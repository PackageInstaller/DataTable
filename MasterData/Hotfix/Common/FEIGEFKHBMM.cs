public static class FEIGEFKHBMM
{
	internal static bool DCLLMDKFPCA(StageSide KKPCKCLJCAJ, StageSide NLNDNKLAOEE)
	{
		if ((KKPCKCLJCAJ == StageSide.Player5) | (KKPCKCLJCAJ == StageSide.Player3))
		{
			if (NLNDNKLAOEE != StageSide.Player2)
			{
				return NLNDNKLAOEE == StageSide.Player1;
			}
			return true;
		}
		return false;
	}

	public static StageSide HJFNNPONCIM(StageSide ECPLMNIMDGH)
	{
		return ECPLMNIMDGH switch
		{
			StageSide.Player1 => StageSide.Player1 | StageSide.Player4, 
			StageSide.Player2 => StageSide.Player2, 
			StageSide.Player3 => StageSide.Player3, 
			StageSide.Player4 => StageSide.Player1 | StageSide.Player4, 
			StageSide.Player5 => StageSide.Player5, 
			_ => StageSide.NAN, 
		};
	}

	public static bool GFIGKAKFCPE(StageSide ACCGGGPIHAM, StageSide FMDHHEJLPML, int AHBDNJBNMKM)
	{
		if (AHBDNJBNMKM != 0)
		{
			return AHBDNJBNMKM == (OOGGGLJHJKG(ACCGGGPIHAM, FMDHHEJLPML) ? 1 : 2);
		}
		return true;
	}

	public static bool KNHLHBEEDKK(StageSide PNFHNANPDMG, StageSide GGNMENPODEC)
	{
		switch (PNFHNANPDMG)
		{
		case StageSide.Player1:
			if (GGNMENPODEC != StageSide.Player1)
			{
				return GGNMENPODEC == StageSide.Player4;
			}
			return true;
		case StageSide.Player2:
			return GGNMENPODEC == StageSide.Player2;
		case StageSide.Player3:
			return GGNMENPODEC == StageSide.Player3;
		case StageSide.Player4:
			if (GGNMENPODEC != StageSide.Player4)
			{
				return GGNMENPODEC == StageSide.Player1;
			}
			return true;
		case StageSide.Player5:
			return GGNMENPODEC == StageSide.Player5;
		default:
			return false;
		}
	}

	public static bool OOGGGLJHJKG(StageSide PNFHNANPDMG, StageSide GGNMENPODEC)
	{
		switch (PNFHNANPDMG)
		{
		case StageSide.Player1:
			if (GGNMENPODEC != StageSide.Player2 && GGNMENPODEC != StageSide.Player3)
			{
				return GGNMENPODEC == StageSide.Player5;
			}
			return true;
		case StageSide.Player2:
			if (GGNMENPODEC != StageSide.Player1 && GGNMENPODEC != StageSide.Player3 && GGNMENPODEC != StageSide.Player4)
			{
				return GGNMENPODEC == StageSide.Player5;
			}
			return true;
		case StageSide.Player3:
			if (GGNMENPODEC != StageSide.Player1 && GGNMENPODEC != StageSide.Player2 && GGNMENPODEC != StageSide.Player4)
			{
				return GGNMENPODEC == StageSide.Player5;
			}
			return true;
		case StageSide.Player4:
			if (GGNMENPODEC != StageSide.Player2 && GGNMENPODEC != StageSide.Player3)
			{
				return GGNMENPODEC == StageSide.Player5;
			}
			return true;
		case StageSide.Player5:
			return GGNMENPODEC != StageSide.Player5;
		default:
			return false;
		}
	}

	internal static bool PGLIHOCDCLO(KPMGCBPIFBH JKNJPNHNFMA, KPMGCBPIFBH IEELGIJIDAL)
	{
		if (JKNJPNHNFMA == null || IEELGIJIDAL == null)
		{
			return false;
		}
		KIGIFPPMDJM kIGIFPPMDJM = null;
		if (IEELGIJIDAL.CIDMEPDFGNC(out MMLFBPDHPKM AAKDAINNPBB))
		{
			kIGIFPPMDJM = AAKDAINNPBB.LCJGEJKPIFD;
		}
		if (IEELGIJIDAL.HPMLIOLJFFH == StageSide.Player4 && JKNJPNHNFMA.HPMLIOLJFFH == StageSide.Player1 && kIGIFPPMDJM != null)
		{
			return kIGIFPPMDJM.FHMCEHHFFJF;
		}
		return false;
	}

	internal static bool JLDGECCJPBH(this KPMGCBPIFBH ENIPNLNMCMH, KPMGCBPIFBH FAGMGGJEEDO)
	{
		return OOGGGLJHJKG(ENIPNLNMCMH.HPMLIOLJFFH, FAGMGGJEEDO.HPMLIOLJFFH);
	}

	internal static bool AJIBBKILHLI(StageSide KKPCKCLJCAJ, StageSide NLNDNKLAOEE)
	{
		if ((KKPCKCLJCAJ == StageSide.Player5) | (KKPCKCLJCAJ == StageSide.Player3))
		{
			return NLNDNKLAOEE == StageSide.Player2;
		}
		return false;
	}

	internal static bool KNHLHBEEDKK(this KPMGCBPIFBH ENIPNLNMCMH, StageSide NLNDNKLAOEE)
	{
		return KNHLHBEEDKK(ENIPNLNMCMH.HPMLIOLJFFH, NLNDNKLAOEE);
	}

	internal static bool JLDGECCJPBH(this KPMGCBPIFBH ENIPNLNMCMH, StageSide NLNDNKLAOEE)
	{
		return OOGGGLJHJKG(ENIPNLNMCMH.HPMLIOLJFFH, NLNDNKLAOEE);
	}

	internal static bool KNHLHBEEDKK(this KPMGCBPIFBH ENIPNLNMCMH, KPMGCBPIFBH FAGMGGJEEDO)
	{
		return KNHLHBEEDKK(ENIPNLNMCMH.HPMLIOLJFFH, FAGMGGJEEDO.HPMLIOLJFFH);
	}

	public static StageSide GIDOKNDIBFL(StageSide ECPLMNIMDGH)
	{
		return ECPLMNIMDGH switch
		{
			StageSide.Player1 => StageSide.Player2 | StageSide.Player3 | StageSide.Player5, 
			StageSide.Player2 => StageSide.Player1 | StageSide.Player3 | StageSide.Player4 | StageSide.Player5, 
			StageSide.Player3 => StageSide.Player1 | StageSide.Player2 | StageSide.Player4 | StageSide.Player5, 
			StageSide.Player4 => StageSide.Player2 | StageSide.Player3 | StageSide.Player5, 
			StageSide.Player5 => StageSide.Player1 | StageSide.Player2 | StageSide.Player3 | StageSide.Player4, 
			_ => StageSide.NAN, 
		};
	}
}
