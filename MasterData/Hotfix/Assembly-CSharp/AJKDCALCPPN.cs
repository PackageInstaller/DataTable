using System;
using System.Runtime.CompilerServices;

public struct AJKDCALCPPN : IEquatable<AJKDCALCPPN>
{
	public GPEEPGPCJOE HHNBHBAAFBK;

	public string AIAPABOHOCK;

	public DGKDAPLGOAK BCGNDGLJCFK;

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is AJKDCALCPPN)
		{
			return Equals((AJKDCALCPPN)BPNAMLNEDMJ);
		}
		return false;
	}

	public bool Equals(AJKDCALCPPN FAGMGGJEEDO)
	{
		if (HHNBHBAAFBK == FAGMGGJEEDO.HHNBHBAAFBK && BCGNDGLJCFK == FAGMGGJEEDO.BCGNDGLJCFK)
		{
			return string.Equals(AIAPABOHOCK, FAGMGGJEEDO.AIAPABOHOCK, StringComparison.Ordinal);
		}
		return false;
	}

	public static AJKDCALCPPN KOIIOBGODOE(DGKDAPLGOAK APHNAKNEGED)
	{
		return new AJKDCALCPPN
		{
			HHNBHBAAFBK = GPEEPGPCJOE.GlobalTimeline,
			BCGNDGLJCFK = APHNAKNEGED
		};
	}

	public override int GetHashCode()
	{
		return ((((int)HHNBHBAAFBK * 397) ^ ((AIAPABOHOCK != null) ? AIAPABOHOCK.GetHashCode() : 0)) * 397) ^ (int)BCGNDGLJCFK;
	}

	[SpecialName]
	public static bool IBNIKKECHNI(AJKDCALCPPN MDANKFBCFDK, AJKDCALCPPN KOKKONFAHHP)
	{
		return !MDANKFBCFDK.Equals(KOKKONFAHHP);
	}

	public static AJKDCALCPPN IFLMEACPKGG(string PCBGAALPLEI, DGKDAPLGOAK APHNAKNEGED)
	{
		return new AJKDCALCPPN
		{
			HHNBHBAAFBK = GPEEPGPCJOE.RegionalPresentation,
			AIAPABOHOCK = PCBGAALPLEI,
			BCGNDGLJCFK = APHNAKNEGED
		};
	}

	[SpecialName]
	public static bool DPCKPIFHMEG(AJKDCALCPPN MDANKFBCFDK, AJKDCALCPPN KOKKONFAHHP)
	{
		return MDANKFBCFDK.Equals(KOKKONFAHHP);
	}
}
