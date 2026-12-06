using System;
using System.Runtime.CompilerServices;
using GF2.FixedMath;

public class POJIACKEABB
{
	public enum EGLBDHEOEBM
	{
		Buff = 1,
		Debuff
	}

	[Flags]
	public enum ODEEFEPHOEN
	{
		None = 0,
		Owner = 1
	}

	[CompilerGenerated]
	private uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private uint DKJLJEHGOKE__BackingField;

	[CompilerGenerated]
	private uint ABDDCFAKINH__BackingField;

	public long EMJLCACDJDI;

	[CompilerGenerated]
	private long GCFDAOCNIIO__BackingField;

	public long FHGFCABIMMN;

	public fix64 PHGBEILDNCE;

	[CompilerGenerated]
	private fix64 OIPDKLFFKGF__BackingField;

	public BDMBBEEBBJP MCJPFDOOONA;

	[CompilerGenerated]
	private FAMGANGLKCF FNDPAIBMFJO__BackingField;

	[CompilerGenerated]
	private uint OBMEBDCOKPP__BackingField;

	[CompilerGenerated]
	private bool GBMEBNLCHCJ__BackingField;

	[CompilerGenerated]
	private bool ICMPFCMKIFK__BackingField;

	[CompilerGenerated]
	private ODEEFEPHOEN MCIEEBAAGIJ__BackingField;

