using CommonFrameWork;

public static class EIDNMJOFNFF
{
	public static bool PCBDPMJFDGN(HNOIJIAPLAD DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.NLCEOGLCJCH == 25 || DMLAAAJAFLL.NLCEOGLCJCH == 24 || DMLAAAJAFLL.NLCEOGLCJCH == 50 || DMLAAAJAFLL.NLCEOGLCJCH == 34 || DMLAAAJAFLL.NLCEOGLCJCH == 51 || DMLAAAJAFLL.NLCEOGLCJCH == 53 || DMLAAAJAFLL.NLCEOGLCJCH == 54 || DMLAAAJAFLL.NLCEOGLCJCH == 55 || DMLAAAJAFLL.NLCEOGLCJCH == 42 || DMLAAAJAFLL.NLCEOGLCJCH == 43 || DMLAAAJAFLL.NLCEOGLCJCH == 44 || DMLAAAJAFLL.NLCEOGLCJCH == 57 || DMLAAAJAFLL.NLCEOGLCJCH == 58 || DMLAAAJAFLL.NLCEOGLCJCH == 66 || DMLAAAJAFLL.NLCEOGLCJCH == 64 || DMLAAAJAFLL.NLCEOGLCJCH == 71 || DMLAAAJAFLL.NLCEOGLCJCH == 72 || DMLAAAJAFLL.NLCEOGLCJCH == 73)
		{
			return true;
		}
		return false;
	}

	public static bool FLICFJHGNAP(HNOIJIAPLAD PLIAKPIMEOB)
	{
		return PLIAKPIMEOB.OECMNJCCHKC != 1;
	}

	public static bool APBLNLHFMCG(GEDOJPFMCMG LHNLBNABPBD)
	{
		if (!CABDKIHGEDP.NKFPKIKGMLE)
		{
			return false;
		}
		long num = Singleton<OGNDAJIEOHA>.Instance.IMHKCEKGNAG;
		if (LHNLBNABPBD == null || (!(LHNLBNABPBD is JLHMKBPLDGB) && !(LHNLBNABPBD is OAPGPFCGHPA)))
		{
			return false;
		}
		if (LHNLBNABPBD.GPNEDNDNELJ == num)
		{
			return true;
		}
		if (LHNLBNABPBD is OAPGPFCGHPA oAPGPFCGHPA)
		{
			return oAPGPFCGHPA.HAGCIPIKHFH == num;
		}
		return false;
	}

	public static string EMIOFJHBKAL(GKDLMCMHCLP.HCIAHMGEADD OMDPMFDBGBO, uint JGAFDEMKGGB)
	{
		string text = string.Empty;
		switch (JGAFDEMKGGB)
		{
		case 0u:
			text = "white";
			break;
		case 1u:
			text = "orange";
			break;
		case 2u:
			text = "yellow";
			break;
		case 3u:
			text = "green";
			break;
		case 4u:
			text = "blue";
			break;
		case 5u:
			text = "purple";
			break;
		}
		return "Scene/teleport_effect_" + OMDPMFDBGBO.ToString() + "_" + text;
	}

	public static bool IJPKLOCIJMI(GEDOJPFMCMG LHNLBNABPBD)
	{
		if (LHNLBNABPBD.ABNKINHJJGO && LHNLBNABPBD.GFBBPOKJGNF == GFBBPOKJGNF.kAlive)
		{
			return LHNLBNABPBD.BOJNNPENBGF.DNNMGNFMNJB;
		}
		return false;
	}
}
