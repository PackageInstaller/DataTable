using System;
using GF2.Battle.Meta;

internal readonly struct AECBPEBFLOP(Unique LHNLBNABPBD, int GHOANJEJADK) : IEquatable<AECBPEBFLOP>
{
	public readonly Unique APEADKEAOKF = LHNLBNABPBD;

	public readonly int ILPBKBJOJJO = GHOANJEJADK;

	public bool Equals(AECBPEBFLOP FAGMGGJEEDO)
	{
		if (APEADKEAOKF.ID == FAGMGGJEEDO.APEADKEAOKF.ID)
		{
			return ILPBKBJOJJO == FAGMGGJEEDO.ILPBKBJOJJO;
		}
		return false;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is AECBPEBFLOP fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (APEADKEAOKF.ID.GetHashCode() * 397) ^ ILPBKBJOJJO;
	}
}
