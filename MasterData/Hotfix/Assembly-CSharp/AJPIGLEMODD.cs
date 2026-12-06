using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;

public static class AJPIGLEMODD
{
	public static int LAIKHDFKOJI(uint LBDGPDDJFGL)
	{
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LBDGPDDJFGL);
		if (lDLDDKKCPLH == null)
		{
			return 0;
		}
		int num = (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		int num2 = 0;
		if (lDLDDKKCPLH.DPNEGCDHJHI > 0)
		{
			num2 = (int)lDLDDKKCPLH.DPNEGCDHJHI;
			if (num2 <= num)
			{
				return 0;
			}
		}
		int num3 = FFCDIJCNADB(LBDGPDDJFGL, num);
		if (num3 > 0 && (num2 <= 0 || num3 < num2))
		{
			num2 = num3;
		}
		return num2;
	}

	public static void LIKBPIJNBPP(uint LFEHMMICMBL, List<uint> MALNOKBCDDH)
	{
		MALNOKBCDDH.Clear();
		DHINCIELGNC dataById = LKPKEOCIFAI.GDHDKJJGHGB.GetDataById(LFEHMMICMBL);
		HashSet<uint> hashSet = new HashSet<uint>();
		for (int i = 0; i < dataById.LLBFMIEFJDF.Count; i++)
		{
			AMIFOLALMAD dataById2 = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(dataById.LLBFMIEFJDF[i]);
			if (dataById2 != null)
			{
				hashSet.Add(dataById2.MEPOINDCEPE);
			}
		}
		foreach (uint item in hashSet)
		{
			foreach (uint item2 in LKPKEOCIFAI.ELPMJIAEALO.GetDataById(item).BJHIGAPDGBP)
			{
				foreach (uint item3 in LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(item2).OINKMJNEJLD)
				{
					if ((dataById.HONGMEBAJNC.Count > 0 && !dataById.HONGMEBAJNC.Contains(item3)) || !HOMJKCMHFCE.LCKCNCHCODK(item3, HOMJKCMHFCE.AMIMOHLAOML.ShopSideTag))
					{
						continue;
					}
					PKPHAFMGFLC dataById3 = LKPKEOCIFAI.PLHJOBIOIGC.GetDataById(item3);
					if (dataById3 != null)
					{
						uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
						if (dataById3.IOOMEFHFBLH(num))
						{
							MALNOKBCDDH.Add(item3);
						}
					}
				}
			}
		}
	}

