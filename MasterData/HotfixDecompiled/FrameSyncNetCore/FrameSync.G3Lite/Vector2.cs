namespace FrameSync.G3Lite
{
	public struct Vector2 : IComparable<Vector2>, IEquatable<Vector2>
	{
		public float x;

		public float y;

		public static readonly Vector2 Zero = new Vector2(0f, 0f);

		public static readonly Vector2 One = new Vector2(1f, 1f);

		public static readonly Vector2 AxisX = new Vector2(1f, 0f);

		public static readonly Vector2 AxisY = new Vector2(0f, 1f);

		public static readonly Vector2 MaxValue = new Vector2(float.MaxValue, float.MaxValue);

		public static readonly Vector2 MinValue = new Vector2(float.MinValue, float.MinValue);

		public float this[int key]
		{
			get
			{
				return (key == 0) ? x : y;
			}
			set
			{
				if (key == 0)
				{
					x = value;
				}
				else
				{
					y = value;
				}
			}
		}

		public float LengthSquared => x * x + y * y;

		public float Length => (float)Math.Sqrt(LengthSquared);

		public Vector2 Normalized
		{
			get
			{
				float length = Length;
				if (length > 1.1920929E-07f)
				{
					float num = 1f / length;
					return new Vector2(x * num, y * num);
				}
				return Zero;
			}
		}

		public bool IsNormalized => Math.Abs(x * x + y * y - 1f) < 1E-06f;

		public bool IsFinite
		{
			get
			{
				float f = x + y;
				return !float.IsNaN(f) && !float.IsInfinity(f);
			}
		}

		public Vector2 Perp => new Vector2(y, 0f - x);

		public Vector2 UnitPerp => new Vector2(y, 0f - x).Normalized;

		public Vector2(float f)
		{
			x = (y = f);
		}

		public Vector2(float x, float y)
		{
			this.x = x;
			this.y = y;
		}

		public Vector2(float[] v2)
		{
			x = v2[0];
			y = v2[1];
		}

		public Vector2(double f)
		{
			x = (y = (float)f);
		}

		public Vector2(double x, double y)
		{
			this.x = (float)x;
			this.y = (float)y;
		}

		public Vector2(double[] v2)
		{
			x = (float)v2[0];
			y = (float)v2[1];
		}

		public Vector2(Vector2 copy)
		{
			x = copy[0];
			y = copy[1];
		}

		public float Normalize(float epsilon = 1.1920929E-07f)
		{
			float num = Length;
			if (num > epsilon)
			{
				float num2 = 1f / num;
				x *= num2;
				y *= num2;
			}
			else
			{
				num = 0f;
				x = (y = 0f);
			}
			return num;
		}

		public void Round(int nDecimals)
		{
			x = (float)Math.Round(x, nDecimals);
			y = (float)Math.Round(y, nDecimals);
		}

		public float Dot(Vector2 v2)
		{
			return x * v2.x + y * v2.y;
		}

		public float Cross(Vector2 v2)
		{
			return x * v2.y - y * v2.x;
		}

		public float DotPerp(Vector2 v2)
		{
			return x * v2.y - y * v2.x;
		}

		public float AngleD(Vector2 v2)
		{
			float num = MathUtil.Clamp(Dot(v2), -1f, 1f);
			return (float)(Math.Acos(num) * (180.0 / Math.PI));
		}

		public static float AngleD(Vector2 v1, Vector2 v2)
		{
			return v1.AngleD(v2);
		}

		public float AngleR(Vector2 v2)
		{
			float num = MathUtil.Clamp(Dot(v2), -1f, 1f);
			return (float)Math.Acos(num);
		}

		public static float AngleR(Vector2 v1, Vector2 v2)
		{
			return v1.AngleR(v2);
		}

		public float DistanceSquared(Vector2 v2)
		{
			float num = v2.x - x;
			float num2 = v2.y - y;
			return num * num + num2 * num2;
		}

		public float Distance(Vector2 v2)
		{
			float num = v2.x - x;
			float num2 = v2.y - y;
			return (float)Math.Sqrt(num * num + num2 * num2);
		}

		public void Set(Vector2 o)
		{
			x = o.x;
			y = o.y;
		}

		public void Set(float fX, float fY)
		{
			x = fX;
			y = fY;
		}

		public void Add(Vector2 o)
		{
			x += o.x;
			y += o.y;
		}

		public void Subtract(Vector2 o)
		{
			x -= o.x;
			y -= o.y;
		}

		public static Vector2 operator -(Vector2 v)
		{
			return new Vector2(0f - v.x, 0f - v.y);
		}

		public static Vector2 operator +(Vector2 a, Vector2 o)
		{
			return new Vector2(a.x + o.x, a.y + o.y);
		}

		public static Vector2 operator +(Vector2 a, float f)
		{
			return new Vector2(a.x + f, a.y + f);
		}

		public static Vector2 operator -(Vector2 a, Vector2 o)
		{
			return new Vector2(a.x - o.x, a.y - o.y);
		}

		public static Vector2 operator -(Vector2 a, float f)
		{
			return new Vector2(a.x - f, a.y - f);
		}

		public static Vector2 operator *(Vector2 a, float f)
		{
			return new Vector2(a.x * f, a.y * f);
		}

		public static Vector2 operator *(float f, Vector2 a)
		{
			return new Vector2(a.x * f, a.y * f);
		}

		public static Vector2 operator /(Vector2 v, float f)
		{
			return new Vector2(v.x / f, v.y / f);
		}

		public static Vector2 operator /(float f, Vector2 v)
		{
			return new Vector2(f / v.x, f / v.y);
		}

		public static Vector2 operator *(Vector2 a, Vector2 b)
		{
			return new Vector2(a.x * b.x, a.y * b.y);
		}

		public static Vector2 operator /(Vector2 a, Vector2 b)
		{
			return new Vector2(a.x / b.x, a.y / b.y);
		}

		public static bool operator ==(Vector2 a, Vector2 b)
		{
			return a.x == b.x && a.y == b.y;
		}

		public static bool operator !=(Vector2 a, Vector2 b)
		{
			return a.x != b.x || a.y != b.y;
		}

		public override bool Equals(object obj)
		{
			return this == (Vector2)obj;
		}

		public override int GetHashCode()
		{
			int num = -2128831035;
			num = (num * 16777619) ^ x.GetHashCode();
			return (num * 16777619) ^ y.GetHashCode();
		}

		public int CompareTo(Vector2 other)
		{
			if (x != other.x)
			{
				return (!(x < other.x)) ? 1 : (-1);
			}
			if (y != other.y)
			{
				return (!(y < other.y)) ? 1 : (-1);
			}
			return 0;
		}

		public bool Equals(Vector2 other)
		{
			return x == other.x && y == other.y;
		}

		public bool EpsilonEqual(Vector2 v2, float epsilon)
		{
			return Math.Abs(x - v2.x) <= epsilon && Math.Abs(y - v2.y) <= epsilon;
		}

		public static Vector2 Lerp(Vector2 a, Vector2 b, float t)
		{
			float num = 1f - t;
			return new Vector2(num * a.x + t * b.x, num * a.y + t * b.y);
		}

		public static Vector2 Lerp(ref Vector2 a, ref Vector2 b, float t)
		{
			float num = 1f - t;
			return new Vector2(num * a.x + t * b.x, num * a.y + t * b.y);
		}

		public override string ToString()
		{
			return $"{x:F8} {y:F8}";
		}
	}
}
