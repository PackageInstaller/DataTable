namespace UnityEngine.Rendering
{
	[Serializable]
	[Obsolete("BatchRendererGroupGlobals and associated cbuffer are now set automatically by Unity. Setting it manually is no longer necessary or supported.")]
	public struct BatchRendererGroupGlobals : IEquatable<BatchRendererGroupGlobals>
	{
		public const string kGlobalsPropertyName = "unity_DOTSInstanceGlobalValues";

		public static readonly int kGlobalsPropertyId = Shader.PropertyToID("unity_DOTSInstanceGlobalValues");

		public Vector4 ProbesOcclusion;

		public Vector4 SpecCube0_HDR;

		public Vector4 SpecCube1_HDR;

		public SHCoefficients SHCoefficients;

		public static BatchRendererGroupGlobals Default
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1412))
				{
					return WrappersManagerImpl.GetPatch(1412).__Gen_Wrap_482();
				}
				BatchRendererGroupGlobals result = default;
				result.ProbesOcclusion = Vector4.one;
				result.SpecCube0_HDR = ReflectionProbe.defaultTextureHDRDecodeValues;
				result.SpecCube1_HDR = result.SpecCube0_HDR;
				result.SHCoefficients = new SHCoefficients(RenderSettings.ambientProbe);
				return result;
			}
		}

		[IDTag(0)]
		public bool Equals(BatchRendererGroupGlobals other)
		{
			if (WrappersManagerImpl.IsPatched(1413))
			{
				return WrappersManagerImpl.GetPatch(1413).__Gen_Wrap_483(ref this, other);
			}
			if (ProbesOcclusion.Equals(other.ProbesOcclusion) && SpecCube0_HDR.Equals(other.SpecCube0_HDR) && SpecCube1_HDR.Equals(other.SpecCube1_HDR))
			{
				return SHCoefficients.Equals(other.SHCoefficients);
			}
			return false;
		}

		[IDTag(1)]
		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(1414))
			{
				return WrappersManagerImpl.GetPatch(1414).__Gen_Wrap_484(ref this, obj);
			}
			if (obj is BatchRendererGroupGlobals other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1415))
			{
				return WrappersManagerImpl.GetPatch(1415).__Gen_Wrap_485(ref this);
			}
			return HashCode.Combine(ProbesOcclusion, SpecCube0_HDR, SpecCube1_HDR, SHCoefficients);
		}

		public static bool operator ==(BatchRendererGroupGlobals left, BatchRendererGroupGlobals right)
		{
			if (WrappersManagerImpl.IsPatched(1416))
			{
				return WrappersManagerImpl.GetPatch(1416).__Gen_Wrap_486(left, right);
			}
			return left.Equals(right);
		}

		public static bool operator !=(BatchRendererGroupGlobals left, BatchRendererGroupGlobals right)
		{
			if (WrappersManagerImpl.IsPatched(1417))
			{
				return WrappersManagerImpl.GetPatch(1417).__Gen_Wrap_486(left, right);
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
