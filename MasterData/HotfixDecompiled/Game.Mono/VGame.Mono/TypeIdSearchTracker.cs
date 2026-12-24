namespace VGame.Mono
{
	public static class TypeIdSearchTracker<T> where T : ITypeIdSearchable
	{
		public static readonly Dictionary<int, List<T>> TypeIdMap = new Dictionary<int, List<T>>();

		private static List<T> holdList = new List<T>();

		public static void Taken(T site)
		{
			holdList.Add(site);
			if (TypeIdMap.TryGetValue(site.GetTypeId(), out var value))
			{
				value.Remove(site);
			}
		}

		public static bool IsTaken(T site)
		{
			return holdList.Contains(site);
		}

		public static void Release(T site)
		{
			holdList.Remove(site);
			int typeId = site.GetTypeId();
			if (!TypeIdMap.TryGetValue(typeId, out var value))
			{
				value = new List<T>();
				TypeIdMap[typeId] = value;
			}
			value.Add(site);
		}

		public static void Add(T inter)
		{
			if (!TypeIdMap.TryGetValue(inter.GetTypeId(), out var value))
			{
				value = new List<T>();
				TypeIdMap[inter.GetTypeId()] = value;
			}
			value.Add(inter);
		}

		public static void Remove(T inter)
		{
			holdList.Remove(inter);
			if (TypeIdMap.TryGetValue(inter.GetTypeId(), out var value))
			{
				value.Remove(inter);
			}
		}
	}
}
