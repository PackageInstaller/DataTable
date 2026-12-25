namespace BlackJack.ProjectU2.Pool;

public interface IObjectPool<T> where T : class
{
	int CountInactive { get; }

	T Get();

	void Release(T p1);

	PooledObject<T> Get(out T p1);

	void Clear();
}
