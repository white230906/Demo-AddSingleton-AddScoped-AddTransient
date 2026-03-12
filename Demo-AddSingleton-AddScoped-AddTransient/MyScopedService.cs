namespace Demo_AddSingleton_AddScoped_AddTransient;

internal class MyScopedService: IMyScopedService
{
    private static int Id = 0; //static dùng chung cho toàn bộ class
    //với mỗi lần object được tạo ra thì Id tự tăng lên 1

    public MyScopedService()
    {
        Console.WriteLine($"Scoped: {++Id}");
    }
}