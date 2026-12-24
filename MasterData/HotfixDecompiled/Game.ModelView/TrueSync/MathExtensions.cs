namespace TrueSync
{
	public static class MathExtensions
	{
		public static TSVector2 ToTSVector2(this Vector2 v)
		{
			return new TSVector2((FP)(v.x), (FP)(v.y));
		}

		public unsafe static Vector2 ToVector2(this TSVector2 v)
		{
			return new Vector2(((FP*)((nint)(&v.x)))->AsFloat(), ((FP*)((nint)(&v.y)))->AsFloat());
		}

		public static TSVector ToTSVector(this Vector3 v)
		{
			return new TSVector((FP)(v.x), (FP)(v.y), (FP)(v.z));
		}

		public unsafe static Vector3 ToVector3(this TSVector v)
		{
			return new Vector3(((FP*)((nint)(&v.x)))->AsFloat(), ((FP*)((nint)(&v.y)))->AsFloat(), ((FP*)((nint)(&v.z)))->AsFloat());
		}

		public static TSVector4 ToTSVector4(this Vector4 v)
		{
			return new TSVector4((FP)(v.x), (FP)(v.y), (FP)(v.z), (FP)(v.w));
		}

		public unsafe static Vector4 ToVector4(this TSVector4 v)
		{
			return new Vector4(((FP*)((nint)(&v.x)))->AsFloat(), ((FP*)((nint)(&v.y)))->AsFloat(), ((FP*)((nint)(&v.z)))->AsFloat(), ((FP*)((nint)(&v.w)))->AsFloat());
		}

		public static TSQuaternion ToTsQuaternion(this Quaternion q)
		{
			return new TSQuaternion((FP)(q.x), (FP)(q.y), (FP)(q.z), (FP)(q.w));
		}

		public unsafe static Quaternion ToQuaternion(this TSQuaternion q)
		{
			return new Quaternion(((FP*)((nint)(&q.x)))->AsFloat(), ((FP*)((nint)(&q.y)))->AsFloat(), ((FP*)((nint)(&q.z)))->AsFloat(), ((FP*)((nint)(&q.w)))->AsFloat());
		}

		public static TSMatrix4x4 ToTSMatrix4x4(this Matrix4x4 q)
		{
			return new TSMatrix4x4((FP)(q.m00), (FP)(q.m01), (FP)(q.m02), (FP)(q.m03), (FP)(q.m10), (FP)(q.m11), (FP)(q.m12), (FP)(q.m13), (FP)(q.m20), (FP)(q.m21), (FP)(q.m22), (FP)(q.m23), (FP)(q.m30), (FP)(q.m31), (FP)(q.m32), (FP)(q.m33));
		}
	}
}
