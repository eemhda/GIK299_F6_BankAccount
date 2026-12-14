// ============================================================================
// GIK299 – F6: BankAccount steg 3
// Klassen BankAccount från F5, nu med lämplig felhantering: klassen KASTAR
// exceptions när något är fel, och den som anropar (Main) FÅNGAR dem.
// ============================================================================

namespace GIK299_F6_BankAccount;

public class BankAccount
{
    // Privat fält: saldot kan bara ändras via klassens egna metoder
    private decimal balance;

    // Privat lista med alla transaktioner på kontot
    private List<Transaction> transactionHistory;

    public string Owner { get; set; }

    // Property av vår egen enum-typ
    public AccountType Type { get; set; }

    public BankAccount(string owner, decimal startBalance)
    {
        // Nytt i F6: ett konto får inte skapas med negativt saldo.
        // Kastar vi här skapas inget objekt alls, så ett felaktigt konto kan aldrig finnas.
        if (startBalance < 0)
        {
            throw new ArgumentException("Startsaldot får inte vara negativt.");
        }

        Owner = owner;
        balance = startBalance;
        transactionHistory = new List<Transaction>();
    }

    // Sätter in pengar på kontot. Beloppet måste vara större än 0.
    public void Deposit(decimal amount)
    {
        // I F5 skrev metoden ut ett felmeddelande och gjorde return.
        // Nu kastar den en ArgumentException i stället: argumentet (amount) är felaktigt.
        // Klassen bestämmer VAD som är fel, den som anropar bestämmer vad som ska hända då.
        if (amount <= 0)
        {
            throw new ArgumentException("Beloppet måste vara större än 0.");
        }

        balance += amount;

        // Spara insättningen i historiken
        transactionHistory.Add(new Transaction
        {
            Date = DateTime.Now,
            Amount = amount
        });
    }

    // Tar ut pengar från kontot. Det går inte att ta ut mer än saldot.
    public void Withdraw(decimal amount)
    {
        // Fel på argumentet: ArgumentException
        if (amount <= 0)
        {
            throw new ArgumentException("Beloppet måste vara större än 0.");
        }

        // Argumentet är i sig okej, men kontot är inte i ett läge där uttaget går:
        // InvalidOperationException
        if (amount > balance)
        {
            throw new InvalidOperationException("Otillräckligt saldo för uttag.");
        }

        // I F5 låg try/catch här inne i metoden. Då fick Main aldrig veta att
        // uttaget misslyckades. Nu lämnar vi try/catch till den som anropar.

        // Hit kommer vi bara om inget kastades, så saldot ändras bara vid giltigt uttag
        balance -= amount;

        // Uttag sparas med negativt belopp
        transactionHistory.Add(new Transaction
        {
            Date = DateTime.Now,
            Amount = -amount
        });
    }

    // Returnerar saldot, eftersom fältet balance är privat
    public decimal GetBalance()
    {
        return balance;
    }

    // Returnerar räntesatsen beroende på kontotyp (0.02m = 2 %)
    public decimal GetInterestRate()
    {
        switch (Type)
        {
            case AccountType.Savings:
                return 0.02m;
            case AccountType.Personal:
                return 0.0m;
            case AccountType.Business:
                return 0.01m;
            default:
                return 0.0m;
        }
    }

    // Skriver ut alla transaktioner i historiken.
    // Bara lyckade insättningar och uttag finns här, eftersom de som kastade
    // en exception aldrig kom fram till transactionHistory.Add.
    public void PrintHistory()
    {
        Console.WriteLine($"Transaktioner för {Owner}:");

        foreach (Transaction transaction in transactionHistory)
        {
            Console.WriteLine($"  {transaction.Date.ToShortTimeString()}  {transaction.Amount} kr");
        }
    }
}
