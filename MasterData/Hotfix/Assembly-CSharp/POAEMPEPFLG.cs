using System;
using CommonFrameWork;

public class POAEMPEPFLG : EOPCAFGGBCC
{
	public const uint HEPICAAODEH = 108u;

	public const uint OOJJDFPEAAP = 10803u;

	public const uint PDNIPFCEKDP = 10802u;

	public const uint BONHHIDNELP = 10801u;

	public const uint CLLLFHHJFPF = 10805u;

	public const uint EKIOBACINEM = 10806u;

	public void MOEEIJKEIHH(Action OBEDKLNBJGK = null)
	{
		BFLFJFBBNLK.FIABLEOPIPD fIABLEOPIPD = new BFLFJFBBNLK.FIABLEOPIPD();
		fIABLEOPIPD.LBICNHFEIDA = OBEDKLNBJGK;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAnniversary2ndGachaWelfarePanel, fIABLEOPIPD);
	}

	public void AILGLBMKECG()
	{
		if (CPLDIOBFCGJ())
		{
			PGCDLFJOLEL.JLMFMPLFJFL("Anniversary2ndGachaData_SkinActivity", 1);
		}
	}

	public bool BHLDIBGMKGM()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			return false;
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyDailyMisshion))
		{
			return false;
		}
		return Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("Main/LobbyDailyQuest") > 0;
	}

	public bool NKJECABOOJE()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("Anniversary2ndGachaData_NewSkinBox", 0) == 0;
	}

	public bool NJINIBLDHLL()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("Anniversary2ndGachaData_LobbyStore", 0) == 0;
	}

	public void GHOCFBKFHPA()
	{
		if (NJINIBLDHLL())
		{
			PGCDLFJOLEL.JLMFMPLFJFL("Anniversary2ndGachaData_LobbyStore", 1);
		}
	}

	public void PHOGFPGLOFF()
	{
		if (ALMJKHBDDPM())
		{
			PGCDLFJOLEL.JLMFMPLFJFL("Anniversary2ndGachaData_NewSkinGoods", 1);
		}
	}

	public bool HIIEBPJCGFN()
	{
		if (!HIDKCAJKIHG() && !BHNPIILMECC() && !CPLDIOBFCGJ() && !NJINIBLDHLL() && !ALMJKHBDDPM() && !NKJECABOOJE() && !NCGKDAENBJC())
		{
			return BHLDIBGMKGM();
		}
		return true;
	}

	public bool NCGKDAENBJC()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("Anniversary2ndGachaData_Lobby", 0) == 0;
	}

	public void NIJCKENBIHJ()
	{
	}

	public bool HIDKCAJKIHG()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("Anniversary2ndGachaData_Buy", 0) == 0;
	}

	public void EPELDLIPBPB()
	{
		if (NKJECABOOJE())
		{
			PGCDLFJOLEL.JLMFMPLFJFL("Anniversary2ndGachaData_NewSkinBox", 1);
		}
	}

	public bool CPLDIOBFCGJ()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10802L);
		if (dataById == null)
		{
			return false;
		}
		if (Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(dataById.IMBDBDFDNLH))
		{
			return true;
		}
		return PGCDLFJOLEL.OOCOIBFDPPE("Anniversary2ndGachaData_SkinActivity", 0) == 0;
	}

	public bool ALMJKHBDDPM()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("Anniversary2ndGachaData_NewSkinGoods", 0) == 0;
	}

	public bool BHNPIILMECC()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("Anniversary2ndGachaData_GunMail", 0) == 0;
	}

	public bool FPICHOPJCDE()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void CHIMJKOBNFG()
	{
		if (NCGKDAENBJC())
		{
			PGCDLFJOLEL.JLMFMPLFJFL("Anniversary2ndGachaData_Lobby", 1);
		}
	}

	public void CJEHHGKJKOJ()
	{
		if (BHNPIILMECC())
		{
			PGCDLFJOLEL.JLMFMPLFJFL("Anniversary2ndGachaData_GunMail", 1);
		}
	}

	public void OONACDLGLFM()
	{
		if (HIDKCAJKIHG())
		{
			PGCDLFJOLEL.JLMFMPLFJFL("Anniversary2ndGachaData_Buy", 1);
		}
	}

	public POAEMPEPFLG()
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
}
