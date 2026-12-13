namespace BlackJack.ProjectU2.Pool;

public class GenericPool<T> where T : class, new()
{
	internal static readonly ObjectPool<T> s_pool = new ObjectPool<T>(() => new T());

	public static T Get()
	{
		return s_pool.Get();
	}

	public static void Release(T _1)
	{
		s_pool.Release(_1);
	}

	public static PooledObject<T> Get(out T _1)
	{
		return s_pool.Get(out _1);
	}
}
