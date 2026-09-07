## Tehnologije

- **Frontend:** Angular 21 
- **Backend:** ASP.NET Core 10 Web API
- **Baza:** PostgreSQL + Entity Framework Core (Code First / Migrations)

## Preduvjeti

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 22+](https://nodejs.org/) i npm
- [PostgreSQL](https://www.postgresql.org/download/) (lokalno instaliran i pokrenut)
- Angular CLI: `npm install -g @angular/cli`

## Pokretanje backenda

1. Pozicioniraj se u backend projekt:
```bash
   cd backend/ContactManagement.Api
```

2. U PostgreSQL-u kreirajte praznu bazu proizvoljnog naziva, npr. contactsdb, te u connection stringu koristite isti taj naziv.

3. Postavi connection string preko user-secrets:
```bash
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=contactsdb;Username=postgres;Password=TVOJA_LOZINKA"
```

4. Primijeni migracije:
```bash
   dotnet ef database update
```

5. Pokreni API:
```bash
   dotnet run
```

   API bi trebao biti dostupan na `http://localhost:5027` (provjeri točan port u konzoli). Swagger dokumentacija: `http://localhost:5027/swagger`.

   Pri prvom pokretanju, aplikacija automatski ubacuje testne kontakte u praznu bazu.

## Pokretanje frontenda

1. Pozicioniraj se u frontend projekt:
```bash
   cd frontend/contact-management
```

2. Instaliraj ovisnosti:
```bash
   npm install
```

3. Pokreni dev server:
```bash
   ng serve
```

   Aplikacija je dostupna na `http://localhost:4200`.

**Napomena:** backend URL je hardkodiran u `src/app/features/contacts/services/contact.service.ts` (`baseUrl`). Ako backend radi na drugom portu, prilagodi tu vrijednost.

## Pokretanje testova

```bash
cd backend/ContactManagement.Tests
dotnet test
```