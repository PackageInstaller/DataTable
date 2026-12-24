namespace YIUIFramework
{
	public static class ArrayExtensions
	{
		public static void Shuffle<T>(this T[] array)
		{
			for (int i = 0; i < array.Length; i++)
			{
				int num = UnityEngine.Random.Range(0, array.Length);
				int num2 = num;
				int num3 = i;
				T val = array[i];
				T val2 = array[num];
				array[num2] = val;
				array[num3] = val2;
			}
		}

		public static T[] RemoveDuplicate<T>(this T[] array)
		{
			HashSet<T> hashSet = new HashSet<T>();
			foreach (T item in array)
			{
				if (!hashSet.Contains(item))
				{
					hashSet.Add(item);
				}
			}
			T[] array2 = new T[hashSet.Count];
			int num = 0;
			foreach (T item2 in hashSet)
			{
				array2[num++] = item2;
			}
			return array2;
		}

		public static U[] Cast<T, U>(this T[] array) where T : class where U : class, T
		{
			return Array.ConvertAll(array, (T input) => input as U);
		}
	}
}
