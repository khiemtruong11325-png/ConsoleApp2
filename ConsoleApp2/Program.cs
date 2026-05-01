using System;

class Program
{
    static void Main()
    {
        Bai1();
        Bai2();
        Bai3();
        Bai4();
        Bai5();
        Bai6();
        Bai7();
        Bai8();
        Bai9();
        Bai10();
    }

    // 1. Sum Two Numbers
    static void Bai1()
    {
        int a = 10, b = 20;
        Console.WriteLine("Sum = " + (a + b));
    }

    // 2. Swap Two Variables
    static void Bai2()
    {
        int a = 5, b = 10;
        int temp = a;
        a = b;
        b = temp;

        Console.WriteLine($"After swap: a={a}, b={b}");
    }

    // 3. Multiply Two Floating Numbers
    static void Bai3()
    {
        float a = 2.5f, b = 4.2f;
        Console.WriteLine("Multiply = " + (a * b));
    }

    // 4. Feet → Meter
    static void Bai4()
    {
        double feet = 10;
        double meter = feet * 0.3048;
        Console.WriteLine($"{feet} feet = {meter} meter");
    }

    // 5. Celsius ↔ Fahrenheit
    static void Bai5()
    {
        double c = 30;
        double f = (c * 9 / 5) + 32;
        Console.WriteLine($"{c}C = {f}F");

        f = 86;
        c = (f - 32) * 5 / 9;
        Console.WriteLine($"{f}F = {c}C");
    }

    // 6. Size of Data Types
    static void Bai6()
    {
        Console.WriteLine("int: " + sizeof(int));
        Console.WriteLine("float: " + sizeof(float));
        Console.WriteLine("double: " + sizeof(double));
        Console.WriteLine("char: " + sizeof(char));
        Console.WriteLine("bool: " + sizeof(bool));
    }

    // 7. ASCII Value
    static void Bai7()
    {
        char c = 'A';
        Console.WriteLine($"ASCII of {c} = {(int)c}");
    }

    // 8. Area of Circle
    static void Bai8()
    {
        double r = 5;
        double area = Math.PI * r * r;
        Console.WriteLine("Area of circle = " + area);
    }

    // 9. Area of Square
    static void Bai9()
    {
        double a = 4;
        Console.WriteLine("Area of square = " + (a * a));
    }

    // 10. Days → Years, Weeks, Days
    static void Bai10()
    {
        int days = 500;

        int years = days / 365;
        int weeks = (days % 365) / 7;
        int remain = (days % 365) % 7;

        Console.WriteLine($"{days} days = {years} years, {weeks} weeks, {remain} days");
    }
}