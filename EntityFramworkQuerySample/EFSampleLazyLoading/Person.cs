 

namespace EFSampleLazyLoading
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        //همانطور که گفتیم برای اینکه از لیزی لودینگ استفاده کنیم حتما این باید Virtual باشه
        public virtual List<Address> Addresses { get; set; }
        public object Address { get; internal set; }
    }
    public class Address
        {
        public int id { get; set; }
        public string City { get; set; }
        }
}
