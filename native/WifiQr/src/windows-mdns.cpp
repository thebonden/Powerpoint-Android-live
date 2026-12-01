// SPDX-License-Identifier: GPL-2.0-or-later
#include "windows.hpp"
#include "qr-pairing.hpp"
#include <windns.h>
#include <atomic>
#include <mutex>

namespace au {
namespace {
// The request, cancellation handle and query string outlive an asynchronous cancellation.
// Caller and completion callback each own one reference; no detached callback sees stack memory.
struct Resolve {
    std::atomic<unsigned> references{2};
    std::wstring name;
    DNS_SERVICE_RESOLVE_REQUEST request{};
    DNS_SERVICE_CANCEL cancellation{};
    Handle done;
    std::mutex mutex;
    std::string endpoint;
    void release(){if(references.fetch_sub(1)==1)delete this;}
    static void WINAPI complete(DWORD status,PVOID context,PDNS_SERVICE_INSTANCE instance) noexcept {
        auto self=static_cast<Resolve*>(context);
        try {
            if(status==ERROR_SUCCESS && instance && instance->pszInstanceName && instance->ip4Address) {
                std::wstring actual=instance->pszInstanceName;
                if(!actual.empty()&&actual.back()==L'.')actual.pop_back();
                if(_wcsicmp(actual.c_str(),self->name.c_str())==0) {
                    auto ip=reinterpret_cast<const unsigned char*>(instance->ip4Address);
                    auto address=std::to_string(ip[0])+"."+std::to_string(ip[1])+"."+std::to_string(ip[2])+"."+std::to_string(ip[3])+":"+std::to_string(instance->wPort);
                    if(valid_endpoint(address)){std::lock_guard<std::mutex> lock(self->mutex);self->endpoint=address;}
                }
            }
        } catch(...) { /* Allocation failure must not escape the Windows callback. */ }
        if(instance)DnsServiceFreeInstance(instance);
        SetEvent(self->done.h);
        self->release();
    }
};
}
std::string resolve_mdns_service(const std::string &name,const std::string &type,const Cancel &cancel,unsigned timeout_ms) {
    if(!service_token(name)||(type!="_adb-tls-pairing._tcp"&&type!="_adb-tls-connect._tcp"))
        throw std::runtime_error("Ugyldig QR-tjeneste.");
    if(cancel())throw std::runtime_error("Annulleret");
    auto state=new Resolve();
    struct Release {Resolve *state;~Release(){state->release();}} caller{state};
    try {state->name=wide(name+"."+type+".local");}
    catch(...){state->release();throw;}
    state->done.h=CreateEventW(nullptr,TRUE,FALSE,nullptr);
    if(!state->done.h){state->release();return {};}
    state->request.Version=DNS_QUERY_REQUEST_VERSION1;
    state->request.InterfaceIndex=0; // All interfaces, including PCs with both Ethernet and Wi-Fi.
    state->request.QueryName=state->name.data();
    state->request.pResolveCompletionCallback=Resolve::complete;
    state->request.pQueryContext=state;
    auto status=DnsServiceResolve(&state->request,&state->cancellation);
    if(status!=DNS_REQUEST_PENDING){state->release();return {};}
    auto end=GetTickCount64()+timeout_ms;
    while(WaitForSingleObject(state->done.h,25)==WAIT_TIMEOUT) {
        if(cancel()||GetTickCount64()>=end){DnsServiceResolveCancel(&state->cancellation);return {};}
    }
    if(cancel())throw std::runtime_error("Annulleret");
    std::lock_guard<std::mutex> lock(state->mutex);return state->endpoint;
}
}
