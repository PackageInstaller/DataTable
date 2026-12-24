namespace Animancer
{
	public interface IIndexer<T>
	{
		[MethodImpl((MethodImplOptions)256)]
		int GetIndex(T item);

		[MethodImpl((MethodImplOptions)256)]
		void SetIndex(T item, int index);

		[MethodImpl((MethodImplOptions)256)]
		void ClearIndex(T item);
	}
}
