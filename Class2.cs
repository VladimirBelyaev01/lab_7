using System;

class Player {
    private int health = 100;

    public void TakeDamage(int damage) {
        if (damage > 0) {
            health -= damage;
            if (health < 0) {
                health = 0;
            }
            Console.WriteLine($"Персонаж получил {damage} урона. Осталось - {health} здоровья.");
            if (health == 0) {
                Console.WriteLine("Персонаж умер!");
            }
        }
    }

    public int GetHealth() {
        return health;
    }
}
