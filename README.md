## Nhắc lại kiến thức quan trọng
### Life của các object:
- Singleton: toàn bộ chương trình chỉ dùng một object duy nhất
- Scoped: 1 object cho mỗi scope(vd: mỗi request)
- Transient: Mỗi lần yêu cầu -> Tạo object mới


### Explain code
```csharp
   private static int Id = 0;
```
    -Static: có nghĩa là biến này dùng cho toàn bộ bộ class
        Với mỗi lần object được tạo ra thì Id tăng lên 1
        Object1 -> Id = 1
        Object2 -> Id = 2

- Chúng ta sẽ tập trung toàn bộ vào file `Program.cs` , và đừng quan tâm cái gì cả
```csharp
var serviceCollection = new ServiceCollection();
```
#### Hãy tượng tượng rằng khi chương trình bắt đầu chạy,
ta tạo ra một cuốn sổ đăng ký dịch vụ

```Plain text
ServiceCollection = cuốn sổ đăng ký
```
- Ban đầu thì cuốn sổ này  trống hoàn toàn, chưa có
    một cái gì bên trong cả
- Sau đó ta tiến hành đăng kí một số thứ vào bên trong chúng:
  - Lần lượt là đăng kí Singleton
  - Đăng ký Scoped
  - Đăng ký Transient
```csharp
serviceCollection.AddSingleton<IMySingletonService>(
    services => new MySingletonService()
);
```
- Ta đang ghi vào cuốn sổ đó là:
```Plain text
IMySingletonService
→ MySingletonService
→ Lifetime: Singleton
```
- Điều này có nghĩa rằng là:
> Nếu sau này ai có hỏi IMySingletonService thì hãy
> tạo giúp tao MySingletonService, nhưng, còn thêm
> một cái luật đó là chỉ tạo một lần duy nhất (SingleTon)

- Đó đó, lúc này DI container sẽ ghi nhớ cách tạo object
    cho MySingletonService
- Tương tự với 2 cái đăng kí còn lại, ta có được:
```HTML
1. Đăng kí Singleton
IMySingletonService
→ MySingletonService
→ Singleton
2. Đăng kí Scoped
IMyScopedService
→ MyScopedService
→ Scoped
3. Đăng kí transient
IMyTransientService
→ MyTransientService
→ Transient
```
> Lưu ý quan trọng rằng: bước này chỉ nói lên rằng
> mỗi object thì sẽ được tạo như thế nào, chứ object chưa được tạo

#### Object bắt đầu được tạo thật sự
- Object thực sự được tạo khi ta `.GetService`
- Mọi thứ hay ho bây giờ sẽ được bắt đầu
```csharp
 Console.WriteLine("Get singleton service");
        obj = service.GetService<IMySingletonService>();
        obj = service.GetService<IMySingletonService>();
        obj = service.GetService<IMySingletonService>();
        
        Console.WriteLine("Get scoped service");
        obj = service.GetService<IMyScopedService>();
        obj = service.GetService<IMyScopedService>();
        obj = service.GetService<IMyScopedService>();
        
        Console.WriteLine("Get transient service");
        obj = service.GetService<IMyTransientService>();
        obj = service.GetService<IMyTransientService>();
        obj = service.GetService<IMyTransientService>();
```
- Ní có đoán được kết quả là gì không?
![img.png](img.png)
```HTML
- Bây giờ chúng ta sẽ đi sâu vào, giải thích từng kết quả này nhé:
    Các số 1,2,3 đó là số object được tạo ra đó.
    Wow, kết quả ra đúng với định nghĩa ban đầu mà chúng ta ôn lại
- Đối với singleton: toàn bộ chương trình chỉ dùng một object duy nhất
    Nên là ở lần gọi đầu tiên, nó sẽ 1 object
    Ở các lần gọi sau đó, vì theo nguyên tắc singleton
    nên nó sẽ trả lại object cũ, mà ko tạo mới, nên ta có, kết quả: 1
- Đối với scoped: 1 object cho mỗi scope
    Hiện tại chương trình của chúng ta chỉ có 1 scope (root scope)
    (Ở dưới có demo sẽ có một scope khác được tạo ra)
    Ở lần đầu tiên, scope chưa có object -> tạo object
    Ở các lần gọi sau, vì scope đã có object rồi nên nó sẽ trả lại
    object cũ, nên ta có kết quả là: 1
- Đối với transient: mỗi lần yêu cầu → tạo object mới
    Ở lần gọi đầu -> tạo object
    Lần 2 -> tạo object
    Lần 3 -> tạo object
```
- Tiến hành tạo scope mới:
```csharp
        var scope = service.CreateScope();
```
```csharp
        Console.WriteLine("Get singleton service");
        obj = scope.ServiceProvider.GetService<IMySingletonService>();
        obj = scope.ServiceProvider.GetService<IMySingletonService>();
        obj = scope.ServiceProvider.GetService<IMySingletonService>();
        
        Console.WriteLine("Get scoped service");
        obj = scope.ServiceProvider.GetService<IMyScopedService>();
        obj = scope.ServiceProvider.GetService<IMyScopedService>();
        obj = scope.ServiceProvider.GetService<IMyScopedService>();
        
        Console.WriteLine("Get transient service");
        obj = scope.ServiceProvider.GetService<IMyTransientService>();
        obj = scope.ServiceProvider.GetService<IMyTransientService>();
        obj = scope.ServiceProvider.GetService<IMyTransientService>();
```
- Bạn có đoán được kết quả của lần chạy này không?
![img_3.png](img_3.png)
- Điều này dễ hiểu tại sao lại ra được kết quả như vậy:
### Tóm lại nó follow theo đúng 3 rule thoi
- Singleton
  -> toàn bộ chương trình chỉ có 1 object
- Scoped
  -> mỗi scope có 1 object
- Transient
  -> mỗi lần gọi là sẽ tạo object 
