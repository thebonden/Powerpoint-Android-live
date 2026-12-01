# Android Live · Hjælp og fejlfinding

## Kom godt i gang

1. Åbn Android Live-fanen. Brug en Android-tablet med trådløs fejlfinding, normalt Android 11 eller nyere.

2. Tilslut pc og tablet til samme Wi-Fi. Åbn Udviklerindstillinger → Trådløs fejlfinding på tabletten. Menuernes navne kan variere.

3. Klik Tilføj tablet / QR i PowerPoint. Vælg parring med QR-kode under trådløs fejlfinding på tabletten, og scan koden dér.

4. Vælg tabletten på listen. Skriv eventuelt Dit navn, og tryk Enter.

5. Klik Indsæt / opdater ramme på den ønskede slide. Flyt og tilpas rammen, og start slideshowet.

Gemte tablets forsøges genforbundet ved næste opstart. Forbind valgt genstarter en gemt forbindelse uden QR.

## Forbundet, men intet billede

1. Kontrollér den valgte tablet i listen. Prøv Forbind valgt og derefter Forhåndsvisning.

2. Virker forhåndsvisningen, men ikke slideshowet? Slå Vis livebilleder til. Vælg samme tablet som rammen tilhører, og brug Indsæt / opdater ramme på sliden.

3. Brug én almindelig rektangulær ramme pr. tablet på samme slide. Rammen skal være helt inden for sliden, synlig og uden rotation. Undgå animationer på rammen.

4. Klik tilbage i slideshowet. Sort/hvid skærm, pause, minimering og et andet program i forgrunden skjuler livevinduerne. Kør kun ét slideshow ad gangen.

5. Virker forhåndsvisningen heller ikke? Åbn Forbindelse og genforbindelse her til venstre og se Status og detaljer.

Tablettens besked om en aktiv trådløs forbindelse bekræfter ikke i sig selv, at videoen vises i den rigtige PowerPoint-ramme.

## Tomt felt eller ventetekst

Det tomme, mørke felt er tilsigtet de første 15 sekunder uden livebillede. Både logo og tekst holdes skjult i den periode.

Efter 15 sekunder vises tabletikonet og Venter på forbindelse til med enhedsnavn og dit eget navn. Videoen erstatter feltet, så snart den er klar; den venter ikke på de 15 sekunder.

Hver tablet har sin egen ventetid. Et nyt forbindelsesudfald eller et nyt besøg på sliden starter ventetiden forfra.

Ser du den gamle redigeringstekst kortvarigt? Kontrollér versionen i dette vindue. 0.0.112 rettede ventefeltets opstart; rettelsen er også med i denne version. Særlige overgange og animerede rammer skal afprøves på din opsætning.

## Forbindelse og genforbindelse

1. Kontrollér Wi-Fi på begge enheder, og at trådløs fejlfinding stadig er slået til på tabletten. Hold tabletten vågen under testen.

2. Vælg den gemte tablet og klik Forbind valgt. Ved flere tablets: Klargør / forbind alle. Det bevarer navn og tilknytningen til dine slides.

3. Hvis der tidligere er trykket Stop valgt eller Stop alle, er automatisk genforbindelse slået fra for disse enheder. Forbind valgt aktiverer den igen.

4. Hvis netværket blev skiftet, eller enheden ikke findes: kontrollér, at enhederne må tale sammen. Gæste- og virksomhedsnet kan blokere dette; bed netværksansvarlig om hjælp.

5. Prøv først Opdater valgt / QR, hvis den almindelige genforbindelse ikke hjælper, eller parringen er fjernet. Vælg den eksisterende tablet, så gamle slides bevarer deres tilknytning.

Lukning af PowerPoint alene slår ikke automatisk genforbindelse fra. Programmet prøver igen efter forbindelsesfejl, men kan ikke forhindre netværksudfald eller dvale.

## QR-koden virker ikke

1. Scan i Trådløs fejlfinding → Par enhed med QR-kode på tabletten. Brug ikke den almindelige kameraapp.

2. Kontrollér, at både pc og tablet bruger samme Wi-Fi. Hold QR-vinduet åbent under parringen.

3. Luk QR-vinduet og åbn en ny kode, hvis koden er udløbet. En udløbet QR-kode betyder ikke nødvendigvis, at en tidligere parring er væk; prøv Forbind valgt først.

4. Ved en kendt tablet: brug Opdater valgt / QR. Tilføj tablet / QR er til en ekstra enhed.

5. Hvis tabletten ikke tilbyder trådløs fejlfinding, kan Android-versionen eller enhedens administration begrænse funktionen. Kontakt den ansvarlige for enheden.

## scrcpy mangler eller kan ikke starte

1. Åbn Indstillinger → Find automatisk. Programmet leder efter en komplet scrcpy-installation.

2. Hvis værktøjer mangler, vælg Installér ADB og scrcpy. Læs licensen og godkend download af Googles Platform Tools og Genymobiles komplette scrcpy-pakke. Filerne kontrolleres med SHA-256 og gemmes under %LOCALAPPDATA%\AndroidLive\Tools. Ingen administratorrettigheder eller ændring af WinTAK/PATH. Du kan også vælge en eksisterende komplet scrcpy 4.1–5.x-installation; ADB findes separat.

