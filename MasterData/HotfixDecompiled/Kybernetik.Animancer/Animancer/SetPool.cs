namespace Animancer
{
	public static class SetPool
	{
		public static HashSet<T> Acquire<T>()
		{
			return SetPool<T>.Instance.Acquire();
		}

		public static void Acquire<T>(out HashSet<T> set)
		{
			set = Acquire<T>();
		}

		public static void Release<T>(HashSet<T> set)
		{
			SetPool<T>.Instance.Release(set);
		}

		public static void Release<T>(ref HashSet<T> set)
		{
			Release(set);
			set = null;
		}
	}
}
