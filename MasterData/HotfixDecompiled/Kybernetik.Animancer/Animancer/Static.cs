namespace Animancer
{
	public static class Static<T> where T : class, new()
	{
		public static readonly T Instance = new T();

		public static void Initialize()
		{
		}

		[Conditional("UNITY_ASSERTIONS")]
		public static void AssertSingularity()
		{
		}
	}
}
