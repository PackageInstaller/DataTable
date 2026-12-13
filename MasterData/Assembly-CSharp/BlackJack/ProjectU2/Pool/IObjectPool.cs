namespace BlackJack.ProjectU2.Pool;

public interface IObjectPool<T> where T : class
{
	int CountInactive { get; }

	T Get();

	void Release(T _1);

	PooledObject<T> Get(out T _1);

	void Clear();
}
