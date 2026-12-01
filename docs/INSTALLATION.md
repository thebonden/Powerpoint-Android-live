# Flyt PowerPoint mellem pc’er · 0.0.115

1. På den pc, hvor du sætter slides op, skal Android Live 0.0.115 være installeret. Åbn præsentationen og gem den med **Ctrl+S**. Det gælder også eksisterende præsentationer, der er oprettet i ældre versioner.
2. Kopiér den gemte `.pptx` eller `.pptm` til præsentations-pc’en.
3. Installér Android Live 0.0.115 på præsentations-pc’en. **Du behøver ikke Copilot, Codex eller udviklingsværktøjer.** ADB og scrcpy kan klargøres af pluginet.
4. Åbn præsentationen. Tabletprofilerne hentes ind. Vælg **Forbind valgt**; kræver tabletten ny godkendelse, vælg den importerede tablet og brug **Opdater valgt / QR**. Brug ikke Tilføj tablet til at genskabe en eksisterende rammes tablet.
5. Gem efter ændringer. Rammernes placering og tabletidentitet bevares, også med flere tablets.

Kun profiler med rammer i præsentationen gemmes. Navne, hardwareidentitet, sidste netværksadresse og billedindstillinger følger med. Ingen ADB-parringsnøgler, adgangskoder eller pc-specifikke programstier gemmes. Import starter ikke forbindelser automatisk og overskriver ikke eksisterende lokale profiler. Filer med identitetskonflikter får ikke lov at vise en forkert tablets billede. Samme tablet kan være kendt under forskellige slide-id’er på de to pc’er; de bevares.

Tabletdata ligger i præsentationens brugerdefinerede XML-del. Gem i moderne PowerPoint-format. Dokumentinspektion eller andre programmer, der fjerner disse data, fjerner også de medfølgende tabletprofiler. Filen kan stadig vises uden plugin, men uden livebillede.

## Rettelse af HTTPS-download

0.0.115 bruger TLS 1.2 på pluginets egen downloadforbindelse, så ældre TLS-standarder i Office ikke forhindrer hentning. PowerPoints globale netværksindstillinger og certifikatkontrol ændres ikke. Fejlbeskeden viser nu den underliggende netværksfejl; proxy/firewall eller certifikatproblemer kan stadig kræve lokal IT-hjælp.

## Automatisk klargøring af ADB og scrcpy (0.0.115)

Klik **Tilføj tablet / QR** eller **Indstillinger → Find automatisk**. Android Live søger efter komplette værktøjer i gemt placering, egen værktøjsmappe, PATH, Android SDK, WinGet og almindelige scrcpy-mapper. Netværksstier, symbolske links og WinTAK-mapper afvises.

Mangler kompatible værktøjer, vælg **Installér ADB og scrcpy…**. Før download vises versioner, kilde, destination og licensinformation. **Nej** henter intet. **Ja** henter Google Android Platform Tools 37.0.3 og Genymobile scrcpy 5.0.1 via HTTPS, kontrollerer faste SHA-256-værdier, udpakker hele pakkerne og kontrollerer versionerne før de vælges.

Filerne ligger i nye mapper under `%LOCALAPPDATA%\AndroidLive\Tools`. Der kræves ikke administratorrettigheder. PATH og eksisterende installationer ændres ikke. Installationsprogrammet til selve pluginet foretager ingen skjult værktøjsdownload. ARM-maskiner får manuel officiel vejledning; respekter virksomhedens IT-politik.

ADB skal bruge protokol 1.0.41 og Platform Tools mindst 30.0.0. scrcpy 4.1–5.x understøttes, med server, SDL, FFmpeg, swresample og libusb. En enkelt adb.exe er ikke tilstrækkelig. ADB kan ligge separat fra scrcpy og vælges eksplicit til både QR, enhedsopslag og videoforbindelse.

Ved checksumfejl, ufuldstændig pakke, timeout eller afbrudt download vælges pakken ikke. Prøv igen eller vælg en komplet eksisterende installation. Tidligere valgte værktøjer og tablets bevares. En fuldført første pakke kan genbruges ved senere søgning, hvis anden download afbrydes.

Den delte server på localhost:5037 kontrolleres via en læseforespørgsel før ADB-operationer og før scrcpy startes. Inkompatible og ukendte svar afvises; ingen automatisk kill-server/reset bruges. QR-helperen kontrollerer igen før hver kommando. WinTAK ændres ikke.

# Nem installation · Android Live 0.0.115

Del **Android-Live-0.0.115-Setup.exe** med hver bruger. Det er én samlet installationsfil. Der skal ikke pakkes ZIP-filer ud, vælges mapper eller installeres udviklingsværktøjer.

