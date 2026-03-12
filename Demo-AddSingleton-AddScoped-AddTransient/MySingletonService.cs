namespace Demo_AddSingleton_AddScoped_AddTransient;

internal class MySingletonService: IMySingletonService
{
    private static int Id = 0;
    public MySingletonService()
    {
        Console.WriteLine($"Singleton: {Id++}");
    }
}