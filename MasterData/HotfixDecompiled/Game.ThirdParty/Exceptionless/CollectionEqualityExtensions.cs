namespace Exceptionless
{
	internal static class CollectionEqualityExtensions
	{
		public static bool CollectionEquals<T>(this IEnumerable<T> source, IEnumerable<T> other)
		{
			if (source == null && other == null)
			{
				return true;
			}
			if (source == null || other == null)
			{
				return false;
			}
			IEnumerator<T> enumerator = source.GetEnumerator();
			IEnumerator<T> enumerator2 = other.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!enumerator2.MoveNext())
				{
					return false;
				}
				T current = enumerator.Current;
				T current2 = enumerator2.Current;
				if ((current != null || current2 != null) && (source == null || other == null || !current.Equals(current2)))
				{
					return false;
				}
			}
			if (enumerator2.MoveNext())
			{
				return false;
			}
			return true;
		}

		public static bool CollectionEquals<TValue>(this IDictionary<string, TValue> source, IDictionary<string, TValue> other)
		{
			if (source == null && other == null)
			{
				return true;
			}
			if (source == null || other == null || source.Count != other.Count)
			{
				return false;
			}
			foreach (string key in source.Keys)
			{
				TValue val = source[key];
				if (!other.TryGetValue(key, out var value))
				{
					return false;
				}
				if ((val != null || value != null) && (source == null || other == null || !val.Equals(value)))
				{
					return false;
				}
			}
			return true;
		}

		public static bool CollectionEquals<TValue>(this ISet<TValue> source, ISet<TValue> other)
		{
			if (source == null && other == null)
			{
				return true;
			}
			if (source == null || other == null || source.Count != other.Count)
			{
				return false;
			}
			return source.SetEquals(other);
		}

		public static int GetCollectionHashCode<T>(this IEnumerable<T> source)
		{
			int num = typeof(T).AssemblyQualifiedName?.GetHashCode() ?? 0;
			List<int> list = new List<int>();
			foreach (T item in source)
			{
				if (item != null)
				{
					list.Add(item.GetHashCode());
				}
			}
			list.Sort();
			foreach (int item2 in list)
			{
				num = (num * 397) ^ item2;
			}
			return num;
		}

		public static int GetCollectionHashCode<TValue>(this IDictionary<string, TValue> source, ISet<string> exclusions = null)
		{
			int num = typeof(TValue).AssemblyQualifiedName?.GetHashCode() ?? 0;
			List<int> list = new List<int>(source.Keys.Count);
			foreach (string key in source.Keys)
			{
				if (exclusions == null || !exclusions.Contains(key))
				{
					TValue val = source[key];
					int hashCode = key.GetHashCode();
					hashCode = (hashCode * 397) ^ (val?.GetHashCode() ?? 0);
					list.Add(hashCode);
				}
			}
			list.Sort();
			foreach (int item in list)
			{
				num = (num * 397) ^ item;
			}
			return num;
		}
	}
}
