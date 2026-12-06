using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using Lobby.Darkov.BadgeDisplay;
using Lobby.World;

public class CPKDPPMBEGD : KODADNOCELN
{
	[CompilerGenerated]
	private sealed class LMCOAFOJAAN
	{
		public DarkovBadgeDisplayBinding binding;

		internal void DEFPJIDLNDC()
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(binding.CEKJJBLDMDB, null, 45f, NLHFONJEAHK: false, AMCPGMLCHMJ: true, FJKFFLNMCMA: false);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyESMedalShowPanel, new EBNHDJPMEDP.NDHINJPODMP(binding), 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.3f, null, Ease.Linear, EECHJBEKAJE: false);
			});
		}

		public LMCOAFOJAAN()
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

	public override void PJGMCHGLMAD()
	{
		LMCOAFOJAAN CS_0024_003C_003E8__locals5 = new LMCOAFOJAAN();
		CS_0024_003C_003E8__locals5.binding = GCOOLHFBGDC().GetComponentInChildren<DarkovBadgeDisplayBinding>(includeInactive: true);
		if (CS_0024_003C_003E8__locals5.binding == null || !CS_0024_003C_003E8__locals5.binding.IIIIEDEGGIB)
		{
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.3f, () =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(CS_0024_003C_003E8__locals5.binding.CEKJJBLDMDB, null, 45f, NLHFONJEAHK: false, AMCPGMLCHMJ: true, FJKFFLNMCMA: false);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyESMedalShowPanel, new EBNHDJPMEDP.NDHINJPODMP(CS_0024_003C_003E8__locals5.binding), 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.3f, null, Ease.Linear, EECHJBEKAJE: false);
			});
		});
	}

	public override List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		if (!KODADNOCELN.DDJOICBAOMO(634u))
		{
			return new List<JJMMCMGCCEC>();
		}
		LNMAFCEEAKK jGLDNCBICLO = ((Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("Main/Lobby/DarkovBadge") > 0) ? LNMAFCEEAKK.NormalRedPoint : LNMAFCEEAKK.None);
		return new List<JJMMCMGCCEC>
		{
			new JJMMCMGCCEC(this, PJGMCHGLMAD, 634u, null, jGLDNCBICLO)
		};
	}

	public CPKDPPMBEGD()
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
}
