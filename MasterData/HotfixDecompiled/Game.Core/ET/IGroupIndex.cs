namespace ET
{
	public interface IGroupIndex<T, in TKey>
	{
		int Count { get; }

		int ValueCount { get; }

		IEqualityComparer<TKey> Comparer { get; }

		IReadOnlyList<T> this[TKey key] { get; }

		bool Contains(TKey key);

		bool TryGet(TKey key, out IReadOnlyList<T> values);
	}
}
