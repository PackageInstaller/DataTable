using System;
using System.Runtime.CompilerServices;

public readonly struct BFPHKFOMFHD : IEquatable<BFPHKFOMFHD>
{
	[CompilerGenerated]
	private readonly long MBIOPGCDLJD__BackingField;

	[CompilerGenerated]
	private readonly int OCMEKDKEIKI__BackingField;

	public long NNABKFKCLGO
	{
		[CompilerGenerated]
		get
		{
			return MBIOPGCDLJD__BackingField;
		}
	}

	public int KAGLNDDEPJM
	{
		[CompilerGenerated]
		get
		{
			return OCMEKDKEIKI__BackingField;
		}
	}

	public override int GetHashCode()
	{
		return (NNABKFKCLGO.GetHashCode() * 397) ^ KAGLNDDEPJM;
	}

	public static BFPHKFOMFHD IHCEEPDKLDB(long FGPMAENBCIF)
	{
		return new BFPHKFOMFHD(FGPMAENBCIF, -1);
	}

	public static BFPHKFOMFHD AHOIOEFGJML(long FGPMAENBCIF, int CDOIOPBHBEM)
	{
		if (CDOIOPBHBEM < 0)
		{
			throw new ArgumentOutOfRangeException("hitIndex");
		}
		return new BFPHKFOMFHD(FGPMAENBCIF, CDOIOPBHBEM);
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is BFPHKFOMFHD fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}

	public bool Equals(BFPHKFOMFHD FAGMGGJEEDO)
	{
		if (NNABKFKCLGO == FAGMGGJEEDO.NNABKFKCLGO)
		{
			return KAGLNDDEPJM == FAGMGGJEEDO.KAGLNDDEPJM;
		}
		return false;
	}

	private BFPHKFOMFHD(long FGPMAENBCIF, int CDOIOPBHBEM)
	{
		MBIOPGCDLJD__BackingField = FGPMAENBCIF;
		OCMEKDKEIKI__BackingField = CDOIOPBHBEM;
	}
}
