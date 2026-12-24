namespace UnityEngine
{
	[NativeHeader("Modules/Physics2D/Public/PolygonCollider2D.h")]
	public sealed class PolygonCollider2D : Collider2D
	{
		public extern int pathCount
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("GetPointCount")]
		public extern int GetTotalPointCount();

		public Vector2[] GetPath(int index)
		{
			if (index >= pathCount)
			{
				throw new ArgumentOutOfRangeException($"Path {index} does not exist.");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException($"Path {index} does not exist; negative path index is invalid.");
			}
			return GetPath_Internal(index);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("GetPath_Binding")]
		private extern Vector2[] GetPath_Internal(int index);

		public void SetPath(int index, Vector2[] points)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException($"Negative path index {index} is invalid.");
			}
			SetPath_Internal(index, points);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("SetPath_Binding")]
		private extern void SetPath_Internal(int index, [NotNull("ArgumentNullException")] Vector2[] points);
	}
}
