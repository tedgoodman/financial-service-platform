using FinancialServicesPlatform.Domain.Enums;

namespace FinancialServicesPlatform.Domain.Entities.Wallets;

public class FiatWallet : Wallet
{
    public CurrencyCode CurrencyCode { get; }

    public override string GetAssetCode()
    {
        return CurrencyCode.ToString();
    }

    private FiatWallet(Account account, CurrencyCode currency) : base(account)
    {
        CurrencyCode = currency;
    }

    public static FiatWallet Open(Account account, CurrencyCode currency)
    {
        ArgumentNullException.ThrowIfNull(account);

        var wallet = new FiatWallet(account, currency);
        account.AttachWallet(wallet);
        return wallet;
    }
}
