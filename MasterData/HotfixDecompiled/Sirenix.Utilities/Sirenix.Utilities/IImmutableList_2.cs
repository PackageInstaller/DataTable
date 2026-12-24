namespace Sirenix.Utilities
{
	public interface IImmutableList<T> : IImmutableList, IList, ICollection, IEnumerable, IList<T>, ICollection<T>, IEnumerable<T>
	{
		new T this[int index] { get; }
	}
}
