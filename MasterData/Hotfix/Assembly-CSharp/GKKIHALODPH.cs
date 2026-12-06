using System;
using CommonFrameWork;

public class GKKIHALODPH : EOPCAFGGBCC
{
	public const uint HEPICAAODEH = 105u;

	public const uint OMCIOJIPJOM = 10501u;

	public const uint OOJJDFPEAAP = 10502u;

	public const uint OCDPHMBJPJM = 10503u;

	public const uint CLLLFHHJFPF = 10504u;

	public const uint EKIOBACINEM = 10505u;

	public void CHIMJKOBNFG()
	{
		if (NCGKDAENBJC())
		{
			PGCDLFJOLEL.JLMFMPLFJFL("OverSeaLobbyAnniversaryData_Lobby", 1);
		}
	}

	public GKKIHALODPH()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void EPELDLIPBPB()
	{
		if (NKJECABOOJE())
		{
			PGCDLFJOLEL.JLMFMPLFJFL("OverSeaLobbyAnniversaryData_NewSkinBox", 1);
		}
	}

	public bool ALMJKHBDDPM()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("OverSeaLobbyAnniversaryData_NewSkinGoods", 0) == 0;
	}

	public bool FHOCBLLJEOJ()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10503L);
		if (dataById == null)
		{
			return false;
		}
		if (Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(dataById.IMBDBDFDNLH))
		{
			return true;
		}
		return PGCDLFJOLEL.OOCOIBFDPPE("OverSeaLobbyAnniversaryData_LobbyActivity", 0) == 0;
	}

	public bool NCGKDAENBJC()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("OverSeaLobbyAnniversaryData_Lobby", 0) == 0;
	}

	public void KEFPCEBFHCJ()
	{
		if (GJCGBPANKJM())
		{
			PGCDLFJOLEL.JLMFMPLFJFL("OverSeaLobbyAnniversaryData_LobbyMail", 1);
		}
	}

	public void PHOGFPGLOFF()
	{
		if (ALMJKHBDDPM())
		{
			PGCDLFJOLEL.JLMFMPLFJFL("OverSeaLobbyAnniversaryData_NewSkinGoods", 1);
		}
	}

	public void GHOCFBKFHPA()
	{
		if (NJINIBLDHLL())
		{
			PGCDLFJOLEL.JLMFMPLFJFL("OverSeaLobbyAnniversaryData_LobbyStore", 1);
		}
	}

	public void NIJCKENBIHJ()
	{
	}

	public bool NJINIBLDHLL()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("OverSeaLobbyAnniversaryData_LobbyStore", 0) == 0;
	}

	public void CJEHHGKJKOJ()
	{
		if (BHNPIILMECC())
		{
			PGCDLFJOLEL.JLMFMPLFJFL("OverSeaLobbyAnniversaryData_GunMail", 1);
		}
	}

	public bool FPICHOPJCDE()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void KAFNMLMIEGH()
	{
		if (FHOCBLLJEOJ())
		{
			PGCDLFJOLEL.JLMFMPLFJFL("OverSeaLobbyAnniversaryData_LobbyActivity", 1);
		}
	}

	public bool GJCGBPANKJM()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("OverSeaLobbyAnniversaryData_LobbyMail", 0) == 0;
	}

	public bool HIIEBPJCGFN()
	{
		if (!GJCGBPANKJM() && !BHNPIILMECC() && !FHOCBLLJEOJ() && !NJINIBLDHLL() && !ALMJKHBDDPM() && !NKJECABOOJE() && !NCGKDAENBJC())
		{
			return Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("Main/LobbyDailyQuest") > 0;
		}
		return true;
	}

	public void MOEEIJKEIHH(Action OBEDKLNBJGK = null)
	{
		PLMLPBJKINB.HNGKMMPPIFM hNGKMMPPIFM = new PLMLPBJKINB.HNGKMMPPIFM();
		hNGKMMPPIFM.LBICNHFEIDA = OBEDKLNBJGK;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyWelfarePanel, hNGKMMPPIFM);
	}

	public bool NKJECABOOJE()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("OverSeaLobbyAnniversaryData_NewSkinBox", 0) == 0;
	}

	public bool BHNPIILMECC()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("OverSeaLobbyAnniversaryData_GunMail", 0) == 0;
	}
}
