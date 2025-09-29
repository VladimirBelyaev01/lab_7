using System;

class Car {
    public string model;
    private int currentSpeed;
    protected string engineType;

    public Car(string model, string engineType) {
        this.model = model;
        SetEngine(engineType);
    }

    public void Accelerate(int speed) {
        if (speed > 0) {
            currentSpeed = speed;
            Console.WriteLine($"Разгон до скорости: {currentSpeed} км/ч");
        }
    }

    private void CheckEngine() {
        Console.WriteLine("Проверка двигателя...");
    }

    protected void SetEngine(string type) {
        engineType = type;
    }

    public int GetCurrentSpeed() {
        return currentSpeed;
    }

    public void Brake() {
        currentSpeed = 0;
        Console.WriteLine("Машина остановлена.");
    }
}

class Car2 {
    static void Main() {
        Car myCar = new Car("BMW", "Бензиновый");
        myCar.Accelerate(60);
        Console.WriteLine($"Текущая скорость: {myCar.GetCurrentSpeed()} км/ч");
        myCar.Brake();
    }
}
