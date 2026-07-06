public static void Task_2_1_CountEven()
{
    Console.WriteLine("\n--- Задача 2.1: PLINQ Подсчет четных чисел ---");

    // Создаем массив случайных чисел
    Console.WriteLine("Генерация данных...");
    int[] data = Enumerable.Range(1, 50000000).ToArray(); // 50 млн чисел

    Stopwatch sw = Stopwatch.StartNew();
    
    // Использование PLINQ
    int evenCount = data.AsParallel()
                        .Count(x => x % 2 == 0);

    sw.Stop();
    Console.WriteLine($"Найдено четных чисел: {evenCount:N0}");
    Console.WriteLine($"Затрачено времени (PLINQ): {sw.ElapsedMilliseconds} мс");
}
