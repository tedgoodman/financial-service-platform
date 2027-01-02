using FinancialServicesPlatform.Application.Services;
using FinancialServicesPlatform.Domain.Entities;
using FinancialServicesPlatform.Domain.Enums;

var accountService = new AccountService();
var walletService = new WalletService();

var clientOne = new Client(
    "giddyteddy",
    "Ted Goodman",
    "+1 3052025746",
    "giddyteddy@proton.me",
    "Cairo, Egypt"
);

var clientOneAccount = accountService.CreateAccount(clientOne);
var clientOneWallet = walletService.CreateCryptoWallet(clientOneAccount, CryptoAsset.BTC);

walletService.Deposit(clientOneWallet, 2500m);

Console.WriteLine($"{clientOne.Username}\nWallet Balance: {clientOneWallet.Balance} {clientOneWallet.AssetCode}");

var depositResult = walletService.Deposit(clientOneWallet, 500m);

if (depositResult.IsSuccess)
{
    Console.WriteLine("Deposit completed successfully.");
    Console.WriteLine($"{clientOne.Username}\nWallet Balance: {clientOneWallet.Balance} {clientOneWallet.AssetCode}");
}
else
{
    Console.WriteLine($"Deposit failed: {depositResult.Error}");
}

foreach (var transaction in clientOneAccount.Transactions)
{
    Console.WriteLine(
        $"{transaction.Type} | {transaction.Amount} " +
        $"{transaction.AssetCode} | {transaction.Status}"
    );
}
