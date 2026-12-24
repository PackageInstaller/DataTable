namespace Spine
{
	public static class SpineSkeletonExtensions
	{
		public static bool IsWeighted(this VertexAttachment va)
		{
			if (va.Bones != null)
			{
				return va.Bones.Length != 0;
			}
			return false;
		}

		public static bool InheritsRotation(this Inherit mode)
		{
			if (mode != Inherit.Normal && mode != Inherit.NoScale)
			{
				return mode == Inherit.NoScaleOrReflection;
			}
			return true;
		}

		public static bool InheritsScale(this Inherit mode)
		{
			if (mode != Inherit.Normal)
			{
				return mode == Inherit.NoRotationOrReflection;
			}
			return true;
		}
	}
}
