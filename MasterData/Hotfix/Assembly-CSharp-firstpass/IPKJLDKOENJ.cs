using UnityEngine;

public static class IPKJLDKOENJ
{
	public static readonly int HNJODBCMPCP = Shader.PropertyToID("GLC_BakedLightArray");

	public static readonly int DCGDIADHLKJ = Shader.PropertyToID("GLC_LowFreqAlbedoArray");

	public static readonly int KHILHLNDFPC = Shader.PropertyToID("GLC_ShadowMaskArray");

	public static readonly int JAEBPMKPBML = Shader.PropertyToID("GLC_Origin");

	public static readonly int CBGOPJFCGIN = Shader.PropertyToID("GLC_WorldParams");

	public static readonly int JAPFGJKPLPL = Shader.PropertyToID("GLC_SamplingParams");

	public static readonly int ANAIAJAKAOJ = Shader.PropertyToID("GLC_StrengthParams");

	public static readonly int FNPBKHKNOMN = Shader.PropertyToID("GLC_FeatureParams");

	public static readonly int FJJCLGLKCBC = Shader.PropertyToID("GLC_EncodeParams");

	public static readonly int AOLMEFONCOG = Shader.PropertyToID("GLC_HeightParams");

	public static void NIJCKENBIHJ()
	{
		Shader.SetGlobalTexture(HNJODBCMPCP, null);
		Shader.SetGlobalTexture(DCGDIADHLKJ, null);
		Shader.SetGlobalTexture(KHILHLNDFPC, null);
		Shader.SetGlobalVector(JAEBPMKPBML, Vector4.zero);
		Shader.SetGlobalVector(CBGOPJFCGIN, Vector4.zero);
		Shader.SetGlobalVector(JAPFGJKPLPL, Vector4.zero);
		Shader.SetGlobalVector(ANAIAJAKAOJ, Vector4.zero);
		Shader.SetGlobalVector(FNPBKHKNOMN, Vector4.zero);
		Shader.SetGlobalVector(FJJCLGLKCBC, new Vector4(0f, 8f, 0f, 0f));
		Shader.SetGlobalVector(AOLMEFONCOG, new Vector4(-100000f, 100000f, 0f, 0f));
	}

	public static void KHHAIAPMDAF(GLC_Data DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null || !DMLAAAJAFLL.HasBakedLight)
		{
			NIJCKENBIHJ();
			return;
		}
		float x = 1f / Mathf.Max(0.001f, DMLAAAJAFLL.WorldRangeXZ.x);
		float y = 1f / Mathf.Max(0.001f, DMLAAAJAFLL.WorldRangeXZ.y);
		Shader.SetGlobalTexture(HNJODBCMPCP, DMLAAAJAFLL.GroundBakedLight);
		if (DMLAAAJAFLL.HasLowFreqAlbedo)
		{
			Shader.SetGlobalTexture(DCGDIADHLKJ, DMLAAAJAFLL.GroundLowFreqAlbedo);
		}
		if (DMLAAAJAFLL.HasShadowMask)
		{
			Shader.SetGlobalTexture(KHILHLNDFPC, DMLAAAJAFLL.GroundShadowMask);
		}
		float x2 = Mathf.Min(DMLAAAJAFLL.HeightMin, DMLAAAJAFLL.HeightMax);
		float y2 = Mathf.Max(DMLAAAJAFLL.HeightMin, DMLAAAJAFLL.HeightMax);
		Shader.SetGlobalVector(JAEBPMKPBML, new Vector4(DMLAAAJAFLL.WorldOrigin.x, DMLAAAJAFLL.WorldOrigin.z, 0f, 0f));
		Shader.SetGlobalVector(CBGOPJFCGIN, new Vector4(x, y, 0f, 0f));
		Shader.SetGlobalVector(JAPFGJKPLPL, new Vector4(DMLAAAJAFLL.ShadowBoost, DMLAAAJAFLL.ShadowBoostColorInfluence, Mathf.Clamp01(DMLAAAJAFLL.ShadowMaskStrength), 0f));
		Shader.SetGlobalVector(ANAIAJAKAOJ, new Vector4(Mathf.Max(0f, DMLAAAJAFLL.BakedLightStrength), Mathf.Clamp01(DMLAAAJAFLL.LowFreqAlbedoBlend), Mathf.Max(0f, DMLAAAJAFLL.ContactAOStrength), Mathf.Clamp01(DMLAAAJAFLL.BakedLightSaturation)));
		Shader.SetGlobalVector(FNPBKHKNOMN, new Vector4(DMLAAAJAFLL.HasBakedLight ? 1f : 0f, DMLAAAJAFLL.HasLowFreqAlbedo ? 1f : 0f, DMLAAAJAFLL.HasLowFreqAlbedo ? 1f : 0f, 1f));
		Shader.SetGlobalVector(FJJCLGLKCBC, new Vector4((DMLAAAJAFLL.BakedLightEncoding == JCINBJHHOMC.RGBM) ? 1f : 0f, Mathf.Max(1f, DMLAAAJAFLL.BakedLightRGBMRange), 1f, 0f));
		Shader.SetGlobalVector(AOLMEFONCOG, new Vector4(x2, y2, 0f, 0f));
	}
}
