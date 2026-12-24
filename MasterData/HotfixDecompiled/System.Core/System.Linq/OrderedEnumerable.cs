namespace System.Linq
{
	internal abstract class OrderedEnumerable<TElement> : IOrderedEnumerable<TElement>, IEnumerable<TElement>, IEnumerable
	{
		internal IEnumerable<TElement> source;

		public IEnumerator<TElement> GetEnumerator()
		{
			Buffer<TElement> buffer = new Buffer<TElement>(source);
			if (buffer.count > 0)
			{
				EnumerableSorter<TElement> enumerableSorter = GetEnumerableSorter(null);
				int[] map = enumerableSorter.Sort(buffer.items, buffer.count);
				for (int i = 0; i < buffer.count; i++)
				{
					yield return buffer.items[map[i]];
				}
			}
		}

		internal abstract EnumerableSorter<TElement> GetEnumerableSorter(EnumerableSorter<TElement> next);

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		IOrderedEnumerable<TElement> IOrderedEnumerable<TElement>.CreateOrderedEnumerable<TKey>(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending)
		{
			return new OrderedEnumerable<TElement, TKey>(source, keySelector, comparer, descending)
			{
				parent = this
			};
		}
	}
}
