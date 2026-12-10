# Solution
Indeholder mine tanker bag de designvalg jeg har taget i udviklingsprocessen.

---
## Afklaringer
* Skal det være muligt for den enkelte kunde at oprette sine egne brugergrupper og gruppetyper?
* Vil der altid være specifikke sub-grupper til de forskellige typer af brugergrupper?
* Er det meningen at man altid hører til et compliance-, geografisk- og kunde-team?
* Hvilke typer rapportering er vi interesseret i at lave og vise?
* Bør der være historik på handlinger omkring tildeling af grupper og sager?
* Skal man kunne sætte flere grupper på en sag?

---

## Antagelser og forudsætninger
* Jeg antager at der eksistere en Case- og User-model et andet sted i systemet, hvoraf Case skal udvides her.
* Jeg antager ikke at der er brugt en ORM som EF Core eller Dapper. Det er holdt i mente med modellerne.
* Jeg antager at der er flere permissions end de jeg har fundet på.
* Antager at permissions kun dækker over generiske system rettigheder, som ikke skal være en dynamisk liste.
* Multi-tenant arkitektur i dataopdelingen.

---

## Implementeringsstrategi:
### Database
Databasen skal have tilføjet nye tabeller til at håndtere ``GroupType``, ``GroupRole``, ``UserGroup`` og ``UserGroupRole``.
Der vil blive behov for at udvide ``Case``-tabel med ``AssignedUserId`` og ``AssignedGroupId``, men da de er nullable,
kan vi undgå at lave datamigrering. Det samme gælder ``User``-tabel, da denne implementering ikke tilføjer nyt.

### Backend
Backend skal have tilføjet API'er til CRUD funktioner omkring ``GroupType``, ``GroupRole`` og ``UserGroup`` tabellerne.

Følgende logik skal implementeres som endpoints:
* Mulighed for at tilføje og fjerne permissions fra en rolle.
* Tjek af en rolles permissions.
* Tilføj / fjern sager til en ``UserGroup`` eller ``User``.

Derudover skal der tilføjes og redigeres i queries til rapporterings motoren, så der kan rapporteres, adskilt på ``UserGroups`` eller ``GroupRoles``.
Der skal muligvis også tilføjes en Authorization logik til eksisterende kald.

### Frontend
Frontend skal have tilføjet overblik over Sager der er tildelt brugeren, rollen, eller gruppen.
Der skal laves et overblik så en admin bruger hos de forskellige tenants, kan oprette ``UserGroups``, ``GroupTypes``, og ``GroupRoles``.
Der skal håndteres hvilke views den givne user har adgang til, skal kobles op til ``UserGroup`` og tilhørende ``GroupRole`` ved at tjekke hos backend.

### Tests
Som udgangspunkt vil jeg implementere mine tests med fail-fast tilgang.
Der skal tilføjes backend og frontend Unit-tests for:
* Authorization / permissions håndtering.
* CRUD funktionalitet.
* Rapporterings funktionalitet.

Der skal laves Integrationstests til backendens funktionaliteter og hvad der skal ske ved fejlende kald.

Tests skal kunne køre i CI/CD Pipeline, så tests køres automatisk og rapporteres ved fejlende commits.

---

## Udførelse
For at undgå forstyrrelser for aktive brugere vil deployment skulle ske gradvist gennem testmiljøer, og ideelt tilpasses 
så det kun er en delmængde af brugerne / kunderne, der kommer til at opleve eller teste det nye funktionalitet af.
Før det rulles ud til alle brugere.

Datamodellerne er opsat så de ikke vil påvirke eksisterende data, der skal altså ikke laves migreringer, da de værdier der bliver
tilføjet til eksisterende tabeller, er nullable, og alt andet er nye tabeller. Dermed kan databasen opdateres rimelig smertefrit.
Det vil ideelt blive gjort i staging / test / preprod før prod miljøet, igen for at sørge for smertefri udrulning.

Backend logikken vil være API Endpoints som vil stå klar til når der bliver kaldt fra frontenden.

Frontenden vil være det sidste jeg ruller på, da det er her der visuelt er en forandring for kunderne.
Ideelt vil der være et offentligt testmiljø for brugerne, eller i hvert fald en video eller artikel af det nye funktionalitet.
Det vil klargøre brugerne så godt som muligt på de nye tilføjelser.

---

## Relationsdiagram
Nedenfor ses et simplificeret ER diagram af datamodellen. Bemærk at ``TenantId`` bør være FK for at sikre kobling.
```mermaid
erDiagram
    GroupType ||--o{ UserGroup : "kategoriserer"
    GroupRole ||--o{ UserGroupRole : "definerer users rolle"
    GroupRole ||--o{ UserGroup : ""
    UserGroup ||--o{ Case : "tildeles"
    User ||--o{ UserGroupRole : "hører til grupper"
    User ||--o{ Case : "tildeles"

    GroupType {
        Guid Id PK
        Guid TenantId
        string Name
    }

    UserGroup {
        Guid Id PK
        Guid TenantId
        string Name
        Guid GroupTypeId FK
    }

    UserGroupRole {
        Guid UserId PK, FK
        Guid GroupRoleId FK
    }

    GroupRole {
        Guid Id PK
        Guid TenantId
        Guid UserGroupId
        string Name
        SystemPermission[] Permissions
    }

    Case {
        Guid Id PK
        Guid TenantId
        Guid AssignedUserId FK "Nullable"
        Guid AssignedGroupId FK "Nullable"
    }
```