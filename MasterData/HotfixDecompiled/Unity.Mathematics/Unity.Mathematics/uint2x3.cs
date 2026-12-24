namespace Unity.Mathematics
{
	[Serializable]
	[Il2CppEagerStaticClassConstruction]
	public struct uint2x3 : IEquatable<uint2x3>, IFormattable
	{
		public uint2 c0;

		public uint2 c1;

		public uint2 c2;

		public static readonly uint2x3 zero;

		public unsafe ref uint2 this[int index]
		{
			get
			{
				fixed (uint2x3* ptr = &this)
				{
					return ref *(uint2*)((byte*)ptr + (nint)index * (nint)sizeof(uint2));
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public uint2x3(uint2 c0, uint2 c1, uint2 c2)
		{
			this.c0 = c0;
			this.c1 = c1;
			this.c2 = c2;
		}

		[MethodImpl((MethodImplOptions)256)]
		public uint2x3(uint m00, uint m01, uint m02, uint m10, uint m11, uint m12)
		{
			c0 = new uint2(m00, m10);
			c1 = new uint2(m01, m11);
			c2 = new uint2(m02, m12);
		}

		[MethodImpl((MethodImplOptions)256)]
		public uint2x3(uint v)
		{
			c0 = v;
			c1 = v;
			c2 = v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public uint2x3(bool v)
		{
			c0 = math.select(new uint2(0u), new uint2(1u), v);
			c1 = math.select(new uint2(0u), new uint2(1u), v);
			c2 = math.select(new uint2(0u), new uint2(1u), v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public uint2x3(bool2x3 v)
		{
			c0 = math.select(new uint2(0u), new uint2(1u), v.c0);
			c1 = math.select(new uint2(0u), new uint2(1u), v.c1);
			c2 = math.select(new uint2(0u), new uint2(1u), v.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public uint2x3(int v)
		{
			c0 = (uint2)v;
			c1 = (uint2)v;
			c2 = (uint2)v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public uint2x3(int2x3 v)
		{
			c0 = (uint2)v.c0;
			c1 = (uint2)v.c1;
			c2 = (uint2)v.c2;
		}

		[MethodImpl((MethodImplOptions)256)]
		public uint2x3(float v)
		{
			c0 = (uint2)v;
			c1 = (uint2)v;
			c2 = (uint2)v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public uint2x3(float2x3 v)
		{
			c0 = (uint2)v.c0;
			c1 = (uint2)v.c1;
			c2 = (uint2)v.c2;
		}

		[MethodImpl((MethodImplOptions)256)]
		public uint2x3(double v)
		{
			c0 = (uint2)v;
			c1 = (uint2)v;
			c2 = (uint2)v;
		}

		[MethodImpl((MethodImplOptions)256)]
		public uint2x3(double2x3 v)
		{
			c0 = (uint2)v.c0;
			c1 = (uint2)v.c1;
			c2 = (uint2)v.c2;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static implicit operator uint2x3(uint v)
		{
			return new uint2x3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator uint2x3(bool v)
		{
			return new uint2x3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator uint2x3(bool2x3 v)
		{
			return new uint2x3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator uint2x3(int v)
		{
			return new uint2x3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator uint2x3(int2x3 v)
		{
			return new uint2x3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator uint2x3(float v)
		{
			return new uint2x3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator uint2x3(float2x3 v)
		{
			return new uint2x3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator uint2x3(double v)
		{
			return new uint2x3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static explicit operator uint2x3(double2x3 v)
		{
			return new uint2x3(v);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator *(uint2x3 lhs, uint2x3 rhs)
		{
			return new uint2x3(lhs.c0 * rhs.c0, lhs.c1 * rhs.c1, lhs.c2 * rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator *(uint2x3 lhs, uint rhs)
		{
			return new uint2x3(lhs.c0 * rhs, lhs.c1 * rhs, lhs.c2 * rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator *(uint lhs, uint2x3 rhs)
		{
			return new uint2x3(lhs * rhs.c0, lhs * rhs.c1, lhs * rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator +(uint2x3 lhs, uint2x3 rhs)
		{
			return new uint2x3(lhs.c0 + rhs.c0, lhs.c1 + rhs.c1, lhs.c2 + rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator +(uint2x3 lhs, uint rhs)
		{
			return new uint2x3(lhs.c0 + rhs, lhs.c1 + rhs, lhs.c2 + rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator +(uint lhs, uint2x3 rhs)
		{
			return new uint2x3(lhs + rhs.c0, lhs + rhs.c1, lhs + rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator -(uint2x3 lhs, uint2x3 rhs)
		{
			return new uint2x3(lhs.c0 - rhs.c0, lhs.c1 - rhs.c1, lhs.c2 - rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator -(uint2x3 lhs, uint rhs)
		{
			return new uint2x3(lhs.c0 - rhs, lhs.c1 - rhs, lhs.c2 - rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator -(uint lhs, uint2x3 rhs)
		{
			return new uint2x3(lhs - rhs.c0, lhs - rhs.c1, lhs - rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator /(uint2x3 lhs, uint2x3 rhs)
		{
			return new uint2x3(lhs.c0 / rhs.c0, lhs.c1 / rhs.c1, lhs.c2 / rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator /(uint2x3 lhs, uint rhs)
		{
			return new uint2x3(lhs.c0 / rhs, lhs.c1 / rhs, lhs.c2 / rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator /(uint lhs, uint2x3 rhs)
		{
			return new uint2x3(lhs / rhs.c0, lhs / rhs.c1, lhs / rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator %(uint2x3 lhs, uint2x3 rhs)
		{
			return new uint2x3(lhs.c0 % rhs.c0, lhs.c1 % rhs.c1, lhs.c2 % rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator %(uint2x3 lhs, uint rhs)
		{
			return new uint2x3(lhs.c0 % rhs, lhs.c1 % rhs, lhs.c2 % rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator %(uint lhs, uint2x3 rhs)
		{
			return new uint2x3(lhs % rhs.c0, lhs % rhs.c1, lhs % rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator ++(uint2x3 val)
		{
			return new uint2x3(++val.c0, ++val.c1, ++val.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator --(uint2x3 val)
		{
			return new uint2x3(--val.c0, --val.c1, --val.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator <(uint2x3 lhs, uint2x3 rhs)
		{
			return new bool2x3(lhs.c0 < rhs.c0, lhs.c1 < rhs.c1, lhs.c2 < rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator <(uint2x3 lhs, uint rhs)
		{
			return new bool2x3(lhs.c0 < rhs, lhs.c1 < rhs, lhs.c2 < rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator <(uint lhs, uint2x3 rhs)
		{
			return new bool2x3(lhs < rhs.c0, lhs < rhs.c1, lhs < rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator <=(uint2x3 lhs, uint2x3 rhs)
		{
			return new bool2x3(lhs.c0 <= rhs.c0, lhs.c1 <= rhs.c1, lhs.c2 <= rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator <=(uint2x3 lhs, uint rhs)
		{
			return new bool2x3(lhs.c0 <= rhs, lhs.c1 <= rhs, lhs.c2 <= rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator <=(uint lhs, uint2x3 rhs)
		{
			return new bool2x3(lhs <= rhs.c0, lhs <= rhs.c1, lhs <= rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator >(uint2x3 lhs, uint2x3 rhs)
		{
			return new bool2x3(lhs.c0 > rhs.c0, lhs.c1 > rhs.c1, lhs.c2 > rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator >(uint2x3 lhs, uint rhs)
		{
			return new bool2x3(lhs.c0 > rhs, lhs.c1 > rhs, lhs.c2 > rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator >(uint lhs, uint2x3 rhs)
		{
			return new bool2x3(lhs > rhs.c0, lhs > rhs.c1, lhs > rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator >=(uint2x3 lhs, uint2x3 rhs)
		{
			return new bool2x3(lhs.c0 >= rhs.c0, lhs.c1 >= rhs.c1, lhs.c2 >= rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator >=(uint2x3 lhs, uint rhs)
		{
			return new bool2x3(lhs.c0 >= rhs, lhs.c1 >= rhs, lhs.c2 >= rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator >=(uint lhs, uint2x3 rhs)
		{
			return new bool2x3(lhs >= rhs.c0, lhs >= rhs.c1, lhs >= rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator -(uint2x3 val)
		{
			return new uint2x3(-val.c0, -val.c1, -val.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator +(uint2x3 val)
		{
			return new uint2x3(+val.c0, +val.c1, +val.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator <<(uint2x3 x, int n)
		{
			return new uint2x3(x.c0 << n, x.c1 << n, x.c2 << n);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator >>(uint2x3 x, int n)
		{
			return new uint2x3(x.c0 >> n, x.c1 >> n, x.c2 >> n);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator ==(uint2x3 lhs, uint2x3 rhs)
		{
			return new bool2x3(lhs.c0 == rhs.c0, lhs.c1 == rhs.c1, lhs.c2 == rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator ==(uint2x3 lhs, uint rhs)
		{
			return new bool2x3(lhs.c0 == rhs, lhs.c1 == rhs, lhs.c2 == rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator ==(uint lhs, uint2x3 rhs)
		{
			return new bool2x3(lhs == rhs.c0, lhs == rhs.c1, lhs == rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator !=(uint2x3 lhs, uint2x3 rhs)
		{
			return new bool2x3(lhs.c0 != rhs.c0, lhs.c1 != rhs.c1, lhs.c2 != rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator !=(uint2x3 lhs, uint rhs)
		{
			return new bool2x3(lhs.c0 != rhs, lhs.c1 != rhs, lhs.c2 != rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool2x3 operator !=(uint lhs, uint2x3 rhs)
		{
			return new bool2x3(lhs != rhs.c0, lhs != rhs.c1, lhs != rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator ~(uint2x3 val)
		{
			return new uint2x3(~val.c0, ~val.c1, ~val.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator &(uint2x3 lhs, uint2x3 rhs)
		{
			return new uint2x3(lhs.c0 & rhs.c0, lhs.c1 & rhs.c1, lhs.c2 & rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator &(uint2x3 lhs, uint rhs)
		{
			return new uint2x3(lhs.c0 & rhs, lhs.c1 & rhs, lhs.c2 & rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator &(uint lhs, uint2x3 rhs)
		{
			return new uint2x3(lhs & rhs.c0, lhs & rhs.c1, lhs & rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator |(uint2x3 lhs, uint2x3 rhs)
		{
			return new uint2x3(lhs.c0 | rhs.c0, lhs.c1 | rhs.c1, lhs.c2 | rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator |(uint2x3 lhs, uint rhs)
		{
			return new uint2x3(lhs.c0 | rhs, lhs.c1 | rhs, lhs.c2 | rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator |(uint lhs, uint2x3 rhs)
		{
			return new uint2x3(lhs | rhs.c0, lhs | rhs.c1, lhs | rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator ^(uint2x3 lhs, uint2x3 rhs)
		{
			return new uint2x3(lhs.c0 ^ rhs.c0, lhs.c1 ^ rhs.c1, lhs.c2 ^ rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator ^(uint2x3 lhs, uint rhs)
		{
			return new uint2x3(lhs.c0 ^ rhs, lhs.c1 ^ rhs, lhs.c2 ^ rhs);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static uint2x3 operator ^(uint lhs, uint2x3 rhs)
		{
			return new uint2x3(lhs ^ rhs.c0, lhs ^ rhs.c1, lhs ^ rhs.c2);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Equals(uint2x3 rhs)
		{
			if (c0.Equals(rhs.c0) && c1.Equals(rhs.c1))
			{
				return c2.Equals(rhs.c2);
			}
			return false;
		}

		public override bool Equals(object o)
		{
			if (o is uint2x3 rhs)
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
			return $"uint2x3({c0.x}, {c1.x}, {c2.x},  {c0.y}, {c1.y}, {c2.y})";
		}

		[MethodImpl((MethodImplOptions)256)]
		public string ToString(string format, IFormatProvider formatProvider)
		{
			return $"uint2x3({c0.x.ToString(format, formatProvider)}, {c1.x.ToString(format, formatProvider)}, {c2.x.ToString(format, formatProvider)},  {c0.y.ToString(format, formatProvider)}, {c1.y.ToString(format, formatProvider)}, {c2.y.ToString(format, formatProvider)})";
		}
	}
}
