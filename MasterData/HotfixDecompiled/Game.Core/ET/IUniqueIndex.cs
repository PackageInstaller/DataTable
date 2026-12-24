namespace ET
{
	public interface IUniqueIndex<T, in TKey>
	{
		int Count { get; }

		IEqualityComparer<TKey> Comparer { get; }

		T this[TKey key] { get; }

		bool Contains(TKey key);

		bool TryGet(TKey key, out T value);
	}
}
