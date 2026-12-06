public static class ANKLBJFKOBJ
{
	public static int PLOJGEPEHHL
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public static string NFOHNMBCPAM(OEJACKPCJAB GGFKMNJJDLE)
	{
		return GGFKMNJJDLE switch
		{
			OEJACKPCJAB.Bag => HOMJKCMHFCE.OEFJKLGKDEC(2002006), 
			OEJACKPCJAB.Map => HOMJKCMHFCE.OEFJKLGKDEC(2003008), 
			OEJACKPCJAB.Health => HOMJKCMHFCE.OEFJKLGKDEC(80077), 
			OEJACKPCJAB.Quest => HOMJKCMHFCE.OEFJKLGKDEC(2007001), 
			OEJACKPCJAB.End => "End", 
			_ => HOMJKCMHFCE.OEFJKLGKDEC(2002006), 
		};
	}

	public static bool BEEBPIJDOAM(OEJACKPCJAB GGFKMNJJDLE, DFBCCPBCCKC LPFJFOBLBHP)
	{
		switch (GGFKMNJJDLE)
		{
		case OEJACKPCJAB.End:
			return LPFJFOBLBHP == DFBCCPBCCKC.Endgame;
		case OEJACKPCJAB.Quest:
			if (LPFJFOBLBHP != DFBCCPBCCKC.Endgame)
			{
				return LPFJFOBLBHP != DFBCCPBCCKC.ShootingRange;
			}
			return false;
		default:
			return true;
		}
	}

	private static bool EINHLPJAIJN(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0)
		{
			return JFDBEBMJNEE < PLOJGEPEHHL;
		}
		return false;
	}

	public static bool BNFDENEGMCN(int OFIODIIEEBC, out OEJACKPCJAB GGFKMNJJDLE)
	{
		if (!EINHLPJAIJN(OFIODIIEEBC))
		{
			GGFKMNJJDLE = OEJACKPCJAB.Bag;
			return false;
		}
		GGFKMNJJDLE = (OEJACKPCJAB)OFIODIIEEBC;
		return true;
	}
}
