using System;
using System.Threading.Channels;

namespace lab_7 {
    internal class Program {
        static void Main(string[] args) {
            Student student1 = new("Вова");
            Student student2 = new("Вова", 18);
            Student student3 = new("Вова", 18, "ISP-233");
        }
    }

    class Student {
        public string name;
        public int age;
        public string group;

        public Student() {
            Console.WriteLine("Создание студента");
            name = "неизвестно";
            age = 18;
            group = "неизвестная";
        }

        public Student(string name) {
            this.name = name;
            age = 18;
            group = "неизвестная";
        }

        public Student(string name, int age) {
            this.name = name;
            this.age = age;
            group = "неизвестная";
        }

        public Student(string name, int age, string group) {
            this.name = name;
            this.age = age;
            this.group = group;
        }

        public void PrintInfo() {
            Console.WriteLine($"Имя {name}, возраст {age}, группа {group}");
        }

        public bool IsAdult() {
            return age >= 18;
        }
    }

    class Student2 {
        public string name;
        public int age;
        public string group;

        public void PrintInfo() {
            Console.WriteLine($"Имя {name}, возраст {age}, группа {group}");
        }
    }

    class Player {
        private int health = 100;

        public int GetHealth() {
            return health;
        }

        public void TakeDamage(int damage) {
            health -= damage;
            if (health < 0) health = 0;
        }
    }

    /*int number = 10;
    Student vova = new Student();
    Student vova2 = new();
    Console.WriteLine(vova);
    vova.name = "Vova";
    vova.age = 18;
    vova.group = "ISP-233";
    vova.PrintInfo();
    Console.WriteLine($"Студент {vova.name} - {vova.IsAdult()}");
    }
    static void Main(string[] args) {

        int number = 5;
        Student pahok = new Student2();
        Console.WriteLine(pahok);
        pahok.name = "Pasha";
        pahok.age = 18;
        pahok.group = "ISP-233";
        pahok.PrintInfo();
    }
    class Student {
        public string name;
        public int age;
        public string group;

        public void PrintInfo() {
            Console.WriteLine($"Имя {name}, возраст {age}, группа {group} ");
        }
    }
    class Student2 {
        public string name;
        public int age;
        public string group;

        public void PrintInfo() {
            Console.WriteLine($"Имя {name}, возраст {age}, группа {group} ");
        }
        Player player = new();
        Console.WriteLine(player);
    }*/
    //}
    /*
namespace lab_7 {
    internal class Program {
        static void Main(string[] args) {
            Player player = new();
            Console.WriteLine(player.GetHealth());
            player.TakeDamage(45);
            Console.WriteLine(player.GetHealth());
        }
    }
}
class Program {
    static public void Print() {
        Console.WriteLine("Hello");
    }
}
*/
}
