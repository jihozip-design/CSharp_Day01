using System;

class Program
{
    static void Main()
    {
        int health;
        
        health = 20;
        Console.WriteLine(health);

        health = 30;
        Console.WriteLine(health);

        int damage = 15;

        int heal = 3;

        health -= damage;
        Console.WriteLine(health);

        health += heal;
        Console.WriteLine(health);

        float moveSpeed = 2.5f;
        Console.WriteLine($"moveSpeed : {moveSpeed}");
        double preciseValue = 2.5;
        Console.WriteLine($"preciseValue : {preciseValue}");
        bool hasShield = true;
        Console.WriteLine($"hasShield : {hasShield}");
        string playerName = "me";
        Console.WriteLine($"playerName : {playerName}");

        Console.WriteLine($"3 + 1 = {3 + 1}");
        Console.WriteLine($"3 - 1 = {3 - 1}");
        Console.WriteLine($"3 * 1 = {3 * 1}");
        Console.WriteLine($"3 / 1 = {3 / 1}");

        int a = 5;
        float b = 1.756f;
        double c =3.45667;

        Console.WriteLine($"a + b + c = {a + b + c}");
        Console.WriteLine($"a - b - c = {a - b - c}");
        Console.WriteLine($"a * b = {a * b}");
        Console.WriteLine($"a / b = {a / b}");

        Console.WriteLine($"플레이어 이름 : {playerName}");

        Console.WriteLine("캐릭터 이름을 입력하세요.");
        string? PlayerName = Console.ReadLine();

        Console.WriteLine($"{PlayerName}의 공격 전 체력: {health}");

        health -= damage;
        Console.WriteLine($"피해량: {damage}");
        Console.WriteLine($"{PlayerName}의 공격 후 체력: {health}");

        
    }
}
