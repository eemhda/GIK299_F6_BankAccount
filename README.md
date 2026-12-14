# GIK299_F6_BankAccount

Exempelkod till föreläsning F6 i kursen GIK299 Objektorienterad programmering, Högskolan Dalarna.

Exemplet bygger vidare på `BankAccount` från F5 (steg 2, repot `GIK299_F5_BankAccount`). I steg 3 får kontot **lämplig felhantering**: klassen kastar exceptions när något är fel, och `Main` fångar dem.

## Filer

| Fil | Innehåll |
|---|---|
| `BankAccount.cs` | Klassen `BankAccount`. Konstruktorn, `Deposit` och `Withdraw` kastar exceptions vid fel. Ny metod `PrintHistory()` |
| `AccountType.cs` | Enumen `AccountType` (samma som i F5) |
| `Transaction.cs` | Structen `Transaction` (samma som i F5) |
| `Program.cs` | `Main` som provar metoderna och fångar fel med `try`, flera `catch` och `finally`. Visar också `null` |

## Nytt sedan steg 2

- **Kasta i klassen, fånga i den som anropar.** I F5 skrev `Deposit` ut ett felmeddelande och `Withdraw` fångade sin egen exception. Då fick `Main` aldrig veta att något gick fel. Nu kastar klassen och `Main` bestämmer vad som ska hända.
- **`throw new ArgumentException(...)`** när argumentet är fel, t.ex. ett belopp som är 0 eller mindre, eller ett negativt startsaldo i konstruktorn.
- **`throw new InvalidOperationException(...)`** när argumentet i sig är okej men objektet inte är i ett läge där åtgärden går, t.ex. uttag större än saldot.
- **Flera `catch`:** metoden `WithdrawAndHandleErrors` i `Program.cs` har en `catch` per typ av exception. Den första som passar körs.
- **`finally`** körs alltid, både när det gick bra och när en exception fångades. Här skrivs saldot ut.
- **Inget ändras vid fel:** `throw` avbryter metoden direkt, så saldot och historiken ändras bara när uttaget är giltigt. `PrintHistory()` visar bara lyckade transaktioner.
- **`null` och `NullReferenceException`:** `BankAccount? account2 = null;` pekar inte på något objekt. Att anropa en metod på den kraschar programmet. Det är ett programmeringsfel som vi undviker med `if (account2 != null)` i stället för att fånga det.

## bool eller exception?

I F5 kunde `Withdraw` ha returnerat `bool` (true om det gick, false annars). Det fungerar, men den som anropar kan glömma att kolla returvärdet, och vi får inte veta *varför* det gick fel. En exception går inte att missa: fångas den inte någonstans stoppas programmet. Den bär också med sig ett meddelande och en stack trace.

## Köra programmet

Öppna `GIK299_F6_BankAccount.csproj` i Visual Studio eller Rider och kör, eller kör i en terminal:

```
dotnet run
```

Förväntad utskrift (klockslagen blir de du kör programmet):

```
Kontotyp: Business

Saldo: 15000 kr

Försöker ta ut 2000 kr
Uttaget lyckades.
Saldo: 13000 kr

Försöker ta ut 20000 kr
Uttaget gick inte: Otillräckligt saldo för uttag.
Saldo: 13000 kr

Försöker ta ut -500 kr
Fel belopp: Beloppet måste vara större än 0.
Saldo: 13000 kr

Fel vid insättning: Beloppet måste vara större än 0.

Transaktioner för Ulrika:
  10:00  10000 kr
  10:00  -2000 kr

account2 är null, inget konto att sätta in pengar på.
```

## Prova själv

1. Ta bort kommentaren framför `account2.Deposit(100m);` i `Program.cs` och kör. Läs stack trace: vilken metod och vilken rad pekar den på? Lägg också märke till varningen du får från kompilatorn.
2. Ta bort `try` och `catch` runt `account1.Deposit(0m);` och kör. Vad händer med resten av programmet?
3. Byt plats på de två `catch`-blocken i `WithdrawAndHandleErrors`. Spelar ordningen någon roll här? Lägg sedan till `catch (Exception ex)` **först**. Vad säger kompilatorn, och varför?
4. Skapa ett konto med negativt startsaldo, `new BankAccount("Test", -100m)`, inuti en `try` och fånga felet.
5. Sätt en breakpoint på `throw` i `Withdraw` och stega med F10. Vart hoppar programmet?
