using System;
using System.Runtime.CompilerServices;

public struct ALMNMNOGBOG : IEquatable<ALMNMNOGBOG>, IComparable<ALMNMNOGBOG>
{
	public static readonly ALMNMNOGBOG GBAGCEGMLIF = new ALMNMNOGBOG(OEMMKKMNBFF.None, -1);

	[CompilerGenerated]
	private readonly OEMMKKMNBFF HEEJDPLIMLI__BackingField;

	[CompilerGenerated]
	private readonly int CNDOBNCAPCH__BackingField;

	[CompilerGenerated]
	private readonly int NPHDANOHOEE__BackingField;

	public OEMMKKMNBFF MJIMGKGBCKN
	{
		[CompilerGenerated]
		get
		{
			return HEEJDPLIMLI__BackingField;
		}
	}

	public int DMPHBCMIKDG
	{
		[CompilerGenerated]
		get
		{
			return CNDOBNCAPCH__BackingField;
		}
	}

	public int LMNHFLJFKBE
	{
		[CompilerGenerated]
		get
		{
			return NPHDANOHOEE__BackingField;
		}
	}

	public bool IAHBOAKDDCK
	{
		get
		{
			if (MJIMGKGBCKN != OEMMKKMNBFF.None)
			{
				if (DMPHBCMIKDG >= 0)
				{
					if (MJIMGKGBCKN == OEMMKKMNBFF.WeaponPlugin)
					{
						return LMNHFLJFKBE < 0;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public bool KHIFOHEADAK => MJIMGKGBCKN == OEMMKKMNBFF.None;

	[SpecialName]
	public static bool IBNIKKECHNI(ALMNMNOGBOG MDANKFBCFDK, ALMNMNOGBOG KOKKONFAHHP)
	{
		return !MDANKFBCFDK.Equals(KOKKONFAHHP);
	}

	public ALMNMNOGBOG(OEMMKKMNBFF DFLIAOLCMKP, int MFKPKHGPOCK, int EFOPHMNABJL = -1)
	{
		HEEJDPLIMLI__BackingField = DFLIAOLCMKP;
		CNDOBNCAPCH__BackingField = MFKPKHGPOCK;
		NPHDANOHOEE__BackingField = EFOPHMNABJL;
	}

	[SpecialName]
	public static bool DPCKPIFHMEG(ALMNMNOGBOG MDANKFBCFDK, ALMNMNOGBOG KOKKONFAHHP)
	{
		return MDANKFBCFDK.Equals(KOKKONFAHHP);
	}

	public int CompareTo(ALMNMNOGBOG FAGMGGJEEDO)
	{
		int num = MJIMGKGBCKN.CompareTo(FAGMGGJEEDO.MJIMGKGBCKN);
		if (num != 0)
		{
			return num;
		}
		int num2 = DMPHBCMIKDG.CompareTo(FAGMGGJEEDO.DMPHBCMIKDG);
		if (num2 == 0)
		{
			return LMNHFLJFKBE.CompareTo(FAGMGGJEEDO.LMNHFLJFKBE);
		}
		return num2;
	}

	public override string ToString()
	{
		return $"{MJIMGKGBCKN}#{DMPHBCMIKDG}:{LMNHFLJFKBE}";
	}

	public bool Equals(ALMNMNOGBOG FAGMGGJEEDO)
	{
		if (MJIMGKGBCKN == FAGMGGJEEDO.MJIMGKGBCKN && DMPHBCMIKDG == FAGMGGJEEDO.DMPHBCMIKDG)
		{
			return LMNHFLJFKBE == FAGMGGJEEDO.LMNHFLJFKBE;
		}
		return false;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is ALMNMNOGBOG fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((((int)MJIMGKGBCKN * 397) ^ DMPHBCMIKDG) * 397) ^ LMNHFLJFKBE;
	}
}
