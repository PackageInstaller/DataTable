using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;

public class KPBGICKOOLO : KODADNOCELN
{
	private JJMMCMGCCEC PMJNGOBEMGG;

	[CompilerGenerated]
	private void NPLGCKMCBHN()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
	}

	private void APOCDIBOIOH()
	{
		MBAMIPAIOLI();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: true);
	}

	public KPBGICKOOLO()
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
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.DEIKPLOBKJD();
	}

	[CompilerGenerated]
	private void CKCBJJIIAPI()
	{
		KJFPIPDILKP.AODFJAEHMPC lCHDHKPOFMB = new KJFPIPDILKP.AODFJAEHMPC
		{
			GJKJMMODDDK = false,
			PGNKHAHKBGE = true,
			APOCDIBOIOH = APOCDIBOIOH,
			EMOJCKDNPPK = EMOJCKDNPPK
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIHandmadeShowPanel, lCHDHKPOFMB);
	}

	private void MBAMIPAIOLI()
	{
	}

	public override void PKBKGFGNFBL(KOALNCOOKKG ELMFNGIGAFA, uint FGGOFDJBDKM, uint FCPGFIFHLFO, LEHLFIHMDPK OEGPPIBHOMI)
	{
		base.PKBKGFGNFBL(ELMFNGIGAFA, FGGOFDJBDKM, FCPGFIFHLFO, OEGPPIBHOMI);
		PMJNGOBEMGG = new JJMMCMGCCEC(this, () =>
		{
			KJFPIPDILKP.AODFJAEHMPC lCHDHKPOFMB = new KJFPIPDILKP.AODFJAEHMPC
			{
				GJKJMMODDDK = false,
				PGNKHAHKBGE = true,
				APOCDIBOIOH = APOCDIBOIOH,
				EMOJCKDNPPK = EMOJCKDNPPK
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIHandmadeShowPanel, lCHDHKPOFMB);
		}, 609u);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LBBKCOPLMCK(GCOOLHFBGDC().transform);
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
		if (list2.IndexOf(909u) > -1)
		{
			return new List<JJMMCMGCCEC>
			{
				new JJMMCMGCCEC(this, () =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
				}, 909u)
			};
		}
		list.Add(PMJNGOBEMGG);
		return list;
	}
}
