using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;

public class HPHLFGIFBGA : KODADNOCELN
{
	private JJMMCMGCCEC PMJNGOBEMGG;

	public override void PKBKGFGNFBL(KOALNCOOKKG ELMFNGIGAFA, uint FGGOFDJBDKM, uint FCPGFIFHLFO, LEHLFIHMDPK OEGPPIBHOMI)
	{
		base.PKBKGFGNFBL(ELMFNGIGAFA, FGGOFDJBDKM, FCPGFIFHLFO, OEGPPIBHOMI);
		PMJNGOBEMGG = new JJMMCMGCCEC(this, () =>
		{
			HLGAMALNMCM.PMNJELMKOPG lCHDHKPOFMB = new HLGAMALNMCM.PMNJELMKOPG
			{
				GJKJMMODDDK = false,
				PGNKHAHKBGE = true,
				APOCDIBOIOH = APOCDIBOIOH,
				EMOJCKDNPPK = EMOJCKDNPPK
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeaponShowPanel, lCHDHKPOFMB);
		}, 608u);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.BJPODIKJPAB(GCOOLHFBGDC().transform);
	}

	public HPHLFGIFBGA()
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

	private void APOCDIBOIOH()
	{
		MBAMIPAIOLI();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: true);
	}

	public override List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		List<JJMMCMGCCEC> list = new List<JJMMCMGCCEC>();
		if (JNDFOMBONDE == null)
		{
			return list;
		}
		List<uint> list2 = BNBIEELLEML.DEPBNNPGCDC(JNDFOMBONDE);
		if (list2.Count <= 0)
		{
			return new List<JJMMCMGCCEC>();
		}
		if (list2.IndexOf(913u) > -1)
		{
			return new List<JJMMCMGCCEC>
			{
				new JJMMCMGCCEC(this, () =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
				}, 913u)
			};
		}
		list.Add(PMJNGOBEMGG);
		return list;
	}

	[CompilerGenerated]
	private void MODIDGFNLIH()
	{
		HLGAMALNMCM.PMNJELMKOPG lCHDHKPOFMB = new HLGAMALNMCM.PMNJELMKOPG
		{
			GJKJMMODDDK = false,
			PGNKHAHKBGE = true,
			APOCDIBOIOH = APOCDIBOIOH,
			EMOJCKDNPPK = EMOJCKDNPPK
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeaponShowPanel, lCHDHKPOFMB);
	}

	public override void AJDJGIBPJBJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (long)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 52 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void MBAMIPAIOLI()
	{
	}

	private unsafe void EMOJCKDNPPK()
	{
		//IL_0002: Invalid comparison between Unknown and I
		if ((nint)/*Error near IL_0004: Stack underflow*/ < (nint)(*(IntPtr*)5))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000b: Unknown opcode: 0x24*/;
	}

	public override void OONPKLNIDAK()
	{
		base.OONPKLNIDAK();
		MBAMIPAIOLI();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AKMOLBJOHID();
	}

	[CompilerGenerated]
	private void EDCPDAKNDII()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
	}
}
