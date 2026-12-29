using System.Globalization;

namespace BankAccount
{
	internal class BankAccountClass
	{
		private string? _cardholderName;
		public int AccountNumber { get; private set; }
		public decimal Balance { get; private set; }

		public BankAccountClass(int accountNumber, string? cardholderName)
		{
			AccountNumber = accountNumber;
			_cardholderName = cardholderName;
		}

		public BankAccountClass(int accountNumber, string? cardholderName, decimal openingBalance) : this(accountNumber, cardholderName)
		{
			Balance = openingBalance;
		}

		public string? CardholderName
		{
			get
			{
				return _cardholderName;
			}
			set
			{
				if (value?.Length >= 3)
				{
					_cardholderName = value;
				}
			}
		}

		public void Deposit(decimal deposited)
		{
			Balance += deposited;
		}

		public void Withdrawal(decimal withdrawn)
		{
			Balance -= withdrawn + 5.00m;
		}

		public override string ToString()
		{
			return $"Conta: {AccountNumber}, Titular: {CardholderName}, Saldo: $ {Balance.ToString("F2", CultureInfo.InvariantCulture)}";
		}
	}
}
