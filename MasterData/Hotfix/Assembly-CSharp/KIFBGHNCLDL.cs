using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;
using UnityEngine;

public class KIFBGHNCLDL : DBHPGPJOHAO
{
	[CompilerGenerated]
	private ulong[] CGCCIIEJNCM__BackingField;

	[CompilerGenerated]
	private ulong[] EKLGNFBOPFB__BackingField;

	public HCCDCKNOLEH AHMCCOJIFHM;

	private int MHDHNHIMOFK;

	[CompilerGenerated]
	private (int, int) JAMIHIFMJFJ__BackingField = (0, 0);

	private MBKGIGNLPJN LGEAMDAKBFN;

	public NNKJABKBECL BLBAOLKJKLI;

	private DGDGLHGLCLC IAIFFMAPALJ;

	private Vector2Int AHODKMPDNEP;

	private Vector2Int HIDMHKCBMGC;

	private Vector2Int MKEMAJFGGCH;

	public override int AONBOMAEOHM => AHODKMPDNEP.x + MKEMAJFGGCH.x;

	public override int IPECNGCHNGO => HIDMHKCBMGC.x + MKEMAJFGGCH.x;

	public override int NPGHDHCADLC => AHODKMPDNEP.y + MKEMAJFGGCH.y;

	public override int FEJKEEJAKIO => HIDMHKCBMGC.y + MKEMAJFGGCH.y;

	public ulong[] OJDLLPPNELP
	{
		[CompilerGenerated]
		get
		{
			return CGCCIIEJNCM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CGCCIIEJNCM__BackingField = value;
		}
	}

	public ulong[] EIHJHOPFIBL
	{
		[CompilerGenerated]
		get
		{
			return EKLGNFBOPFB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EKLGNFBOPFB__BackingField = value;
		}
	}

	public Vector2Int ADFJIOPPCGK => MKEMAJFGGCH;

	public (int, int) CPJBMGEMODP
	{
		[CompilerGenerated]
		get
		{
			return JAMIHIFMJFJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JAMIHIFMJFJ__BackingField = value;
		}
	}

	public uint OJFFKBHGLHO(uint JFDBEBMJNEE)
	{
		return DDFBMDDBGKO.HEDBHKJPCKD((int)JFDBEBMJNEE, IPECNGCHNGO, AONBOMAEOHM, NPGHDHCADLC, MHDHNHIMOFK, 1);
	}

	public static KIFBGHNCLDL PKCAGFNOJKK(FNEMCNBIPPC FJGNLLKNIHD, DGDGLHGLCLC IAIFFMAPALJ, NNKJABKBECL BLBAOLKJKLI)
	{
		return new KIFBGHNCLDL(IAIFFMAPALJ, FJGNLLKNIHD, BLBAOLKJKLI);
	}

	private KIFBGHNCLDL(DGDGLHGLCLC NCHEKKIOBIM, FNEMCNBIPPC FJGNLLKNIHD, NNKJABKBECL LOCOPFKAMLB)
	{
		AHODKMPDNEP = new Vector2Int(FJGNLLKNIHD.OLCCKIFEKOG.BDFDDDMNJBL, FJGNLLKNIHD.OLCCKIFEKOG.AOHJHBNOAIM);
		HIDMHKCBMGC = new Vector2Int(FJGNLLKNIHD.ECFJNJHLJDG.BDFDDDMNJBL, FJGNLLKNIHD.ECFJNJHLJDG.AOHJHBNOAIM);
		IAIFFMAPALJ = NCHEKKIOBIM;
		MHDHNHIMOFK = DMAIBPDOCDD.JOFCDBFLMNO.HGCGPBKFAEK;
		RepeatedField<MECEKLKGAAF> repeatedField = FJGNLLKNIHD.CAHAOJIJBCO;
		if (repeatedField != null)
		{
			OJDLLPPNELP = new ulong[repeatedField.Count];
			for (int i = 0; i < repeatedField.Count; i++)
			{
				MECEKLKGAAF mECEKLKGAAF = repeatedField[i];
				OJDLLPPNELP[i] = mECEKLKGAAF.MDOEPDEILIN;
			}
		}
		RepeatedField<MECEKLKGAAF> repeatedField2 = FJGNLLKNIHD.HEJGMOMGFHI;
		if (repeatedField2 != null)
		{
			EIHJHOPFIBL = new ulong[repeatedField2.Count];
			for (int j = 0; j < repeatedField2.Count; j++)
			{
				MECEKLKGAAF mECEKLKGAAF2 = repeatedField2[j];
				EIHJHOPFIBL[j] = mECEKLKGAAF2.MDOEPDEILIN;
			}
		}
		BLBAOLKJKLI = LOCOPFKAMLB;
		AHMCCOJIFHM = FJGNLLKNIHD.EPPABEKNHEO;
		GGMBBFPLMHH();
	}

	public void GGMBBFPLMHH()
	{
		MKEMAJFGGCH = new Vector2Int(IAIFFMAPALJ.DGABPKALEIJ.x.MOKLNBFLMFP(), IAIFFMAPALJ.DGABPKALEIJ.z.MOKLNBFLMFP());
	}

	public uint AIDFDIJELGP(uint JFDBEBMJNEE)
	{
		return DDFBMDDBGKO.HEDBHKJPCKD((int)JFDBEBMJNEE, IPECNGCHNGO, AONBOMAEOHM, NPGHDHCADLC, MHDHNHIMOFK, IPDOOONLBFL.CHKHMIDPCPO, CPJBMGEMODP.Item1, CPJBMGEMODP.Item2);
	}
}
