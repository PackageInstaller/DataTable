namespace UnityEngine.Rendering
{
	[Serializable]
	public struct SphericalHarmonicsL1
	{
		public Vector4 shAr;

		public Vector4 shAg;

		public Vector4 shAb;

		public static readonly SphericalHarmonicsL1 zero = new SphericalHarmonicsL1
		{
			shAr = Vector4.zero,
			shAg = Vector4.zero,
			shAb = Vector4.zero
		};

		public static SphericalHarmonicsL1 operator +(SphericalHarmonicsL1 lhs, SphericalHarmonicsL1 rhs)
		{
			if (WrappersManagerImpl.IsPatched(1168))
			{
				return WrappersManagerImpl.GetPatch(1168).__Gen_Wrap_372(lhs, rhs);
			}
			return new SphericalHarmonicsL1
			{
				shAr = lhs.shAr + rhs.shAr,
				shAg = lhs.shAg + rhs.shAg,
				shAb = lhs.shAb + rhs.shAb
			};
		}

		public static SphericalHarmonicsL1 operator -(SphericalHarmonicsL1 lhs, SphericalHarmonicsL1 rhs)
		{
			if (WrappersManagerImpl.IsPatched(1169))
			{
				return WrappersManagerImpl.GetPatch(1169).__Gen_Wrap_372(lhs, rhs);
			}
			return new SphericalHarmonicsL1
			{
				shAr = lhs.shAr - rhs.shAr,
				shAg = lhs.shAg - rhs.shAg,
				shAb = lhs.shAb - rhs.shAb
			};
		}

		public static SphericalHarmonicsL1 operator *(SphericalHarmonicsL1 lhs, float rhs)
		{
			if (WrappersManagerImpl.IsPatched(1170))
			{
				return WrappersManagerImpl.GetPatch(1170).__Gen_Wrap_373(lhs, rhs);
			}
			return new SphericalHarmonicsL1
			{
				shAr = lhs.shAr * rhs,
				shAg = lhs.shAg * rhs,
				shAb = lhs.shAb * rhs
			};
		}

		public static SphericalHarmonicsL1 operator /(SphericalHarmonicsL1 lhs, float rhs)
		{
			if (WrappersManagerImpl.IsPatched(1171))
			{
				return WrappersManagerImpl.GetPatch(1171).__Gen_Wrap_373(lhs, rhs);
			}
			return new SphericalHarmonicsL1
			{
				shAr = lhs.shAr / rhs,
				shAg = lhs.shAg / rhs,
				shAb = lhs.shAb / rhs
			};
		}

		public static bool operator ==(SphericalHarmonicsL1 lhs, SphericalHarmonicsL1 rhs)
		{
			if (WrappersManagerImpl.IsPatched(1172))
			{
				return WrappersManagerImpl.GetPatch(1172).__Gen_Wrap_374(lhs, rhs);
			}
			if (lhs.shAr == rhs.shAr && lhs.shAg == rhs.shAg)
			{
				return lhs.shAb == rhs.shAb;
			}
			return false;
		}

		public static bool operator !=(SphericalHarmonicsL1 lhs, SphericalHarmonicsL1 rhs)
		{
			if (WrappersManagerImpl.IsPatched(1173))
			{
				return WrappersManagerImpl.GetPatch(1173).__Gen_Wrap_374(lhs, rhs);
			}
			return !(lhs == rhs);
		}

		public override bool Equals(object other)
		{
			if (WrappersManagerImpl.IsPatched(1174))
			{
				return WrappersManagerImpl.GetPatch(1174).__Gen_Wrap_375(ref this, other);
			}
			if (!(other is SphericalHarmonicsL1))
			{
				return false;
			}
			return this == (SphericalHarmonicsL1)other;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1175))
			{
				return WrappersManagerImpl.GetPatch(1175).__Gen_Wrap_376(ref this);
			}
			return ((391 + shAr.GetHashCode()) * 23 + shAg.GetHashCode()) * 23 + shAb.GetHashCode();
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