	public static bool IMHCKMKEAPK(uint LFEHMMICMBL)
	{
		List<uint> list = new List<uint>();
		JPPJECJNGGK(LFEHMMICMBL, list);
		for (int i = 0; i < list.Count; i++)
		{
			if (Singleton<OILGONAIODM>.Instance.ANJBNGKBLOG(list.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public static int HCCBGGADMJG(uint MGAFECDCLGH)
	{
		int num = 0;
		List<uint> list = new List<uint>();
		MNJCFFGDNCE(MGAFECDCLGH, list);
		for (int i = 0; i < list.Count; i++)
		{
			if (Singleton<OILGONAIODM>.Instance.GEGNMHGHCKA(list.get_Item(i)))
			{
				LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(list.get_Item(i));
				if (!lDLDDKKCPLH.NGIAOPAAMNG() && !lDLDDKKCPLH.NABCGPPIHOL())
				{
					num++;
				}
			}
		}
		return num;
	}

	public static int LKCIMPHNJFL(uint LFEHMMICMBL)
	{
		int num = 0;
		List<uint> list = new List<uint>();
		JPPJECJNGGK(LFEHMMICMBL, list);
		for (int i = 0; i < list.Count; i++)
		{
			if (Singleton<OILGONAIODM>.Instance.GEGNMHGHCKA(list.get_Item(i)))
			{
				LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(list.get_Item(i));
				if (!lDLDDKKCPLH.NGIAOPAAMNG() && !lDLDDKKCPLH.NABCGPPIHOL())
				{
					num++;
				}
			}
		}
		return num;
	}

	public static int FFCDIJCNADB(uint LBDGPDDJFGL, int MEKBCNDEDFP)
	{
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LBDGPDDJFGL);
		if (lDLDDKKCPLH == null)
		{
			return 0;
		}
		int result = 0;
		switch (lDLDDKKCPLH.LIEJAKDPGMJ)
		{
		case 1u:
		{
			COLCDHCDNKK dataById3 = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(12L);
			if (!dataById3.JDCBMGGIFPE(out var CHELPAKEKJD3, out var FAANHOOCANF3))
			{
				LoggerHelper.Error($"刷新时间配置({dataById3.IHCHOJFOAAJ}: {dataById3.JAEAJPOPOIN})错误，将以0点为一天起点进行计算");
			}
			result = DKPKAKAEJLO.EIJPPNMLCKK(MEKBCNDEDFP, CHELPAKEKJD3, FAANHOOCANF3);
			break;
		}
		case 2u:
		{
			COLCDHCDNKK dataById2 = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(45L);
			if (!dataById2.JDCBMGGIFPE(out var CHELPAKEKJD2, out var FAANHOOCANF2))
			{
				LoggerHelper.Error($"刷新时间配置({dataById2.IHCHOJFOAAJ}: {dataById2.JAEAJPOPOIN})错误，将以0点为一天起点进行计算");
			}
			if (!dataById2.MENJJCBBIHK(out var OMJNKFEIPEI))
			{
				LoggerHelper.Error($"刷新时间配置({dataById2.IHCHOJFOAAJ}: {dataById2.MIPEEHACPHH})错误，将以周一为一周起点进行计算");
			}
			result = DKPKAKAEJLO.OPEFBNNOOIO(MEKBCNDEDFP, CHELPAKEKJD2, FAANHOOCANF2, OMJNKFEIPEI);
			break;
		}
		case 3u:
		{
			COLCDHCDNKK dataById = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(46L);
			if (!dataById.JDCBMGGIFPE(out var CHELPAKEKJD, out var FAANHOOCANF))
			{
				LoggerHelper.Error($"刷新时间配置({dataById.IHCHOJFOAAJ}: {dataById.JAEAJPOPOIN})错误，将以0点为一天起点进行计算");
			}
			if (!dataById.CNHAJKGPCII(out var NPFIMMGKEMM))
			{
				LoggerHelper.Error($"刷新时间配置({dataById.IHCHOJFOAAJ}: {dataById.MIPEEHACPHH})错误，将以1号为一月起点进行计算");
			}
			result = DKPKAKAEJLO.MLNLODFCDBG(MEKBCNDEDFP, CHELPAKEKJD, FAANHOOCANF, NPFIMMGKEMM);
			break;
		}
		}
		return result;
	}

	public static void JPPJECJNGGK(uint LFEHMMICMBL, List<uint> OJGIGMPHAON)
	{
		List<uint> list = new List<uint>();
		LIKBPIJNBPP(LFEHMMICMBL, list);
		for (int i = 0; i < list.Count; i++)
		{
			foreach (uint item in LKPKEOCIFAI.KLIAADNFOLL.GetDataById(list.get_Item(i)).BJHIGAPDGBP)
			{
				if (Singleton<OILGONAIODM>.Instance.HIPMDAJJNJA(item))
				{
					OJGIGMPHAON.Add(item);
				}
			}
		}
	}

	public static void MNJCFFGDNCE(uint PCONHCLLNBM, List<uint> OJGIGMPHAON)
	{
		OJGIGMPHAON.Clear();
		foreach (uint item in LKPKEOCIFAI.KLIAADNFOLL.GetDataById(PCONHCLLNBM).BJHIGAPDGBP)
		{
			if (Singleton<OILGONAIODM>.Instance.HIPMDAJJNJA(item))
			{
				OJGIGMPHAON.Add(item);
			}
		}
	}

	public static bool GCHFLMLEPLK(uint MGAFECDCLGH)
	{
		List<uint> list = new List<uint>();
		MNJCFFGDNCE(MGAFECDCLGH, list);
		for (int i = 0; i < list.Count; i++)
		{
			if (Singleton<OILGONAIODM>.Instance.ANJBNGKBLOG(list.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}
}
