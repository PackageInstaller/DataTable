using System.Collections.Generic;
using CommonFrameWork;
using Lobby.World;

public class BMKACJKLGPN : KODADNOCELN
{
	private JJMMCMGCCEC PMJNGOBEMGG;

	private uint HBOENMIAGPO;

	public override void PKBKGFGNFBL(KOALNCOOKKG ELMFNGIGAFA, uint FGGOFDJBDKM, uint FCPGFIFHLFO, LEHLFIHMDPK OEGPPIBHOMI)
	{
		base.PKBKGFGNFBL(ELMFNGIGAFA, FGGOFDJBDKM, FCPGFIFHLFO, OEGPPIBHOMI);
		HBOENMIAGPO = JDMKLIPEKKE.JINJBFLIJIB(FGGOFDJBDKM, FCPGFIFHLFO);
		PMJNGOBEMGG = new JJMMCMGCCEC(this, PJGMCHGLMAD, 638u);
	}

	public override void PJGMCHGLMAD()
	{
		if (HBOENMIAGPO != 0 && KODADNOCELN.DDJOICBAOMO(638u) && LobbyHelper.DKMMAMJLFPG(FGGOFDJBDKM) && CACPDCENAFI())
		{
			CEEHLFGIPHO.FOCOBLLLNMG lCHDHKPOFMB = new CEEHLFGIPHO.FOCOBLLLNMG
			{
				FGGOFDJBDKM = FGGOFDJBDKM,
				IOFIAEPHKGL = HBOENMIAGPO,
				KKNELHKFBPJ = EPFPAGMCDPP.Customize
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEditPanelV2, lCHDHKPOFMB);
		}
	}

	public override List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		if (HBOENMIAGPO == 0 || !KODADNOCELN.DDJOICBAOMO(638u))
		{
			return new List<JJMMCMGCCEC>();
		}
		if (!LobbyHelper.DKMMAMJLFPG(FGGOFDJBDKM))
		{
			return new List<JJMMCMGCCEC>();
		}
		if (!CACPDCENAFI())
		{
			return new List<JJMMCMGCCEC>();
		}
		return new List<JJMMCMGCCEC> { PMJNGOBEMGG };
	}

	private bool CACPDCENAFI()
	{
		if (FGGOFDJBDKM != LKPKEOCIFAI.IHMIGPPBMCB.KDAHAMNMLNL)
		{
			return true;
		}
		return Singleton<KCCEOAPFOEH>.Instance.GMMMPCNBMAA();
	}

	public BMKACJKLGPN()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ~/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 52 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override bool DDJOICBAOMO()
	{
		if (!LobbyHelper.DKMMAMJLFPG(FGGOFDJBDKM))
		{
			return false;
		}
		if (!CACPDCENAFI())
		{
			return false;
		}
		return base.DDJOICBAOMO();
	}
}
