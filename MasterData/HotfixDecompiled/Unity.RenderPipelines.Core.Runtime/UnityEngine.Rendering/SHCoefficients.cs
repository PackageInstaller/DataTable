namespace UnityEngine.Rendering
{
	[Serializable]
	public struct SHCoefficients(SphericalHarmonicsL2 sh) : IEquatable<SHCoefficients>
	{
		public Vector4 SHAr = GetSHA(sh, 0);

		public Vector4 SHAg = GetSHA(sh, 1);

		public Vector4 SHAb = GetSHA(sh, 2);

		public Vector4 SHBr = GetSHB(sh, 0);

		public Vector4 SHBg = GetSHB(sh, 1);

		public Vector4 SHBb = GetSHB(sh, 2);

		public Vector4 SHC = GetSHC(sh);

		public Vector4 ProbesOcclusion = Vector4.one;

		public SHCoefficients(SphericalHarmonicsL2 sh, Vector4 probesOcclusion)
			: this(sh)
		{
			ProbesOcclusion = probesOcclusion;
		}

		private static Vector4 GetSHA(SphericalHarmonicsL2 sh, int i)
		{
			if (WrappersManagerImpl.IsPatched(1404))
			{
				return WrappersManagerImpl.GetPatch(1404).__Gen_Wrap_476(sh, i);
			}
			return new Vector4(sh[i, 3], sh[i, 1], sh[i, 2], sh[i, 0] - sh[i, 6]);
		}

		private static Vector4 GetSHB(SphericalHarmonicsL2 sh, int i)
		{
			if (WrappersManagerImpl.IsPatched(1405))
			{
				return WrappersManagerImpl.GetPatch(1405).__Gen_Wrap_476(sh, i);
			}
			return new Vector4(sh[i, 4], sh[i, 5], sh[i, 6] * 3f, sh[i, 7]);
		}

		private static Vector4 GetSHC(SphericalHarmonicsL2 sh)
		{
			if (WrappersManagerImpl.IsPatched(1406))
			{
				return WrappersManagerImpl.GetPatch(1406).__Gen_Wrap_477(sh);
			}
			return new Vector4(sh[0, 8], sh[1, 8], sh[2, 8], 1f);
		}

		[IDTag(0)]
		public bool Equals(SHCoefficients other)
		{
			if (WrappersManagerImpl.IsPatched(1407))
			{
				return WrappersManagerImpl.GetPatch(1407).__Gen_Wrap_478(ref this, other);
			}
			if (SHAr.Equals(other.SHAr) && SHAg.Equals(other.SHAg) && SHAb.Equals(other.SHAb) && SHBr.Equals(other.SHBr) && SHBg.Equals(other.SHBg) && SHBb.Equals(other.SHBb) && SHC.Equals(other.SHC))
			{
				return ProbesOcclusion.Equals(other.ProbesOcclusion);
			}
			return false;
		}

		[IDTag(1)]
		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(1408))
			{
				return WrappersManagerImpl.GetPatch(1408).__Gen_Wrap_479(ref this, obj);
			}
			if (obj is SHCoefficients other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1409))
			{
				return WrappersManagerImpl.GetPatch(1409).__Gen_Wrap_480(ref this);
			}
			return HashCode.Combine(SHAr, SHAg, SHAb, SHBr, SHBg, SHBb, SHC, ProbesOcclusion);
		}

		public static bool operator ==(SHCoefficients left, SHCoefficients right)
		{
			if (WrappersManagerImpl.IsPatched(1410))
			{
				return WrappersManagerImpl.GetPatch(1410).__Gen_Wrap_481(left, right);
			}
			return left.Equals(right);
		}

		public static bool operator !=(SHCoefficients left, SHCoefficients right)
		{
			if (WrappersManagerImpl.IsPatched(1411))
			{
				return WrappersManagerImpl.GetPatch(1411).__Gen_Wrap_481(left, right);
			}
			return !left.Equals(right);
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
