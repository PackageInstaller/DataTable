using System.Collections.Generic;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public class DJDKBMMCPEL : IHHBMCADHEK
{
	private AFNDNLGEJBF GJGMAEKKIOH;

	private GameObject KBOHPOCFKBN;

	private IPBKBCBBFKC AOIBDNGNBLE;

	private uint NNOFDHGAFAH;

	private uint ODPNCKBGMLB;

	private AJKNCHEJGEA JJAFHOFCJBE;

	public void BLPDIPMOJAA()
	{
	}

	public bool DLIJLAAOKHN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public GameObject GCOOLHFBGDC()
	{
		return KBOHPOCFKBN;
	}

	public void PJGMCHGLMAD()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.DPNNBDGECDL())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802639));
			return;
		}
		JJAFHOFCJBE?.OFCHJEBIIKP();
		JJAFHOFCJBE = null;
		JJAFHOFCJBE = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.MADONAHIFDM(IDJOLHPECMD: false);
		});
		AEHEKFDGHAJ.ODMMMGHDCGH = true;
		IACAOJFHMCF lCHDHKPOFMB = new IACAOJFHMCF
		{
			OMLLHNECHED = NNOFDHGAFAH,
			IKLMPILBICA = ODPNCKBGMLB,
			JDHPJJJDKMD = (AOIBDNGNBLE == null)
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPhotoPanel, lCHDHKPOFMB);
	}

	public bool FKFCDGLNJPK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public uint ECPJNEDJIEA()
	{
		return NNOFDHGAFAH * 10000;
	}

	public void PKBKGFGNFBL(AFNDNLGEJBF JMHBBNJMMFA)
	{
		GJGMAEKKIOH = JMHBBNJMMFA;
		AOIBDNGNBLE = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(GJGMAEKKIOH.OMLLHNECHED, ignoreEmpty: true);
		NNOFDHGAFAH = GJGMAEKKIOH.OMLLHNECHED;
		ODPNCKBGMLB = GJGMAEKKIOH.IKLMPILBICA;
		KBOHPOCFKBN = GJGMAEKKIOH.AMGEEMKONGM;
	}

	public void DMHKKDLPIBK()
	{
	}

	public List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(514L);
		string gKLHMFMBJBG = string.Empty;
		if (AOIBDNGNBLE != null)
		{
			gKLHMFMBJBG = string.Format(dataById.JIKLFKMPINJ.EFBNCCHMFCE, AOIBDNGNBLE.DDHPKJBACAD.EFBNCCHMFCE);
		}
		else
		{
			GKCBAPJODHF dataById2 = LKPKEOCIFAI.DKNCNJIBOGH.GetDataById(NNOFDHGAFAH);
			if (dataById2 != null)
			{
				gKLHMFMBJBG = dataById2.DDHPKJBACAD.EFBNCCHMFCE;
			}
		}
		return new List<JJMMCMGCCEC>
		{
			new JJMMCMGCCEC(this, PJGMCHGLMAD, 514u, gKLHMFMBJBG)
		};
	}

	public uint IJGFCLHOGPL()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public DJDKBMMCPEL()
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

	public bool BGEKJGFPAPK()
	{
		if (AOIBDNGNBLE != null && AOIBDNGNBLE.FDDMBOMMIPI != MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH)
		{
			return false;
		}
		float MEEPBPJJGMN;
		return HJFIHDFHLNM.IGNMLHMBPNO(KBOHPOCFKBN, out MEEPBPJJGMN);
	}

	public void FNMCIBMKENJ(KIFAHDCJPML DKAFGABDJLJ)
	{
	}
}
