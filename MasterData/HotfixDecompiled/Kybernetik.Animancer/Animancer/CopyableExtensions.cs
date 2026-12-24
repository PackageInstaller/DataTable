namespace Animancer
{
	public static class CopyableExtensions
	{
		public static void CopyFrom<T>(this T copyTo, T copyFrom) where T : ICopyable<T>
		{
			CloneContext cloneContext = CloneContext.Pool.Instance.Acquire();
			copyTo.CopyFrom(copyFrom, cloneContext);
			CloneContext.Pool.Instance.Release(cloneContext);
		}

		public static T CopyableClone<T>(this T original, CloneContext context) where T : ICopyable<T>
		{
			if (original == null)
			{
				return default;
			}
			T result = (T)Activator.CreateInstance(original.GetType());
			result.CopyFrom(original, context);
			return result;
		}

		public static T CopyableClone<T>(this T original) where T : ICopyable<T>
		{
			CloneContext cloneContext = CloneContext.Pool.Instance.Acquire();
			T result = original.CopyableClone(cloneContext);
			CloneContext.Pool.Instance.Release(cloneContext);
			return result;
		}

		public static void CopyFromBase<TChild, TBase>(this TChild copyTo, TBase copyFrom, CloneContext context) where TChild : ICopyable<TChild>, ICopyable<TBase> where TBase : ICopyable<TBase>
		{
			if (copyFrom is TChild copyFrom2)
			{
				copyTo.CopyFrom(copyFrom2, context);
			}
			else
			{
				copyTo.CopyFrom(copyFrom, context);
			}
		}
	}
}