3. Ved manuelt valg: vælg scrcpy.exe fra den udpakkede mappe sammen med dens øvrige filer.

4. Prøv Forbind valgt igen. Se Status og detaljer, hvis start stadig fejler, og giv den viste fejl til din IT-support.

OBS Studio er ikke nødvendig for Android Live.

## Lyd, fingertryk og orientering

Vælg først den tablet, du vil ændre.

Lyd slår tabletlyd til eller fra på pc'en. Kontrollér også tablettens medielyd, Windows-lydstyrke og valgt højttaler. Nogle Android-versioner eller apps kan begrænse lydoptagelse.

Vis fingertryk viser fysiske berøringer på tabletten. Slå knappen fra igen for at skjule markeringerne.

Orientering kan være Automatisk, Liggende eller Stående. Prøv Automatisk, hvis billedet vender forkert. Hele skærmen tilpasses rammen; sorte kanter er normale ved forskellige billedformater.

Ændringer genstarter kort den valgte tablets videoforbindelse. Lyd kan fortsætte, selv om billedet er skjult på en anden slide; slå Lyd fra eller stop tabletten for at standse den.

## Navne, flere tablets og genbrug

Listen viser Android-enhedens navn og dit eget navn. Skriv i Dit navn og tryk Enter, eller brug Ændr navn… for også at kunne følge Android-navnet igen.

Tilføj flere tablets, og vælg den rigtige, før du indsætter en ramme. Forskellige tablets kan bruges på samme slide eller på hver sin slide.

Gamle rammer opdateres med logo og aktuelle navne ved Indsæt / opdater ramme. Rammen beholder sin placering og enhedstilknytning. Knappen erstatter rammens egen tekst og udseende.

Brug Opdater valgt / QR til at genforbinde en gemt tablet. Fjern fra listen fjerner den gemte profil; de gamle rammer kan derefter ikke vise den. Tilføjelse igen giver en ny tilknytning, så de gamle rammer skal erstattes.

## Klargøring til en undervisningsdag

1. Installér og afprøv opdateringer før undervisningsdagen. Gem præsentationen og luk PowerPoint før installation.

2. På stedet: forbind pc og tablets til undervisningens Wi-Fi. Åbn præsentationen og klik Klargør / forbind alle ved behov.

3. Test en slide med hver tablet, skift frem og tilbage, og prøv lyd, orientering og eventuel præsentationsvisning på projektoren.

4. Sørg for strøm og en passende skærm-/dvaleindstilling efter stedets regler. Wi-Fi og trådløs fejlfinding skal fortsat være tilgængelige.

5. Ved udfald: giv genforbindelsen tid, og følg Forbindelse og genforbindelse, hvis billedet ikke vender tilbage.

En hel undervisningsdag skal afprøves på det konkrete netværk. Automatiske tests er ikke en garanti for otte timers fysisk Wi-Fi-forbindelse.

## Installation eller manglende fane

1. Gem præsentationen og luk alle PowerPoint-vinduer. Kør Android Live-installationsfilen, og vælg Installer / opdater.

2. Åbn PowerPoint igen og se efter Android Live-fanen. Brug installationsprogrammets vejledning, hvis Microsoft-komponenter mangler.

3. Hvis fanen mangler: se Filer → Indstillinger → Tilføjelsesprogrammer → Administrer COM-tilføjelsesprogrammer → Udfør. Se også Deaktiverede elementer. Menuernes navne kan variere.

4. Hvis organisationen administrerer tilføjelsesprogrammer, kontakt IT med installationsfejlen. Ændr ikke generelle sikkerhedsindstillinger for at få programmet til at indlæse.

Android Live er et Windows-tilføjelsesprogram til PowerPoint på skrivebordet. Det er ikke beregnet til PowerPoint i browseren eller på Mac.

## Optagelse, eksport og begrænsninger

Livebilledet og ventevisningen ligger i eksterne vinduer oven på slideshowet. De er ikke indlejret video i selve sliden.

PowerPoints PDF-/videoeksport og deling af kun slideindholdet medtager derfor ikke livebilledet. Test en eventuel optagelse eller deling af hele skærmen særskilt.

Brug statiske, rektangulære rammer. Animerede rammer og særlige overgange kan vise den underliggende grafik, før livevinduet placeres.

OBS Studio kan fortsat bruges som en separat løsning til mere frie forløb; det er ikke en forudsætning for dette tilføjelsesprogram.

## Status og detaljer

Åbn Hjælp og fejlfinding → Status og detaljer. Opdater status for at læse lokale kontroller og seneste fejl. Kopiér kun ved behov; gennemse enhedsnavne og netværksadresser, før du deler oplysninger med support.

Vejledningen til trådløs parring bygger på [Androids officielle ADB-guide](https://developer.android.com/tools/adb#wireless). Enhedens menuer kan variere.
