public static class EEAEGFKLLGP
{
	public static bool LAADLLNOKKJ(long FDJILAAJAHE, StageSide ECPLMNIMDGH)
	{
		if (ECPLMNIMDGH != StageSide.Player1)
		{
			return false;
		}
		return true;
	}

	public static bool PPPPHBEOLMK(int IKJHNKPIFKI, StageSide KKNLLDDNIAI, StageSide JHFANBOIACB, bool JFACCPOIOOL, bool ANKJFPHEPEB, StageSide PCDLCHPJHKB, LPKHEECLCMA KKLDDNLAGHN, bool KMACDHIDHHD)
	{
		if ((!JFACCPOIOOL & ANKJFPHEPEB) && (!KMACDHIDHHD || KKLDDNLAGHN != LPKHEECLCMA.Evacuate))
		{
			return false;
		}
		switch (IKJHNKPIFKI)
		{
		case 1:
			return (KKNLLDDNIAI & JHFANBOIACB) != 0;
		case 2:
			if ((KKNLLDDNIAI & StageSide.Player1) == 0 || !FEIGEFKHBMM.KNHLHBEEDKK(PCDLCHPJHKB, JHFANBOIACB))
			{
				if ((KKNLLDDNIAI & StageSide.Player2) != 0)
				{
					return FEIGEFKHBMM.OOGGGLJHJKG(PCDLCHPJHKB, JHFANBOIACB);
				}
				return false;
			}
			return true;
		default:
			return false;
		}
	}

	public static int CIIDNIDIMLJ(int GCKBOLJDIIG, KIGIFPPMDJM MHOMGIADNBB)
	{
		return GCKBOLJDIIG switch
		{
			0 => MHOMGIADNBB.EOJEDEBMOLB, 
			-1 => 0, 
			_ => GCKBOLJDIIG, 
		};
	}

	public static bool OBHAHFGOPCM(bool EJDDOHHJIBJ, PLBOEFMNBMH EPNADLJEHFK, bool IKAGEMOMDKO, bool AGLJBLCLHKP, bool KMBNHIIFFCI, bool KHPEJLJDNOB, bool GOIPEBHMOAG)
	{
		if (EJDDOHHJIBJ && EPNADLJEHFK != PLBOEFMNBMH.Normal)
		{
			return false;
		}
		if (IKAGEMOMDKO || !GOIPEBHMOAG)
		{
			return false;
		}
		if (AGLJBLCLHKP && (!KMBNHIIFFCI | KHPEJLJDNOB))
		{
			return false;
		}
		return true;
	}

	public static bool PHMDMBOKEHP(PLBOEFMNBMH CAOJLBNFPPJ, PLBOEFMNBMH EPNADLJEHFK)
	{
		if (CAOJLBNFPPJ == PLBOEFMNBMH.Normal)
		{
			return EPNADLJEHFK == PLBOEFMNBMH.Normal;
		}
		return (EPNADLJEHFK & CAOJLBNFPPJ) != 0;
	}

	public static bool JKEOMIIFBCG(long FPDDGJCJDDA, int CCFNJIAIHMB, int NNCCABNHDEN, long FDJILAAJAHE, StageSide ECPLMNIMDGH)
	{
		if (ECPLMNIMDGH != StageSide.Player1)
		{
			return false;
		}
		if (CCFNJIAIHMB > NNCCABNHDEN && FPDDGJCJDDA == FDJILAAJAHE)
		{
			return false;
		}
		return true;
	}
}
