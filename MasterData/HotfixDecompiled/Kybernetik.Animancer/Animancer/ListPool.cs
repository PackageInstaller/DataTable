namespace Animancer
{
	public static class ListPool
	{
		public static List<T> Acquire<T>()
		{
			return ListPool<T>.Instance.Acquire();
		}

		public static void Acquire<T>(out List<T> list)
		{
			list = Acquire<T>();
		}

		public static void Release<T>(List<T> list)
		{
			ListPool<T>.Instance.Release(list);
		}

		public static void Release<T>(ref List<T> list)
		{
			Release(list);
			list = null;
		}
	}
}
