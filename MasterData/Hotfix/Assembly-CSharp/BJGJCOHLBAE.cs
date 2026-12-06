using System;
using System.Globalization;
using System.Runtime.CompilerServices;

internal readonly struct BJGJCOHLBAE : IEquatable<BJGJCOHLBAE>
{
	public readonly GMKOGKNBNCK AFCKCGOPEPP;

	public readonly LCMMKKCAJMI DKGIBBBELLD;

	public readonly ulong PMFHNCIIDAG;

	public bool AFFJPPPMDLD
	{
		get
		{
			if (PMFHNCIIDAG != 0L)
			{
				return LADAKKJCOCJ(AFCKCGOPEPP, DKGIBBBELLD);
			}
			return false;
		}
	}

	[SpecialName]
	public static bool IBNIKKECHNI(BJGJCOHLBAE MDANKFBCFDK, BJGJCOHLBAE KOKKONFAHHP)
	{
		return !MDANKFBCFDK.Equals(KOKKONFAHHP);
	}

	public bool Equals(BJGJCOHLBAE FAGMGGJEEDO)
	{
		if (AFCKCGOPEPP == FAGMGGJEEDO.AFCKCGOPEPP && DKGIBBBELLD == FAGMGGJEEDO.DKGIBBBELLD)
		{
			return PMFHNCIIDAG == FAGMGGJEEDO.PMFHNCIIDAG;
		}
		return false;
	}

	[SpecialName]
	public static bool DPCKPIFHMEG(BJGJCOHLBAE MDANKFBCFDK, BJGJCOHLBAE KOKKONFAHHP)
	{
		return MDANKFBCFDK.Equals(KOKKONFAHHP);
	}

	public static BJGJCOHLBAE NBMCFDKOGDO(uint PFFMPCEFEEN)
	{
		return AGOGFHAADHL(GMKOGKNBNCK.CustomMarker, LCMMKKCAJMI.CustomMarker, PFFMPCEFEEN);
	}

	private static bool LADAKKJCOCJ(GMKOGKNBNCK MDBGKGEPCJF, LCMMKKCAJMI AGEJEBLMIGK)
	{
		switch (AGEJEBLMIGK)
		{
		case LCMMKKCAJMI.WorldServerObject:
		case LCMMKKCAJMI.WorldLocalObject:
			if (MDBGKGEPCJF != GMKOGKNBNCK.Interact && MDBGKGEPCJF != GMKOGKNBNCK.Boss)
			{
				return MDBGKGEPCJF == GMKOGKNBNCK.Npc;
			}
			return true;
		case LCMMKKCAJMI.CustomMarker:
			return MDBGKGEPCJF == GMKOGKNBNCK.CustomMarker;
		case LCMMKKCAJMI.MapEvent:
			return MDBGKGEPCJF == GMKOGKNBNCK.Event;
		default:
			return false;
		}
	}

	private BJGJCOHLBAE(GMKOGKNBNCK MDBGKGEPCJF, LCMMKKCAJMI AGEJEBLMIGK, ulong JCHOMONDHAK)
	{
		AFCKCGOPEPP = MDBGKGEPCJF;
		DKGIBBBELLD = AGEJEBLMIGK;
		PMFHNCIIDAG = JCHOMONDHAK;
	}

	public static BJGJCOHLBAE ELOEBIKGFHH(GMKOGKNBNCK MDBGKGEPCJF, uint BELEJMIPJMO, uint MKCJOCBBDMM, uint ONJMMPNHKDL = 0u)
	{
		if (MDBGKGEPCJF != GMKOGKNBNCK.Interact && MDBGKGEPCJF != GMKOGKNBNCK.Boss && MDBGKGEPCJF != GMKOGKNBNCK.Npc)
		{
			return default;
		}
		if (MKCJOCBBDMM != 0)
		{
			return AGOGFHAADHL(MDBGKGEPCJF, LCMMKKCAJMI.WorldServerObject, MKCJOCBBDMM);
		}
		uint num = ((ONJMMPNHKDL != 0) ? ONJMMPNHKDL : BELEJMIPJMO);
		return AGOGFHAADHL(MDBGKGEPCJF, LCMMKKCAJMI.WorldLocalObject, num);
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is BJGJCOHLBAE fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (int)(((uint)((int)AFCKCGOPEPP * 397) ^ (uint)DKGIBBBELLD) * 397) ^ PMFHNCIIDAG.GetHashCode();
	}

	public static bool HLCMLHODOEA(GMKOGKNBNCK MDBGKGEPCJF, LCMMKKCAJMI AGEJEBLMIGK, string JCHOMONDHAK, out BJGJCOHLBAE JJHIEGJDPCP)
	{
		JJHIEGJDPCP = default;
		if (!LADAKKJCOCJ(MDBGKGEPCJF, AGEJEBLMIGK) || !COONPKPKIPF(JCHOMONDHAK, out var IABBDMBMPFD))
		{
			return false;
		}
		JJHIEGJDPCP = AGOGFHAADHL(MDBGKGEPCJF, AGEJEBLMIGK, IABBDMBMPFD);
		return true;
	}

	public override string ToString()
	{
		return $"{AFCKCGOPEPP}:{DKGIBBBELLD}:{PMFHNCIIDAG.ToString(CultureInfo.InvariantCulture)}";
	}

	public static BJGJCOHLBAE FCEHIDILDDF(ulong COGHMMDJFOF)
	{
		return AGOGFHAADHL(GMKOGKNBNCK.Event, LCMMKKCAJMI.MapEvent, COGHMMDJFOF);
	}

	private static BJGJCOHLBAE AGOGFHAADHL(GMKOGKNBNCK MDBGKGEPCJF, LCMMKKCAJMI AGEJEBLMIGK, ulong JCHOMONDHAK)
	{
		if (JCHOMONDHAK != 0L)
		{
			return new BJGJCOHLBAE(MDBGKGEPCJF, AGEJEBLMIGK, JCHOMONDHAK);
		}
		return default;
	}

	private static bool COONPKPKIPF(string JCHOMONDHAK, out ulong IABBDMBMPFD)
	{
		if (ulong.TryParse(JCHOMONDHAK, NumberStyles.None, CultureInfo.InvariantCulture, out IABBDMBMPFD))
		{
			return IABBDMBMPFD != 0;
		}
		return false;
	}
}
