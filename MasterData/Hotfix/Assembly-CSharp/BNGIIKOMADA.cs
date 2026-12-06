using UnityEngine;

internal static class BNGIIKOMADA
{
	private const int MBEPNKBIGEC = 4;

	public static bool LMBCAJLGMPM(uint INJCHNFONDA, LCBANOFJPJE KMGKMBGJOCK, out MBKLALOLIFK LPKBAELNKLH)
	{
		LPKBAELNKLH = default;
		if (KMGKMBGJOCK < LCBANOFJPJE.Slot0 || KMGKMBGJOCK >= (LCBANOFJPJE)4)
		{
			return false;
		}
		if (INJCHNFONDA == 0)
		{
			return false;
		}
		uint num = (uint)(KMGKMBGJOCK + 1);
		DBBJEGLKHPI dBBJEGLKHPI = MHJIIPMGNOD.ACMMJKJJDCO(INJCHNFONDA, (int)KMGKMBGJOCK);
		if (dBBJEGLKHPI == null || dBBJEGLKHPI.DCPIPPLDOFG != num || dBBJEGLKHPI.JFDCJHCLCCB == 0)
		{
			return false;
		}
		LPKBAELNKLH = new MBKLALOLIFK(KMGKMBGJOCK, dBBJEGLKHPI.DCPIPPLDOFG, dBBJEGLKHPI.JFDCJHCLCCB, dBBJEGLKHPI.JPDFGOCPFHJ);
		return true;
	}

	public static bool IHCJBHKJMJC(uint GHOANJEJADK, out DAELDFPNEOE DMLAAAJAFLL)
	{
		DMLAAAJAFLL = null;
		if (GHOANJEJADK == 0 || GHOANJEJADK > 255)
		{
			return false;
		}
		DMLAAAJAFLL = LKPKEOCIFAI.ONIPJILGFOM.GetDataById(GHOANJEJADK, ignoreEmpty: true);
		if (DMLAAAJAFLL != null)
		{
			return DMLAAAJAFLL.BJHIGAPDGBP == GHOANJEJADK;
		}
		return false;
	}

	public static bool ODDGPKCJGLP(uint KOKKEMABOMA)
	{
		OIJFLKHENML oIJFLKHENML = ((KOKKEMABOMA != 0) ? HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA) : null);
		GJFONNNILKM LPKBAELNKLH;
		if (oIJFLKHENML != null && oIJFLKHENML.PAPJDGEPNMB == 318)
		{
			return OOLAJGPBLFD(KOKKEMABOMA, out LPKBAELNKLH);
		}
		return false;
	}

	public static bool OOLAJGPBLFD(uint KOKKEMABOMA, out GJFONNNILKM LPKBAELNKLH)
	{
		LPKBAELNKLH = default;
		CLCJGFIDCEL cLCJGFIDCEL = ((KOKKEMABOMA != 0) ? LKPKEOCIFAI.HAKGEHAHPBD.GetDataById(KOKKEMABOMA, ignoreEmpty: true) : null);
		if (cLCJGFIDCEL == null || cLCJGFIDCEL.NLCEOGLCJCH == 0)
		{
			return false;
		}
		LPKBAELNKLH = new GJFONNNILKM(KOKKEMABOMA, cLCJGFIDCEL.NLCEOGLCJCH);
		return true;
	}

	public static bool IGKJGOLKMEF(uint INJCHNFONDA, uint AOJNLLPBIDK, out MBKLALOLIFK LPKBAELNKLH)
	{
		LPKBAELNKLH = default;
		if (!OOLAJGPBLFD(AOJNLLPBIDK, out var LPKBAELNKLH2))
		{
			return false;
		}
		int num = MHJIIPMGNOD.LBGHGBKNGLC(AOJNLLPBIDK, INJCHNFONDA);
		if (num < 0 || num >= 4)
		{
			return false;
		}
		if (LMBCAJLGMPM(INJCHNFONDA, (LCBANOFJPJE)num, out LPKBAELNKLH))
		{
			return LPKBAELNKLH.HOGEDBMMJEP == LPKBAELNKLH2.HOGEDBMMJEP;
		}
		return false;
	}

	public static bool AAALHOPFBBL(uint INJCHNFONDA, LCBANOFJPJE KMGKMBGJOCK, out uint KFNNAIHCEID)
	{
		KFNNAIHCEID = 0u;
		if (LMBCAJLGMPM(INJCHNFONDA, KMGKMBGJOCK, out var _))
		{
			return MHJIIPMGNOD.LMPKJCMNIEN(INJCHNFONDA, (int)KMGKMBGJOCK, out KFNNAIHCEID);
		}
		return false;
	}

	public static bool BOKIGBCPCAG(uint KJIHJJBIAOP, out uint LJNELLJDKMC)
	{
		LJNELLJDKMC = 0u;
		if (KJIHJJBIAOP == 0)
		{
			return false;
		}
		ALICOOMFNOO dataById = LKPKEOCIFAI.KNCNCGANCDC.GetDataById(KJIHJJBIAOP, ignoreEmpty: true);
		if (dataById == null || dataById.NEOJDAFLAJB == null || dataById.NEOJDAFLAJB.Count == 0)
		{
			return false;
		}
		bool flag = false;
		for (int i = 0; i < dataById.NEOJDAFLAJB.Count; i++)
		{
			FGMHIOAJBNO dataById2 = LKPKEOCIFAI.ELINPCLDEOK.GetDataById(dataById.NEOJDAFLAJB[i], ignoreEmpty: true);
			if (dataById2 != null && (!flag || dataById2.MNGIEDKPHMC > LJNELLJDKMC))
			{
				LJNELLJDKMC = dataById2.MNGIEDKPHMC;
				flag = true;
			}
		}
		return flag;
	}

	public static Sprite EOCOHDKLMGK(uint INJCHNFONDA, LCBANOFJPJE KMGKMBGJOCK)
	{
		if (!LMBCAJLGMPM(INJCHNFONDA, KMGKMBGJOCK, out var _))
		{
			return null;
		}
		return MHJIIPMGNOD.GILPHDGMGHH(INJCHNFONDA, (int)KMGKMBGJOCK);
	}
}
