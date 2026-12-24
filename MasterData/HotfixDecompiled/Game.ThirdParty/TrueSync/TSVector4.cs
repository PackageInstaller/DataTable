namespace TrueSync
{
	[Serializable]
	public struct TSVector4
	{
		private static FP ZeroEpsilonSq;

		internal static TSVector4 InternalZero;

		public FP x;

		public FP y;

		public FP z;

		public FP w;

		public static readonly TSVector4 zero;

		public static readonly TSVector4 one;

		public static readonly TSVector4 MinValue;

		public static readonly TSVector4 MaxValue;

		public FP sqrMagnitude => x * x + y * y + z * z + w * w;

		public FP magnitude => FP.Sqrt(sqrMagnitude);

		public TSVector4 normalized
		{
			get
			{
				TSVector4 result = new TSVector4(x, y, z, w);
				result.Normalize();
				return result;
			}
		}

		static TSVector4()
		{
			ZeroEpsilonSq = TSMath.Epsilon;
			one = new TSVector4(1, 1, 1, 1);
			zero = new TSVector4(0, 0, 0, 0);
			MinValue = new TSVector4(FP.MinValue);
			MaxValue = new TSVector4(FP.MaxValue);
			InternalZero = zero;
		}

		public static TSVector4 Abs(TSVector4 other)
		{
			return new TSVector4(FP.Abs(other.x), FP.Abs(other.y), FP.Abs(other.z), FP.Abs(other.z));
		}

		public static TSVector4 ClampMagnitude(TSVector4 vector, FP maxLength)
		{
			return Normalize(vector) * maxLength;
		}

		public TSVector4(int x, int y, int z, int w)
		{
			this.x = x;
			this.y = y;
			this.z = z;
			this.w = w;
		}

		public TSVector4(FP x, FP y, FP z, FP w)
		{
			this.x = x;
			this.y = y;
			this.z = z;
			this.w = w;
		}

		public void Scale(TSVector4 other)
		{
			x *= other.x;
			y *= other.y;
			z *= other.z;
			w *= other.w;
		}

		public void Set(FP x, FP y, FP z, FP w)
		{
			this.x = x;
			this.y = y;
			this.z = z;
			this.w = w;
		}

		public TSVector4(FP xyzw)
		{
			x = xyzw;
			y = xyzw;
			z = xyzw;
			w = xyzw;
		}

		public static TSVector4 Lerp(TSVector4 from, TSVector4 to, FP percent)
		{
			return from + (to - from) * percent;
		}

		public override string ToString()
		{
			return $"({x.AsFloat():f1}, {y.AsFloat():f1}, {z.AsFloat():f1}, {w.AsFloat():f1})";
		}

		public override bool Equals(object obj)
		{
			if (!(obj is TSVector4 tSVector))
			{
				return false;
			}
			if (x == tSVector.x && y == tSVector.y && z == tSVector.z)
			{
				return w == tSVector.w;
			}
			return false;
		}

		public static TSVector4 Scale(TSVector4 vecA, TSVector4 vecB)
		{
			TSVector4 result = default;
			result.x = vecA.x * vecB.x;
			result.y = vecA.y * vecB.y;
			result.z = vecA.z * vecB.z;
			result.w = vecA.w * vecB.w;
			return result;
		}

		public static bool operator ==(TSVector4 value1, TSVector4 value2)
		{
			if (value1.x == value2.x && value1.y == value2.y && value1.z == value2.z)
			{
				return value1.w == value2.w;
			}
			return false;
		}

		public static bool operator !=(TSVector4 value1, TSVector4 value2)
		{
			if (value1.x == value2.x && value1.y == value2.y && value1.z == value2.z)
			{
				return value1.w != value2.w;
			}
			return true;
		}

		public static TSVector4 Min(TSVector4 value1, TSVector4 value2)
		{
			Min(ref value1, ref value2, out var result);
			return result;
		}

		public static void Min(ref TSVector4 value1, ref TSVector4 value2, out TSVector4 result)
		{
			result.x = ((value1.x < value2.x) ? value1.x : value2.x);
			result.y = ((value1.y < value2.y) ? value1.y : value2.y);
			result.z = ((value1.z < value2.z) ? value1.z : value2.z);
			result.w = ((value1.w < value2.w) ? value1.w : value2.w);
		}

		public static TSVector4 Max(TSVector4 value1, TSVector4 value2)
		{
			Max(ref value1, ref value2, out var result);
			return result;
		}

		public static FP Distance(TSVector4 v1, TSVector4 v2)
		{
			return FP.Sqrt((v1.x - v2.x) * (v1.x - v2.x) + (v1.y - v2.y) * (v1.y - v2.y) + (v1.z - v2.z) * (v1.z - v2.z) + (v1.w - v2.w) * (v1.w - v2.w));
		}

		public static void Max(ref TSVector4 value1, ref TSVector4 value2, out TSVector4 result)
		{
			result.x = ((value1.x > value2.x) ? value1.x : value2.x);
			result.y = ((value1.y > value2.y) ? value1.y : value2.y);
			result.z = ((value1.z > value2.z) ? value1.z : value2.z);
			result.w = ((value1.w > value2.w) ? value1.w : value2.w);
		}

		public void MakeZero()
		{
			x = FP.Zero;
			y = FP.Zero;
			z = FP.Zero;
			w = FP.Zero;
		}

		public bool IsZero()
		{
			return sqrMagnitude == FP.Zero;
		}

		public bool IsNearlyZero()
		{
			return sqrMagnitude < ZeroEpsilonSq;
		}

		public static TSVector4 Transform(TSVector4 position, TSMatrix4x4 matrix)
		{
			Transform(ref position, ref matrix, out var result);
			return result;
		}

		public static TSVector4 Transform(TSVector position, TSMatrix4x4 matrix)
		{
			Transform(ref position, ref matrix, out var result);
			return result;
		}

		public static void Transform(ref TSVector vector, ref TSMatrix4x4 matrix, out TSVector4 result)
		{
			result.x = vector.x * matrix.M11 + vector.y * matrix.M12 + vector.z * matrix.M13 + matrix.M14;
			result.y = vector.x * matrix.M21 + vector.y * matrix.M22 + vector.z * matrix.M23 + matrix.M24;
			result.z = vector.x * matrix.M31 + vector.y * matrix.M32 + vector.z * matrix.M33 + matrix.M34;
			result.w = vector.x * matrix.M41 + vector.y * matrix.M42 + vector.z * matrix.M43 + matrix.M44;
		}

		public static void Transform(ref TSVector4 vector, ref TSMatrix4x4 matrix, out TSVector4 result)
		{
			result.x = vector.x * matrix.M11 + vector.y * matrix.M12 + vector.z * matrix.M13 + vector.w * matrix.M14;
			result.y = vector.x * matrix.M21 + vector.y * matrix.M22 + vector.z * matrix.M23 + vector.w * matrix.M24;
			result.z = vector.x * matrix.M31 + vector.y * matrix.M32 + vector.z * matrix.M33 + vector.w * matrix.M34;
			result.w = vector.x * matrix.M41 + vector.y * matrix.M42 + vector.z * matrix.M43 + vector.w * matrix.M44;
		}

		public static FP Dot(TSVector4 vector1, TSVector4 vector2)
		{
			return Dot(ref vector1, ref vector2);
		}

		public static FP Dot(ref TSVector4 vector1, ref TSVector4 vector2)
		{
			return vector1.x * vector2.x + vector1.y * vector2.y + vector1.z * vector2.z + vector1.w * vector2.w;
		}

		public static TSVector4 Add(TSVector4 value1, TSVector4 value2)
		{
			Add(ref value1, ref value2, out var result);
			return result;
		}

		public static void Add(ref TSVector4 value1, ref TSVector4 value2, out TSVector4 result)
		{
			result.x = value1.x + value2.x;
			result.y = value1.y + value2.y;
			result.z = value1.z + value2.z;
			result.w = value1.w + value2.w;
		}

		public static TSVector4 Divide(TSVector4 value1, FP scaleFactor)
		{
			Divide(ref value1, scaleFactor, out var result);
			return result;
		}

		public static void Divide(ref TSVector4 value1, FP scaleFactor, out TSVector4 result)
		{
			result.x = value1.x / scaleFactor;
			result.y = value1.y / scaleFactor;
			result.z = value1.z / scaleFactor;
			result.w = value1.w / scaleFactor;
		}

		public static TSVector4 Subtract(TSVector4 value1, TSVector4 value2)
		{
			Subtract(ref value1, ref value2, out var result);
			return result;
		}

		public static void Subtract(ref TSVector4 value1, ref TSVector4 value2, out TSVector4 result)
		{
			result.x = value1.x - value2.x;
			result.y = value1.y - value2.y;
			result.z = value1.z - value2.z;
			result.w = value1.w - value2.w;
		}

		public override int GetHashCode()
		{
			return x.GetHashCode() ^ y.GetHashCode() ^ z.GetHashCode() ^ w.GetHashCode();
		}

		public void Negate()
		{
			x = -x;
			y = -y;
			z = -z;
			w = -w;
		}

		public static TSVector4 Negate(TSVector4 value)
		{
			Negate(ref value, out var result);
			return result;
		}

		public static void Negate(ref TSVector4 value, out TSVector4 result)
		{
			result.x = -value.x;
			result.y = -value.y;
			result.z = -value.z;
			result.w = -value.w;
		}

		public static TSVector4 Normalize(TSVector4 value)
		{
			Normalize(ref value, out var result);
			return result;
		}

		public void Normalize()
		{
			FP fP = x * x + y * y + z * z + w * w;
			FP fP2 = FP.One / FP.Sqrt(fP);
			x *= fP2;
			y *= fP2;
			z *= fP2;
			w *= fP2;
		}

		public static void Normalize(ref TSVector4 value, out TSVector4 result)
		{
			FP fP = value.x * value.x + value.y * value.y + value.z * value.z + value.w * value.w;
			FP fP2 = FP.One / FP.Sqrt(fP);
			result.x = value.x * fP2;
			result.y = value.y * fP2;
			result.z = value.z * fP2;
			result.w = value.w * fP2;
		}

		public static void Swap(ref TSVector4 vector1, ref TSVector4 vector2)
		{
			FP fP = vector1.x;
			vector1.x = vector2.x;
			vector2.x = fP;
			fP = vector1.y;
			vector1.y = vector2.y;
			vector2.y = fP;
			fP = vector1.z;
			vector1.z = vector2.z;
			vector2.z = fP;
			fP = vector1.w;
			vector1.w = vector2.w;
			vector2.w = fP;
		}

		public static TSVector4 Multiply(TSVector4 value1, FP scaleFactor)
		{
			Multiply(ref value1, scaleFactor, out var result);
			return result;
		}

		public static void Multiply(ref TSVector4 value1, FP scaleFactor, out TSVector4 result)
		{
			result.x = value1.x * scaleFactor;
			result.y = value1.y * scaleFactor;
			result.z = value1.z * scaleFactor;
			result.w = value1.w * scaleFactor;
		}

		public static FP operator *(TSVector4 value1, TSVector4 value2)
		{
			return Dot(ref value1, ref value2);
		}

		public static TSVector4 operator *(TSVector4 value1, FP value2)
		{
			Multiply(ref value1, value2, out var result);
			return result;
		}

		public static TSVector4 operator *(FP value1, TSVector4 value2)
		{
			Multiply(ref value2, value1, out var result);
			return result;
		}

		public static TSVector4 operator -(TSVector4 value1, TSVector4 value2)
		{
			Subtract(ref value1, ref value2, out var result);
			return result;
		}

		public static TSVector4 operator +(TSVector4 value1, TSVector4 value2)
		{
			Add(ref value1, ref value2, out var result);
			return result;
		}

		public static TSVector4 operator /(TSVector4 value1, FP value2)
		{
			Divide(ref value1, value2, out var result);
			return result;
		}

		public TSVector2 ToTSVector2()
		{
			return new TSVector2(x, y);
		}

		public TSVector ToTSVector()
		{
			return new TSVector(x, y, z);
		}
	}
}
