using System.Collections.Generic;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public class KNLNEGEKAEH : IHHBMCADHEK
{
	private GPDCPOHFKPD DLMPFOGOPCG;

	private List<JJMMCMGCCEC> NKEFMEKFCMD = new List<JJMMCMGCCEC>();

	private JJMMCMGCCEC MGNAOLBNMME;

	private JJMMCMGCCEC HNKMGIMEOJL;

	private JJMMCMGCCEC AJPNHBEONPJ;

	private JJMMCMGCCEC GEGMKPGNJCC;

	private JJMMCMGCCEC BOCDPCILOFK;

	public void DMHKKDLPIBK()
	{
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

	public void PKBKGFGNFBL(GPDCPOHFKPD OLFNFBHBBGC)
	{
		DLMPFOGOPCG = OLFNFBHBBGC;
		MGNAOLBNMME = new JJMMCMGCCEC(this, PJGMCHGLMAD, 624u);
		HNKMGIMEOJL = new JJMMCMGCCEC(this, PJGMCHGLMAD, 625u);
		AJPNHBEONPJ = new JJMMCMGCCEC(this, PJGMCHGLMAD, 626u);
		GEGMKPGNJCC = new JJMMCMGCCEC(this, PJGMCHGLMAD, 627u);
		BOCDPCILOFK = new JJMMCMGCCEC(this, PJGMCHGLMAD, 628u);
	}

	public uint ECPJNEDJIEA()
	{
		return DLMPFOGOPCG.GHOANJEJADK * LDOHMAOADFM.ONPCFJLBFBD;
	}

	public void PJGMCHGLMAD()
	{
		if (Singleton<ELCLECKEIGP>.Instance.KBIMHCOBFIF() == OAPCJLJDEDA.None)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyFlowerPlantingPanel);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyFlowerPlantingManagePanel);
		}
	}

	public void BLPDIPMOJAA()
	{
	}

	public bool FKFCDGLNJPK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool DLIJLAAOKHN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void FNMCIBMKENJ(KIFAHDCJPML DKAFGABDJLJ)
	{
	}

	public List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		NKEFMEKFCMD.Clear();
		switch (Singleton<ELCLECKEIGP>.Instance.KBIMHCOBFIF())
		{
		case OAPCJLJDEDA.None:
			NKEFMEKFCMD.Add(MGNAOLBNMME);
			break;
		case OAPCJLJDEDA.Growing:
			NKEFMEKFCMD.Add(HNKMGIMEOJL);
			break;
		case OAPCJLJDEDA.Mature:
			NKEFMEKFCMD.Add(AJPNHBEONPJ);
			break;
		case OAPCJLJDEDA.Withered:
			NKEFMEKFCMD.Add(GEGMKPGNJCC);
			break;
		case OAPCJLJDEDA.Dead:
			NKEFMEKFCMD.Add(BOCDPCILOFK);
			break;
		}
		return NKEFMEKFCMD;
	}

	public GameObject GCOOLHFBGDC()
	{
		return DLMPFOGOPCG.LLJMDMEOLKJ;
	}

	public uint IJGFCLHOGPL()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}
