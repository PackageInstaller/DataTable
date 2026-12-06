using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;

public class GFEGKOIIDDJ : KODADNOCELN
{
	[CompilerGenerated]
	private sealed class MDCOGPMLFBF
	{
		public uint furnitureId;

		public MDCOGPMLFBF()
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

		internal void IONALCKIEOG()
		{
			CEEHLFGIPHO.FOCOBLLLNMG lCHDHKPOFMB = new CEEHLFGIPHO.FOCOBLLLNMG
			{
				FGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH,
				FCPGFIFHLFO = furnitureId,
				KKNELHKFBPJ = EPFPAGMCDPP.Ornament,
				JFALBMDDMJM = true
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEditPanelV2, lCHDHKPOFMB);
		}
	}

	private JJMMCMGCCEC PMJNGOBEMGG;

	public GFEGKOIIDDJ()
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

	public override void PKBKGFGNFBL(KOALNCOOKKG ELMFNGIGAFA, uint FGGOFDJBDKM, uint FCPGFIFHLFO, LEHLFIHMDPK OEGPPIBHOMI)
	{
		MDCOGPMLFBF CS_0024_003C_003E8__locals3 = new MDCOGPMLFBF();
		CS_0024_003C_003E8__locals3.furnitureId = FCPGFIFHLFO;
		base.PKBKGFGNFBL(ELMFNGIGAFA, FGGOFDJBDKM, CS_0024_003C_003E8__locals3.furnitureId, OEGPPIBHOMI);
		PMJNGOBEMGG = new JJMMCMGCCEC(this, () =>
		{
			CEEHLFGIPHO.FOCOBLLLNMG lCHDHKPOFMB = new CEEHLFGIPHO.FOCOBLLLNMG
			{
				FGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH,
				FCPGFIFHLFO = CS_0024_003C_003E8__locals3.furnitureId,
				KKNELHKFBPJ = EPFPAGMCDPP.Ornament,
				JFALBMDDMJM = true
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEditPanelV2, lCHDHKPOFMB);
		}, 701u);
	}

	public override List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		if (!KODADNOCELN.DDJOICBAOMO(701u))
		{
			return new List<JJMMCMGCCEC>();
		}
		return new List<JJMMCMGCCEC> { PMJNGOBEMGG };
	}
}
