using System;
using System.Collections.Generic;
using GF2.Data;
using GF2.FixedMath;

public static class BMNHCOPCPJH
{
	public static int BBENFCPEDII(this Dictionary<MBKCELAKEFA, fix64> IMBDBDFDNLH, MBKCELAKEFA PAPJDGEPNMB)
	{
		if (IMBDBDFDNLH.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return fix64.BJOMNPPFKNI(value);
		}
		return 0;
	}

	public static int CHFJFDPPDAG(this Dictionary<MBKCELAKEFA, fix64> IMBDBDFDNLH, MBKCELAKEFA PAPJDGEPNMB)
	{
		if (IMBDBDFDNLH.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return fix64.MLFAJAPNCIG(value).MOKLNBFLMFP();
		}
		return 0;
	}

	public static fix64 BDCJABPHONE(this fix64[] IMBDBDFDNLH, MBKCELAKEFA PAPJDGEPNMB)
	{
		return IMBDBDFDNLH[(int)PAPJDGEPNMB];
	}

	public static void GGMBBFPLMHH(this fix64[] IMBDBDFDNLH)
	{
		for (int i = 0; i < IMBDBDFDNLH.Length; i++)
		{
			IMBDBDFDNLH[i] = fix64.MEKONCAOKFG(0);
		}
	}

	public static int CHFJFDPPDAG(this fix64[] IMBDBDFDNLH, MBKCELAKEFA PAPJDGEPNMB)
	{
		return fix64.MLFAJAPNCIG(IMBDBDFDNLH[(int)PAPJDGEPNMB]).MOKLNBFLMFP();
	}

	public static bool JHPBPHNNDNB(this fix64[] IMBDBDFDNLH, MBKCELAKEFA PAPJDGEPNMB)
	{
		return IMBDBDFDNLH[(int)PAPJDGEPNMB].MOKLNBFLMFP() == 1;
	}

	public static void FEFCMDCNIAL(this fix64[] OLHOLPKHIEI, MBKCELAKEFA PAPJDGEPNMB, fix64 IMBDBDFDNLH)
	{
		try
		{
			OLHOLPKHIEI[(int)PAPJDGEPNMB] = IMBDBDFDNLH;
		}
		catch (Exception)
		{
			throw new Exception($"未曾向结果中初始化key为：{PAPJDGEPNMB} 的索引");
		}
	}

	public static bool JHPBPHNNDNB(this Dictionary<MBKCELAKEFA, fix64> IMBDBDFDNLH, MBKCELAKEFA PAPJDGEPNMB)
	{
		if (IMBDBDFDNLH.ContainsKey(PAPJDGEPNMB))
		{
			return IMBDBDFDNLH.BBENFCPEDII(PAPJDGEPNMB) == 1;
		}
		return false;
	}

	public static int BBENFCPEDII(this fix64[] IMBDBDFDNLH, MBKCELAKEFA PAPJDGEPNMB)
	{
		return fix64.BJIFBIPMJDG(IMBDBDFDNLH[(int)PAPJDGEPNMB]).MOKLNBFLMFP();
	}

	public static int CACECLIBKJB(this MMOAJHMDGOM[] KPMCDAFHDMH, DevelopProperty JJHIEGJDPCP, int PLCBPNIOECB)
	{
		if (KPMCDAFHDMH == null)
		{
			return PLCBPNIOECB;
		}
		for (int i = 0; i < KPMCDAFHDMH.Length; i++)
		{
			if (KPMCDAFHDMH[i].LOFOELMBDBM == JJHIEGJDPCP)
			{
				return KPMCDAFHDMH[i].IMBDBDFDNLH;
			}
		}
		return PLCBPNIOECB;
	}

	public static fix64 BDCJABPHONE(this Dictionary<MBKCELAKEFA, fix64> IMBDBDFDNLH, MBKCELAKEFA PAPJDGEPNMB)
	{
		if (IMBDBDFDNLH.ContainsKey(PAPJDGEPNMB))
		{
			return IMBDBDFDNLH.get_Item(PAPJDGEPNMB);
		}
		return fix64.MEKONCAOKFG(0);
	}
}
