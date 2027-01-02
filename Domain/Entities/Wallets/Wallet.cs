using FinancialServicesPlatform.Domain.Enums;

namespace FinancialServicesPlatform.Domain.Entities.Wallets;

public abstract class Wallet
{
    public Guid WalletID { get; protected set; } = Guid.NewGuid();
    public decimal Balance { get; protected set; }

    internal Account Account { get; }

    internal Wallet(Account account)
    {
        Account = account;
    }

    public abstract string GetAssetCode();

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                "Deposit amount must be greater than zero."
            );

        if (!Account.CanTransact)
            throw new InvalidOperationException(
                $"Deposit declined. Your account is currently {Account.AccountStatus}."
            );

        Credit(amount);

        Account.RecordTransaction(new Transaction(
            WalletID,
            TransactionType.Deposit,
            amount,
            GetAssetCode(),
            TransactionStatus.Successful
        ));
    }

    internal void Credit(decimal amount)
    {
        Balance += amount;
    }
}
