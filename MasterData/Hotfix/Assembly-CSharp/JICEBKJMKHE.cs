using UnityEngine;

public static class JICEBKJMKHE
{
	public enum LAJLJKDMCJI
	{
		None = -1,
		_Start_ = 1,
		CafeGuidePage = _Start_,
		CafeBaristaPage = 2,
		CafeHandbookPage = 3,
		_End_ = 4
	}

	public enum HMACJDIBOHI
	{
		None = -1,
		_Start_ = 1,
		CafeTeamPage = _Start_,
		CafeCatPage = 2,
		_End_ = 3
	}

	public enum NOKKBGIJNJJ
	{
		None = -1,
		_Start_ = 1,
		CatPage = _Start_,
		GuestPage = 2,
		CafePage = 3,
		_End_ = 4
	}

	public static int IJLCFIDCIIM(LAJLJKDMCJI IEILGMKCPBD)
	{
		return IEILGMKCPBD switch
		{
			LAJLJKDMCJI._Start_ => 275120, 
			LAJLJKDMCJI.CafeBaristaPage => 275107, 
			LAJLJKDMCJI.CafeHandbookPage => 275126, 
			_ => 275107, 
		};
	}

	public static void LMHCDKGOIIN(int CONEILLICCH, int JCECOLIPJCB)
	{
		PDOCNHDPILG.NMKPEHDKKIJ(CONEILLICCH, JCECOLIPJCB);
	}

	public static Sprite BLGLGDDFLGF(NOKKBGIJNJJ IEILGMKCPBD)
	{
		return IEILGMKCPBD switch
		{
			NOKKBGIJNJJ._Start_ => APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/KittyCafe/Icon_KittyCafeOperation_Cat"), 
			NOKKBGIJNJJ.GuestPage => APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/KittyCafe/Icon_KittyCafeOperation_Guest"), 
			NOKKBGIJNJJ.CafePage => APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/KittyCafe/Icon_KittyCafeOperation_Coffee"), 
			_ => APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/KittyCafe/Icon_KittyCafeOperation_Barista"), 
		};
	}

	public static FAEPJHPADLC FFLKCKGDBHG(HMACJDIBOHI IEILGMKCPBD, Transform IIHMKDNGOAA)
	{
		return IEILGMKCPBD switch
		{
			HMACJDIBOHI._Start_ => (FAEPJHPADLC)new DJIJCIIIKAJ(IIHMKDNGOAA), 
			HMACJDIBOHI.CafeCatPage => new LIMKBKAPDAD(IIHMKDNGOAA), 
			_ => null, 
		};
	}

	public static Sprite HJEPHCDHJEG(LAJLJKDMCJI IEILGMKCPBD)
	{
		return IEILGMKCPBD switch
		{
			LAJLJKDMCJI.CafeBaristaPage => APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Sprites/KittyCafe/Operation/Img_KittyCafeOperation_BaristaSel.png"), 
			LAJLJKDMCJI._Start_ => APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Sprites/KittyCafe/Operation/Img_KittyCafeOperation_FestivalSel.png"), 
			LAJLJKDMCJI.CafeHandbookPage => APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Sprites/KittyCafe/Operation/Img_KittyCafeOperation_HandbookSel.png"), 
			_ => null, 
		};
	}

	public static int IJLCFIDCIIM(HMACJDIBOHI IEILGMKCPBD)
	{
		return IEILGMKCPBD switch
		{
			HMACJDIBOHI._Start_ => 275108, 
			HMACJDIBOHI.CafeCatPage => 275159, 
			_ => 275108, 
		};
	}

	public static NFGMGLEHCMD FFLKCKGDBHG(LAJLJKDMCJI IEILGMKCPBD, ScrollListChild IIHMKDNGOAA)
	{
		return IEILGMKCPBD switch
		{
			LAJLJKDMCJI.CafeBaristaPage => (NFGMGLEHCMD)new MHFHOMAKKEJ(IIHMKDNGOAA.JBJILGPFMHJ()), 
			LAJLJKDMCJI._Start_ => new MFNLNMMIDAP(IIHMKDNGOAA.JBJILGPFMHJ()), 
			LAJLJKDMCJI.CafeHandbookPage => new MPLGOJEAKNM(IIHMKDNGOAA.JBJILGPFMHJ()), 
			_ => null, 
		};
	}

	public static int IJLCFIDCIIM(NOKKBGIJNJJ IEILGMKCPBD)
	{
		return IEILGMKCPBD switch
		{
			NOKKBGIJNJJ._Start_ => 275127, 
			NOKKBGIJNJJ.GuestPage => 275128, 
			NOKKBGIJNJJ.CafePage => 275129, 
			_ => 274322, 
		};
	}

	public static Sprite JDMDFMBAMBI(LAJLJKDMCJI IEILGMKCPBD)
	{
		return IEILGMKCPBD switch
		{
			LAJLJKDMCJI.CafeBaristaPage => APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Sprites/KittyCafe/Operation/Img_KittyCafeOperation_Barista.png"), 
			LAJLJKDMCJI._Start_ => APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Sprites/KittyCafe/Operation/Img_KittyCafeOperation_Festival.png"), 
			LAJLJKDMCJI.CafeHandbookPage => APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Sprites/KittyCafe/Operation/Img_KittyCafeOperation_Handbook.png"), 
			_ => null, 
		};
	}

	public static CNPHHJPJIGD FFLKCKGDBHG(NOKKBGIJNJJ IEILGMKCPBD, Transform IIHMKDNGOAA)
	{
		return IEILGMKCPBD switch
		{
			NOKKBGIJNJJ._Start_ => (CNPHHJPJIGD)new ODLJHLKPBAL(IIHMKDNGOAA), 
			NOKKBGIJNJJ.GuestPage => new EFBOENENOCP(IIHMKDNGOAA), 
			NOKKBGIJNJJ.CafePage => new KLECINKFJOC(IIHMKDNGOAA), 
			_ => null, 
		};
	}

	public static Sprite BLGLGDDFLGF(HMACJDIBOHI IEILGMKCPBD)
	{
		return IEILGMKCPBD switch
		{
			HMACJDIBOHI._Start_ => APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/KittyCafe/Icon_KittyCafeOperation_Barista"), 
			HMACJDIBOHI.CafeCatPage => APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/KittyCafe/Icon_KittyCafeOperation_Worker"), 
			_ => APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/KittyCafe/Icon_KittyCafeOperation_Worker"), 
		};
	}
}
