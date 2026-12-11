# Bruktbørsen

Bruktbørsen er en Blazor Web App som fungerer som klient for REST API-et utviklet i mappeinnlevering del 1.

## Funksjonalitet

- Registrering og innlogging
- Opprettelse og administrasjon av annonser
- Budgivning
- Favoritter
- Analysefunksjoner
- Kategoriadministrasjon

---

# Krav

- .NET 10 SDK
- API-prosjektet (Mappeinnlevering del 1)

---

# Oppstart

## 1. Start API-et

Åpne API-prosjektet og kjør:

```bash
dotnet run
```

API-et kjører på:

```text
https://localhost:XXXX
```

(Fyll inn korrekt port)

---

## 2. Start klienten

Åpne Bruktborsen.Client og kjør:

```bash
dotnet run
```

Klienten kjører på:

```text
http://localhost:5133
```

---

# Oppstartsrekkefølge

1. Start API-et
2. Start klienten
3. Klienten åpnes automatisk i nettleseren

---

# Testbrukere

Følgende brukere er opprettet som seed-data og kan brukes til testing.

| Rolle | Navn | E-post | Passord |
|---------|---------|---------|---------|
| Admin | Admin Adminsen | admin@brukt.no | Admin123! |
| User | Ola Nordmann | ola@brukt.no | User123! |
| User | Kari Nordmann | kari@brukt.no | User123! |
| User | Per Hansen | per@brukt.no | User123! |

## Administrator

Administratorbrukeren kan:

- Opprette kategorier
- Slette kategorier
- Teste admin-funksjonalitet

E-post:

```text
admin@brukt.no
```

Passord:

```text
Admin123!
```

## Vanlige brukere

Følgende brukere kan brukes til testing av:

- Innlogging
- Favoritter
- Opprettelse av annonser
- Budgivning
- Analysefunksjoner

### Ola Nordmann

```text
E-post: ola@brukt.no
Passord: User123!
```

### Kari Nordmann

```text
E-post: kari@brukt.no
Passord: User123!
```

### Per Hansen

```text
E-post: per@brukt.no
Passord: User123!
```

# Repository

Prosjektet består av:

```text
Mappeinnlevering_2       (API)
Bruktborsen.Client       (Blazor Web App)
```