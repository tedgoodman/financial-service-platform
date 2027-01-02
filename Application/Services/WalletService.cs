using FinancialServicesPlatform.Application.Common;
using FinancialServicesPlatform.Domain.Entities;
using FinancialServicesPlatform.Domain.Entities.Wallets;
using FinancialServicesPlatform.Domain.Enums;

namespace FinancialServicesPlatform.Application.Services;

public class WalletService
{
    public FiatWallet CreateFiatWallet(Account account, CurrencyCode currency)
    {
        ArgumentNullException.ThrowIfNull(account);
        return FiatWallet.Open(account, currency);
    }

    public CryptoWallet CreateCryptoWallet(Account account, CryptoAsset asset)
    {
        ArgumentNullException.ThrowIfNull(account);
        return CryptoWallet.Open(account, asset);
    }

    public OperationResult Deposit(Wallet wallet, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(wallet);

        try
        {
            wallet.Deposit(amount);
            return OperationResult.Success();
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentOutOfRangeException)
        {
            return OperationResult.Failure(ex.Message);
        }
    }
}
