using System;
using System.Runtime.CompilerServices;

public readonly struct PAFJLEONFGO : IEquatable<PAFJLEONFGO>
{
	[CompilerGenerated]
	private readonly ushort NEEBBMGPBFL__BackingField;

	public ushort DNKINNAGKKE
	{
		[CompilerGenerated]
		get
		{
			return NEEBBMGPBFL__BackingField;
		}
	}

	[SpecialName]
	public static PAFJLEONFGO KPIDMNAKHIJ(ushort NECKPKCEBJM)
	{
		return new PAFJLEONFGO(NECKPKCEBJM);
	}

	public PAFJLEONFGO(ushort IMBDBDFDNLH)
	{
		NEEBBMGPBFL__BackingField = IMBDBDFDNLH;
	}

	[SpecialName]
	public static ushort MEKONCAOKFG(PAFJLEONFGO IHCHOJFOAAJ)
	{
		return IHCHOJFOAAJ.DNKINNAGKKE;
	}

	public override string ToString()
	{
		return DNKINNAGKKE.ToString();
	}

	public bool Equals(PAFJLEONFGO FAGMGGJEEDO)
	{
		return DNKINNAGKKE == FAGMGGJEEDO.DNKINNAGKKE;
	}

	public override int GetHashCode()
	{
		return DNKINNAGKKE.GetHashCode();
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is PAFJLEONFGO fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}
}
