namespace YIUIFramework
{
	public static class ListExtensions
	{
		public static void Shuffle<T>(this IList<T> array)
		{
			for (int i = 0; i < array.Count; i++)
			{
				int num = UnityEngine.Random.Range(0, array.Count);
				int index = num;
				int index2 = i;
				T val = array[i];
				T val2 = array[num];
				T val3 = (array[index] = val);
				val3 = (array[index2] = val2);
			}
		}

		public static void RemoveDuplicate<T>(this List<T> list)
		{
			Dictionary<T, int> dictionary = new Dictionary<T, int>();
			foreach (T item in list)
			{
				int value = 0;
				if (!dictionary.TryGetValue(item, out value))
				{
					dictionary.Add(item, 0);
				}
			}
			list.Clear();
			foreach (KeyValuePair<T, int> item2 in dictionary)
			{
				list.Add(item2.Key);
			}
		}
	}
}
