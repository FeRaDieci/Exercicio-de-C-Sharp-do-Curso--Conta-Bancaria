using BankAccount;
using System.Globalization;

Console.Write("Entre com o número da conta: ");
int.TryParse(Console.ReadLine(), out int accountNumber);

Console.Write("Nome do titular da conta: ");
string? cardholderName = Console.ReadLine();

Console.Write("Haverá depósito inicial (s/n)? ");
string? openingDepositConfirmation = Console.ReadLine();

BankAccountClass account;

while (openingDepositConfirmation != "s" && openingDepositConfirmation != "n")
{
	Console.Write("\nResposta inválida\nHaverá depósito inicial (s/n)? ");
	openingDepositConfirmation = Console.ReadLine();
}

if (openingDepositConfirmation == "s")
{
	Console.Write("\nEntre com o valor do depósito inicial: $ ");
	decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out decimal openingDeposit);

	account = new BankAccountClass(accountNumber, cardholderName, openingDeposit);
}
else
{
	account = new BankAccountClass(accountNumber, cardholderName);
}

Console.WriteLine($"\nDados da conta:\n{account}");

Console.Write("\nEntre com um valor para depósito: $ ");
decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out decimal deposit);
account.Deposit(deposit);

Console.WriteLine($"\nDados da conta atualizados:\n{account}");

Console.Write("\nEntre com um valor para saque: $ ");
decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out decimal withdrawal);
account.Withdrawal(withdrawal);

Console.WriteLine($"\nDados da conta atualizados:\n{account}");