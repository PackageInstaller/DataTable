namespace FrameSync.G3Lite
{
	public struct Index3 : IComparable<Index3>, IEquatable<Index3>
	{
		public int a;

		public int b;

		public int c;

		public static readonly Index3 Zero = new Index3(0, 0, 0);

		public static readonly Index3 One = new Index3(1, 1, 1);

		public static readonly Index3 Max = new Index3(int.MaxValue, int.MaxValue, int.MaxValue);

		public static readonly Index3 Min = new Index3(int.MinValue, int.MinValue, int.MinValue);

		public int this[int key]
		{
			get
			{
				return key switch
				{
					1 => b, 
					0 => a, 
					_ => c, 
				};
			}
			set
			{
				switch (key)
				{
				case 0:
					a = value;
					break;
				case 1:
					b = value;
					break;
				default:
					c = value;
					break;
				}
			}
		}

		public int[] array => new int[3] { a, b, c };

		public int LengthSquared => a * a + b * b + c * c;

		public int Length => (int)Math.Sqrt(LengthSquared);

		public Index3(int z)
		{
			a = (b = (c = z));
		}

		public Index3(int ii, int jj, int kk)
		{
			a = ii;
			b = jj;
			c = kk;
		}

		public Index3(int[] i2)
		{
			a = i2[0];
			b = i2[1];
			c = i2[2];
		}

		public Index3(Index3 copy)
		{
			a = copy.a;
			b = copy.b;
			c = copy.b;
		}

		public Index3(int ii, int jj, int kk, bool cycle)
		{
			a = ii;
			if (cycle)
			{
				b = kk;
				c = jj;
			}
			else
			{
				b = jj;
				c = kk;
			}
		}

		public void Set(Index3 o)
		{
			a = o[0];
			b = o[1];
			c = o[2];
		}

		public void Set(int ii, int jj, int kk)
		{
			a = ii;
			b = jj;
			c = kk;
		}

		public static Index3 operator -(Index3 v)
		{
			return new Index3(-v.a, -v.b, -v.c);
		}

		public static Index3 operator *(int f, Index3 v)
		{
			return new Index3(f * v.a, f * v.b, f * v.c);
		}

		public static Index3 operator *(Index3 v, int f)
		{
			return new Index3(f * v.a, f * v.b, f * v.c);
		}

		public static Index3 operator /(Index3 v, int f)
		{
			return new Index3(v.a / f, v.b / f, v.c / f);
		}

		public static Index3 operator *(Index3 a, Index3 b)
		{
			return new Index3(a.a * b.a, a.b * b.b, a.c * b.c);
		}

		public static Index3 operator /(Index3 a, Index3 b)
		{
			return new Index3(a.a / b.a, a.b / b.b, a.c / b.c);
		}

		public static Index3 operator +(Index3 v0, Index3 v1)
		{
			return new Index3(v0.a + v1.a, v0.b + v1.b, v0.c + v1.c);
		}

		public static Index3 operator +(Index3 v0, int f)
		{
			return new Index3(v0.a + f, v0.b + f, v0.c + f);
		}

		public static Index3 operator -(Index3 v0, Index3 v1)
		{
			return new Index3(v0.a - v1.a, v0.b - v1.b, v0.c - v1.c);
		}

		public static Index3 operator -(Index3 v0, int f)
		{
			return new Index3(v0.a - f, v0.b - f, v0.c - f);
		}

		public static bool operator ==(Index3 a, Index3 b)
		{
			return a.a == b.a && a.b == b.b && a.c == b.c;
		}

		public static bool operator !=(Index3 a, Index3 b)
		{
			return a.a != b.a || a.b != b.b || a.c != b.c;
		}

		public override bool Equals(object obj)
		{
			return this == (Index3)obj;
		}

		public override int GetHashCode()
		{
			int num = -2128831035;
			num = (num * 16777619) ^ a.GetHashCode();
			num = (num * 16777619) ^ b.GetHashCode();
			return (num * 16777619) ^ c.GetHashCode();
		}

		public int CompareTo(Index3 other)
		{
			if (a != other.a)
			{
				return (a >= other.a) ? 1 : (-1);
			}
			if (b != other.b)
			{
				return (b >= other.b) ? 1 : (-1);
			}
			if (c != other.c)
			{
				return (c >= other.c) ? 1 : (-1);
			}
			return 0;
		}

		public bool Equals(Index3 other)
		{
			return a == other.a && b == other.b && c == other.c;
		}

		public override string ToString()
		{
			return $"[{a},{b},{c}]";
		}
	}
}
