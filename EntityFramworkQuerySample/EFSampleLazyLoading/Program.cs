using EFSampleLazyLoading;
using Microsoft.EntityFrameworkCore;


var optionBuilder = new DbContextOptionsBuilder<LazyDBContext>();
optionBuilder.UseSqlServer("Server=.;Initial Catalog=LazyLoadingDb;" +
    "Integrated Security=True;Trust Server Certificate=True;MultipleActiveResultSets=True");
//این خط پایین خیلی مهمه
optionBuilder.UseLazyLoadingProxies();
LazyDBContext ctx = new LazyDBContext(optionBuilder.Options);
var people=ctx.People;
foreach(var person in people)
{
    Console.WriteLine(person);
    foreach(var address in person.Addresses)
    {
        Console.WriteLine($"{person.Id} {person.Address}");
    }
}
/*حالا برای اینکه من نرم و
 * Migration بزنم و بعد دیتابیس رو Update-database نزنم
 */
ctx.Database.EnsureCreated();
/*فرمول بالا ما رو مطمن میکنه که دیتا بیس وجود دارد و آبجکتهاش هست
 * و اصلا برای محیط های توسعه خوب نیست و فقط ما رو از 
 * Migration زدن بی نیاز میکنه 
 */
