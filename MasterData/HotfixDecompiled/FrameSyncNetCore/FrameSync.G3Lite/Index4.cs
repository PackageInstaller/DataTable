namespace FrameSync.G3Lite
{
	public struct Index4
	{
		public int a;

		public int b;

		public int c;

		public int d;

		public static readonly Index4 Zero = new Index4(0, 0, 0, 0);

		public static readonly Index4 One = new Index4(1, 1, 1, 1);

		public static readonly Index4 Max = new Index4(int.MaxValue, int.MaxValue, int.MaxValue, int.MaxValue);

		public int this[int key]
		{
			get
			{
				return key switch
				{
					2 => c, 
					1 => b, 
					0 => a, 
					_ => d, 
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
				case 2:
					c = value;
					break;
				default:
					d = value;
					break;
				}
			}
		}

		public int[] array => new int[4] { a, b, c, d };

		public int LengthSquared => a * a + b * b + c * c + d * d;

		public int Length => (int)Math.Sqrt(LengthSquared);

		public Index4(int z)
		{
			a = (b = (c = (d = z)));
		}

		public Index4(int aa, int bb, int cc, int dd)
		{
			a = aa;
			b = bb;
			c = cc;
			d = dd;
		}

		public Index4(int[] i2)
		{
			a = i2[0];
			b = i2[1];
			c = i2[2];
			d = i2[3];
		}

		public Index4(Index4 copy)
		{
			a = copy.a;
			b = copy.b;
			c = copy.b;
			d = copy.d;
		}

		public void Set(Index4 o)
		{
			a = o[0];
			b = o[1];
			c = o[2];
			d = o[3];
		}

		public void Set(int aa, int bb, int cc, int dd)
		{
			a = aa;
			b = bb;
			c = cc;
			d = dd;
		}

		public bool Contains(int val)
		{
			return a == val || b == val || c == val || d == val;
		}

		public void Sort()
		{
			if (d < c)
			{
				int num = d;
				d = c;
				c = num;
			}
			if (c < b)
			{
				int num = c;
				c = b;
				b = num;
			}
			if (b < a)
			{
				int num = b;
				b = a;
				a = num;
			}
			if (b > c)
			{
				int num = c;
				c = b;
				b = num;
			}
			if (c > d)
			{
				int num = d;
				d = c;
				c = num;
			}
			if (b > c)
			{
				int num = c;
				c = b;
				b = num;
			}
		}

		public static Index4 operator -(Index4 v)
		{
			return new Index4(-v.a, -v.b, -v.c, -v.d);
		}

		public static Index4 operator *(int f, Index4 v)
		{
			return new Index4(f * v.a, f * v.b, f * v.c, f * v.d);
		}

		public static Index4 operator *(Index4 v, int f)
		{
			return new Index4(f * v.a, f * v.b, f * v.c, f * v.d);
		}

		public static Index4 operator /(Index4 v, int f)
		{
			return new Index4(v.a / f, v.b / f, v.c / f, v.d / f);
		}

		public static Index4 operator *(Index4 a, Index4 b)
		{
			return new Index4(a.a * b.a, a.b * b.b, a.c * b.c, a.d * b.d);
		}

		public static Index4 operator /(Index4 a, Index4 b)
		{
			return new Index4(a.a / b.a, a.b / b.b, a.c / b.c, a.d / b.d);
		}

		public static Index4 operator +(Index4 v0, Index4 v1)
		{
			return new Index4(v0.a + v1.a, v0.b + v1.b, v0.c + v1.c, v0.d + v1.d);
		}

		public static Index4 operator +(Index4 v0, int f)
		{
			return new Index4(v0.a + f, v0.b + f, v0.c + f, v0.d + f);
		}

		public static Index4 operator -(Index4 v0, Index4 v1)
		{
			return new Index4(v0.a - v1.a, v0.b - v1.b, v0.c - v1.c, v0.d - v1.d);
		}

		public static Index4 operator -(Index4 v0, int f)
		{
			return new Index4(v0.a - f, v0.b - f, v0.c - f, v0.d - f);
		}

		public static bool operator ==(Index4 a, Index4 b)
		{
			return a.a == b.a && a.b == b.b && a.c == b.c && a.d == b.d;
		}

		public static bool operator !=(Index4 a, Index4 b)
		{
			return a.a != b.a || a.b != b.b || a.c != b.c || a.d != b.d;
		}

		public override bool Equals(object obj)
		{
			return this == (Index4)obj;
		}

		public override int GetHashCode()
		{
			int num = -2128831035;
			num = (num * 16777619) ^ a.GetHashCode();
			num = (num * 16777619) ^ b.GetHashCode();
			num = (num * 16777619) ^ c.GetHashCode();
			return (num * 16777619) ^ d.GetHashCode();
		}

		public int CompareTo(Index4 other)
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
			if (d != other.d)
			{
				return (d >= other.d) ? 1 : (-1);
			}
			return 0;
		}

		public bool Equals(Index4 other)
		{
			return a == other.a && b == other.b && c == other.c && d == other.d;
		}

		public override string ToString()
		{
			return $"[{a},{b},{c},{d}]";
		}
	}
}
