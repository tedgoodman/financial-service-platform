using FinancialServicesPlatform.Domain.Enums;

namespace FinancialServicesPlatform.Domain.Entities.Wallets;

public class CryptoWallet : Wallet
{
    public CryptoAsset AssetCode { get; }

    public override string GetAssetCode()
    {
        return AssetCode.ToString();
    }

    private CryptoWallet(Account account, CryptoAsset asset) : base(account)
    {
        AssetCode = asset;
    }

    public static CryptoWallet Open(Account account, CryptoAsset asset)
    {
        ArgumentNullException.ThrowIfNull(account);

        var wallet = new CryptoWallet(account, asset);
        account.AttachWallet(wallet);
        return wallet;
    }
}
