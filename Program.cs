// ============================================================================
// GIK299 – F6: BankAccount steg 3
// Startpunkt för programmet. Samma körning som i F5, men nu fångar Main de
// exceptions som BankAccount kastar, med try, flera catch och finally.
// ============================================================================

namespace GIK299_F6_BankAccount;

class Program
{
    static void Main(string[] args)
    {
        BankAccount account1 = new BankAccount("Ulrika", 5000m);

        // Sätt kontotyp med ett värde från enumen AccountType
        account1.Type = AccountType.Business;

        Console.WriteLine($"Kontotyp: {account1.Type}");
        Console.WriteLine();

        account1.Deposit(10000m);

        Console.WriteLine($"Saldo: {account1.GetBalance()} kr");

        Console.WriteLine();

        // Ett giltigt uttag: inget kastas, så ingen catch körs
        WithdrawAndHandleErrors(account1, 2000m);

        // Uttaget är större än saldot: Withdraw kastar InvalidOperationException
        WithdrawAndHandleErrors(account1, 20000m);

        // Negativt belopp: Withdraw kastar ArgumentException
        WithdrawAndHandleErrors(account1, -500m);

        // Felaktig insättning: Deposit kastar ArgumentException
        try
        {
            account1.Deposit(0m);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Fel vid insättning: {ex.Message}");
        }

        Console.WriteLine();

        // Bara lyckade transaktioner hamnar i historiken
        account1.PrintHistory();

        Console.WriteLine();

        // ---------------------------------------------------------------
        // null och NullReferenceException
        // ---------------------------------------------------------------
        // En variabel av referenstyp kan vara null, alltså inte peka på något
        // objekt på heapen. Frågetecknet i BankAccount? säger att det är tillåtet.
        BankAccount? account2 = null;

        // Ta bort kommentaren på raden nedan och kör. Programmet kraschar med en
        // NullReferenceException. Läs stack trace i felutskriften: den visar
        // vilken metod och vilken rad felet uppstod på.
        // account2.Deposit(100m);

        // En NullReferenceException är ett programmeringsfel. Den ska vi inte fånga
        // med try/catch, utan undvika genom att kontrollera null innan vi använder variabeln.
        if (account2 != null)
        {
            account2.Deposit(100m);
        }
        else
        {
            Console.WriteLine("account2 är null, inget konto att sätta in pengar på.");
        }
    }

    // Försöker göra ett uttag och hanterar de fel som Withdraw kan kasta.
    static void WithdrawAndHandleErrors(BankAccount account, decimal amount)
    {
        Console.WriteLine($"Försöker ta ut {amount} kr");

        try
        {
            account.Withdraw(amount);
            Console.WriteLine("Uttaget lyckades.");
        }
        // Flera catch: den första catch som passar exceptionens typ körs.
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Fel belopp: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Uttaget gick inte: {ex.Message}");
        }
        // finally körs ALLTID, både när det gick bra och när en exception fångades
        finally
        {
            Console.WriteLine($"Saldo: {account.GetBalance()} kr");
            Console.WriteLine();
        }
    }
}
