# HelpdeskApp

IT gedimų registravimo ir valdymo sistema, sukurta VU Kauno fakulteto praktiniam darbui Nr. 2 (2026 m.). Sistemos tikslas – registruoti gedimus, stebėti jų sprendimą ir valdyti IT įrangą.

## Komanda

- **Tomas Repšys** – gedimų registravimas ir peržiūra, slapukai, lankomumo analitika, spausdinama ataskaita, navigacijos tobulinimas, testavimas ir dokumentacija.
- **Klaidas Kasparavičius** – naudotojų registracija ir vaidmenų valdymas, įrangos CRUD, naudotojų skydeliai, gedimų valdymas, duomenų modeliai, migracijos, sąsajos stilizavimas ir testavimas.

## Technologijos

- C#, .NET 9 SDK, ASP.NET Core MVC ir Razor.
- Entity Framework Core ir ASP.NET Core Identity 9.0.8, SQLite.
- HTML, CSS, JavaScript, Bootstrap 5.3.3, jQuery 3.7.1, jQuery Validation 1.21.0, jQuery Validation Unobtrusive 4.0.0.

NuGet paketai nurodyti `HelpdeskApp.csproj`, sąsajos bibliotekos pateiktos `wwwroot/lib/`.

## Diegimas ir paleidimas

Įdiekite [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0). Išskleiskite projekto archyvą ir atidarykite terminalą aplanke, kuriame yra `HelpdeskApp.csproj`.

```powershell
dotnet restore
dotnet tool install --global dotnet-ef --version 9.0.8
dotnet ef database update
dotnet dev-certs https --trust
dotnet run --launch-profile https
```

Jei `dotnet-ef` jau įdiegtas ir jo versija suderinama, diegimo komandą praleiskite.

Naršyklėje atidarykite [https://localhost:7015](https://localhost:7015). Programa sustabdoma terminale paspaudus `Ctrl+C`.

Duomenų bazė `app.db` sukuriama vykdant migracijas. Jungtis nustatyta `appsettings.json`, serverio adresai – `Properties/launchSettings.json`. Pradiniai duomenys sukuriami paleidus programą. Vieša priegloba nenaudojama.

## Demonstracinės paskyros

| Vaidmuo    | El. paštas      | Funkcijos                                                                      |
| ---------- | --------------- | ------------------------------------------------------------------------------ |
| User       | `user@test.lt`  | Gedimų registravimas ir savo gedimų peržiūra.                                  |
| Technician | `it@test.lt`    | Gedimų paieška, filtravimas, uždarymas, įrangos CRUD ir spausdinama ataskaita. |
| Admin      | `admin@test.lt` | Techniko funkcijos, vaidmenų valdymas ir lankomumo statistika.                 |

Visų pradinių demonstracinių paskyrų slaptažodis – `Test123!`. Paskyros skirtos tik vietinei demonstracijai su testiniais duomenimis. Esamų paskyrų slaptažodžiai automatiškai neatkuriami.

Slapukų nustatymuose galima sutikti su analitika arba jos atsisakyti. Pasirinkimas saugomas 30 dienų ir gali būti pakeistas poraštėje. Lankomumo statistika renkama tik gavus sutikimą.

## Testavimas

```powershell
dotnet build
dotnet ef migrations list
```

Rankiniu būdu tikrinamas gedimų registravimas ir uždarymas, įrangos CRUD, filtrai, prieigos teisės, ataskaitos spausdinimas, slapukų pasirinkimas ir analitika. Išsamūs testavimo rezultatai pateikiami praktinio darbo ataskaitoje.

## Žinomi apribojimai

- Šalinant įrangą pašalinami susiję gedimai; pakeitus naudotojo vaidmenį į techniko ar administratoriaus, gali būti prarasta jo gedimų istorija.
- Pakeitus vaidmenį rekomenduojama prisijungti iš naujo.
- Prieš viešą diegimą būtina pašalinti fiksuotų demonstracinių paskyrų ir automatinio administratoriaus priskyrimo logiką.
- Analitika skaičiuoja puslapių peržiūras, o ne unikalius lankytojus.

## Šaltiniai ir DI naudojimas

- [ASP.NET Core](https://learn.microsoft.com/aspnet/core/), [EF Core](https://learn.microsoft.com/ef/core/), [SQLite](https://www.sqlite.org/docs.html).
- [Bootstrap](https://getbootstrap.com/), [jQuery](https://jquery.com/), [jQuery Validation](https://jqueryvalidation.org/) – MIT; [jQuery Validation Unobtrusive](https://github.com/aspnet/jquery-validation-unobtrusive) – Apache 2.0.

„ChatGPT“ naudotas kodo peržiūrai, funkcijų įgyvendinimo pasiūlymams, klaidų šalinimui, testavimo scenarijams, dokumentacijai ir diagramoms rengti.
