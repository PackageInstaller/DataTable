namespace Unity.Mathematics
{
	[Serializable]
	[Il2CppEagerStaticClassConstruction]
	public struct int3x2 : IEquatable<int3x2>, IFormattable
	{
		public int3 c0;

		public int3 c1;

		public static readonly int3x2 zero;

		public unsafe ref int3 this[int index]
		{
			get
			{
				fixed (int3x2* ptr = &this)
				{
					return ref *(int3*)((byte*)ptr + (nint)index * (nint)sizeof(int3));
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public int3x2(int3 c0, int3 c1)
		{
			this.c0 = c0;
			this.c1 = c1;
		}

		[MethodImpl((MethodImplOptions)256)]
		public int3x2(int m00, int m01, int m10, int m11, int m20, int m21)
		{
			c0 = new int3(m00, m10, m20);
			c1 = new int3(m01, m11, m21);
		}

		[MethodImpl((MethodImplOptions)256)]
		public int3x2(int v)
		{
			c0 = v;
			c1 = v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public int3x2(bool v)
		{
			c0 = math.select(new int3(0), new int3(1), v);
			c1 = math.select(new int3(0), new int3(1), v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public int3x2(bool3x2 v)
		{
			c0 = math.select(new int3(0), new int3(1), v.c0);
			c1 = math.select(new int3(0), new int3(1), v.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public int3x2(uint v)
		{
			c0 = (int3)v;
			c1 = (int3)v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public int3x2(uint3x2 v)
		{
			c0 = (int3)v.c0;
			c1 = (int3)v.c1;
		}

		[MethodImpl((MethodImplOptions)256)]
		public int3x2(float v)
		{
			c0 = (int3)v;
			c1 = (int3)v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public int3x2(float3x2 v)
		{
			c0 = (int3)v.c0;
			c1 = (int3)v.c1;
		}

		[MethodImpl((MethodImplOptions)256)]
		public int3x2(double v)
		{
			c0 = (int3)v;
			c1 = (int3)v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public int3x2(double3x2 v)
		{
			c0 = (int3)v.c0;
			c1 = (int3)v.c1;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static implicit operator int3x2(int v)
		{
			return new int3x2(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator int3x2(bool v)
		{
			return new int3x2(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator int3x2(bool3x2 v)
		{
			return new int3x2(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator int3x2(uint v)
		{
			return new int3x2(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator int3x2(uint3x2 v)
		{
			return new int3x2(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator int3x2(float v)
		{
			return new int3x2(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator int3x2(float3x2 v)
		{
			return new int3x2(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator int3x2(double v)
		{
			return new int3x2(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator int3x2(double3x2 v)
		{
			return new int3x2(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator *(int3x2 lhs, int3x2 rhs)
		{
			return new int3x2(lhs.c0 * rhs.c0, lhs.c1 * rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator *(int3x2 lhs, int rhs)
		{
			return new int3x2(lhs.c0 * rhs, lhs.c1 * rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator *(int lhs, int3x2 rhs)
		{
			return new int3x2(lhs * rhs.c0, lhs * rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator +(int3x2 lhs, int3x2 rhs)
		{
			return new int3x2(lhs.c0 + rhs.c0, lhs.c1 + rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator +(int3x2 lhs, int rhs)
		{
			return new int3x2(lhs.c0 + rhs, lhs.c1 + rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator +(int lhs, int3x2 rhs)
		{
			return new int3x2(lhs + rhs.c0, lhs + rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator -(int3x2 lhs, int3x2 rhs)
		{
			return new int3x2(lhs.c0 - rhs.c0, lhs.c1 - rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator -(int3x2 lhs, int rhs)
		{
			return new int3x2(lhs.c0 - rhs, lhs.c1 - rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator -(int lhs, int3x2 rhs)
		{
			return new int3x2(lhs - rhs.c0, lhs - rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator /(int3x2 lhs, int3x2 rhs)
		{
			return new int3x2(lhs.c0 / rhs.c0, lhs.c1 / rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator /(int3x2 lhs, int rhs)
		{
			return new int3x2(lhs.c0 / rhs, lhs.c1 / rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator /(int lhs, int3x2 rhs)
		{
			return new int3x2(lhs / rhs.c0, lhs / rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator %(int3x2 lhs, int3x2 rhs)
		{
			return new int3x2(lhs.c0 % rhs.c0, lhs.c1 % rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator %(int3x2 lhs, int rhs)
		{
			return new int3x2(lhs.c0 % rhs, lhs.c1 % rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator %(int lhs, int3x2 rhs)
		{
			return new int3x2(lhs % rhs.c0, lhs % rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator ++(int3x2 val)
		{
			return new int3x2(++val.c0, ++val.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator --(int3x2 val)
		{
			return new int3x2(--val.c0, --val.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator <(int3x2 lhs, int3x2 rhs)
		{
			return new bool3x2(lhs.c0 < rhs.c0, lhs.c1 < rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator <(int3x2 lhs, int rhs)
		{
			return new bool3x2(lhs.c0 < rhs, lhs.c1 < rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator <(int lhs, int3x2 rhs)
		{
			return new bool3x2(lhs < rhs.c0, lhs < rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator <=(int3x2 lhs, int3x2 rhs)
		{
			return new bool3x2(lhs.c0 <= rhs.c0, lhs.c1 <= rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator <=(int3x2 lhs, int rhs)
		{
			return new bool3x2(lhs.c0 <= rhs, lhs.c1 <= rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator <=(int lhs, int3x2 rhs)
		{
			return new bool3x2(lhs <= rhs.c0, lhs <= rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator >(int3x2 lhs, int3x2 rhs)
		{
			return new bool3x2(lhs.c0 > rhs.c0, lhs.c1 > rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator >(int3x2 lhs, int rhs)
		{
			return new bool3x2(lhs.c0 > rhs, lhs.c1 > rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator >(int lhs, int3x2 rhs)
		{
			return new bool3x2(lhs > rhs.c0, lhs > rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator >=(int3x2 lhs, int3x2 rhs)
		{
			return new bool3x2(lhs.c0 >= rhs.c0, lhs.c1 >= rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator >=(int3x2 lhs, int rhs)
		{
			return new bool3x2(lhs.c0 >= rhs, lhs.c1 >= rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator >=(int lhs, int3x2 rhs)
		{
			return new bool3x2(lhs >= rhs.c0, lhs >= rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator -(int3x2 val)
		{
			return new int3x2(-val.c0, -val.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator +(int3x2 val)
		{
			return new int3x2(+val.c0, +val.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator <<(int3x2 x, int n)
		{
			return new int3x2(x.c0 << n, x.c1 << n);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator >>(int3x2 x, int n)
		{
			return new int3x2(x.c0 >> n, x.c1 >> n);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator ==(int3x2 lhs, int3x2 rhs)
		{
			return new bool3x2(lhs.c0 == rhs.c0, lhs.c1 == rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator ==(int3x2 lhs, int rhs)
		{
			return new bool3x2(lhs.c0 == rhs, lhs.c1 == rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator ==(int lhs, int3x2 rhs)
		{
			return new bool3x2(lhs == rhs.c0, lhs == rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator !=(int3x2 lhs, int3x2 rhs)
		{
			return new bool3x2(lhs.c0 != rhs.c0, lhs.c1 != rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator !=(int3x2 lhs, int rhs)
		{
			return new bool3x2(lhs.c0 != rhs, lhs.c1 != rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool3x2 operator !=(int lhs, int3x2 rhs)
		{
			return new bool3x2(lhs != rhs.c0, lhs != rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator ~(int3x2 val)
		{
			return new int3x2(~val.c0, ~val.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator &(int3x2 lhs, int3x2 rhs)
		{
			return new int3x2(lhs.c0 & rhs.c0, lhs.c1 & rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator &(int3x2 lhs, int rhs)
		{
			return new int3x2(lhs.c0 & rhs, lhs.c1 & rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator &(int lhs, int3x2 rhs)
		{
			return new int3x2(lhs & rhs.c0, lhs & rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator |(int3x2 lhs, int3x2 rhs)
		{
			return new int3x2(lhs.c0 | rhs.c0, lhs.c1 | rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator |(int3x2 lhs, int rhs)
		{
			return new int3x2(lhs.c0 | rhs, lhs.c1 | rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator |(int lhs, int3x2 rhs)
		{
			return new int3x2(lhs | rhs.c0, lhs | rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator ^(int3x2 lhs, int3x2 rhs)
		{
			return new int3x2(lhs.c0 ^ rhs.c0, lhs.c1 ^ rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator ^(int3x2 lhs, int rhs)
		{
			return new int3x2(lhs.c0 ^ rhs, lhs.c1 ^ rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int3x2 operator ^(int lhs, int3x2 rhs)
		{
			return new int3x2(lhs ^ rhs.c0, lhs ^ rhs.c1);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Equals(int3x2 rhs)
		{
			if (c0.Equals(rhs.c0))
			{
				return c1.Equals(rhs.c1);
			}
			return false;
		}

		public override bool Equals(object o)
		{
			if (o is int3x2 rhs)
			{
				return Equals(rhs);
			}
			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public override int GetHashCode()
		{
			return (int)math.hash(this);
		}

		[MethodImpl((MethodImplOptions)256)]
		public override string ToString()
		{
			return $"int3x2({c0.x}, {c1.x},  {c0.y}, {c1.y},  {c0.z}, {c1.z})";
		}

		[MethodImpl((MethodImplOptions)256)]
		public string ToString(string format, IFormatProvider formatProvider)
		{
			return $"int3x2({c0.x.ToString(format, formatProvider)}, {c1.x.ToString(format, formatProvider)},  {c0.y.ToString(format, formatProvider)}, {c1.y.ToString(format, formatProvider)},  {c0.z.ToString(format, formatProvider)}, {c1.z.ToString(format, formatProvider)})";
		}
	}
}
