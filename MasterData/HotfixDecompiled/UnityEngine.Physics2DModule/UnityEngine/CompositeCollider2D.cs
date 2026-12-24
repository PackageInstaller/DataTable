namespace UnityEngine
{
	[RequireComponent(typeof(Rigidbody2D))]
	[NativeHeader("Modules/Physics2D/Public/CompositeCollider2D.h")]
	public sealed class CompositeCollider2D : Collider2D
	{
		public extern int pathCount
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern int pointCount
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public int GetPath(int index, Vector2[] points)
		{
			if (index < 0 || index >= pathCount)
			{
				throw new ArgumentOutOfRangeException("index", $"Path index {index} must be in the range of 0 to {pathCount - 1}.");
			}
			if (points == null)
			{
				throw new ArgumentNullException("points");
			}
			return GetPathArray_Internal(index, points);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("GetPathArray_Binding")]
		private extern int GetPathArray_Internal(int index, [NotNull("ArgumentNullException")][Unmarshalled] Vector2[] points);
	}
}
