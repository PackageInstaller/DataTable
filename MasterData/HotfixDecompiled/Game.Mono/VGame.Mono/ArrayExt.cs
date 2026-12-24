namespace VGame.Mono
{
	public static class ArrayExt
	{
		public static T Random<T>(this IEnumerable<T> list)
		{
			int index = UnityEngine.Random.Range((0), (list.Count()));
			return list.ElementAt(index);
		}
	}
}