	public uint BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EEHILFMHHOH__BackingField = value;
		}
	}

	public uint HBLLANIANHO
	{
		[CompilerGenerated]
		get
		{
			return DKJLJEHGOKE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DKJLJEHGOKE__BackingField = value;
		}
	}

	public uint MAAHNFPPCKM
	{
		[CompilerGenerated]
		get
		{
			return ABDDCFAKINH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ABDDCFAKINH__BackingField = value;
		}
	}

	public long OLHCEDOOEKK
	{
		[CompilerGenerated]
		get
		{
			return GCFDAOCNIIO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GCFDAOCNIIO__BackingField = value;
		}
	}

	public fix64 BBEMADFJCNO
	{
		[CompilerGenerated]
		get
		{
			return OIPDKLFFKGF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OIPDKLFFKGF__BackingField = value;
		}
	}

	public FAMGANGLKCF BMCFLALCNDC
	{
		[CompilerGenerated]
		get
		{
			return FNDPAIBMFJO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FNDPAIBMFJO__BackingField = value;
		}
	}

	public uint OPNLDJDHLHI
	{
		[CompilerGenerated]
		get
		{
			return OBMEBDCOKPP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OBMEBDCOKPP__BackingField = value;
		}
	}

	public bool BEGJPGPFCCG
	{
		[CompilerGenerated]
		get
		{
			return GBMEBNLCHCJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GBMEBNLCHCJ__BackingField = value;
		}
	}

	public bool IHPECKBPHOJ
	{
		[CompilerGenerated]
		get
		{
			return ICMPFCMKIFK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ICMPFCMKIFK__BackingField = value;
		}
	}

	public ODEEFEPHOEN DJNGBAPJJHK
	{
		[CompilerGenerated]
		get
		{
			return MCIEEBAAGIJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MCIEEBAAGIJ__BackingField = value;
		}
	}

	public float BKOMCGMNNGB()
	{
		return fix64.NHLIFFEIEPA(BBEMADFJCNO, PHGBEILDNCE).AEGDKGKFIEC();
	}

	public virtual void NNHHLNDPHAK(bool HLJOCLGBCMH)
	{
	}

	public void BHJJHABHLIL()
	{
	}

	public virtual bool Update(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		if (IHPECKBPHOJ || fix64.EADCAHOAADH(BBEMADFJCNO, fix64.MEKONCAOKFG(0)))
		{
			return false;
		}
		long num = DMAIBPDOCDD.LIIIFJKJDEC.BDNGJOHGKGH();
		BBEMADFJCNO = fix64.MEKONCAOKFG((float)(OLHCEDOOEKK - num) / 1000f);
		if (fix64.GJFPPBMKEJA(BBEMADFJCNO, fix64.MEKONCAOKFG(0)))
		{
			BBEMADFJCNO = fix64.MEKONCAOKFG(0);
		}
		return true;
	}

	public string JAABDEMGHDG()
	{
		return $"唯一ID:[{BJHIGAPDGBP}] 对象ID:[{HBLLANIANHO}] 表格ID:[{BMCFLALCNDC.IHCHOJFOAAJ}]";
	}

	public bool NDBJDJFBEEN(ODEEFEPHOEN NCKJEFLCKJB)
	{
		return (DJNGBAPJJHK & NCKJEFLCKJB) > ODEEFEPHOEN.None;
	}

	public bool JCFBOCMDIEM(out uint IHCHOJFOAAJ)
	{
		MBPOKPKOGME dataById = LKPKEOCIFAI.NLKKNMPGNDN.GetDataById(BJHIGAPDGBP, ignoreEmpty: true);
		if (dataById == null)
		{
			IHCHOJFOAAJ = 0u;
			return false;
		}
		IHCHOJFOAAJ = dataById.NNEBENKKCIF;
		return true;
	}

	public POJIACKEABB()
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

	public void LPGHBBNLIFA(uint IHCHOJFOAAJ, uint CCHKHABFNNM, BCPLHJFCHMC.PPNAOPCALHO.EOIPFJBGIGC PBPEAHBKIDD, long KNFENKNLFLL, long MKLGCENPBKL, uint JJDBINEHHEK, uint LAPHKKDGLKP, uint MOCNOCHBIGD)
	{
		BJHIGAPDGBP = IHCHOJFOAAJ;
		BMCFLALCNDC = LKPKEOCIFAI.ABGIDPJPBIM.GetDataById(CCHKHABFNNM);
		HBLLANIANHO = LAPHKKDGLKP;
		MAAHNFPPCKM = MOCNOCHBIGD;
		EMJLCACDJDI = KNFENKNLFLL;
		OLHCEDOOEKK = KNFENKNLFLL + MKLGCENPBKL;
		FHGFCABIMMN = MKLGCENPBKL;
		IHPECKBPHOJ = PBPEAHBKIDD == BCPLHJFCHMC.PPNAOPCALHO.EOIPFJBGIGC.Permanent;
		OPNLDJDHLHI = JJDBINEHHEK;
		PHGBEILDNCE = fix64.MEKONCAOKFG((float)FHGFCABIMMN / 1000f);
		long num = DMAIBPDOCDD.LIIIFJKJDEC.BDNGJOHGKGH();
		BBEMADFJCNO = fix64.MEKONCAOKFG((float)(OLHCEDOOEKK - num) / 1000f);
		BEGJPGPFCCG = !string.IsNullOrEmpty(BMCFLALCNDC.HJANMMINPGN);
	}

	public bool DGECABPHGNP(EGLBDHEOEBM COMOPPJNCBP)
	{
		return (ulong)BMCFLALCNDC.NPHIFIMDPEA == (ulong)COMOPPJNCBP;
	}

	public void MHMNHHGDGPL(bool HLJOCLGBCMH)
	{
		NNHHLNDPHAK(HLJOCLGBCMH);
		MCJPFDOOONA = null;
	}

	public void IOAGMPDHOMG(ODEEFEPHOEN NCKJEFLCKJB)
	{
		DJNGBAPJJHK |= NCKJEFLCKJB;
	}

	public virtual void EGHPPCJIHKA(BDMBBEEBBJP PLJIMODMACH)
	{
		MCJPFDOOONA = PLJIMODMACH;
	}

	public virtual void OOBMAFNFHCM(long KNFENKNLFLL, long MKLGCENPBKL, uint JJDBINEHHEK)
	{
		EMJLCACDJDI = KNFENKNLFLL;
		FHGFCABIMMN = MKLGCENPBKL;
		OLHCEDOOEKK = EMJLCACDJDI + MKLGCENPBKL;
		PHGBEILDNCE = fix64.MEKONCAOKFG((float)FHGFCABIMMN / 1000f);
		long num = DMAIBPDOCDD.LIIIFJKJDEC.BDNGJOHGKGH();
		BBEMADFJCNO = fix64.MEKONCAOKFG((float)(OLHCEDOOEKK - num) / 1000f);
		OPNLDJDHLHI = JJDBINEHHEK;
	}

	public void EAINOFJEDCH(ODEEFEPHOEN NCKJEFLCKJB)
	{
		DJNGBAPJJHK &= ~NCKJEFLCKJB;
	}

	public string EHCNKNLGOPP()
	{
		return HOMJKCMHFCE.OEFJKLGKDEC((int)LKPKEOCIFAI.FNDKCHDODEH.APKDIEHFOND[MAAHNFPPCKM]);
	}

	public string OOIIANCJLMP()
	{
		return TimeSpan.FromSeconds(BBEMADFJCNO.CBIDEENJCIP()).ToString("mm\\:ss");
	}

	public uint BMNGJNFCFJJ()
	{
		return BJHIGAPDGBP * 10000 + HBLLANIANHO;
	}

	public bool EJALHLBNLEA(uint PAPJDGEPNMB, out uint HGFCFIEBKEA)
	{
		if (BMCFLALCNDC == null || BMCFLALCNDC.CJDEOIKBCCP != PAPJDGEPNMB)
		{
			HGFCFIEBKEA = 0u;
			return false;
		}
		HGFCFIEBKEA = BMCFLALCNDC.AOILIMPLLND;
		if (HGFCFIEBKEA == 0)
		{
			return false;
		}
		return true;
	}
}
