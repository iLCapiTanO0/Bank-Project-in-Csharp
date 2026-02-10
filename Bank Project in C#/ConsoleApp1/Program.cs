using System;
using System.Collections.Generic;

public class BankAccount
{
    public const string BankCode = "BNK001";
    public readonly DateTime CreatedDate;

    protected int _accountNumber;
    protected decimal _balance;

    private string _fullName;
    private string _nationalID;
    private string _phoneNumber;
    private string _address;

    private static int _accountCounter = 1000;

    public int AccountNumber => _accountNumber;
    public decimal Balance => _balance;

    public string FullName
    {
        get { return _fullName; }
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new Exception("Full name cannot be empty");
            _fullName = value;
        }
    }

    public string NationalID
    {
        get { return _nationalID; }
        set
        {
            if (value.Length != 14)
                throw new Exception("National ID must be 14 digits");
            _nationalID = value;
        }
    }

    public string PhoneNumber
    {
        get { return _phoneNumber; }
        set
        {
            if (!value.StartsWith("01") || value.Length != 11)
                throw new Exception("Invalid phone number");
            _phoneNumber = value;
        }
    }

    public string Address
    {
        get { return _address; }
        set { _address = value; }
    }

    public BankAccount()
    {
        CreatedDate = DateTime.Now;
        _accountNumber = ++_accountCounter;
        _balance = 0;
    }

    public BankAccount(string name, string nid, string phone, string address, decimal balance)
        : this()
    {
        FullName = name;
        NationalID = nid;
        PhoneNumber = phone;
        Address = address;
        Deposit(balance);
    }

    public BankAccount(string name, string nid, string phone, string address)
        : this(name, nid, phone, address, 0) { }

    public virtual void ShowAccountDetails()
    {
        Console.WriteLine($"Account #: {_accountNumber}");
        Console.WriteLine($"Name: {FullName}");
        Console.WriteLine($"Number: {PhoneNumber}");
        Console.WriteLine($"Balance: {_balance}");
    }

    public bool IsValidNationalID()
    {
        return _nationalID.Length == 14;
    }

    public bool IsValidPhoneNumber()
    {
        return _phoneNumber.StartsWith("01") && _phoneNumber.Length == 11;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0) throw new Exception("Invalid deposit");
        else _balance += amount;
    }

    public virtual void Withdraw(decimal amount)
    {
        if (amount > _balance)
            throw new Exception("Insufficient balance");
        else _balance -= amount;
    }
}
public class CurrentAccount : BankAccount
{
    public decimal OverdraftLimit { get; set; }

    public CurrentAccount(string name, string nid, string phone, string address, decimal balance, decimal overdraft)
        : base(name, nid, phone, address, balance)
    {
        OverdraftLimit = overdraft;
    }

    public override void Withdraw(decimal amount)
    {
        if (_balance - amount < -OverdraftLimit)
            throw new Exception("Overdraft limit exceeded");
        _balance -= amount;
    }

    public override void ShowAccountDetails()
    {
        Console.WriteLine("\nThe Current Account Details");
        base.ShowAccountDetails();
        Console.WriteLine($"Overdraft Limit: {OverdraftLimit}");
    }
}
public class SavingAccount : BankAccount
{
    public decimal InterestRate { get; set; }

    public SavingAccount(string name, string nid, string phone, string address, decimal balance, decimal interest)
        : base(name, nid, phone, address, balance)
    {
        InterestRate = interest;
    }

    public decimal CalculateInterest()
    {
        return _balance * InterestRate;
    }

    public override void ShowAccountDetails()
    {
        Console.WriteLine("\nThe Saving Account Details");
        base.ShowAccountDetails();
        Console.WriteLine($"Interest Rate: {InterestRate}");
    }
}

public class Customer
{
    public int CustomerId { get; }
    public string Name { get; set; }
    public string NationalID { get; }
    public DateTime DateOfBirth { get; set; }

    public List<BankAccount> Accounts = new List<BankAccount>();

    private static int _counter = 1;

    public Customer(string name, string nid, DateTime dob)
    {
        CustomerId = _counter++;
        Name = name;
        NationalID = nid;
        DateOfBirth = dob;
    }

    public decimal TotalBalance()
    {
        decimal total = 0;
        foreach (BankAccount acc in Accounts)
            total += acc.Balance;
        return total;
    }
}
public class Bank
{
    public string Name { get; }
    public string BranchCode { get; }

    public List<Customer> Customers = new List<Customer>();

    public Bank(string name, string branch)
    {
        Name = name;
        BranchCode = branch;
    }

    public void AddCustomer(Customer customer)
    {
        Customers.Add(customer);
    }

    public void ShowReport()
    {
        foreach (Customer c in Customers)
        {
            Console.WriteLine($"Customer Name: {c.Name}\nTotal Balance: {c.TotalBalance()}");
            foreach (BankAccount acc in c.Accounts)
                acc.ShowAccountDetails();
        }
    }
}
class Program
{
    static void Main()
    {

        Bank bank = new Bank("My Bank", "BR001");
        Console.WriteLine("Please enter your Name:");
        string namee = (Console.ReadLine());
        Console.Clear();
        Console.WriteLine("Please enter your Phonenumber:");
        string phonee = (Console.ReadLine());
        Console.Clear();
        Console.WriteLine("Please enter your NationalId:");
        string idd = (Console.ReadLine());
        Console.Clear();
        Console.WriteLine("Please enter your Current account amount:");
        int cam = (int.Parse(Console.ReadLine()));
        Console.Clear();
        Console.WriteLine("Please enter your Saving account amount:");
        int sam = (int.Parse(Console.ReadLine()));
        Console.Clear();

        Customer customer = new Customer(namee, idd, new DateTime(1995, 5, 1));
        CurrentAccount ca = new CurrentAccount(namee, idd, phonee, "Cairo", cam, 1000);
        SavingAccount sa = new SavingAccount(namee, idd, phonee, "Cairo", sam, 0.05m);

        customer.Accounts.Add(ca);
        customer.Accounts.Add(sa);

        bank.AddCustomer(customer);

        bank.ShowReport();

        Console.WriteLine("Interest from Savings: " + sa.CalculateInterest());
    }
}
