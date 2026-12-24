namespace Animancer
{
	public interface IReadOnlyIndexedList<T> : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>
	{
		int Capacity { get; set; }

		bool Contains(T item);

		bool Contains(T item, int index);

		void CopyTo(T[] array, int index);

		int IndexOf(T item);

		string DeepToString(string separator = "\n• ");
	}
}
