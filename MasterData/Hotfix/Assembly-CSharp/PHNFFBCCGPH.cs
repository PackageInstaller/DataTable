using System;
using System.Runtime.CompilerServices;

public struct PHNFFBCCGPH : IEquatable<PHNFFBCCGPH>
{
	[CompilerGenerated]
	private readonly bool IBMOJLCFDBF__BackingField;

	[CompilerGenerated]
	private readonly uint OPDCGLJGCIN__BackingField;

	[CompilerGenerated]
	private readonly bool ADPLNIKGHCL__BackingField;

	[CompilerGenerated]
	private readonly bool AHJCCBBLJAL__BackingField;

	[CompilerGenerated]
	private readonly bool DIBIAFCJIGM__BackingField;

	[CompilerGenerated]
	private readonly long NAELBHMJGKP__BackingField;

	public bool IMCEAAIMCFL
	{
		[CompilerGenerated]
		get
		{
			return IBMOJLCFDBF__BackingField;
		}
	}

	public uint OKKOOLHAJIJ
	{
		[CompilerGenerated]
		get
		{
			return OPDCGLJGCIN__BackingField;
		}
	}

	public bool MPDGLDJMIKF
	{
		[CompilerGenerated]
		get
		{
			return ADPLNIKGHCL__BackingField;
		}
	}

	public bool KCAIBCFKKON
	{
		[CompilerGenerated]
		get
		{
			return AHJCCBBLJAL__BackingField;
		}
	}

	public bool BLBAPFGKAPC
	{
		[CompilerGenerated]
		get
		{
			return DIBIAFCJIGM__BackingField;
		}
	}

	public long GHLKPKNEFNA
	{
		[CompilerGenerated]
		get
		{
			return NAELBHMJGKP__BackingField;
		}
	}

	public bool Equals(PHNFFBCCGPH FAGMGGJEEDO)
	{
		if (IMCEAAIMCFL == FAGMGGJEEDO.IMCEAAIMCFL && OKKOOLHAJIJ == FAGMGGJEEDO.OKKOOLHAJIJ && MPDGLDJMIKF == FAGMGGJEEDO.MPDGLDJMIKF && KCAIBCFKKON == FAGMGGJEEDO.KCAIBCFKKON && BLBAPFGKAPC == FAGMGGJEEDO.BLBAPFGKAPC)
		{
			return GHLKPKNEFNA == FAGMGGJEEDO.GHLKPKNEFNA;
		}
		return false;
	}

	public PHNFFBCCGPH(bool FFCKJDNJJJE, uint NLCJHAFHLMG, bool HIMBFEGPKDJ = false, bool COKOAADKOLF = false, bool PIPOEJLOHME = false, long ENJBOOIEDNL = 0L)
	{
		IBMOJLCFDBF__BackingField = FFCKJDNJJJE;
		OPDCGLJGCIN__BackingField = NLCJHAFHLMG;
		ADPLNIKGHCL__BackingField = HIMBFEGPKDJ;
		AHJCCBBLJAL__BackingField = COKOAADKOLF;
		DIBIAFCJIGM__BackingField = PIPOEJLOHME;
		NAELBHMJGKP__BackingField = ENJBOOIEDNL;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is PHNFFBCCGPH fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((((17 * 31 + IMCEAAIMCFL.GetHashCode()) * 31 + OKKOOLHAJIJ.GetHashCode()) * 31 + MPDGLDJMIKF.GetHashCode()) * 31 + KCAIBCFKKON.GetHashCode()) * 31 + BLBAPFGKAPC.GetHashCode()) * 31 + GHLKPKNEFNA.GetHashCode();
	}
}
