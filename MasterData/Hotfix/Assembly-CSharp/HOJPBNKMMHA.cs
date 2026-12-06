using System;

public static class HOJPBNKMMHA
{
	public static int JIJPHBCMPGO(this NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return 0;
		}
		if (OIAPNLFMIFI.CGAPMPDELHE != null)
		{
			return OIAPNLFMIFI.CGAPMPDELHE.ODKBLGEPPDD;
		}
		if (OIAPNLFMIFI.NMKNFHAPBBA != null)
		{
			return OIAPNLFMIFI.NMKNFHAPBBA.ODKBLGEPPDD;
		}
		if (OIAPNLFMIFI.PEHCALJNMGF != null)
		{
			return OIAPNLFMIFI.PEHCALJNMGF.ODKBLGEPPDD;
		}
		return 0;
	}

	public static bool ACICCCDGLIF(this NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return true;
		}
		return OIAPNLFMIFI.LPPNHNIELOA == 0;
	}

	public static uint NDMCPDABGCC(this NJEDNGHNLKB OIAPNLFMIFI)
	{
		CMEANPILAEG cMEANPILAEG = OIAPNLFMIFI.BBNIHFNPDFO();
		if (cMEANPILAEG != null && OIAPNLFMIFI != null)
		{
			return (uint)(cMEANPILAEG.NBCBPAOLOCN * OIAPNLFMIFI.PLOJGEPEHHL);
		}
		return 0u;
	}

	public static bool MNJKNNPKNOP(this NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return false;
		}
		int num = OIAPNLFMIFI.JIJPHBCMPGO();
		if (num <= 0)
		{
			return false;
		}
		double num2 = LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG;
		int num3 = (int)Math.Floor((double)OIAPNLFMIFI.JDCCMEEPBMJ() * num2);
		int num4 = (int)Math.Floor((double)num * num2);
		return num3 < num4;
	}

	public static CMEANPILAEG BBNIHFNPDFO(this NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return null;
		}
		return LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
	}

	public static bool FFILIMEPCOO(this NJEDNGHNLKB OIAPNLFMIFI)
	{
		CMEANPILAEG cMEANPILAEG = OIAPNLFMIFI.BBNIHFNPDFO();
		if (cMEANPILAEG != null && cMEANPILAEG.GFEEDLACBNG != 0)
		{
			return !cMEANPILAEG.GAFOOCCLNFN;
		}
		return true;
	}

	public static int JDCCMEEPBMJ(this NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return 0;
		}
		if (OIAPNLFMIFI.CGAPMPDELHE != null)
		{
			return OIAPNLFMIFI.CGAPMPDELHE.FGJNLDPGLHB;
		}
		if (OIAPNLFMIFI.NMKNFHAPBBA != null)
		{
			return OIAPNLFMIFI.NMKNFHAPBBA.FGJNLDPGLHB;
		}
		if (OIAPNLFMIFI.PEHCALJNMGF != null)
		{
			return OIAPNLFMIFI.PEHCALJNMGF.FGJNLDPGLHB;
		}
		return 0;
	}

	public static KDGEDELEBBG HEOEBJJNEKH(float CJKIMHCCNEJ)
	{
		LKPKEOCIFAI.IMDLEEBPDLK.ForcePreLoadAll();
		KDGEDELEBBG kDGEDELEBBG = LKPKEOCIFAI.IMDLEEBPDLK.GetDataById(1L);
		foreach (KDGEDELEBBG item in LKPKEOCIFAI.IMDLEEBPDLK.GetList())
		{
			if ((float)item.CPBPFDKKJGN < CJKIMHCCNEJ * 100f && (kDGEDELEBBG == null || kDGEDELEBBG.CPBPFDKKJGN < item.CPBPFDKKJGN))
			{
				kDGEDELEBBG = item;
			}
		}
		return kDGEDELEBBG;
	}

	public static OIJFLKHENML DGCLFFFHGPI(this NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return null;
		}
		return LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true);
	}

	public static LGKMAACCKOO MKLHIFDIEGK(this NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return LGKMAACCKOO.None;
		}
		return (LGKMAACCKOO)(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OIAPNLFMIFI.LPPNHNIELOA, ignoreEmpty: true)?.PAPJDGEPNMB ?? 0);
	}
}
