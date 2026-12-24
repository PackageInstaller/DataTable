namespace System.Collections.Generic.Enumerable
{
	internal static class EnumerableIList
	{
		public static EnumerableIList<T> Create<T>(IList<T> list)
		{
			return new EnumerableIList<T>(list);
		}
	}
}
