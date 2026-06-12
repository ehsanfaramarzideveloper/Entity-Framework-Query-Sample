using EFSampleLazyLoading;

internal class LazyDbContext
{
    public object Database { get; internal set; }

    public static implicit operator LazyDbContext(LazyDBContext v)
    {
        throw new NotImplementedException();
    }
}