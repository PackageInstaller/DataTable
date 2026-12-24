namespace System
{
	public static class Nullable
	{
		public static int Compare<T>(T? n1, T? n2) where T : struct
		{
			if (n1.HasValue)
			{
				if (n2.HasValue)
				{
					return Comparer<T>.Default.Compare(n1.value, n2.value);
				}
				return 1;
			}
			if (n2.HasValue)
			{
				return -1;
			}
			return 0;
		}

		public static bool Equals<T>(T? n1, T? n2) where T : struct
		{
			if (n1.HasValue)
			{
				if (n2.HasValue)
				{
					return EqualityComparer<T>.Default.Equals(n1.value, n2.value);
				}
				return false;
			}
			if (n2.HasValue)
			{
				return false;
			}
			return true;
		}

		public static Type GetUnderlyingType(Type nullableType)
		{
			if ((object)nullableType == null)
			{
				throw new ArgumentNullException("nullableType");
			}
			if (nullableType.IsGenericType && !nullableType.IsGenericTypeDefinition && (object)nullableType.GetGenericTypeDefinition() == typeof(Nullable<>))
			{
				return nullableType.GetGenericArguments()[0];
			}
			return null;
		}
	}
}
