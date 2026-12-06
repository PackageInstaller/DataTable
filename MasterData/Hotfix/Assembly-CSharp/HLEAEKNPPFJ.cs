using System;

public static class HLEAEKNPPFJ
{
	private const string DGAGHMHKPLI = "DarkovLootBpRecommendShown_{0}";

	private const string MGLDFBGGMLH = "DarkovLootWallSeen_{0}_{1}";

	public static void ANGKJFIBIAH(uint ACOMAGONNML)
	{
		OGFHDNOBEDN(ACOMAGONNML);
		PGCDLFJOLEL.HOFNHGOGACB("DarkovLootBpRecommendShown_{0}", true, ACOMAGONNML);
	}

	private static void OGFHDNOBEDN(uint ACOMAGONNML)
	{
		if (ACOMAGONNML == 0)
		{
			throw new ArgumentOutOfRangeException("seasonId");
		}
	}

	public static bool OOHJLCPMCIP(uint ACOMAGONNML)
	{
		OGFHDNOBEDN(ACOMAGONNML);
		return PGCDLFJOLEL.HMJGALHBBFB("DarkovLootBpRecommendShown_{0}", false, ACOMAGONNML);
	}

	private static void PILMFKNBBIB(uint ACOMAGONNML, uint IOFIAEPHKGL)
	{
		OGFHDNOBEDN(ACOMAGONNML);
		if (IOFIAEPHKGL == 0)
		{
			throw new ArgumentOutOfRangeException("wallId");
		}
	}

	public static bool DNIJMLCPPKN(uint ACOMAGONNML, uint IOFIAEPHKGL)
	{
		PILMFKNBBIB(ACOMAGONNML, IOFIAEPHKGL);
		return PGCDLFJOLEL.HMJGALHBBFB("DarkovLootWallSeen_{0}_{1}", false, ACOMAGONNML, IOFIAEPHKGL);
	}

	public static void KKCOPPDCPOL(uint ACOMAGONNML, uint IOFIAEPHKGL)
	{
		PILMFKNBBIB(ACOMAGONNML, IOFIAEPHKGL);
		PGCDLFJOLEL.HOFNHGOGACB("DarkovLootWallSeen_{0}_{1}", true, ACOMAGONNML, IOFIAEPHKGL);
	}
}
