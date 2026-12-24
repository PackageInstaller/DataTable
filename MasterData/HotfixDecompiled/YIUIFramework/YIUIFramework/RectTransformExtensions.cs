namespace YIUIFramework
{
	public static class RectTransformExtensions
	{
		private static Vector3[] corners = new Vector3[4];

		public static Vector3 GetWorldCenter(this RectTransform transform)
		{
			if (WrappersManagerImpl.IsPatched(2379))
			{
				return WrappersManagerImpl.GetPatch(2379).__Gen_Wrap_430(transform);
			}
			transform.GetWorldCorners(corners);
			return (corners[0] + corners[2]) / 2f;
		}

		public static float GetWorldCenterX(this RectTransform transform)
		{
			if (WrappersManagerImpl.IsPatched(2380))
			{
				return WrappersManagerImpl.GetPatch(2380).__Gen_Wrap_15(transform);
			}
			transform.GetWorldCorners(corners);
			return (corners[0].x + corners[2].x) / 2f;
		}

		public static float GetWorldCenterY(this RectTransform transform)
		{
			if (WrappersManagerImpl.IsPatched(2381))
			{
				return WrappersManagerImpl.GetPatch(2381).__Gen_Wrap_15(transform);
			}
			transform.GetWorldCorners(corners);
			return (corners[0].y + corners[2].y) / 2f;
		}

		public static float GetWorldCenterZ(this RectTransform transform)
		{
			if (WrappersManagerImpl.IsPatched(2382))
			{
				return WrappersManagerImpl.GetPatch(2382).__Gen_Wrap_15(transform);
			}
			transform.GetWorldCorners(corners);
			return (corners[0].z + corners[2].z) / 2f;
		}
	}
}
