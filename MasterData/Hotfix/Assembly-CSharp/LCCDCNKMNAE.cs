using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;

public class LCCDCNKMNAE : IHHBMCADHEK
{
	private JPDPOHDIMDK EGFMNILPMCB;

	private GameObject KBOHPOCFKBN;

	private IPBKBCBBFKC AOIBDNGNBLE;

	private uint NNOFDHGAFAH;

	private uint DKHHCHFJLIE;

	public void BLPDIPMOJAA()
	{
	}

	public bool DLIJLAAOKHN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public LCCDCNKMNAE()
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

	public uint ECPJNEDJIEA()
	{
		return NNOFDHGAFAH * 10000;
	}

	public List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(515L);
		POAKFPDCHCF dataById2 = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(DKHHCHFJLIE);
		LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById2.EMFLAKIJLKP[0]);
		INFPEFNEJMB iNFPEFNEJMB = null;
		iNFPEFNEJMB = ((!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing) ? Singleton<ELCLECKEIGP>.Instance.JCOMFDOMCBJ : MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ);
		string gKLHMFMBJBG = JPKBLHJDOAI.MEKONCAOKFG(AOIBDNGNBLE.DDHPKJBACAD);
		string fMEGPAFPPMG = string.Format(dataById.KGEGBMIBGFD, iNFPEFNEJMB.NAHEPDAHGII.DJHKCIMONGH);
		return new List<JJMMCMGCCEC>
		{
			new JJMMCMGCCEC(this, PJGMCHGLMAD, 515u, gKLHMFMBJBG, LNMAFCEEAKK.None, fMEGPAFPPMG)
		};
	}

	public void FNMCIBMKENJ(KIFAHDCJPML DKAFGABDJLJ)
	{
	}

	public void PKBKGFGNFBL(JPDPOHDIMDK JICNKIJKNOB)
	{
		EGFMNILPMCB = JICNKIJKNOB;
		AOIBDNGNBLE = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(EGFMNILPMCB.OMLLHNECHED);
		NNOFDHGAFAH = EGFMNILPMCB.OMLLHNECHED;
		KBOHPOCFKBN = EGFMNILPMCB.AMGEEMKONGM;
		DKHHCHFJLIE = EGFMNILPMCB.EKOGLCCPAPK;
	}

	public void PJGMCHGLMAD()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.DPNNBDGECDL())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802639));
			return;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.PartyUnlockFurniture, null, NNOFDHGAFAH);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.HHJJEBHMJPA(EGFMNILPMCB);
	}

	public bool BGEKJGFPAPK()
	{
		if (AOIBDNGNBLE.FDDMBOMMIPI != MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH)
		{
			return false;
		}
		float MEEPBPJJGMN;
		return HJFIHDFHLNM.IGNMLHMBPNO(KBOHPOCFKBN, out MEEPBPJJGMN);
	}

	public bool FKFCDGLNJPK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void DMHKKDLPIBK()
	{
	}

	public GameObject GCOOLHFBGDC()
	{
		return KBOHPOCFKBN;
	}

	public uint IJGFCLHOGPL()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}
