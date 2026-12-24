namespace FrameSync.G3Lite
{
	public struct Vector3 : IComparable<Vector3>, IEquatable<Vector3>
	{
		public float x;

		public float y;

		public float z;

		public static readonly Vector3 zero = new Vector3(0f, 0f, 0f);

		public static readonly Vector3 one = new Vector3(1f, 1f, 1f);

		public static readonly Vector3 forward = new Vector3(0f, 0f, 1f);

		public static readonly Vector3 back = new Vector3(0f, 0f, -1f);

		public static readonly Vector3 up = new Vector3(0f, 1f, 0f);

		public static readonly Vector3 down = new Vector3(0f, -1f, 0f);

		public static readonly Vector3 left = new Vector3(-1f, 0f, 0f);

		public static readonly Vector3 right = new Vector3(1f, 0f, 0f);

		public static readonly Vector3 OneNormalized = new Vector3(1f, 1f, 1f).normalized;

		public static readonly Vector3 Invalid = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);

		public static readonly Vector3 AxisX = new Vector3(1f, 0f, 0f);

		public static readonly Vector3 AxisY = new Vector3(0f, 1f, 0f);

		public static readonly Vector3 AxisZ = new Vector3(0f, 0f, 1f);

		public static readonly Vector3 MaxValue = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);

		public static readonly Vector3 MinValue = new Vector3(float.MinValue, float.MinValue, float.MinValue);

		public float this[int key]
		{
			get
			{
				return key switch
				{
					1 => y, 
					0 => x, 
					_ => z, 
				};
			}
			set
			{
				switch (key)
				{
				case 0:
					x = value;
					break;
				case 1:
					y = value;
					break;
				default:
					z = value;
					break;
				}
			}
		}

		public Vector2 xy
		{
			get
			{
				return new Vector2(x, y);
			}
			set
			{
				x = value.x;
				y = value.y;
			}
		}

		public Vector2 xz
		{
			get
			{
				return new Vector2(x, z);
			}
			set
			{
				x = value.x;
				z = value.y;
			}
		}

		public Vector2 yz
		{
			get
			{
				return new Vector2(y, z);
			}
			set
			{
				y = value.x;
				z = value.y;
			}
		}

		public float sqrMagnitude => x * x + y * y + z * z;

		public float magnitude => (float)Math.Sqrt(sqrMagnitude);

		public float LengthL1 => Math.Abs(x) + Math.Abs(y) + Math.Abs(z);

		public float Max => Math.Max(x, Math.Max(y, z));

		public float Min => Math.Min(x, Math.Min(y, z));

		public float MaxAbs => Math.Max(Math.Abs(x), Math.Max(Math.Abs(y), Math.Abs(z)));

		public float MinAbs => Math.Min(Math.Abs(x), Math.Min(Math.Abs(y), Math.Abs(z)));

		public Vector3 normalized
		{
			get
			{
				float num = magnitude;
				if (num > 1.1920929E-07f)
				{
					float num2 = 1f / num;
					return new Vector3(x * num2, y * num2, z * num2);
				}
				return zero;
			}
		}

		public bool IsNormalized => Math.Abs(x * x + y * y + z * z - 1f) < 1E-06f;

		public bool IsFinite
		{
			get
			{
				float f = x + y + z;
				return !float.IsNaN(f) && !float.IsInfinity(f);
			}
		}

		public Vector3(float f)
		{
			x = (y = (z = f));
		}

		public Vector3(float x, float y, float z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		public Vector3(float[] v2)
		{
			x = v2[0];
			y = v2[1];
			z = v2[2];
		}

		public Vector3(Vector3 copy)
		{
			x = copy.x;
			y = copy.y;
			z = copy.z;
		}

		public Vector3(double f)
		{
			x = (y = (z = (float)f));
		}

		public Vector3(double x, double y, double z)
		{
			this.x = (float)x;
			this.y = (float)y;
			this.z = (float)z;
		}

		public Vector3(double[] v2)
		{
			x = (float)v2[0];
			y = (float)v2[1];
			z = (float)v2[2];
		}

		public float Normalize(float epsilon = 1.1920929E-07f)
		{
			float num = magnitude;
			if (num > epsilon)
			{
				float num2 = 1f / num;
				x *= num2;
				y *= num2;
				z *= num2;
			}
			else
			{
				num = 0f;
				x = (y = (z = 0f));
			}
			return num;
		}

		public void Round(int nDecimals)
		{
			x = (float)Math.Round(x, nDecimals);
			y = (float)Math.Round(y, nDecimals);
			z = (float)Math.Round(z, nDecimals);
		}

		public float Dot(Vector3 v2)
		{
			return x * v2[0] + y * v2[1] + z * v2[2];
		}

		public static float Dot(Vector3 v1, Vector3 v2)
		{
			return v1.Dot(v2);
		}

		public Vector3 Cross(Vector3 v2)
		{
			return new Vector3(y * v2.z - z * v2.y, z * v2.x - x * v2.z, x * v2.y - y * v2.x);
		}

		public static Vector3 Cross(Vector3 v1, Vector3 v2)
		{
			return v1.Cross(v2);
		}

		public Vector3 UnitCross(Vector3 v2)
		{
			Vector3 result = new Vector3(y * v2.z - z * v2.y, z * v2.x - x * v2.z, x * v2.y - y * v2.x);
			result.Normalize();
			return result;
		}

		public float AngleD(Vector3 v2)
		{
			float num = MathUtil.Clamp(Dot(v2), -1f, 1f);
			return (float)(Math.Acos(num) * (180.0 / Math.PI));
		}

		public static float AngleD(Vector3 v1, Vector3 v2)
		{
			return v1.AngleD(v2);
		}

		public float AngleR(Vector3 v2)
		{
			float num = MathUtil.Clamp(Dot(v2), -1f, 1f);
			return (float)Math.Acos(num);
		}

		public static float AngleR(Vector3 v1, Vector3 v2)
		{
			return v1.AngleR(v2);
		}

		public float DistanceSquared(Vector3 v2)
		{
			float num = v2.x - x;
			float num2 = v2.y - y;
			float num3 = v2.z - z;
			return num * num + num2 * num2 + num3 * num3;
		}

		public float Distance(Vector3 v2)
		{
			float num = v2.x - x;
			float num2 = v2.y - y;
			float num3 = v2.z - z;
			return (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		}

		public void Set(Vector3 o)
		{
			x = o[0];
			y = o[1];
			z = o[2];
		}

		public void Set(float fX, float fY, float fZ)
		{
			x = fX;
			y = fY;
			z = fZ;
		}

		public void Add(Vector3 o)
		{
			x += o[0];
			y += o[1];
			z += o[2];
		}

		public void Subtract(Vector3 o)
		{
			x -= o[0];
			y -= o[1];
			z -= o[2];
		}

		public static Vector3 operator -(Vector3 v)
		{
			return new Vector3(0f - v.x, 0f - v.y, 0f - v.z);
		}

		public static Vector3 operator *(float f, Vector3 v)
		{
			return new Vector3(f * v.x, f * v.y, f * v.z);
		}

		public static Vector3 operator *(Vector3 v, float f)
		{
			return new Vector3(f * v.x, f * v.y, f * v.z);
		}

		public static Vector3 operator /(Vector3 v, float f)
		{
			return new Vector3(v.x / f, v.y / f, v.z / f);
		}

		public static Vector3 operator /(float f, Vector3 v)
		{
			return new Vector3(f / v.x, f / v.y, f / v.z);
		}

		public static Vector3 operator *(Vector3 a, Vector3 b)
		{
			return new Vector3(a.x * b.x, a.y * b.y, a.z * b.z);
		}

		public static Vector3 operator /(Vector3 a, Vector3 b)
		{
			return new Vector3(a.x / b.x, a.y / b.y, a.z / b.z);
		}

		public static Vector3 operator +(Vector3 v0, Vector3 v1)
		{
			return new Vector3(v0.x + v1.x, v0.y + v1.y, v0.z + v1.z);
		}

		public static Vector3 operator +(Vector3 v0, float f)
		{
			return new Vector3(v0.x + f, v0.y + f, v0.z + f);
		}

		public static Vector3 operator -(Vector3 v0, Vector3 v1)
		{
			return new Vector3(v0.x - v1.x, v0.y - v1.y, v0.z - v1.z);
		}

		public static Vector3 operator -(Vector3 v0, float f)
		{
			return new Vector3(v0.x - f, v0.y - f, v0.z - f);
		}

		public static bool operator ==(Vector3 a, Vector3 b)
		{
			return a.x == b.x && a.y == b.y && a.z == b.z;
		}

		public static bool operator !=(Vector3 a, Vector3 b)
		{
			return a.x != b.x || a.y != b.y || a.z != b.z;
		}

		public override bool Equals(object obj)
		{
			return this == (Vector3)obj;
		}

		public override int GetHashCode()
		{
			int num = -2128831035;
			num = (num * 16777619) ^ x.GetHashCode();
			num = (num * 16777619) ^ y.GetHashCode();
			return (num * 16777619) ^ z.GetHashCode();
		}

		public int CompareTo(Vector3 other)
		{
			if (x != other.x)
			{
				return (!(x < other.x)) ? 1 : (-1);
			}
			if (y != other.y)
			{
				return (!(y < other.y)) ? 1 : (-1);
			}
			if (z != other.z)
			{
				return (!(z < other.z)) ? 1 : (-1);
			}
			return 0;
		}

		public bool Equals(Vector3 other)
		{
			return x == other.x && y == other.y && z == other.z;
		}

		public bool EpsilonEqual(Vector3 v2, float epsilon)
		{
			return Math.Abs(x - v2.x) <= epsilon && Math.Abs(y - v2.y) <= epsilon && Math.Abs(z - v2.z) <= epsilon;
		}

		public static Vector3 Lerp(Vector3 a, Vector3 b, float t)
		{
			float num = 1f - t;
			return new Vector3(num * a.x + t * b.x, num * a.y + t * b.y, num * a.z + t * b.z);
		}

		public override string ToString()
		{
			return $"{x:F8} {y:F8} {z:F8}";
		}

		public string ToString(string fmt)
		{
			return $"{x.ToString(fmt)} {y.ToString(fmt)} {z.ToString(fmt)}";
		}
	}
}
