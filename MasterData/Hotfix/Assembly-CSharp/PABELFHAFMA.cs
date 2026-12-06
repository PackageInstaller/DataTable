public static class PABELFHAFMA
{
	public const int GNALFNMKEBE = 4;

	public static bool GKCIBCALDKA(MEIPFEEBMBE KMGKMBGJOCK)
	{
		if (KMGKMBGJOCK != MEIPFEEBMBE.Muzzle && KMGKMBGJOCK != MEIPFEEBMBE.Scope && KMGKMBGJOCK != MEIPFEEBMBE.Magazine)
		{
			return KMGKMBGJOCK == MEIPFEEBMBE.Stock;
		}
		return true;
	}

	public static bool LGDNFMCPAMC(MEIPFEEBMBE KMGKMBGJOCK, out EECEEHJEBJL MMCADIBLGCJ)
	{
		switch (KMGKMBGJOCK)
		{
		case MEIPFEEBMBE.Muzzle:
			MMCADIBLGCJ = EECEEHJEBJL.Muzzle;
			return true;
		case MEIPFEEBMBE.Scope:
			MMCADIBLGCJ = EECEEHJEBJL.Scope;
			return true;
		case MEIPFEEBMBE.Magazine:
			MMCADIBLGCJ = EECEEHJEBJL.Magazine;
			return true;
		case MEIPFEEBMBE.Stock:
			MMCADIBLGCJ = EECEEHJEBJL.Stock;
			return true;
		default:
			MMCADIBLGCJ = (EECEEHJEBJL)0;
			return false;
		}
	}

	public static bool NGMCCKJNFLA(MEIPFEEBMBE KMGKMBGJOCK, out int EMIODLNLOAI)
	{
		if ((uint)(KMGKMBGJOCK - 1) <= 3u)
		{
			EMIODLNLOAI = (int)(KMGKMBGJOCK - 1);
			return true;
		}
		EMIODLNLOAI = -1;
		return false;
	}

	public static bool LFNFLFFDPHD(EECEEHJEBJL MMCADIBLGCJ, out MEIPFEEBMBE KMGKMBGJOCK)
	{
		switch (MMCADIBLGCJ)
		{
		case EECEEHJEBJL.Muzzle:
			KMGKMBGJOCK = MEIPFEEBMBE.Muzzle;
			return true;
		case EECEEHJEBJL.Scope:
			KMGKMBGJOCK = MEIPFEEBMBE.Scope;
			return true;
		case EECEEHJEBJL.Magazine:
			KMGKMBGJOCK = MEIPFEEBMBE.Magazine;
			return true;
		case EECEEHJEBJL.Stock:
			KMGKMBGJOCK = MEIPFEEBMBE.Stock;
			return true;
		default:
			KMGKMBGJOCK = MEIPFEEBMBE.None;
			return false;
		}
	}

	public static bool CJLECFGGPBF(int PELGCNGHDID, out MEIPFEEBMBE KMGKMBGJOCK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)((double[])/*Error near IL_0005: Stack underflow*/)[-15] != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public static bool NDEPNECBBHF(MEIPFEEBMBE KMGKMBGJOCK, out int PELGCNGHDID)
	{
		if (!LGDNFMCPAMC(KMGKMBGJOCK, out var MMCADIBLGCJ))
		{
			PELGCNGHDID = -1;
			return false;
		}
		PELGCNGHDID = (int)(MMCADIBLGCJ - 1);
		if (PELGCNGHDID >= 0)
		{
			return PELGCNGHDID < 4;
		}
		return false;
	}

	public static bool NEPLBBJDGHK(int EMIODLNLOAI, out MEIPFEEBMBE KMGKMBGJOCK)
	{
		switch (EMIODLNLOAI)
		{
		case 0:
			KMGKMBGJOCK = MEIPFEEBMBE.Muzzle;
			return true;
		case 1:
			KMGKMBGJOCK = MEIPFEEBMBE.Scope;
			return true;
		case 2:
			KMGKMBGJOCK = MEIPFEEBMBE.Stock;
			return true;
		case 3:
			KMGKMBGJOCK = MEIPFEEBMBE.Magazine;
			return true;
		default:
			KMGKMBGJOCK = MEIPFEEBMBE.None;
			return false;
		}
	}
}
