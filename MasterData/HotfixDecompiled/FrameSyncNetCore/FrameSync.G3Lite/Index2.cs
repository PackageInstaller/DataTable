namespace FrameSync.G3Lite
{
	public struct Index2 : IComparable<Index2>, IEquatable<Index2>
	{
		public int a;

		public int b;

		public static readonly Index2 Zero = new Index2(0, 0);

		public static readonly Index2 One = new Index2(1, 1);

		public static readonly Index2 Max = new Index2(int.MaxValue, int.MaxValue);

		public static readonly Index2 Min = new Index2(int.MinValue, int.MinValue);

		public int this[int key]
		{
			get
			{
				return (key == 0) ? a : b;
			}
			set
			{
				if (key == 0)
				{
					a = value;
				}
				else
				{
					b = value;
				}
			}
		}

		public int[] array => new int[2] { a, b };

		public int LengthSquared => a * a + b * b;

		public int Length => (int)Math.Sqrt(LengthSquared);

		public Index2(int z)
		{
			a = (b = z);
		}

		public Index2(int ii, int jj)
		{
			a = ii;
			b = jj;
		}

		public Index2(int[] i2)
		{
			a = i2[0];
			b = i2[1];
		}

		public Index2(Index2 copy)
		{
			a = copy.a;
			b = copy.b;
		}

		public void Set(Index2 o)
		{
			a = o[0];
			b = o[1];
		}

		public void Set(int ii, int jj)
		{
			a = ii;
			b = jj;
		}

		public static Index2 operator -(Index2 v)
		{
			return new Index2(-v.a, -v.b);
		}

		public static Index2 operator *(int f, Index2 v)
		{
			return new Index2(f * v.a, f * v.b);
		}

		public static Index2 operator *(Index2 v, int f)
		{
			return new Index2(f * v.a, f * v.b);
		}

		public static Index2 operator /(Index2 v, int f)
		{
			return new Index2(v.a / f, v.b / f);
		}

		public static Index2 operator *(Index2 a, Index2 b)
		{
			return new Index2(a.a * b.a, a.b * b.b);
		}

		public static Index2 operator /(Index2 a, Index2 b)
		{
			return new Index2(a.a / b.a, a.b / b.b);
		}

		public static Index2 operator +(Index2 v0, Index2 v1)
		{
			return new Index2(v0.a + v1.a, v0.b + v1.b);
		}

		public static Index2 operator +(Index2 v0, int f)
		{
			return new Index2(v0.a + f, v0.b + f);
		}

		public static Index2 operator -(Index2 v0, Index2 v1)
		{
			return new Index2(v0.a - v1.a, v0.b - v1.b);
		}

		public static Index2 operator -(Index2 v0, int f)
		{
			return new Index2(v0.a - f, v0.b - f);
		}

		public static bool operator ==(Index2 a, Index2 b)
		{
			return a.a == b.a && a.b == b.b;
		}

		public static bool operator !=(Index2 a, Index2 b)
		{
			return a.a != b.a || a.b != b.b;
		}

		public override bool Equals(object obj)
		{
			return this == (Index2)obj;
		}

		public override int GetHashCode()
		{
			int num = -2128831035;
			num = (num * 16777619) ^ a.GetHashCode();
			return (num * 16777619) ^ b.GetHashCode();
		}

		public int CompareTo(Index2 other)
		{
			if (a != other.a)
			{
				return (a >= other.a) ? 1 : (-1);
			}
			if (b != other.b)
			{
				return (b >= other.b) ? 1 : (-1);
			}
			return 0;
		}

		public bool Equals(Index2 other)
		{
			return a == other.a && b == other.b;
		}

		public override string ToString()
		{
			return $"[{a},{b}]";
		}
	}
}
