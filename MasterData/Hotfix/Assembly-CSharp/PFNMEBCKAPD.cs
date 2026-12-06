using System;

public static class PFNMEBCKAPD
{
	public static KOEAGPKHAPC AFJMEIABAHM(KPJONADJMLO LPKBAELNKLH, uint IOFIAEPHKGL, Func<uint, int> EEACNOHOGDJ)
	{
		if (LPKBAELNKLH == null)
		{
			throw new ArgumentNullException("definition");
		}
		if (EEACNOHOGDJ == null)
		{
			throw new ArgumentNullException("getItemCount");
		}
		if (!LPKBAELNKLH.GDKHJELEOOO(IOFIAEPHKGL, out var _))
		{
			throw new ArgumentOutOfRangeException("wallId");
		}
		if (IOFIAEPHKGL != 0 && EEACNOHOGDJ(LPKBAELNKLH.HFECNFHCGGM) <= 0)
		{
			return KOEAGPKHAPC.Locked;
		}
		return KOEAGPKHAPC.Owned;
	}

	public static bool EIIEKOMJMMB(KDLPIMMJOOH MJCKAFAFJCH, KPJONADJMLO JLBPPCKLMMJ, Func<uint, int> EEACNOHOGDJ, bool GMFMADLBHMD, bool MBJABBFFPAJ)
	{
		if (!GMFMADLBHMD | MBJABBFFPAJ)
		{
			return false;
		}
		if (ELIBICFOJJE(MJCKAFAFJCH, JLBPPCKLMMJ))
		{
			return AFJMEIABAHM(JLBPPCKLMMJ, JLBPPCKLMMJ.HFECNFHCGGM, EEACNOHOGDJ) == KOEAGPKHAPC.Locked;
		}
		return false;
	}

	public static HHDMCLHLNIG JFIDGEADFDD(KDLPIMMJOOH MJCKAFAFJCH, uint ACOMAGONNML, NECCJBFEJEF LPKBAELNKLH, Func<uint, int> EEACNOHOGDJ)
	{
		if (MJCKAFAFJCH == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		if (LPKBAELNKLH == null)
		{
			throw new ArgumentNullException("definition");
		}
		if (EEACNOHOGDJ == null)
		{
			throw new ArgumentNullException("getItemCount");
		}
		if (MJCKAFAFJCH.OJKOCAHJMAD(ACOMAGONNML, LPKBAELNKLH.DDJBFOIOGCC))
		{
			return HHDMCLHLNIG.Unlocked;
		}
		if (EEACNOHOGDJ(LPKBAELNKLH.HFECNFHCGGM) <= 0)
		{
			return HHDMCLHLNIG.Locked;
		}
		return HHDMCLHLNIG.Unlockable;
	}

	public static int BFOLNCIBOCC(KDLPIMMJOOH MJCKAFAFJCH, KPJONADJMLO JLBPPCKLMMJ, Func<uint, int> EEACNOHOGDJ)
	{
		if (JLBPPCKLMMJ == null)
		{
			throw new ArgumentNullException("season");
		}
		int num = 0;
		for (int i = 0; i < JLBPPCKLMMJ.KPBHPMIPJKP.Count; i++)
		{
			if (JFIDGEADFDD(MJCKAFAFJCH, JLBPPCKLMMJ.NEHAAJCANMG, JLBPPCKLMMJ.KPBHPMIPJKP.get_Item(i), EEACNOHOGDJ) == HHDMCLHLNIG.Unlockable)
			{
				num++;
			}
		}
		return num;
	}

	public static bool NIKGBAMGDHP(KDLPIMMJOOH MJCKAFAFJCH, KPJONADJMLO JLBPPCKLMMJ, uint PKBMPMKFAMH, bool JAEEPNPPENK = false)
	{
		if (PKBMPMKFAMH == JLBPPCKLMMJ.HFECNFHCGGM)
		{
			if (!JAEEPNPPENK)
			{
				return ELIBICFOJJE(MJCKAFAFJCH, JLBPPCKLMMJ);
			}
			return true;
		}
		return false;
	}

	public static bool ELIBICFOJJE(KDLPIMMJOOH MJCKAFAFJCH, KPJONADJMLO JLBPPCKLMMJ)
	{
		if (MJCKAFAFJCH == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		if (JLBPPCKLMMJ == null)
		{
			throw new ArgumentNullException("season");
		}
		for (int i = 0; i < JLBPPCKLMMJ.KPBHPMIPJKP.Count; i++)
		{
			if (!MJCKAFAFJCH.OJKOCAHJMAD(JLBPPCKLMMJ.NEHAAJCANMG, JLBPPCKLMMJ.KPBHPMIPJKP.get_Item(i).DDJBFOIOGCC))
			{
				return false;
			}
		}
		return JLBPPCKLMMJ.KPBHPMIPJKP.Count > 0;
	}
}
