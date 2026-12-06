using System.Collections.Generic;

[LCKEAHJOPBF(ONHPIAFNBKA.No)]
public class FKLGDKPLALF
{
	private readonly EHNIBHBBONK PCOCGHOCADA;

	private uint MFKKFNICMBD;

	private bool NGIFPONGBKL;

	private readonly ulong KKCEFCMAOEJ;

	private readonly DLPPKGMLIID DJHACLJMMPD;

	public readonly Dictionary<uint, uint> MFBLBECMLFK = new Dictionary<uint, uint>();

	public readonly List<uint> IPOLIIDKOEJ = new List<uint>();

	public static string NDPKCGCDPKM = "newRemouldChip";

	private uint HKMMJCGLIEP;

	public ulong EJNJEKKMDMC => KKCEFCMAOEJ;

	public uint EEIHHPDOLBF => PCOCGHOCADA.BJHIGAPDGBP;

	public uint IILPPJKCLIO => PCOCGHOCADA.IILPPJKCLIO;

	public uint MJDEHHHEIJJ => PCOCGHOCADA.PKCGOFDNHPM;

	public string MOLMKCBPIAH => NFOHNMBCPAM();

	public uint AAFADPIBLFO => MFKKFNICMBD;

	public bool CJDBGAAANPA => NGIFPONGBKL;

	public uint NLCEOGLCJCH => PCOCGHOCADA.NLCEOGLCJCH;

	public uint OKFIDNJMIKI
	{
		get
		{
			if (HKMMJCGLIEP == 0 && DJHACLJMMPD != null && DJHACLJMMPD.GGHLAMLOCNK.Count > 1)
			{
				uint num = DJHACLJMMPD.GGHLAMLOCNK[1];
				NKIPIDONODB dataById = LKPKEOCIFAI.JHPPBKAKDBO.GetDataById(num);
				if (dataById != null)
				{
					HKMMJCGLIEP = dataById.NLCEOGLCJCH;
				}
			}
			return HKMMJCGLIEP;
		}
	}

	public string GPCAEFFCAME => JPKBLHJDOAI.MEKONCAOKFG(PCOCGHOCADA.MOLMKCBPIAH);

	public static FKLGDKPLALF BBJBNKEIBMN(FKLGDKPLALF AMHNIIGKHFH)
	{
		FKLGDKPLALF fKLGDKPLALF = new FKLGDKPLALF(AMHNIIGKHFH.DJHACLJMMPD);
		fKLGDKPLALF.CJNFIBJCGGM(AMHNIIGKHFH.AAFADPIBLFO);
		fKLGDKPLALF.NGIFPONGBKL = AMHNIIGKHFH.CJDBGAAANPA;
		return fKLGDKPLALF;
	}

