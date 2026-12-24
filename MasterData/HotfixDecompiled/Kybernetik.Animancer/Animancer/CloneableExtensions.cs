namespace Animancer
{
	public static class CloneableExtensions
	{
		public static T Clone<T>(this ICloneable<T> original)
		{
			if (original == null)
			{
				return default;
			}
			CloneContext cloneContext = CloneContext.Pool.Instance.Acquire();
			T result = original.Clone(cloneContext);
			CloneContext.Pool.Instance.Release(cloneContext);
			return result;
		}

		[Conditional("UNITY_ASSERTIONS")]
		internal static void AssertCloneType<T>(this ICloneable<T> original, object clone)
		{
		}
	}
}
