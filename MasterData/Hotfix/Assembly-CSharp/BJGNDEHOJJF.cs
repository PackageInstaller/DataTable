using System.Collections.Generic;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public class BJGNDEHOJJF : IHHBMCADHEK
{
	private GPDCPOHFKPD DLMPFOGOPCG;

	public void FNMCIBMKENJ(KIFAHDCJPML DKAFGABDJLJ)
	{
	}

	public uint ECPJNEDJIEA()
	{
		return DLMPFOGOPCG.GHOANJEJADK * LDOHMAOADFM.ONPCFJLBFBD;
	}

	public static void LMJMHNGCGLK()
	{
		PlayerPrefs.SetInt("HasInteractFurnitureWelcome", 1);
	}

	public void DMHKKDLPIBK()
	{
	}

	public void PJGMCHGLMAD()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyWelcomeEventSetDialog);
		LMJMHNGCGLK();
	}

	public bool FKFCDGLNJPK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public uint IJGFCLHOGPL()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static bool MGDKPEOBAAL()
	{
		return PlayerPrefs.GetInt("HasInteractFurnitureWelcome") == 0;
	}

	public void PKBKGFGNFBL(GPDCPOHFKPD OLFNFBHBBGC)
	{
		DLMPFOGOPCG = OLFNFBHBBGC;
	}

	public bool BGEKJGFPAPK()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LNMFLPBIOAN || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Normal)
		{
			return false;
		}
		float MEEPBPJJGMN;
		if (DLMPFOGOPCG != null)
		{
			return HJFIHDFHLNM.DMAJDNGIHPD(DLMPFOGOPCG, out MEEPBPJJGMN);
		}
		return false;
	}

	public List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		LNMAFCEEAKK jGLDNCBICLO = (MGDKPEOBAAL() ? LNMAFCEEAKK.NewRedPoint : LNMAFCEEAKK.None);
		return new List<JJMMCMGCCEC>
		{
			new JJMMCMGCCEC(this, PJGMCHGLMAD, 622u, null, jGLDNCBICLO)
		};
	}

	public void BLPDIPMOJAA()
	{
	}

	public BJGNDEHOJJF()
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

	public bool DLIJLAAOKHN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public GameObject GCOOLHFBGDC()
	{
		return DLMPFOGOPCG.LLJMDMEOLKJ;
	}
}
