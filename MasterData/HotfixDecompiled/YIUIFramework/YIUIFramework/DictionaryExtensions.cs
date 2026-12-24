namespace YIUIFramework
{
	public static class DictionaryExtensions
	{
		private static class RemoveList<T>
		{
			private static List<T> sweepList = new List<T>();

			public static List<T> SweepList => sweepList;
		}

		public static void RemoveAll<K, V>(this Dictionary<K, V> dic, Func<K, V, bool> filter)
		{
			List<K> sweepList = RemoveList<K>.SweepList;
			Dictionary<K, V>.Enumerator enumerator = dic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				KeyValuePair<K, V> current = enumerator.Current;
				if (filter(current.Key, current.Value))
				{
					sweepList.Add(current.Key);
				}
			}
			for (int i = 0; i < sweepList.Count; i++)
			{
				dic.Remove(sweepList[i]);
			}
			sweepList.Clear();
		}
	}
}
