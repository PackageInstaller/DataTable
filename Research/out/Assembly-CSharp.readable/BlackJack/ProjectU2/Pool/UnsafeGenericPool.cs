namespace BlackJack.ProjectU2.Pool;

public static class UnsafeGenericPool<T> where T : class, new()
{
	internal static readonly ObjectPool<T> s_pool = new ObjectPool<T>(() => new T(), null, null, null, p5: false);

	public static T Get()
	{
		return s_pool.Get();
	}

	public static void Release(T p1)
	{
		s_pool.Release(p1);
	}

	public static PooledObject<T> Get(out T p1)
	{
		return s_pool.Get(out p1);
	}
}
