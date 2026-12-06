using System;
using UnityEngine;

public static class BBENFPHBMDF
{
	public static Func<BCPEHIMIDCE> AEGCAOBOHJH;

	public static Func<BCPEHIMIDCE, BCPEHIMIDCE, BCPEHIMIDCE> FHHDJLKDGOI;

	private static MAIDCLLFHKM CCAHDMJKLIO;

	private static BCPEHIMIDCE APIGPEMABDD;

	private static HADDFNFOLMA IDCHEMLGDOI;

	private static BCPEHIMIDCE OHECBPNICJP;

	public static MAIDCLLFHKM BFPDEPBEOAK => CCAHDMJKLIO;

	public static BCPEHIMIDCE CLMHKIKNFKA
	{
		get
		{
			if (APIGPEMABDD == null)
			{
				APIGPEMABDD = BLDAICGCPBO(CCAHDMJKLIO);
			}
			return APIGPEMABDD;
		}
	}

	public static event Action<MAIDCLLFHKM> DJOMBJDIMOI;

	public static void CLHPKCEFGDK(MAIDCLLFHKM GDOKHMHOCKH)
	{
		BCPEHIMIDCE bCPEHIMIDCE = BLDAICGCPBO(GDOKHMHOCKH);
		CCAHDMJKLIO = GDOKHMHOCKH;
		APIGPEMABDD = bCPEHIMIDCE;
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Nav))
		{
			Debug.Log($"[RecastNav] 寻路后端切换: {GDOKHMHOCKH} → 实际生效 {bCPEHIMIDCE.MOLMKCBPIAH}");
		}
		DJOMBJDIMOI?.Invoke(GDOKHMHOCKH);
	}

	public static void HMCMEAFALGO()
	{
		OHECBPNICJP?.KDJGOAOGOLM();
		OHECBPNICJP = null;
		APIGPEMABDD = null;
	}

	private static BCPEHIMIDCE BLDAICGCPBO(MAIDCLLFHKM GDOKHMHOCKH)
	{
		if (IDCHEMLGDOI == null)
		{
			IDCHEMLGDOI = new HADDFNFOLMA();
		}
		switch (GDOKHMHOCKH)
		{
		case MAIDCLLFHKM.Recast:
		{
			BCPEHIMIDCE bCPEHIMIDCE2 = CIGANLGNJIA();
			if (bCPEHIMIDCE2 != null)
			{
				return bCPEHIMIDCE2;
			}
			Debug.LogError("[RecastNav] Recast 后端不可用(未注册工厂或场景无数据),回退 UnityNavMesh");
			return IDCHEMLGDOI;
		}
		case MAIDCLLFHKM.Shadow:
		{
			BCPEHIMIDCE bCPEHIMIDCE = CIGANLGNJIA();
			if (bCPEHIMIDCE != null && FHHDJLKDGOI != null)
			{
				return FHHDJLKDGOI(IDCHEMLGDOI, bCPEHIMIDCE);
			}
			Debug.LogError("[RecastNav] Shadow 后端不可用(Recast 数据或影子工厂缺失),回退 UnityNavMesh");
			return IDCHEMLGDOI;
		}
		default:
			return IDCHEMLGDOI;
		}
	}

	private static BCPEHIMIDCE CIGANLGNJIA()
	{
		if (OHECBPNICJP != null && OHECBPNICJP.CJMIODAMPAK)
		{
			return OHECBPNICJP;
		}
		if (AEGCAOBOHJH == null)
		{
			return null;
		}
		OHECBPNICJP = AEGCAOBOHJH();
		if (OHECBPNICJP == null || !OHECBPNICJP.CJMIODAMPAK)
		{
			return null;
		}
		return OHECBPNICJP;
	}
}
