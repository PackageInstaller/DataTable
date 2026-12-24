namespace YIUIFramework
{
	public interface IAsyncObjectPoolFactory<in TBase> where TBase : class
	{
		IAsyncObjectPool<T> Create<T>() where T : class, TBase;
	}
}