	public unsafe void LKLKFENIDLG(bool OLNJLCGMCGL)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: ldloc 108 (out-of-bounds)*/;
		/*Error near IL_0005: Invalid branch target*/;
	}

	private void BADCJAFOEPF()
	{
		foreach (uint item in IPOLIIDKOEJ)
		{
			NKIPIDONODB dataById = LKPKEOCIFAI.JHPPBKAKDBO.GetDataById(item, ignoreEmpty: true);
			if (dataById != null)
			{
				MFBLBECMLFK.TryGetValue(dataById.NLNIODAMACF, out var value);
				MFBLBECMLFK.set_Item(dataById.NLNIODAMACF, dataById.PKCGOFDNHPM + value);
			}
		}
	}

	private void BNNCJHMGEKP(DLPPKGMLIID JGFLCECCBDD)
	{
		IPOLIIDKOEJ.AddRange(JGFLCECCBDD.GGHLAMLOCNK);
	}

	public uint LPPJPHEEGCC()
	{
		uint num = DJHACLJMMPD.GGHLAMLOCNK[1];
		NKIPIDONODB dataById = LKPKEOCIFAI.JHPPBKAKDBO.GetDataById(num);
		MFBLBECMLFK.TryGetValue(dataById.NLNIODAMACF, out var value);
		return value;
	}

	public void CJNFIBJCGGM(uint GLMHFKJLMDP)
	{
		MFKKFNICMBD = GLMHFKJLMDP;
		DJHACLJMMPD.OMPKIALFHKL = GLMHFKJLMDP;
	}

	public uint BDMGDBJOIGB(int JFDBEBMJNEE = 1)
	{
		uint num = DJHACLJMMPD.GGHLAMLOCNK[JFDBEBMJNEE];
		return LKPKEOCIFAI.JHPPBKAKDBO.GetDataById(num).NLNIODAMACF;
	}

	public FKLGDKPLALF(DLPPKGMLIID JGFLCECCBDD)
	{
		KKCEFCMAOEJ = JGFLCECCBDD.BJHIGAPDGBP;
		MFKKFNICMBD = JGFLCECCBDD.OMPKIALFHKL;
		NGIFPONGBKL = JGFLCECCBDD.GMAAODLDPNI;
		PCOCGHOCADA = LKPKEOCIFAI.LDMGCJOJDPA.GetDataById(JGFLCECCBDD.MCGAGLHLLPG);
		DJHACLJMMPD = JGFLCECCBDD;
		BNNCJHMGEKP(JGFLCECCBDD);
		BADCJAFOEPF();
	}

	public void OEDJGFMNFME()
	{
		MFKKFNICMBD = 0u;
		DJHACLJMMPD.OMPKIALFHKL = 0u;
	}

	public void FBFCHIFCLBO()
	{
		if (FODBJDFHHJC())
		{
			PGCDLFJOLEL.JLMFMPLFJFL(NDPKCGCDPKM + EJNJEKKMDMC, 0);
		}
	}

	public static bool LEHBEBCMBCK(ulong GNJBJFIDANB)
	{
		return DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.AMDDKDDOEMO(GNJBJFIDANB);
	}

	private string NFOHNMBCPAM()
	{
		if (DJHACLJMMPD == null || DJHACLJMMPD.GGHLAMLOCNK.Count <= 1)
		{
			return "";
		}
		uint num = DJHACLJMMPD.GGHLAMLOCNK[0];
		uint num2 = DJHACLJMMPD.GGHLAMLOCNK[1];
		NKIPIDONODB dataById = LKPKEOCIFAI.JHPPBKAKDBO.GetDataById(num);
		NKIPIDONODB dataById2 = LKPKEOCIFAI.JHPPBKAKDBO.GetDataById(num2);
		if (dataById != null && dataById2 != null)
		{
			string text = "·";
			return dataById2.NFOGIEGKJFN.EFBNCCHMFCE + text + dataById.NKJEENJHGMG.EFBNCCHMFCE;
		}
		return JPKBLHJDOAI.MEKONCAOKFG(PCOCGHOCADA.LOFOELMBDBM);
	}

	public void DEBAANBBIBB()
	{
		if (!FODBJDFHHJC())
		{
			PGCDLFJOLEL.JLMFMPLFJFL(NDPKCGCDPKM + EJNJEKKMDMC, 1);
		}
	}

	public bool FODBJDFHHJC()
	{
		if (PGCDLFJOLEL.LJKDKLIKALA(NDPKCGCDPKM + EJNJEKKMDMC))
		{
			return PGCDLFJOLEL.OOCOIBFDPPE(NDPKCGCDPKM + EJNJEKKMDMC) == 1;
		}
		return true;
	}

	public unsafe void OLCIKAOHLFJ(bool OLNJLCGMCGL)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: ldloc 108 (out-of-bounds)*/;
		/*Error near IL_0005: Invalid branch target*/;
	}

	public uint HMCLILKCIGG()
	{
		uint num = DJHACLJMMPD.GGHLAMLOCNK[0];
		return LKPKEOCIFAI.JHPPBKAKDBO.GetDataById(num).NLNIODAMACF;
	}
}
