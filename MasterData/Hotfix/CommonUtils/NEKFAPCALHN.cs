using System;
using System.Runtime.CompilerServices;

public struct NEKFAPCALHN : IEquatable<NEKFAPCALHN>, IComparable<NEKFAPCALHN>, IComparable
{
	private ushort GHEOLKCJOME;

	private ushort AMGKPPCCNLE;

	private ushort NHMLOFEDMEL;

	public uint DNKINNAGKKE => (uint)(((GHEOLKCJOME ^ AMGKPPCCNLE) << 16) | (ushort)(NHMLOFEDMEL ^ AMGKPPCCNLE));

	private NEKFAPCALHN(uint NECKPKCEBJM)
	{
		this = default;
		AMGKPPCCNLE = (ushort)((NECKPKCEBJM >> 16) ^ (NECKPKCEBJM & 0xFFFF));
		AMGKPPCCNLE = (byte)((AMGKPPCCNLE >> 8) ^ (AMGKPPCCNLE & 0xFF));
		AMGKPPCCNLE = (ushort)((ushort)(AMGKPPCCNLE << 8) | AMGKPPCCNLE);
		GHEOLKCJOME = (ushort)((ushort)(NECKPKCEBJM >> 16) ^ AMGKPPCCNLE);
		NHMLOFEDMEL = (ushort)((NECKPKCEBJM & 0xFFFF) ^ AMGKPPCCNLE);
	}

	[SpecialName]
	public static bool EMJMCILLGIE(NEKFAPCALHN MDANKFBCFDK, NEKFAPCALHN KOKKONFAHHP)
	{
		return MDANKFBCFDK.CompareTo(KOKKONFAHHP) >= 0;
	}

	[SpecialName]
	public static bool EADCAHOAADH(NEKFAPCALHN MDANKFBCFDK, NEKFAPCALHN KOKKONFAHHP)
	{
		return MDANKFBCFDK.CompareTo(KOKKONFAHHP) <= 0;
	}

	[SpecialName]
	public static bool IBNIKKECHNI(NEKFAPCALHN MDANKFBCFDK, NEKFAPCALHN KOKKONFAHHP)
	{
		return !MDANKFBCFDK.Equals(KOKKONFAHHP);
	}

	[SpecialName]
	public static NEKFAPCALHN MEKONCAOKFG(uint NECKPKCEBJM)
	{
		return new NEKFAPCALHN(NECKPKCEBJM);
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is NEKFAPCALHN fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}

	public int CompareTo(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			return 1;
		}
		if (!(BPNAMLNEDMJ is NEKFAPCALHN fAGMGGJEEDO))
		{
			throw new ArgumentException("Object must be of type ObfuscatorUint");
		}
		return CompareTo(fAGMGGJEEDO);
	}

	public override int GetHashCode()
	{
		return (int)DNKINNAGKKE;
	}

	[SpecialName]
	public static uint MEKONCAOKFG(NEKFAPCALHN EKCPDOJFJFC)
	{
		return EKCPDOJFJFC.DNKINNAGKKE;
	}

	public bool Equals(NEKFAPCALHN FAGMGGJEEDO)
	{
		return FAGMGGJEEDO.DNKINNAGKKE == DNKINNAGKKE;
	}

	[SpecialName]
	public static bool DPCKPIFHMEG(NEKFAPCALHN MDANKFBCFDK, NEKFAPCALHN KOKKONFAHHP)
	{
		return MDANKFBCFDK.Equals(KOKKONFAHHP);
	}

	[SpecialName]
	public static bool FNCJFNAMCBH(NEKFAPCALHN MDANKFBCFDK, NEKFAPCALHN KOKKONFAHHP)
	{
		return MDANKFBCFDK.CompareTo(KOKKONFAHHP) > 0;
	}

	[SpecialName]
	public static bool GJFPPBMKEJA(NEKFAPCALHN MDANKFBCFDK, NEKFAPCALHN KOKKONFAHHP)
	{
		return MDANKFBCFDK.CompareTo(KOKKONFAHHP) < 0;
	}

	public int CompareTo(NEKFAPCALHN FAGMGGJEEDO)
	{
		return DNKINNAGKKE.CompareTo(FAGMGGJEEDO.DNKINNAGKKE);
	}
}
