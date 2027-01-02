using FinancialServicesPlatform.Domain.Enums;
using FinancialServicesPlatform.Domain.Entities.Wallets;

namespace FinancialServicesPlatform.Domain.Entities;

public class Account
{
    public Guid AccountID { get; protected set; } = Guid.NewGuid();
    public Status AccountStatus { get; private set; } = Status.Active;
    public FiatWallet? FiatWallet { get; private set; }
    public CryptoWallet? CryptoWallet { get; private set; }

    private readonly List<Transaction> _transactions = [];

    public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();

    public bool CanTransact => AccountStatus == Status.Active;

    public void Close()
    {
        if (AccountStatus == Status.Closed)
            throw new InvalidOperationException(
                "The account is already closed!"
            );

        if (AccountStatus == Status.Locked)
            throw new InvalidOperationException(
                "Locked accounts cannot be closed!"
            );

        AccountStatus = Status.Closed;
    }

    public void Suspend()
    {
        if (AccountStatus == Status.Closed)
            throw new InvalidOperationException(
                "The account you're trying to suspend is already closed!"
            );

        if (AccountStatus == Status.Suspended)
            throw new InvalidOperationException(
                "The account is already suspended!"
            );

        if (AccountStatus == Status.Locked)
            throw new InvalidOperationException(
                "Locked accounts cannot be suspended!"
            );

        AccountStatus = Status.Suspended;
    }

    public void Reactivate()
    {
        switch (AccountStatus)
        {
            case Status.Closed:
                throw new InvalidOperationException(
                    "Your account cannot be reactivated. It's permanently closed."
                );

            case Status.Locked:
                throw new InvalidOperationException(
                    "Locked accounts cannot be reactivated. Contact customer support."
                );

            case Status.Active:
                throw new InvalidOperationException(
                    "The account is already active!"
                );

            case Status.Suspended:
                AccountStatus = Status.Active;
                return;
        }
    }

    internal void AttachWallet(Wallet wallet)
    {
        ArgumentNullException.ThrowIfNull(wallet);

        if (!ReferenceEquals(wallet.Account, this))
            throw new InvalidOperationException(
                "The wallet does not belong to this account."
            );

        switch (wallet)
        {
            case FiatWallet fiat:
                if (FiatWallet != null)
                    throw new InvalidOperationException(
                        "This account already has a fiat wallet."
                    );

                FiatWallet = fiat;
                break;

            case CryptoWallet crypto:
                if (CryptoWallet != null)
                    throw new InvalidOperationException(
                        "This account already has a crypto wallet."
                    );

                CryptoWallet = crypto;
                break;
        }
    }

    internal void RecordTransaction(Transaction transaction)
    {
        _transactions.Add(transaction);
    }
}
