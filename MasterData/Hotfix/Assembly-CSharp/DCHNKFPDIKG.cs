using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public sealed class DCHNKFPDIKG
{
	private const float GAAGAONJHKA = 0.0001f;

	public readonly string OMLJOLDNBOE;

	public readonly JGCNHHPKNOH MEEDAPJEEJI;

	public readonly int KGFHPBMADND;

	public readonly string AFJLOHMOHKB;

	public readonly string ECHOFNDHKJL;

	public readonly GameObject EEHHMBHFPHL;

	public readonly KCOENLLBIBO FOGGPDJOKBP;

	[CompilerGenerated]
	private bool HLDDJFKJDGO__BackingField;

	private readonly IReadOnlyList<string> BONKNJEFAIC;

	private float NNAIJKNLLPJ;

	private bool CJEGEIOHFAN;

	public bool CCLNFHBHAFC
	{
		[CompilerGenerated]
		get
		{
			return HLDDJFKJDGO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HLDDJFKJDGO__BackingField = value;
		}
	}

	private DCHNKFPDIKG(string JJHIEGJDPCP, JGCNHHPKNOH AOOKDDNLFPK, int CFOJAGIBLJB, string BDIEBJOKKBI, string IPOOHDCBDBG, GameObject GMGFIDINPKJ, KCOENLLBIBO IMJEPJKHLDA, IReadOnlyList<string> NDNECPOPJBM, float JMNOIENMPDL)
	{
		OMLJOLDNBOE = JJHIEGJDPCP;
		MEEDAPJEEJI = AOOKDDNLFPK;
		KGFHPBMADND = CFOJAGIBLJB;
		AFJLOHMOHKB = BDIEBJOKKBI;
		ECHOFNDHKJL = IPOOHDCBDBG;
		EEHHMBHFPHL = GMGFIDINPKJ;
		FOGGPDJOKBP = IMJEPJKHLDA;
		BONKNJEFAIC = NDNECPOPJBM;
		if (BONKNJEFAIC != null && BONKNJEFAIC.Count > 0)
		{
			NNAIJKNLLPJ = Mathf.Clamp01(JMNOIENMPDL);
			CJEGEIOHFAN = true;
		}
	}

	public void OJDDDGOALMN(float HIEIONGJBHK)
	{
		if (CCLNFHBHAFC || FOGGPDJOKBP == null || BONKNJEFAIC == null || BONKNJEFAIC.Count == 0)
		{
			return;
		}
		float num = Mathf.Clamp01(HIEIONGJBHK);
		if (!CJEGEIOHFAN || !(Mathf.Abs(NNAIJKNLLPJ - num) <= 0.0001f))
		{
			for (int i = 0; i < BONKNJEFAIC.Count; i++)
			{
				FOGGPDJOKBP.KJHIMHFJBPI(BONKNJEFAIC.get_Item(i), num);
			}
			NNAIJKNLLPJ = num;
			CJEGEIOHFAN = true;
		}
	}

	public static bool HLCMLHODOEA(int CFOJAGIBLJB, string JJHIEGJDPCP, JGCNHHPKNOH AOOKDDNLFPK, bool ANMLFNFHHLH, Vector3 OPADFCOKLIM, out DCHNKFPDIKG EJEAFLAIJLG, out string PGJKIKKCAPJ)
	{
		return HLCMLHODOEA(CFOJAGIBLJB, JJHIEGJDPCP, AOOKDDNLFPK, ANMLFNFHHLH, OPADFCOKLIM, null, 0f, out EJEAFLAIJLG, out PGJKIKKCAPJ);
	}

	public static bool HLCMLHODOEA(int CFOJAGIBLJB, string JJHIEGJDPCP, JGCNHHPKNOH AOOKDDNLFPK, bool ANMLFNFHHLH, Vector3 OPADFCOKLIM, IReadOnlyList<string> NDNECPOPJBM, float JMNOIENMPDL, out DCHNKFPDIKG EJEAFLAIJLG, out string PGJKIKKCAPJ)
	{
		EJEAFLAIJLG = null;
		PGJKIKKCAPJ = string.Empty;
		bool flag;
		string BDIEBJOKKBI;
		string IPOOHDCBDBG;
		PIHHLFFNOCK BEBFPFAFNNB;
		try
		{
			flag = CGBMGEDJEOK.ICPHCBHKMOM(CFOJAGIBLJB, out BDIEBJOKKBI, out IPOOHDCBDBG, out BEBFPFAFNNB, JJILELKKDLH: false);
		}
		catch (Exception ex)
		{
			PGJKIKKCAPJ = $"audioId={CFOJAGIBLJB} 解析失败（{ex.GetType().Name}: {ex.Message}）";
			return false;
		}
		if (!flag)
		{
			PGJKIKKCAPJ = $"audioId={CFOJAGIBLJB} 无法解析为单一 Cue";
			return false;
		}
		if (BEBFPFAFNNB != PIHHLFFNOCK.BGEffect)
		{
			PGJKIKKCAPJ = $"audioId={CFOJAGIBLJB} 类型为 {BEBFPFAFNNB}，环境音仅支持 BGEffect";
			return false;
		}
		if (CriWareAudioController.IMEHFOJFKKB == null)
		{
			PGJKIKKCAPJ = "CriWareAudioController 未初始化";
			return false;
		}
		string text = (string.IsNullOrEmpty(JJHIEGJDPCP) ? CFOJAGIBLJB.ToString() : JJHIEGJDPCP);
		GameObject gameObject = new GameObject($"DarKovEnvironmentAudio_{AOOKDDNLFPK}_{text}");
		gameObject.hideFlags = HideFlags.HideAndDontSave;
		gameObject.transform.position = OPADFCOKLIM;
		KCOENLLBIBO kCOENLLBIBO = CriWareAudioController.HIEBIOJIGCB(BDIEBJOKKBI, IPOOHDCBDBG, gameObject, ANMLFNFHHLH, NDNECPOPJBM, JMNOIENMPDL);
		if (kCOENLLBIBO == null)
		{
			UnityEngine.Object.Destroy(gameObject);
			PGJKIKKCAPJ = $"audioId={CFOJAGIBLJB} 播放失败";
			return false;
		}
		EJEAFLAIJLG = new DCHNKFPDIKG(text, AOOKDDNLFPK, CFOJAGIBLJB, BDIEBJOKKBI, IPOOHDCBDBG, gameObject, kCOENLLBIBO, NDNECPOPJBM, JMNOIENMPDL);
		return true;
	}

	public void GCOIBHGFMOC()
	{
		if (CCLNFHBHAFC)
		{
			return;
		}
		CCLNFHBHAFC = true;
		if (!(EEHHMBHFPHL == null))
		{
			if (CriWareAudioController.IMEHFOJFKKB != null)
			{
				CriWareAudioController.BJLGFOCMDBJ(AFJLOHMOHKB, ECHOFNDHKJL, EEHHMBHFPHL);
				CriWareAudioController.KMKEPPHNACK(EEHHMBHFPHL);
			}
			if (EEHHMBHFPHL != null)
			{
				UnityEngine.Object.Destroy(EEHHMBHFPHL);
			}
		}
	}
}
