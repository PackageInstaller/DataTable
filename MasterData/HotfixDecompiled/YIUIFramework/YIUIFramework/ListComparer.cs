namespace YIUIFramework
{
	public sealed class ListComparer<T> : IEqualityComparer<List<T>>
	{
		private static volatile ListComparer<T> defaultComparer;

		public static ListComparer<T> Default
		{
			get
			{
				if (defaultComparer == null)
				{
					defaultComparer = new ListComparer<T>();
				}
				return defaultComparer;
			}
		}

		public bool Equals(List<T> x, List<T> y)
		{
			return x.SequenceEqual(y);
		}

		public int GetHashCode(List<T> obj)
		{
			int num = 0;
			foreach (T item in obj)
			{
				num ^= item.GetHashCode();
			}
			return num;
		}
	}
}
