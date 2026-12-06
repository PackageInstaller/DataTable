using System;
using System.Runtime.CompilerServices;
using IWanna;
using UnityEngine;

public class CEJOAJIBBKA : GPKCGBMBCFN, BBDLMJHBGNJ, KEACCMCJOOH
{
	[CompilerGenerated]
	private Action DANBDNCODGE__BackingField;

	private JCBJLMJPPFG GNOCNGONDJI;

	private int IMMJDDPMPDO;

	private bool DLPLOAGPAPN;

	private Transform NMMILDIJDLE;

	private Vector3 OPADFCOKLIM;

	private Vector3 NLEPJEHDPIN;

	private Quaternion LLKOLAIIBDB;

	private Action<Actor> PEPOHOFGAAB;

	private object GADOOBILDBI;

	public Action LCJPHCHEHGO
	{
		[CompilerGenerated]
		get
		{
			return DANBDNCODGE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DANBDNCODGE__BackingField = value;
		}
	}

	public void NIJCKENBIHJ()
	{
		GGMBBFPLMHH();
	}

	public void ANGNGENECDN(object LCHDHKPOFMB)
	{
		GADOOBILDBI = LCHDHKPOFMB;
	}

	public static CEJOAJIBBKA KIOMHMGBHLJ(JCBJLMJPPFG MOOIAKONNFG, int PNNMKIICJPD = -1, Action NBMEINEPCOJ = null)
	{
		CEJOAJIBBKA cEJOAJIBBKA = BFBOFABHFJK.KIOMHMGBHLJ<CEJOAJIBBKA>();
		cEJOAJIBBKA.LCJPHCHEHGO = NBMEINEPCOJ;
		cEJOAJIBBKA.GNOCNGONDJI = MOOIAKONNFG;
		cEJOAJIBBKA.IMMJDDPMPDO = PNNMKIICJPD;
		return cEJOAJIBBKA;
	}

	public CEJOAJIBBKA()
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

	public void DMAAFHLMHFM(Action<Actor> JJKNCOLEFOO)
	{
		PEPOHOFGAAB = JJKNCOLEFOO;
	}

	public void DGFCIHCNDKP()
	{
		DLPLOAGPAPN = true;
		KNMCDFIADBI.IMEHFOJFKKB.HBADCEFODGB(this);
	}

	public void GGMBBFPLMHH()
	{
		GNOCNGONDJI = (JCBJLMJPPFG)0;
		IMMJDDPMPDO = 0;
		DLPLOAGPAPN = false;
		LCJPHCHEHGO = null;
		NMMILDIJDLE = null;
		PEPOHOFGAAB = null;
		GADOOBILDBI = null;
		OPADFCOKLIM = Vector3.zero;
		NLEPJEHDPIN = Vector3.one;
		LLKOLAIIBDB = Quaternion.identity;
	}

	public void NNLHJDLIEEP(Transform FCCAIMEGIKH, Vector3 NOKKGPADENC, Vector3 OHCLPPIHFBE, Quaternion DCJKBPCJHNE)
	{
		NMMILDIJDLE = FCCAIMEGIKH;
		OPADFCOKLIM = NOKKGPADENC;
		NLEPJEHDPIN = OHCLPPIHFBE;
		LLKOLAIIBDB = DCJKBPCJHNE;
	}

	public void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		if (DLPLOAGPAPN)
		{
			Actor actor = MBBBKJALPHC.JCOAMEFCCJG<Actor>(GNOCNGONDJI, IMMJDDPMPDO, NMMILDIJDLE, OPADFCOKLIM, NLEPJEHDPIN, LLKOLAIIBDB, GADOOBILDBI);
			IWannaBlackboardBase wannaBlackboardBase = actor.LIDAOPJEMCN<IWannaBlackboardBase>();
			if (wannaBlackboardBase != null)
			{
				wannaBlackboardBase.rebornReset = true;
			}
			PEPOHOFGAAB?.Invoke(actor);
			DLPLOAGPAPN = false;
			KNMCDFIADBI.IMEHFOJFKKB.GNCHLMIOCBK(this);
			LCJPHCHEHGO?.Invoke();
			BFBOFABHFJK.GCOIBHGFMOC(this);
		}
	}

	public bool AEACLBMCOGB()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void KDJGOAOGOLM()
	{
		KNMCDFIADBI.IMEHFOJFKKB.GNCHLMIOCBK(this);
		BFBOFABHFJK.GCOIBHGFMOC(this);
	}
}
