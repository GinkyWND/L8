public static void Task_2_2_FindPrimes()
{
    Console.WriteLine("\n--- Задача 2.2: PLINQ Нахождение простых чисел ---");

    int limit = 2000000;
    Console.WriteLine($"Поиск простых чисел от 1 до {limit:N0}...");

    Stopwatch sw = Stopwatch.StartNew();

    // Находим простые числа параллельно и сортируем результат
    var primes = Enumerable.Range(1, limit)
                           .AsParallel()
                           .Where(IsPrime)
                           .ToList();

    sw.Stop();
    Console.WriteLine($"Найдено простых чисел: {primes.Count:N0}");
    Console.WriteLine($"Затрачено времени: {sw.ElapsedMilliseconds} мс");
    Console.WriteLine($"Первые 10 простых чисел: {string.Join(", ", primes.Take(10))}");
}

// Вспомогательный метод проверки числа на простоту
private static bool IsPrime(int number)
{
    if (number <= 1) return false;
    if (number == 2) return true;
    if (number % 2 == 0) return false;

    int boundary = (int)Math.Floor(Math.Sqrt(number));

    for (int i = 3; i <= boundary; i += 2)
    {
        if (number % i == 0) return false;
    }
    return true;
}
