using System;
using System.Runtime.CompilerServices;

public struct FHHADCDIMAB : IEquatable<FHHADCDIMAB>, IComparable<FHHADCDIMAB>, IComparable
{
	private short GHEOLKCJOME;

	private short AMGKPPCCNLE;

	private short NHMLOFEDMEL;

	public int DNKINNAGKKE => ((GHEOLKCJOME ^ AMGKPPCCNLE) << 16) | (ushort)(NHMLOFEDMEL ^ AMGKPPCCNLE);

	public bool Equals(FHHADCDIMAB FAGMGGJEEDO)
	{
		return FAGMGGJEEDO.DNKINNAGKKE == DNKINNAGKKE;
	}

	[SpecialName]
	public static int MEKONCAOKFG(FHHADCDIMAB EKCPDOJFJFC)
	{
		return EKCPDOJFJFC.DNKINNAGKKE;
	}

	[SpecialName]
	public static bool IBNIKKECHNI(FHHADCDIMAB MDANKFBCFDK, FHHADCDIMAB KOKKONFAHHP)
	{
		return !MDANKFBCFDK.Equals(KOKKONFAHHP);
	}

	[SpecialName]
	public static bool DPCKPIFHMEG(FHHADCDIMAB MDANKFBCFDK, FHHADCDIMAB KOKKONFAHHP)
	{
		return MDANKFBCFDK.Equals(KOKKONFAHHP);
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is FHHADCDIMAB fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return DNKINNAGKKE;
	}

	public int CompareTo(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			return 1;
		}
		if (!(BPNAMLNEDMJ is FHHADCDIMAB fAGMGGJEEDO))
		{
			throw new ArgumentException("Object must be of type ObfuscatorInt");
		}
		return CompareTo(fAGMGGJEEDO);
	}

	[SpecialName]
	public static FHHADCDIMAB MEKONCAOKFG(int NECKPKCEBJM)
	{
		return new FHHADCDIMAB(NECKPKCEBJM);
	}

	[SpecialName]
	public static bool GJFPPBMKEJA(FHHADCDIMAB MDANKFBCFDK, FHHADCDIMAB KOKKONFAHHP)
	{
		return MDANKFBCFDK.CompareTo(KOKKONFAHHP) < 0;
	}

	private FHHADCDIMAB(int NECKPKCEBJM)
	{
		this = default;
		AMGKPPCCNLE = (short)((NECKPKCEBJM >> 16) ^ (NECKPKCEBJM & 0xFFFF));
		AMGKPPCCNLE = (byte)((AMGKPPCCNLE >> 8) ^ (AMGKPPCCNLE & 0xFF));
		AMGKPPCCNLE = (short)((short)(AMGKPPCCNLE << 8) | AMGKPPCCNLE);
		GHEOLKCJOME = (short)((short)(NECKPKCEBJM >> 16) ^ AMGKPPCCNLE);
		NHMLOFEDMEL = (short)((NECKPKCEBJM & 0xFFFF) ^ AMGKPPCCNLE);
	}

	[SpecialName]
	public static bool FNCJFNAMCBH(FHHADCDIMAB MDANKFBCFDK, FHHADCDIMAB KOKKONFAHHP)
	{
		return MDANKFBCFDK.CompareTo(KOKKONFAHHP) > 0;
	}

	[SpecialName]
	public static bool EADCAHOAADH(FHHADCDIMAB MDANKFBCFDK, FHHADCDIMAB KOKKONFAHHP)
	{
		return MDANKFBCFDK.CompareTo(KOKKONFAHHP) <= 0;
	}

	public int CompareTo(FHHADCDIMAB FAGMGGJEEDO)
	{
		return DNKINNAGKKE.CompareTo(FAGMGGJEEDO.DNKINNAGKKE);
	}

	[SpecialName]
	public static bool EMJMCILLGIE(FHHADCDIMAB MDANKFBCFDK, FHHADCDIMAB KOKKONFAHHP)
	{
		return MDANKFBCFDK.CompareTo(KOKKONFAHHP) >= 0;
	}
}
