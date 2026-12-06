public static class BIHPCMDJDBK
{
	private const ulong ILBBPHMIEHF = 1uL;

	private const int GFCBAMIOIIL = 16;

	private const uint JDPJBCHALPO = 65535u;

	private const ulong PDEANKOGGEM = 1000uL;

	private const uint AJAKMKEHEMK = 0u;

	private static ulong CHNFHOBNHKF;

	public static bool CJMIODAMPAK => CHNFHOBNHKF != 0;

	public static ulong JHMIBOOBGDB(uint LICLLHBLMAP, uint KOLJEHEKCGN)
	{
		if (KOLJEHEKCGN > 65535)
		{
			KOLJEHEKCGN = 65535u;
		}
		return ((ulong)LICLLHBLMAP << 16) | KOLJEHEKCGN;
	}

	public static void JOPPJNIEDBM(ulong KJPPIOPBLNH)
	{
		CHNFHOBNHKF = KJPPIOPBLNH;
	}

	public static ulong FADCGEHCJEL(uint ALOAMFEFOGN)
	{
		return 0x100000000uL | (ulong)ALOAMFEFOGN;
	}

	public static bool KDAPIPEMEKA(uint ALOAMFEFOGN, uint LICLLHBLMAP, int CCMPLFANNPB, out ulong JGBDIPMBBDA)
	{
		JGBDIPMBBDA = 0uL;
		if (CHNFHOBNHKF == 0L || CCMPLFANNPB <= 0)
		{
			return false;
		}
		if ((ulong)CCMPLFANNPB >= 1000uL)
		{
			return true;
		}
		ulong fMPFCFGEFJB = FADCGEHCJEL(ALOAMFEFOGN);
		ulong jJHIEGJDPCP = DODHGBOGIAC.OMGGDFAGOCF(CHNFHOBNHKF, fMPFCFGEFJB);
		ulong dELPNFKDBCL = DODHGBOGIAC.LMJALADNNNK(CHNFHOBNHKF, fMPFCFGEFJB);
		ulong mDLJCPCEJCM = DODHGBOGIAC.MCHDLFOLIFB(jJHIEGJDPCP, dELPNFKDBCL, JHMIBOOBGDB(LICLLHBLMAP, 0u));
		JGBDIPMBBDA = HLCDCLGNMBP.AMDHIMNFKFJ(mDLJCPCEJCM, 1000uL);
		return JGBDIPMBBDA < (ulong)CCMPLFANNPB;
	}

	public static void GGMBBFPLMHH()
	{
		CHNFHOBNHKF = 0uL;
	}
}
