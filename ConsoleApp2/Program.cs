using System;

class Program
{
    static void Main()
    {
        var calculator = new Calculator();

        Console.WriteLine("計算する2つの数字を入力してください。");

        int a = ReadInt("1つ目の数字:");
        int b = ReadInt("2つ目の数字:");

        Console.WriteLine($"足し算: {calculator.Add(a, b)}");
        Console.WriteLine($"引き算: {calculator.Subtract(a, b)}");
        Console.WriteLine($"掛け算: {calculator.Multiply(a, b)}");

        try
        {
            Console.WriteLine($"割り算: {calculator.Divide(a, b)}");
        }
        catch (DivideByZeroException e)
        {
            Console.WriteLine($"割り算: エラー ({e.Message})");
        }
    }

    // 入力値のバリデーションをまとめたメソッド
    static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (int.TryParse(input, out int value))
                return value;

            Console.WriteLine("数字を正しく入力してください。");
        }
    }
}
