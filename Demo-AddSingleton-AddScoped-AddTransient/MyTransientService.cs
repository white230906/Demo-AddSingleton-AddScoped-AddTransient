namespace Demo_AddSingleton_AddScoped_AddTransient;

internal class MyTransientService: IMyTransientService
{
    private static int Id = 0;

    public MyTransientService()
    {
        Console.WriteLine($"Transient: {Id++}");
    }
}