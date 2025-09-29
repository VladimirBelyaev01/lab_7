/*static void Main(string[] args) {
    BankAccount bankAccount = new BankAccount();
    bankAccount.Deposit(50);
    bankAccount.Withdraw(23);
    //bankAccount.balance=200m;
}
internal class BankAccount {
    private decimal balance = 0m; // закр поле балик
    public void Deposit(decimal amount) {
        if (amount > 0) {
            balance += amount;
            Console.WriteLine($"Пополнение:{amount}. Текущий баланс:{balance}");

        }
    }
    public void Withdraw(decimal amount) {
        if (amount > 0 && amount <= balance) {
            balance -= amount;
            Console.WriteLine($"Снятие {amount}.Остаток {balance}");
        }
        else {
            Console.WriteLine("Недостаточно средств");
        }
    }
}*/
/*
class Student {
    public string? name;
    public int age;
    public string? group;
    public Student() {
        Console.WriteLine("Создание объекта студент");
        name = "неизвестно";
        age = 18;
        group = "неизвестно";
    }
    public void PrintInfo() { Console.WriteLine($"Имя: {name}, Возраст: {age}, Группа: {group}"); }

    public bool IsAdult() {
        return age >= 18;
    }

    static void Main(string[] args) {
        Student denis = new Student();
        denis.name = "Denis";
        denis.age = 18;
        denis.group = "ISP-233";
        denis.PrintInfo();
        Console.WriteLine($"Студент {denis.name}совершенолетний - {denis.IsAdult()}");

        Student anton = new();
        anton.PrintInfo();


    }
}*/

//Шаг 11


