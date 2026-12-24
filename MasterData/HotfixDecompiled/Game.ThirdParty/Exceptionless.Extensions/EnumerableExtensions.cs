namespace Exceptionless.Extensions
{
	internal static class EnumerableExtensions
	{
		public static void AddRange<T>(this ICollection<T> list, IEnumerable<T> range)
		{
			foreach (T item in range)
			{
				list.Add(item);
			}
		}
	}
}
