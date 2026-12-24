namespace ET
{
	public interface IBinaryHeap<T> : IEnumerable<T>, IEnumerable
	{
		int Count { get; }

		bool IsEmpty { get; }

		IComparer<T> Comparer { get; }

		T Peek();

		bool TryPeek(out T item);

		T Pop();

		bool TryPop(out T item);

		void Push(T item);

		void PushRange(IEnumerable<T> collection);

		T PushPop(T item);

		T PopPush(T item);

		void Clear();

		void Rebuild();

		bool Contains(T item);

		bool Contains(Func<T, bool> predicate);

		bool TryGet(Func<T, bool> predicate, out T element);

		bool TryGetAll(Func<T, bool> predicate, out IList<T> elements);

		bool Remove(T item);

		int RemoveAll(Func<T, bool> predicate);

		T[] ToArray();
	}
}