1. Gem præsentationen, og luk PowerPoint.
2. Dobbeltklik på **Android-Live-0.0.115-Setup.exe**.
3. Klik **Installer / opdater**, og følg eventuelle Microsoft-vinduer.
4. Når installationsprogrammet skriver **Færdig**, start PowerPoint normalt.

Installationsfilen skal køres af den Windows-bruger, som skal bruge PowerPoint; brug ikke Kør som administrator. Den placerer selv programmet i en kort, fast mappe under brugerens lokale appdata. Den samme fil kan deles med flere brugere på hver deres pc. IT kan også udrulle den centralt i brugerkontekst med den separate IT-pakke. Se [IT-vejledningen](IT-DEPLOYMENT.md).

## Forudsætninger og første forbindelse

Windows 10 (1607 eller nyere)/11, 64-bit, med desktop-PowerPoint. Installationsvinduet kræver .NET Framework 4.6.2 eller nyere (normalt allerede på disse Windows-versioner). Hvis selve Office-tilføjelsen mangler .NET Framework 4.8 eller VSTO Runtime, starter Microsofts komponentinstallation. Den kan kræve internet, administratorhjælp og genstart. Efter genstart køres den samme installationsfil igen.

Brug **scrcpy 4.1–5.x**. Android Live finder en eksisterende installation eller tilbyder selv at hente og installere de kontrollerede værktøjspakker efter samtykke. Selve plugin-installeren henter ikke værktøjer i baggrunden. Brugeren skal også aktivere Trådløs fejlfinding og godkende tabletparringen første gang. OBS Studio er ikke nødvendigt.

## Opdatering og fjernelse

Kør den nye versions installationsfil på samme måde. Programmet kontrollerer PowerPoint, validerer hele pakken og flytter kendte tidligere Office-installationer til den faste placering. Tabletindstillinger og PPTX-filer bevares.

Ved en afbrudt Office-installation forsøger programmet at gendanne gamle programfiler og registreringen. Statusvinduet fortæller, hvis geninstallationen af den gamle udgave ikke lykkes. Backups beholdes til fejlfinding. Hvis den gamle kildeplacering mangler, eller der er modstridende registreringer, kan Windows' Installerede apps stadig være nødvendige; programmet fjerner ikke ukendte installationer.

Fjern **Android Live / AndroidLive** via Windows' Installerede apps for at deaktivere tilføjelsen. De udpakkede programfiler/backups og tabletindstillinger bevares lokalt.

## Før bred deling

Denne udgave er en udviklingsudgave. Den ydre EXE er endnu ikke offentligt udgiversigneret, og Office-manifester bruger et udviklingscertifikat. Windows/Microsoft kan vise en advarsel om ukendt udgiver. Brugerne skal selv vurdere tillidsprompter; installationsprogrammet ændrer ikke sikkerhedsindstillinger og tilføjer ikke certifikater til betroede udgivere.

Før bred distribution skal en ansvarlig udgiver levere et offentligt signeringscertifikat eller en tilsvarende godkendt signeringstjeneste, og vi skal teste installation/opdatering på rene pc'er. Lydløs IT-installation er implementeret i brugerkontekst. IT skal klargøre forudsætninger og godkende udgiversignaturen; det er ikke en MSI-installation for alle brugere på én gang.

Den gamle ZIP-pakke er kun til fejlfinding/udvikling. Brug den samlede EXE til almindelige brugere.
## På undervisningsdagen

Åbn din gemte PowerPoint på den samme pc/brugerprofil. Tænd Trådløs fejlfinding på tablets, og forbind dem til samme Wi-Fi som pc'en. PowerPoint forsøger automatisk at genforbinde de gemte tablets, når deres identitet er kendt. Hvis du tidligere har valgt **Stop**, tryk **Klargør / forbind alle** for at starte dem igen.

Programmet forsøger først den gemte adresse og derefter annoncerede Wi-Fi-enheder, som matcher den kendte enheds identitet. Første gang efter opgradering skal en gammel enhed muligvis opdateres med QR, så identiteten kan læses.

Hvis en enhed ikke bliver fundet: tjek samme Wi-Fi og Trådløs fejlfinding, vælg den i **Tablet**, og prøv **Forbind valgt**. Knappen åbner ikke QR. Hvis parringen mangler, eller forbindelsesadressen skal opdateres manuelt, brug **Opdater valgt / QR**. Scan en ny QR-kode, eller skriv forbindelsesadressen fra tabletten. Brug denne knap til eksisterende enheder; **Tilføj tablet / QR** er til nye enheder. Egne navne og slide-tilknytninger bevares.

