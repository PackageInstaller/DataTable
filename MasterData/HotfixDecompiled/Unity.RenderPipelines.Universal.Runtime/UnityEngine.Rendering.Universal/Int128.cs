namespace UnityEngine.Rendering.Universal
{
	internal struct Int128
	{
		private long hi;

		private ulong lo;

		public Int128(long _lo)
		{
			lo = (ulong)_lo;
			if (_lo < 0)
			{
				hi = -1L;
			}
			else
			{
				hi = 0L;
			}
		}

		public Int128(long _hi, ulong _lo)
		{
			lo = _lo;
			hi = _hi;
		}

		public Int128(Int128 val)
		{
			hi = val.hi;
			lo = val.lo;
		}

		public bool IsNegative()
		{
			if (WrappersManagerImpl.IsPatched(284))
			{
				return WrappersManagerImpl.GetPatch(284).__Gen_Wrap_92(ref this);
			}
			return hi < 0;
		}

		public static bool operator ==(Int128 val1, Int128 val2)
		{
			if (WrappersManagerImpl.IsPatched(285))
			{
				return WrappersManagerImpl.GetPatch(285).__Gen_Wrap_93(val1, val2);
			}
			if ((object)val1 == (object)val2)
			{
				return true;
			}
			if ((object)val1 == null || (object)val2 == null)
			{
				return false;
			}
			if (val1.hi == val2.hi)
			{
				return val1.lo == val2.lo;
			}
			return false;
		}

		public static bool operator !=(Int128 val1, Int128 val2)
		{
			if (WrappersManagerImpl.IsPatched(286))
			{
				return WrappersManagerImpl.GetPatch(286).__Gen_Wrap_93(val1, val2);
			}
			return !(val1 == val2);
		}

		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(287))
			{
				return WrappersManagerImpl.GetPatch(287).__Gen_Wrap_94(ref this, obj);
			}
			if (obj == null || !(obj is Int128 int5))
			{
				return false;
			}
			if (int5.hi == hi)
			{
				return int5.lo == lo;
			}
			return false;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(288))
			{
				return WrappersManagerImpl.GetPatch(288).__Gen_Wrap_95(ref this);
			}
			return hi.GetHashCode() ^ lo.GetHashCode();
		}

		public static bool operator >(Int128 val1, Int128 val2)
		{
			if (WrappersManagerImpl.IsPatched(289))
			{
				return WrappersManagerImpl.GetPatch(289).__Gen_Wrap_93(val1, val2);
			}
			if (val1.hi != val2.hi)
			{
				return val1.hi > val2.hi;
			}
			return val1.lo > val2.lo;
		}

		public static bool operator <(Int128 val1, Int128 val2)
		{
			if (WrappersManagerImpl.IsPatched(290))
			{
				return WrappersManagerImpl.GetPatch(290).__Gen_Wrap_93(val1, val2);
			}
			if (val1.hi != val2.hi)
			{
				return val1.hi < val2.hi;
			}
			return val1.lo < val2.lo;
		}

		public static Int128 operator +(Int128 lhs, Int128 rhs)
		{
			if (WrappersManagerImpl.IsPatched(291))
			{
				return WrappersManagerImpl.GetPatch(291).__Gen_Wrap_96(lhs, rhs);
			}
			lhs.hi += rhs.hi;
			lhs.lo += rhs.lo;
			if (lhs.lo < rhs.lo)
			{
				lhs.hi++;
			}
			return lhs;
		}

		public static Int128 operator -(Int128 lhs, Int128 rhs)
		{
			if (WrappersManagerImpl.IsPatched(292))
			{
				return WrappersManagerImpl.GetPatch(292).__Gen_Wrap_96(lhs, rhs);
			}
			return lhs + -rhs;
		}

		public static Int128 operator -(Int128 val)
		{
			if (WrappersManagerImpl.IsPatched(293))
			{
				return WrappersManagerImpl.GetPatch(293).__Gen_Wrap_97(val);
			}
			if (val.lo == 0L)
			{
				return new Int128(-val.hi, 0uL);
			}
			return new Int128(~val.hi, ~val.lo + 1);
		}

		public static explicit operator double(Int128 val)
		{
			if (WrappersManagerImpl.IsPatched(294))
			{
				return WrappersManagerImpl.GetPatch(294).__Gen_Wrap_98(val);
			}
			if (val.hi < 0)
			{
				if (val.lo == 0L)
				{
					return (double)val.hi * 1.8446744073709552E+19;
				}
				return 0.0 - ((double)(~val.lo) + (double)(~val.hi) * 1.8446744073709552E+19);
			}
			return (double)val.lo + (double)val.hi * 1.8446744073709552E+19;
		}

		public static Int128 Int128Mul(long lhs, long rhs)
		{
			if (WrappersManagerImpl.IsPatched(295))
			{
				return WrappersManagerImpl.GetPatch(295).__Gen_Wrap_99(lhs, rhs);
			}
			bool flag = lhs < 0 != rhs < 0;
			if (lhs < 0)
			{
				lhs = -lhs;
			}
			if (rhs < 0)
			{
				rhs = -rhs;
			}
			long num = lhs >>> 32;
			ulong num2 = (ulong)(lhs & 0xFFFFFFFFu);
			ulong num3 = (ulong)rhs >> 32;
			ulong num4 = (ulong)(rhs & 0xFFFFFFFFu);
			ulong num5 = (ulong)num * num3;
			ulong num6 = num2 * num4;
			ulong num7 = (ulong)(num * (long)num4) + num2 * num3;
			long num8 = (long)(num5 + (num7 >> 32));
			ulong num9 = (num7 << 32) + num6;
			if (num9 < num6)
			{
				num8++;
			}
			Int128 int5 = new Int128(num8, num9);
			if (!flag)
			{
				return int5;
			}
			return -int5;
		}

		public bool <>iFixBaseProxy_Equals(object P0)
		{
			return base.Equals(P0);
		}

		public int <>iFixBaseProxy_GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
