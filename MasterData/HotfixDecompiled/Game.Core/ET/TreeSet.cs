namespace ET
{
	[Serializable]
	public sealed class TreeSet<T> : SortedSet<T>
	{
		public TreeSet()
		{
		}

		public TreeSet(IComparer<T> comparer)
			: base(comparer)
		{
		}

		internal TreeSet(TreeSet<T> set, IComparer<T> comparer)
			: base((IEnumerable<T>)set, comparer)
		{
		}

		private TreeSet(SerializationInfo siInfo, StreamingContext context)
			: base(siInfo, context)
		{
		}

		internal override bool AddIfNotPresent(T item)
		{
			bool flag = base.AddIfNotPresent(item);
			if (!flag)
			{
				throw new ArgumentException($"SR.Argument_AddingDuplicate, {item}");
			}
			return flag;
		}
	}
}