En ny enhed får automatisk sit Android-navn, fx Tablet001; hvis Android ikke oplyser det, bruges modellen eller Tablet 1 osv. Gamle standardnavne som **Tablet 1** bliver også opdateret ved næste forbindelse.

Vil du give eller ændre dit eget navn: vælg tabletten i listen, skriv i feltet **Dit navn** ved listen, og tryk **Enter**. Navnet bliver gemt med det samme og huskes ved genforbindelse. Enheden behøver ikke være forbundet. Du kan fx ændre **Hold A** til **Nyt kursus**, når du genbruger slides; rammerne beholder forbindelsen til samme enhed.

Knappen **Ændr navn…** åbner også et navnevindue. Her kan du altid skrive i navnefeltet; når du skriver, vælges dit eget navn automatisk. Klik **Gem**. Vil du igen følge Android-navnet, sæt markeringen i **Brug enhedens Android-navn** og gem. Hvis Android-navnet endnu ikke er læst, hentes det ved næste forbindelse.

Listen viser begge navne, fx **Tablet001 — Undervisning**: først Android-navnet, derefter dit eget navn. Er de ens, vises navnet kun én gang. Hvis Android-navnet endnu ikke er hentet, står det tydeligt sammen med dit eget navn; forbind enheden for at hente navnet.

### Fjern en tablet fra listen

Vælg enheden, klik **Fjern fra listen**, og bekræft. Dens livebillede stoppes, og den fjernes fra den gemte liste og status. Andre enheder fortsætter. Android-parringen fjernes ikke.

Slides og rammer bliver bevaret, men rammer til den fjernede enhed viser ikke længere livebillede. Tilføjer du enheden igen, får den en ny plads i listen; slet dens gamle rammer og indsæt nye med **Indsæt / opdater ramme**. Brug i stedet **Opdater valgt / QR**, hvis du vil genforbinde en eksisterende enhed og beholde rammernes tilknytning.

Navnevalget ændrer hverken navnet på selve Android-enheden eller forbindelsen mellem tablet og slides. Rammen viser fx **Livebillede fra Tablet001 — INSTRUKTØR** og **under slideshow**, uden versionsnummer. Begge navne bruges; ens navne vises kun én gang.

Har du allerede en ramme på sliden: vælg dens tablet i listen, og klik **Indsæt / opdater ramme**. Det opdaterer teksten i den eksisterende ramme uden at indsætte en ekstra ramme eller ændre enhedens slide-tilknytning. Brug samme knap efter navneændringer, når du genbruger en slide. Eventuel tekst, du selv har skrevet inde i tabletrammen, erstattes ved denne handling.

QR-koden bruges kun til parring og vises i en kort session. Den gemmes ikke i præsentationen og forlænges ikke til 24 timer. Android styrer parringsgodkendelsen og kan slå trådløs fejlfinding fra eller ændre forbindelsesadressen. Ny QR er kun nødvendig, hvis den tidligere parring/genforbindelse ikke længere virker. Netværk, der blokerer mDNS eller trafik mellem klienter, kan kræve manuel adresse eller et andet Wi-Fi.

Enhedslisten tilhører pc'ens brugerprofil. Flytning af PPTX til en anden pc overfører ikke enhedslisten. Livebilleder er fortsat eksterne vinduer; de bliver ikke til indlejret video eller en del af PDF/videoeksport.
## Neutralt navn og eksisterende indstillinger

Programmet hedder **Android Live**. Organisationsnavnet er fjernet fra produktnavn, nye programfiler, namespaces, certifikatnavn og nye datamapper. Gamle identifikatorer findes kun i kompatibilitetskoden, så tidligere installerede udgaver, gemte tabletindstillinger og eksisterende slides kan migreres. Dine egne tablet-navne ændres ikke.

Der er to leverancer: **Android-Live-0.0.115-Setup.exe** til almindelig installation og **Android-Live-0.0.115-IT.zip** til IT med samme EXE, lydløse kommandoer, detektion og vejledning.
## Hele skærmen i rammen

Android Live tilpasser automatisk hele Android-skærmen til tabletrammen og forhåndsvisningen. Billedet bevarer sine proportioner og bliver ikke beskåret eller strakt. Hvis rammen og enheden har forskellige formater, vises sorte kanter over/under eller ved siderne. Du kan frit gøre rammen bredere, smallere, større eller mindre. Tilpasningen følger også enhedens rotation.

Dette ændrer kun visningen på pc'en. Indhold, som Android selv skjuler, fx systembjælker i fuldskærmsapps, vises ikke ved denne tilpasning.
## En hel undervisningsdag og pauser

Planlæg klargøring og undervisning som ét samlet forløb, fx én times test og otte timers undervisning. Programmet har ingen fast grænse for, hvor længe det forsøger at bevare forbindelserne.

