using System.Collections.Generic;
using CommonFrameWork;

public static class OCCJHNFNEEJ
{
	public delegate bool ABBEAIDGFBO(KCNALCBOMGF.LNLPANGIKFA BPNAMLNEDMJ);

	public static int EMIACODBIDJ(this List<KCNALCBOMGF.LNLPANGIKFA> BPNAMLNEDMJ, ABBEAIDGFBO EPJFKFADHLN)
	{
		int num = 0;
		foreach (KCNALCBOMGF.LNLPANGIKFA item in BPNAMLNEDMJ)
		{
			if (EPJFKFADHLN(item))
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	public static uint BAJNPCALOHO(uint JGCHJNDCACB, uint JDOAEINPJFL, int ENPGNJGALOD)
	{
		if (ENPGNJGALOD == 0)
		{
			return 0u;
		}
		HMGNKIMGGFL hMGNKIMGGFL = Singleton<EFEPLNMFCBB>.Instance.FEDCHJEMBIF(JDOAEINPJFL);
		if (hMGNKIMGGFL == null)
		{
			return 0u;
		}
		uint num = 0u;
		if (hMGNKIMGGFL.PHLDJPJEFPJ != null)
		{
			num = hMGNKIMGGFL.PHLDJPJEFPJ.DNOKAONNHLI;
		}
		long num2 = ENPGNJGALOD + num;
		uint num3 = 0u;
		for (uint num4 = num + 1; num4 <= num2; num4++)
		{
			DKJDDJAKLLF dataById = LKPKEOCIFAI.EECCMNLIOJH.GetDataById(num4);
			if (dataById == null || dataById.FDGIKCFGPLB.OMLJOLDNBOE.Count == 0)
			{
				break;
			}
			num3 += dataById.FDGIKCFGPLB.DNKINNAGKKE[0];
		}
		return num3;
	}

	public static int GCPLFBNLMMB(this List<KCNALCBOMGF.LNLPANGIKFA> BPNAMLNEDMJ, ABBEAIDGFBO EPJFKFADHLN)
	{
		int num = 0;
		foreach (KCNALCBOMGF.LNLPANGIKFA item in BPNAMLNEDMJ)
		{
			if (EPJFKFADHLN(item))
			{
				num++;
			}
		}
		return num;
	}

	public static KCNALCBOMGF.LNLPANGIKFA PFFIPLADGEL(this List<KCNALCBOMGF.LNLPANGIKFA> BPNAMLNEDMJ, ABBEAIDGFBO EPJFKFADHLN)
	{
		foreach (KCNALCBOMGF.LNLPANGIKFA item in BPNAMLNEDMJ)
		{
			if (EPJFKFADHLN(item))
			{
				return item;
			}
		}
		return null;
	}

	public static bool JCODKCJJMJC(uint JGCHJNDCACB, uint JDOAEINPJFL, int ENPGNJGALOD)
	{
		uint iHCHOJFOAAJ = 1u;
		uint num = BAJNPCALOHO(JGCHJNDCACB, JDOAEINPJFL, ENPGNJGALOD);
		return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L) >= num;
	}

	public static void DILILEAAHBH(uint ADGAEJOCILH, uint NBPJBAMNKNE, List<KCNALCBOMGF.LNLPANGIKFA> FPJJFFACLGM)
	{
		if (FPJJFFACLGM == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < FPJJFFACLGM.Count; i++)
		{
			if (FPJJFFACLGM.get_Item(i).HBHJPAJAFIH == ADGAEJOCILH)
			{
				num = i;
			}
			if (FPJJFFACLGM.get_Item(i).HBHJPAJAFIH == NBPJBAMNKNE)
			{
				num2 = i;
			}
		}
		int index = num;
		int index2 = num2;
		KCNALCBOMGF.LNLPANGIKFA lNLPANGIKFA = FPJJFFACLGM.get_Item(num2);
		KCNALCBOMGF.LNLPANGIKFA lNLPANGIKFA2 = FPJJFFACLGM.get_Item(num);
		KCNALCBOMGF.LNLPANGIKFA lNLPANGIKFA3;
		FPJJFFACLGM.set_Item(index, lNLPANGIKFA3 = lNLPANGIKFA);
		FPJJFFACLGM.set_Item(index2, lNLPANGIKFA3 = lNLPANGIKFA2);
	}

	public static bool LOJHFLCBGLA(uint JGCHJNDCACB, uint JDOAEINPJFL, int ENPGNJGALOD)
	{
		if (ENPGNJGALOD <= 0)
		{
			return true;
		}
		CNPODNALAPB dataById = LKPKEOCIFAI.OICNMJGBONB.GetDataById(JGCHJNDCACB);
		HMGNKIMGGFL hMGNKIMGGFL = Singleton<EFEPLNMFCBB>.Instance.FEDCHJEMBIF(JDOAEINPJFL);
		if (hMGNKIMGGFL == null || dataById == null)
		{
			return false;
		}
		uint num = 0u;
		if (hMGNKIMGGFL.PHLDJPJEFPJ != null)
		{
			num = hMGNKIMGGFL.PHLDJPJEFPJ.NABIANFCOKP;
		}
		return ENPGNJGALOD <= num;
	}

	public static void DILILEAAHBH(uint ADGAEJOCILH, bool BIOFNCIAKDI, List<KCNALCBOMGF.LNLPANGIKFA> FPJJFFACLGM)
	{
		if (FPJJFFACLGM == null || !BIOFNCIAKDI)
		{
			return;
		}
		for (int i = 0; i < FPJJFFACLGM.Count; i++)
		{
			if (FPJJFFACLGM.get_Item(i).HBHJPAJAFIH == ADGAEJOCILH)
			{
				int index = i;
				int index2 = FPJJFFACLGM.Count - 1;
				KCNALCBOMGF.LNLPANGIKFA lNLPANGIKFA = FPJJFFACLGM.get_Item(FPJJFFACLGM.Count - 1);
				KCNALCBOMGF.LNLPANGIKFA lNLPANGIKFA2 = FPJJFFACLGM.get_Item(i);
				KCNALCBOMGF.LNLPANGIKFA lNLPANGIKFA3;
				FPJJFFACLGM.set_Item(index, lNLPANGIKFA3 = lNLPANGIKFA);
				FPJJFFACLGM.set_Item(index2, lNLPANGIKFA3 = lNLPANGIKFA2);
				break;
			}
		}
	}
}
