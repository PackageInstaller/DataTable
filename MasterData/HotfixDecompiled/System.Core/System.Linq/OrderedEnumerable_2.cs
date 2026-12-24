namespace System.Linq
{
	internal class OrderedEnumerable<TElement, TKey> : OrderedEnumerable<TElement>
	{
		internal OrderedEnumerable<TElement> parent;

		internal Func<TElement, TKey> keySelector;

		internal IComparer<TKey> comparer;

		internal bool descending;

		internal OrderedEnumerable(IEnumerable<TElement> source, Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending)
		{
			if (source == null)
			{
				throw Error.ArgumentNull("source");
			}
			if (keySelector == null)
			{
				throw Error.ArgumentNull("keySelector");
			}
			base.source = source;
			parent = null;
			this.keySelector = keySelector;
			IComparer<TKey> comparer3;
			if (comparer == null)
			{
				IComparer<TKey> comparer2 = Comparer<TKey>.Default;
				comparer3 = comparer2;
			}
			else
			{
				comparer3 = comparer;
			}
			this.comparer = comparer3;
			this.descending = descending;
		}

		internal override EnumerableSorter<TElement> GetEnumerableSorter(EnumerableSorter<TElement> next)
		{
			EnumerableSorter<TElement> enumerableSorter = new EnumerableSorter<TElement, TKey>(keySelector, comparer, descending, next);
			if (parent != null)
			{
				enumerableSorter = parent.GetEnumerableSorter(enumerableSorter);
			}
			return enumerableSorter;
		}
	}
}
