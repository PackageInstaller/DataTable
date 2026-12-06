using System;
using GF2.Data;

public class CFMFBPGFFMN
{
	protected int NFNNKCKKJDE;

	protected int DICLMIEBCOP;

	protected int LNGCIBOHHGN;

	protected int OOMIPEABAGE;

	protected int GGBMHHEBOIN;

	protected int KAELDLNJCEL;

	protected int BNMPHOJGPMO;

	protected int GMGGBKPAOGC;

	protected int AJBGGCBCALC;

	protected int HAIKEODNEHE;

	protected int FGNOLAFEAHP;

	protected int ENGNJPNONBB;

	protected int MIDPKGKJFPO;

	protected int IHNIGJLPCPD;

	protected int NHOEBIEINHJ;

	protected int GEPLPIBLAAI;

	protected int KOPOIBMKHDC;

	protected int HBGLPKELPDD;

	protected int JDOOBBJCJKK;

	protected int OKOFNCIMFOO;

	public int FEPEPHPEMFG => NFNNKCKKJDE;

	public int IFKDLLGCALO => DICLMIEBCOP;

	public int IHOCELODJMM => LNGCIBOHHGN;

	public int CABICKLHCHM => OOMIPEABAGE;

	public int PPLBABBBBBI => GGBMHHEBOIN;

	public int HCAMKFEPJJI => KAELDLNJCEL;

	public int LBCLCNJIKGI => BNMPHOJGPMO;

	public int LOKIKBMJLHO => GMGGBKPAOGC;

	public int CHNHIIPBDCA => AJBGGCBCALC;

	public int DGIPODECCKE => HAIKEODNEHE;

	public int ODGPHHMNDBH => FGNOLAFEAHP;

	public int DPMJPOOHALF => ENGNJPNONBB;

	public int HEAGADPPAGL => MIDPKGKJFPO;

	public int GNHLMDKIDIO => IHNIGJLPCPD;

	public int BCBLAFOIEGJ => NHOEBIEINHJ;

	public int NNFKEMAFNDI => GEPLPIBLAAI;

	public int PKLNNDNGDOJ => KOPOIBMKHDC;

	public int GDLGMNDDNFJ => HBGLPKELPDD;

	public int NEHEFHGFPKA => JDOOBBJCJKK;

	public int MCBHINGPBBK => OKOFNCIMFOO;

	public void BMHALFAIEDN(string LOFOELMBDBM, float IMBDBDFDNLH, bool NBLBGOJDHKI = false)
	{
		if (LOFOELMBDBM.Equals("") || LOFOELMBDBM == null)
		{
			return;
		}
		DevelopProperty developProperty = (DevelopProperty)Enum.Parse(typeof(DevelopProperty), LOFOELMBDBM);
		float num = (NBLBGOJDHKI ? (IMBDBDFDNLH * 0.001f + 1f) : IMBDBDFDNLH);
		if (developProperty <= DevelopProperty.MaxHp)
		{
			switch (developProperty)
			{
			case DevelopProperty.MaxHp:
				NFNNKCKKJDE = (NBLBGOJDHKI ? GFMath.CeilToInt(num * (float)NFNNKCKKJDE) : (NFNNKCKKJDE + (int)IMBDBDFDNLH));
				break;
			case DevelopProperty.Pow:
				GGBMHHEBOIN = (NBLBGOJDHKI ? GFMath.CeilToInt(num * (float)GGBMHHEBOIN) : (GGBMHHEBOIN + (int)IMBDBDFDNLH));
				break;
			}
			return;
		}
		switch (developProperty)
		{
		default:
			_ = 102;
			break;
		case DevelopProperty.MaxAp:
			DICLMIEBCOP = (NBLBGOJDHKI ? GFMath.CeilToInt(num * (float)DICLMIEBCOP) : (DICLMIEBCOP + (int)IMBDBDFDNLH));
			break;
		case DevelopProperty.Hit:
			KAELDLNJCEL = (NBLBGOJDHKI ? GFMath.CeilToInt(num * (float)KAELDLNJCEL) : (KAELDLNJCEL + (int)IMBDBDFDNLH));
			break;
		case DevelopProperty.Dodge:
			BNMPHOJGPMO = (NBLBGOJDHKI ? GFMath.CeilToInt(num * (float)BNMPHOJGPMO) : (BNMPHOJGPMO + (int)IMBDBDFDNLH));
			break;
		case DevelopProperty.Crit:
			GMGGBKPAOGC = (NBLBGOJDHKI ? GFMath.CeilToInt(num * (float)GMGGBKPAOGC) : (GMGGBKPAOGC + (int)IMBDBDFDNLH));
			break;
		case DevelopProperty.SuppressValue:
		case DevelopProperty.MaxWillValue:
		case DevelopProperty.CritMult:
		case DevelopProperty.Hp:
			break;
		}
	}

	protected void HHJNGINAALA(PCODPEIDJAH MIOMIMFHMJI, DNBMAADLBOI OFKAECKPDPN)
	{
		NFNNKCKKJDE = KJPIAEMBNHH.FFIDHACCMIF(MIOMIMFHMJI, OFKAECKPDPN, DevelopProperty.MaxHp);
		DICLMIEBCOP = KJPIAEMBNHH.FFIDHACCMIF(MIOMIMFHMJI, OFKAECKPDPN, DevelopProperty.MaxAp);
		GMGGBKPAOGC = KJPIAEMBNHH.FFIDHACCMIF(MIOMIMFHMJI, OFKAECKPDPN, DevelopProperty.Crit);
		GEPLPIBLAAI = KJPIAEMBNHH.FFIDHACCMIF(MIOMIMFHMJI, OFKAECKPDPN, DevelopProperty.CritMult);
		KOPOIBMKHDC = KJPIAEMBNHH.FFIDHACCMIF(MIOMIMFHMJI, OFKAECKPDPN, DevelopProperty.ScratchReduction);
		HBGLPKELPDD = KJPIAEMBNHH.FFIDHACCMIF(MIOMIMFHMJI, OFKAECKPDPN, DevelopProperty.Scratch);
	}

	public long OEEGBEFOKPK(string LOFOELMBDBM)
	{
		if (LOFOELMBDBM.Equals("") || LOFOELMBDBM == null)
		{
			return 0L;
		}
		DevelopProperty developProperty = (DevelopProperty)Enum.Parse(typeof(DevelopProperty), LOFOELMBDBM);
		long result = 0L;
		switch (developProperty)
		{
		case DevelopProperty.MaxHp:
			result = NFNNKCKKJDE;
			break;
		case DevelopProperty.Pow:
			result = GGBMHHEBOIN;
			break;
		case DevelopProperty.Hit:
			result = KAELDLNJCEL;
			break;
		case DevelopProperty.DodgePercentage:
			result = BNMPHOJGPMO;
			break;
		case DevelopProperty.Crit:
			result = GMGGBKPAOGC;
			break;
		case DevelopProperty.CritMult:
			result = GEPLPIBLAAI;
			break;
		case DevelopProperty.ScratchReduction:
			result = KOPOIBMKHDC;
			break;
		case DevelopProperty.Scratch:
			result = HBGLPKELPDD;
			break;
		}
		return result;
	}

	public CFMFBPGFFMN()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
