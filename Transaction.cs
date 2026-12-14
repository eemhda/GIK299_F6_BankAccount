// ============================================================================
// GIK299 – F6: BankAccount steg 3
// Struct för en transaktion. En struct är en värdetyp och passar för små
// datapaket som bara håller några värden, här datum och belopp.
// ============================================================================

namespace GIK299_F6_BankAccount;

public struct Transaction
{
    public DateTime Date { get; set; }

    // Positivt belopp = insättning, negativt belopp = uttag
    public decimal Amount { get; set; }
}
