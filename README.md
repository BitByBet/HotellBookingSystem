# Hotel Booking System

## Om prosjektet

Dette er et konsollbasert hotellbookingsystem laget i C#. Oppgaven har hatt fokus på å bruke objektorientert programmering i praksis, spesielt arv, abstraksjon, interface og polymorfi.

Systemet lar deg registrere gjester, se rom, og opprette bookinger med ulike betalingsmetoder.

---

## Funksjonalitet

Programmet støtter:

* Ulike romtyper (SingleRoom, DoubleRoom, Suite)
* Ulike gjestetyper (RegularGuest og VipGuest)
* Oppretting av bookinger
* Betaling via kort eller Vipps
* Automatisk beregning av pris og eventuell rabatt
* Enkel konsollmeny for bruk

VIP-gjester får 15% rabatt og samler loyalty points, mens vanlige gjester har begrensning på antall bookinger.

---

## Hvordan kjøre programmet

1. Åpne prosjektet i VS Code
2. Åpne terminal
3. Kjør:

```bash
dotnet run
```

Programmet starter med en meny hvor du kan velge hva du vil gjøre.

---

## Testing

Det er laget en enkel TestRunner som kjører automatisk når programmet starter.

Testene sjekker blant annet:

* At VIP-rabatt fungerer riktig
* At totalpris beregnes korrekt
* At man ikke kan booke et rom som allerede er opptatt
* At rom blir ledig etter utsjekk

---

## Struktur

Prosjektet er delt opp i flere deler:

* Models → inneholder klasser som Room, Guest, Booking og Hotel
* Services → betalingsmetoder (CardPayment og VippsPayment)
* Interfaces → IPayable
* Tests → TestRunner

Dette er gjort for å holde koden ryddig og lettere å forstå.

---

## Refleksjon

Jeg har jobbet steg for steg med oppgaven og fokusert på å forstå hvordan klassene henger sammen, spesielt hvordan arv og interface brukes i praksis.

Det mest nyttige har vært å bygge systemet lagvis og teste underveis.

---
