using System;
using System.Runtime.CompilerServices;

namespace GF2.Battle.Meta;

[Serializable]
public readonly struct Unique : IEquatable<Unique>, IComparable<Unique>, IComparable
{
	public static readonly Unique Default;

	[NonSerialized]
	public readonly long ID;

	public ushort Index => (ushort)((ID >> 48) & 0xFFFF);

	public int BitId => (int)(ID & 0xFFFFFFFFu);

	public short Type => (short)((ID >>> 40) & 0xFF);

	public short Area => (short)((ID >>> 32) & 0xFF);

	public int CompareTo(Unique FAGMGGJEEDO)
	{
		return BitId.CompareTo(FAGMGGJEEDO.BitId);
	}

	public static bool HGCAIOBOLGC(long HHAILJJOAMP)
	{
		if (HHAILJJOAMP == 0L)
		{
			return true;
		}
		if ((HHAILJJOAMP & -4294967296L) == 0L)
		{
			return false;
		}
		return true;
	}

	[SpecialName]
	public static bool DPCKPIFHMEG(Unique NEBKGLLPBPC, Unique DKHAJKOJBHF)
	{
		return NEBKGLLPBPC.Equals(DKHAJKOJBHF);
	}

	[SpecialName]
	public static bool IBNIKKECHNI(Unique NEBKGLLPBPC, Unique DKHAJKOJBHF)
	{
		return !NEBKGLLPBPC.Equals(DKHAJKOJBHF);
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is Unique fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}

	public Unique(long HMOMANKODMI)
	{
		ID = HMOMANKODMI;
	}

	[SpecialName]
	public static bool FNCJFNAMCBH(Unique MDANKFBCFDK, Unique KOKKONFAHHP)
	{
		return MDANKFBCFDK.CompareTo(KOKKONFAHHP) > 0;
	}

	[SpecialName]
	public static long MEKONCAOKFG(Unique DOGCJFDKLOB)
	{
		return DOGCJFDKLOB.ID;
	}

	public override string ToString()
	{
		return "UID : " + BitId + ", 类型 : " + ((FEEBKCEFLHH)Type/*cast due to constrained. prefix*/).ToString() + " , 区域 : " + Area;
	}

	[SpecialName]
	public static bool EMJMCILLGIE(Unique MDANKFBCFDK, Unique KOKKONFAHHP)
	{
		return MDANKFBCFDK.CompareTo(KOKKONFAHHP) >= 0;
	}

	[SpecialName]
	public static Unique MEKONCAOKFG(long HHAILJJOAMP)
	{
		if (!HGCAIOBOLGC(HHAILJJOAMP))
		{
			NKPCJIMOOLG.HCACLDKOOCC("用组合ID索引时，高位没有索引信息，请检查代码");
		}
		return new Unique(HHAILJJOAMP);
	}

	public int CompareTo(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			return 1;
		}
		if (!(BPNAMLNEDMJ is Unique fAGMGGJEEDO))
		{
			throw new ArgumentException("Object must be of type Unique");
		}
		return CompareTo(fAGMGGJEEDO);
	}

	[SpecialName]
	public static bool EADCAHOAADH(Unique MDANKFBCFDK, Unique KOKKONFAHHP)
	{
		return MDANKFBCFDK.CompareTo(KOKKONFAHHP) <= 0;
	}

	public override int GetHashCode()
	{
		return ID.GetHashCode();
	}

	static Unique()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	public static bool GJFPPBMKEJA(Unique MDANKFBCFDK, Unique KOKKONFAHHP)
	{
		return MDANKFBCFDK.CompareTo(KOKKONFAHHP) < 0;
	}

	public static FEEBKCEFLHH AGIDACEKKLG(long IHCHOJFOAAJ)
	{
		return (FEEBKCEFLHH)((IHCHOJFOAAJ >>> 32) & 0xFF);
	}

	public static bool HKCCDPJNJKL(long IHCHOJFOAAJ, out Unique FJLPDJOIEAI)
	{
		if (HGCAIOBOLGC(IHCHOJFOAAJ))
		{
			FJLPDJOIEAI = new Unique(IHCHOJFOAAJ);
			return true;
		}
		FJLPDJOIEAI = default;
		return false;
	}

	public static FEEBKCEFLHH OJIMMBOMDAN(long IHCHOJFOAAJ)
	{
		return (FEEBKCEFLHH)((IHCHOJFOAAJ >>> 40) & 0xFF);
	}

	public bool KHNDLPPBBCE()
	{
		return ID == 0;
	}

	public bool Equals(Unique FAGMGGJEEDO)
	{
		return ID == FAGMGGJEEDO.ID;
	}
}
