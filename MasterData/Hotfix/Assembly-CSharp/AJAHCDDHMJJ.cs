using System.Collections.Generic;
using AVG3DSystem;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public class AJAHCDDHMJJ : IHHBMCADHEK
{
	private KGMCKCGNLHH LMODLELGOAC;

	private Vector3 DHBANOMEJBL;

	private GameObject KBOHPOCFKBN;

	private BIMHIAPDNGO OCOBNKEAJOB;

	public bool BGEKJGFPAPK()
	{
		if (LMODLELGOAC.CNLMPCFIHMD.FDDMBOMMIPI != MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH)
		{
			return false;
		}
		float MEEPBPJJGMN;
		return HJFIHDFHLNM.FKPEFDKAEOP(DHBANOMEJBL, out MEEPBPJJGMN);
	}

	public uint IJGFCLHOGPL()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		string text = "";
		AGHCPJJAOJM aGHCPJJAOJM;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			aGHCPJJAOJM = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(521L);
			text = aGHCPJJAOJM.KGEGBMIBGFD;
		}
		else
		{
			aGHCPJJAOJM = ((LMODLELGOAC.IHAAMANEKNM != KGMCKCGNLHH.BMBABILIBMH.Dialogue) ? LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(512L) : LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(511L));
			string arg = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ.NAHEPDAHGII.DJHKCIMONGH;
			text = string.Format(aGHCPJJAOJM.KGEGBMIBGFD, arg);
		}
		string gKLHMFMBJBG = string.Format(aGHCPJJAOJM.JIKLFKMPINJ.EFBNCCHMFCE, LMODLELGOAC.CNLMPCFIHMD.DDHPKJBACAD.EFBNCCHMFCE);
		return new List<JJMMCMGCCEC>
		{
			new JJMMCMGCCEC(this, PJGMCHGLMAD, aGHCPJJAOJM.ELICMKOKKFL, gKLHMFMBJBG, LNMAFCEEAKK.None, text)
		};
	}

	public GameObject GCOOLHFBGDC()
	{
		return KBOHPOCFKBN;
	}

	public void FNMCIBMKENJ(KIFAHDCJPML DKAFGABDJLJ)
	{
	}

	public uint ECPJNEDJIEA()
	{
		return LMODLELGOAC.OMLLHNECHED * 10000;
	}

	public bool FKFCDGLNJPK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void PJGMCHGLMAD()
	{
		LMODLELGOAC.INNBNOIPPKJ.LKDFBOPCJFK.PDGKCDAHKLK = true;
		if (LMODLELGOAC.IHAAMANEKNM == KGMCKCGNLHH.BMBABILIBMH.Dialogue)
		{
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(LMODLELGOAC.INNBNOIPPKJ.LKDFBOPCJFK);
		}
		else
		{
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(LMODLELGOAC.INNBNOIPPKJ.LKDFBOPCJFK);
		}
	}

	public bool DLIJLAAOKHN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void DMHKKDLPIBK()
	{
	}

	public void BLPDIPMOJAA()
	{
	}

	public AJAHCDDHMJJ(KGMCKCGNLHH NMHIDLMLBHE, BIMHIAPDNGO LOFIJDPCMDE)
	{
		LMODLELGOAC = NMHIDLMLBHE;
		OCOBNKEAJOB = LOFIJDPCMDE;
		DHBANOMEJBL = new Vector3((float)LMODLELGOAC.INNBNOIPPKJ.BNIGNOEECPP[0], (float)LMODLELGOAC.INNBNOIPPKJ.BNIGNOEECPP[1], (float)LMODLELGOAC.INNBNOIPPKJ.BNIGNOEECPP[2]);
		KBOHPOCFKBN = new GameObject("[DialogueInteractItem]");
		KBOHPOCFKBN.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform);
		KBOHPOCFKBN.transform.position = DHBANOMEJBL;
	}
}
