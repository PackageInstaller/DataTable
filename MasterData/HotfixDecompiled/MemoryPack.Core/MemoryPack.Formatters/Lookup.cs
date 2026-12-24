namespace MemoryPack.Formatters
{
	[Preserve]
	internal sealed class Lookup<TKey, TElement> : ILookup<TKey, TElement>, IEnumerable<IGrouping<TKey, TElement>>, IEnumerable where TKey : notnull
	{
		private readonly Dictionary<TKey, IGrouping<TKey, TElement>> groupings;

		public IEnumerable<TElement> this[TKey key]
		{
			get
			{
				if (!groupings.TryGetValue(key, out IGrouping<TKey, TElement> value))
				{
					return Enumerable.Empty<TElement>();
				}
				return value;
			}
		}

		public int Count => groupings.Count;

		public Lookup(Dictionary<TKey, IGrouping<TKey, TElement>> groupings)
		{
			this.groupings = groupings;
		}

		public bool Contains(TKey key)
		{
			return groupings.ContainsKey(key);
		}

		public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator()
		{
			return groupings.Values.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return groupings.Values.GetEnumerator();
		}
	}
}
