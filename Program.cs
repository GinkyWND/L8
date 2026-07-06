class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("====== ЗАПУСК ПАРАЛЛЕЛЬНЫХ ВЫЧИСЛЕНИЙ ======");

        // --- Тесты Parallel ---
        Task_1_1_Factorials();
        Task_1_2_Fibonacci();

        // --- Тесты PLINQ ---
        Task_2_1_CountEven();
        Task_2_2_FindPrimes();
        Task_2_3_SumOfSquares();

        Console.WriteLine("\n=============================================");
        Console.WriteLine("Все задачи выполнены успешно!");
        Console.ReadLine();
    }
}
