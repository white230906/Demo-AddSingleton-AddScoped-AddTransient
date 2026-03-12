namespace Demo_AddSingleton_AddScoped_AddTransient;

internal class MyScopedService: IMyScopedService
{
    private static int Id = 0;

    public MyScopedService()
    {
        Console.WriteLine($"Scoped: {Id++}");
    }
}