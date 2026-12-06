using CommonFrameWork;
using LogEngine;
using UnityEngine;

public static class BJIHOPHEFAE
{
	public static string JOMDGNHKKAO(ECGONJPEEOB BCFEOCIMGPP)
	{
		ECKMHIDIJAO dataById = LKPKEOCIFAI.PJNNMGGBCJC.GetDataById((uint)BCFEOCIMGPP);
		if (dataById == null)
		{
			return string.Empty;
		}
		JJGPOHIDJMA jJGPOHIDJMA = null;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			JJGPOHIDJMA dataById2 = LKPKEOCIFAI.PAIOKPHNDCH.GetDataById(dataById.BJHIGAPDGBP[i]);
			if ((jJGPOHIDJMA == null || dataById2.LGKGBADHBIH < jJGPOHIDJMA.LGKGBADHBIH) && AFPBFPLBJEG(dataById2.LADPJLHACBG))
			{
				jJGPOHIDJMA = dataById2;
			}
		}
		if (jJGPOHIDJMA != null)
		{
			return CNBEFBNEDDD(jJGPOHIDJMA);
		}
		return string.Empty;
	}

	private static bool AFPBFPLBJEG(int FJPEDDJOIPP)
	{
		switch ((MEDBONMNGFN)FJPEDDJOIPP)
		{
		case MEDBONMNGFN.None:
			return true;
		case MEDBONMNGFN.FirstEnter:
			return AJKKMMHPADB.EPDMNIHLPHF();
		case MEDBONMNGFN.IsUpdateRefreshCount:
		{
			uint num = Singleton<KILCFJOMFKF>.Instance.AFINPIBDNLP();
			return Singleton<KILCFJOMFKF>.Instance.CDCEHGEHPLL() < num;
		}
		case MEDBONMNGFN.HasRefreshCountWithoutReachMax:
			if (Singleton<KILCFJOMFKF>.Instance.FCBNMPCKPHJ() > 0)
			{
				return Singleton<KILCFJOMFKF>.Instance.LMFHBGPMMBP() != 0;
			}
			return false;
		case MEDBONMNGFN.NoRefreshCountWithoutReachMax:
			if (Singleton<KILCFJOMFKF>.Instance.FCBNMPCKPHJ() == 0)
			{
				return Singleton<KILCFJOMFKF>.Instance.LMFHBGPMMBP() != 0;
			}
			return false;
		case MEDBONMNGFN.HasRefreshCountWithReachMax:
			if (Singleton<KILCFJOMFKF>.Instance.FCBNMPCKPHJ() > 0)
			{
				return Singleton<KILCFJOMFKF>.Instance.LMFHBGPMMBP() == 0;
			}
			return false;
		case MEDBONMNGFN.EnterLoopRefreshState:
			return Singleton<KILCFJOMFKF>.Instance.FCBNMPCKPHJ() < 0;
		default:
			return false;
		}
	}

	private static string CNBEFBNEDDD(JJGPOHIDJMA OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL.IPHIGCPAMGO == null || OHOBGIGFMNL.IPHIGCPAMGO.Count <= 0)
		{
			LoggerHelper.Error($"[Mayling]weekly_shop_aside中的{OHOBGIGFMNL.IHCHOJFOAAJ}的旁白文本没有配置");
			return string.Empty;
		}
		switch ((JNIAKJIMJDN)OHOBGIGFMNL.BKAIIJKAAGP)
		{
		case JNIAKJIMJDN.Sequence:
		{
			string mDODOCLDJJO = $"MaylingProcurementTextSequence_{OHOBGIGFMNL.IHCHOJFOAAJ}";
			int num = PGCDLFJOLEL.OOCOIBFDPPE(mDODOCLDJJO, 0);
			if (num >= OHOBGIGFMNL.IPHIGCPAMGO.Count)
			{
				num = 0;
			}
			PGCDLFJOLEL.JLMFMPLFJFL(mDODOCLDJJO, num);
			return HOMJKCMHFCE.OEFJKLGKDEC(OHOBGIGFMNL.IPHIGCPAMGO[0]);
		}
		case JNIAKJIMJDN.Random:
			if (OHOBGIGFMNL.IPHIGCPAMGO.Count >= 2)
			{
				return HOMJKCMHFCE.OEFJKLGKDEC(OHOBGIGFMNL.IPHIGCPAMGO[Random.Range(0, OHOBGIGFMNL.IPHIGCPAMGO.Count - 1)]);
			}
			return HOMJKCMHFCE.OEFJKLGKDEC(OHOBGIGFMNL.IPHIGCPAMGO[0]);
		default:
			LoggerHelper.Error($"[Mayling]weekly_shop_aside中的{OHOBGIGFMNL.IHCHOJFOAAJ}配置了尚未定义的文本选取规则");
			return string.Empty;
		}
	}
}
