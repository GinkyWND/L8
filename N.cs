public static void Task_1_1_Factorials()
{
    Console.WriteLine("\n--- Задача 1.1: Параллельное вычисление факториалов ---");
    
    int[] numbers = { 5000, 8000, 12000, 15000, 7000, 9000, 11000, 6000 };
    BigInteger[] results = new BigInteger[numbers.Length];

    // Вычисляем факториалы параллельно
    Parallel.For(0, numbers.Length, i =>
    {
        Console.WriteLine($"[Поток {Thread.CurrentThread.ManagedThreadId}] Начал вычисление факториала для {numbers[i]}");
        results[i] = CalculateFactorial(numbers[i]);
        Console.WriteLine($"[Поток {Thread.CurrentThread.ManagedThreadId}] Закончил вычисление для {numbers[i]}");
    });

    Console.WriteLine("\nРезультаты (первые 50 цифр каждого факториала):");
    for (int i = 0; i < numbers.Length; i++)
    {
        string fullResult = results[i].ToString();
        string preview = fullResult.Length > 50 ? fullResult.Substring(0, 50) + "..." : fullResult;
        Console.WriteLine($"{numbers[i]}! = {preview} (всего цифр: {fullResult.Length})");
    }
}

// Вспомогательный метод для подсчета факториала
private static BigInteger CalculateFactorial(int n)
{
    BigInteger result = 1;
    for (int i = 2; i <= n; i++)
    {
        result *= i;
    }
    return result;
}
