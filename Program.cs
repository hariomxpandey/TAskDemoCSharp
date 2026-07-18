class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Program Started...");

        await DoWork();

        Console.WriteLine("Program Finished.");
    }

    static async Task DoWork()
    {
        Console.WriteLine("Working...");

        await Task.Delay(3000); // 3 seconds wait (non-blocking)

        Console.WriteLine("Work Completed!");
    }
}