- Åbn PowerPoint med pc og tablet på samme Wi-Fi og Trådløs fejlfinding tændt. Gemte, kendte tablets genforbindes automatisk. Start slideshow eller Forhåndsvisning for at se billedet; opstart åbner ikke forhåndsvisningsvinduer af sig selv.
- Test alle de enheder og slides, du skal bruge, før undervisningen. Navne, rammer, lyd og orientering bevares ved genforbindelse.
- Lad forbindelserne være startet i pauser og på slides uden tabletbillede. Programmet kontrollerer dem løbende og genforbinder ved udfald. Det kræver ikke, at du går ud af slideshowet.
- Sørg for strøm og undgå, at pc'en går i dvale. Androids strømbesparelse, Wi-Fi og Trådløs fejlfinding styres fortsat af enheden; programmet ændrer ikke disse indstillinger.
- **Stop valgt / Stop alle** standser også automatisk genforbindelse og huskes næste gang PowerPoint åbnes. **Forbind valgt / Klargør / forbind alle** aktiverer det igen.
- Ved genforbindelse kan billedet være væk en periode. Forsøg har tidsgrænser og stigende pauser. **Status** viser, hvad programmet forsøger, og seneste fejl.
- Hvis en gammel tablet mangler en gemt identitet, vælg **Forbind valgt** én gang. Programmet vælger ikke en tilfældig tablet som erstatning.

QR-koden skal ikke fornys alene, fordi PowerPoint lukkes. Genforbindelse bruger den eksisterende parring. Hvis Android har fjernet godkendelsen, skal du godkende/parre igen. Se [Androids vejledning om Wi-Fi-forbindelse](https://developer.android.com/tools/adb#wireless).

Ni timers drift er testet med simuleret tid og gentagne udfald i programtests. En rigtig ni timers test med de konkrete tablets, netværk, pauser og strømforhold er stadig nødvendig før heldagsbrug kan regnes som afprøvet.
## Tablet siger forbundet, men intet billede efter opstart

Version 0.0.110 retter en fejl i 0.0.109, hvor genforbindelsen fandt tabletten, men videostarten blev afvist på grund af forkert programtråd. **Status** viste i dette tilfælde “Call the controller on PowerPoint's UI thread.”

Indtil opdateringen er installeret, kan **Forbind valgt** starte den gemte forbindelse uden ny QR. I redigeringsvisning ses billedet i **Forhåndsvisning**; på selve sliden vises det under slideshow, når enhedens ramme er indsat og **Vis livebilleder** er slået til. Den automatiske opstart åbner ikke forhåndsvisningsvinduet af sig selv.
## Rolig start på slides med livebillede

I 0.0.111 dækker et tomt, mørkt felt redigeringsteksten, mens livebilledet mangler. **Både ikon og ventetekst er skjult de første 15 sekunder.** Derefter vises et tabletikon og “Venter på forbindelse til” med enhedsnavn og dit eget navn. Livebilledet vises, så snart det er klar; de 15 sekunder forsinker kun ventevisningen. Hver tablet har sin egen ventetid.

Ved et nyt forbindelsesudfald starter de 15 sekunder forfra. Slidens gemte tekst ændres ikke. Ventefelt og video er eksterne vinduer, som følger slideshowet; animerede rammer og særlige overgange skal afprøves på den konkrete opsætning.
### Rettelse i 0.0.112

I 0.0.111 kunne den gamle tekst stadig ses under den korte opstart: ventefeltets Windows-vindue var markeret synligt, men formularens normale visning var ikke startet. 0.0.112 retter denne visning samt skjul/genvisning. Forsinkelsen er fortsat 15 sekunder for både ikon og ventetekst; livebilledet forsinkes ikke.
## Logo, ikoner og hjælp i 0.0.115

Knapperne i Android Live-fanen har nu ikoner. Vælg **Hjælp og fejlfinding** for at søge i den danske vejledning uden internet. **Status** åbner fanen med lokale kontroller og tekniske detaljer i det samme vindue. Kopiering til support sker kun, når du selv klikker; gennemse indholdet, før du deler det.

Nye rammer indeholder tablet/Wi-Fi-logoet. På en gammel ramme: vælg den tilhørende tablet og klik **Indsæt / opdater ramme**. Det opdaterer rammens grafik og tekst, men bevarer placering, størrelse og enhedstilknytning. Tekst eller farver, du selv har ændret inde i rammen, bliver erstattet ved denne handling.

Logoet i ventevisningen kommer først efter 15 sekunder uden livebillede. Rettelsen fra 0.0.112 er med. Se også [Hjælp og fejlfinding](HELP.md).