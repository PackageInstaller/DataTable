using System;
using System.Runtime.CompilerServices;

public readonly struct MOJBGIBPEND : IEquatable<MOJBGIBPEND>
{
	public readonly uint AFCLBBEPFJB;

	public readonly uint POIOMCNEPKB;

	public readonly uint HEMFMDCPACK;

	public readonly uint ANKBFNFKEJO;

	[SpecialName]
	public static bool IBNIKKECHNI(MOJBGIBPEND MDANKFBCFDK, MOJBGIBPEND KOKKONFAHHP)
	{
		return !DPCKPIFHMEG(MDANKFBCFDK, KOKKONFAHHP);
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is MOJBGIBPEND fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((17 * 31 + AFCLBBEPFJB.GetHashCode()) * 31 + POIOMCNEPKB.GetHashCode()) * 31 + HEMFMDCPACK.GetHashCode()) * 31 + ANKBFNFKEJO.GetHashCode();
	}

	[SpecialName]
	public static bool DPCKPIFHMEG(MOJBGIBPEND MDANKFBCFDK, MOJBGIBPEND KOKKONFAHHP)
	{
		return MDANKFBCFDK.Equals(KOKKONFAHHP);
	}

	public override string ToString()
	{
		return $"MixRuleKey(OrgElement: {AFCLBBEPFJB}, OrgLevel: {POIOMCNEPKB}, AddElement: {HEMFMDCPACK}, AddLevel: {ANKBFNFKEJO})";
	}

	public bool Equals(MOJBGIBPEND FAGMGGJEEDO)
	{
		if (AFCLBBEPFJB == FAGMGGJEEDO.AFCLBBEPFJB && POIOMCNEPKB == FAGMGGJEEDO.POIOMCNEPKB && HEMFMDCPACK == FAGMGGJEEDO.HEMFMDCPACK)
		{
			return ANKBFNFKEJO == FAGMGGJEEDO.ANKBFNFKEJO;
		}
		return false;
	}

	public MOJBGIBPEND(uint AFCLBBEPFJB, uint POIOMCNEPKB, uint HEMFMDCPACK, uint ANKBFNFKEJO)
	{
		this.AFCLBBEPFJB = AFCLBBEPFJB;
		this.POIOMCNEPKB = POIOMCNEPKB;
		this.HEMFMDCPACK = HEMFMDCPACK;
		this.ANKBFNFKEJO = ANKBFNFKEJO;
	}
}
