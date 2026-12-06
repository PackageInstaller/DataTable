using System;
using System.Collections.Generic;
using System.Globalization;
using CommonFrameWork;
using LogEngine;

public static class KNNEEFFOGOM
{
	public static bool FMIPCCHJBDL(uint LBDGPDDJFGL, out string NAFIFHCADIB)
	{
		NAFIFHCADIB = null;
		if (Singleton<AccountNetCmdHandler>.Instance.AAKHFCJBCFP(KOPMICJCOBG.StoreBuy, LBDGPDDJFGL))
		{
			NAFIFHCADIB = HOMJKCMHFCE.OEFJKLGKDEC(740001);
			return false;
		}
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(LBDGPDDJFGL);
		if (lDLDDKKCPLH == null)
		{
			LoggerHelper.Error($"  {LBDGPDDJFGL}   商品不存在!");
			return false;
		}
		if (lDLDDKKCPLH.GENMNOEKGOE())
		{
			NAFIFHCADIB = HOMJKCMHFCE.OEFJKLGKDEC(900009);
			return false;
		}
		if (!lDLDDKKCPLH.NHNONCOPGKP)
		{
			NAFIFHCADIB = HOMJKCMHFCE.OEFJKLGKDEC(260048);
			return false;
		}
		PKPHAFMGFLC dataById = LKPKEOCIFAI.PLHJOBIOIGC.GetDataById(lDLDDKKCPLH.LCHEENAAGGA, ignoreEmpty: true);
		if (dataById != null && !dataById.IOOMEFHFBLH(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()))
		{
			NAFIFHCADIB = HOMJKCMHFCE.OEFJKLGKDEC(260048);
			return false;
		}
		if (lDLDDKKCPLH.NGIAOPAAMNG() || lDLDDKKCPLH.NABCGPPIHOL())
		{
			NAFIFHCADIB = HOMJKCMHFCE.OEFJKLGKDEC(60007);
			return false;
		}
		return true;
	}

	public static int ALHLKBGPPFN(uint ODKBAMLOAGJ, uint MEKBCNDEDFP, IList<string> LJELOCFKHOC)
	{
		if (ODKBAMLOAGJ != 3)
		{
			return 0;
		}
		if (LJELOCFKHOC.Count > 0)
		{
			if (!uint.TryParse(LJELOCFKHOC.get_Item(0), out var _))
			{
				return 0;
			}
			DateTime dateTime = DKPKAKAEJLO.IMEHFOJFKKB.EOGHMCKBMEI();
			if (LJELOCFKHOC.Count > 2)
			{
				if (!DateTime.TryParseExact($"{LJELOCFKHOC.get_Item(1)} {LJELOCFKHOC.get_Item(2)}", "yyyyMMdd HH:mm:ss", null, DateTimeStyles.None, out var result2))
				{
					return -1;
				}
				if ((uint)(result2 - dateTime).TotalSeconds > MEKBCNDEDFP)
				{
					return 0;
				}
			}
			if (LJELOCFKHOC.Count > 4 && DateTime.TryParseExact($"{LJELOCFKHOC.get_Item(3)} {LJELOCFKHOC.get_Item(4)}", "yyyyMMdd HH:mm:ss", null, DateTimeStyles.None, out var result3))
			{
				int num = (int)(result3 - dateTime).TotalSeconds;
				if (num < MEKBCNDEDFP)
				{
					return 0;
				}
				return num - (int)MEKBCNDEDFP;
			}
			return -1;
		}
		return 0;
	}

	public static bool BFAFGGEIBIE(uint ODKBAMLOAGJ, uint MEKBCNDEDFP, IList<string> LJELOCFKHOC)
	{
		return ALHLKBGPPFN(ODKBAMLOAGJ, MEKBCNDEDFP, LJELOCFKHOC) != 0;
	}
}
