using System;
using CommonFrameWork;
using Lobby.World;
using LogEngine;

public class CBHCNJGPDFO : LIBONGKBKDI
{
	[Flags]
	private enum OIDNDDGAGAO
	{
		None = 0,
		EnterLobby = 2,
		ManagerEnable = 4,
		TutorialEnable = 8,
		All = EnterLobby | ManagerEnable | TutorialEnable
	}

	private IAAJDNAAMCI EBOHEBHGKOJ;

	private OIDNDDGAGAO BLNLMDKLPLH;

	public string KKOEHKINBAI => "LobbyTutorial";

	public bool LMJOHLCNKHD => EBOHEBHGKOJ?.LMJOHLCNKHD ?? false;

	private void BHGGDOCCCPF(OIDNDDGAGAO JPHIGEOMIND, bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			BLNLMDKLPLH |= JPHIGEOMIND;
		}
		else
		{
			BLNLMDKLPLH &= ~JPHIGEOMIND;
		}
		CIPNDGNFCLE();
	}

	public void CNPBKPOBKKB()
	{
	}

	public void JHPBPHNNDNB()
	{
		BHGGDOCCCPF(OIDNDDGAGAO.TutorialEnable, NMBFAHLNFFF: true);
	}

	public void OPHOBEECLBC()
	{
	}

	public void PFLEIHMKPJB()
	{
	}

	public void HIMGLOBHPPI()
	{
	}

	public void OCHEEHEMFOP(bool DOPNDNCHIAB)
	{
		BHGGDOCCCPF(OIDNDDGAGAO.ManagerEnable, DOPNDNCHIAB);
	}

	public void EFMIHFBCBBP()
	{
		EBOHEBHGKOJ.GCOIBHGFMOC();
		BLNLMDKLPLH = OIDNDDGAGAO.ManagerEnable;
	}

	private void CIPNDGNFCLE()
	{
		bool flag = (BLNLMDKLPLH & OIDNDDGAGAO.All) == OIDNDDGAGAO.All;
		LoggerHelper.Info(string.Format("[LobbyTutorial][Lifecycle] 状态决策 flags={0} → {1}", BLNLMDKLPLH, flag ? "齐全,激活监控" : "缺失,关闭监控"));
		if (flag)
		{
			EBOHEBHGKOJ.JHPBPHNNDNB();
		}
		else
		{
			EBOHEBHGKOJ.ILLIIPANEOH();
		}
	}

	public void KLNNOEMLAFC(bool KCILNKKMMAA)
	{
	}

	public void OGGHOLBNLHO(bool FACMABGMPMI)
	{
	}

	public void CLOLOIGJNFF()
	{
		EBOHEBHGKOJ = new IAAJDNAAMCI();
		EBOHEBHGKOJ.LPGHBBNLIFA();
		BLNLMDKLPLH = OIDNDDGAGAO.ManagerEnable;
	}

	public void DBACAELENFL()
	{
		BLNLMDKLPLH = OIDNDDGAGAO.ManagerEnable;
	}

	public void ILLIIPANEOH()
	{
		BHGGDOCCCPF(OIDNDDGAGAO.TutorialEnable, NMBFAHLNFFF: false);
	}

	public CBHCNJGPDFO()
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

	public void HDHBPLBCFEH()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
		{
			BHGGDOCCCPF(OIDNDDGAGAO.EnterLobby, NMBFAHLNFFF: true);
		}
		else
		{
			BHGGDOCCCPF(OIDNDDGAGAO.EnterLobby, NMBFAHLNFFF: false);
		}
	}

	public void HDEEKGGDAHK()
	{
	}
}
