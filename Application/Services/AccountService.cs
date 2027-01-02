using FinancialServicesPlatform.Domain.Entities;
using FinancialServicesPlatform.Domain.Entities.BankingAccounts;

namespace FinancialServicesPlatform.Application.Services;

public class AccountService
{
    public Account CreateAccount(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);

        var account = new CurrentAccount();
        client.AddAccount(account);
        return account;
    }
}
