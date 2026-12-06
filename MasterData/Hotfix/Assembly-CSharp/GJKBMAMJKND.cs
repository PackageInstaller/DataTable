using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class GJKBMAMJKND : KODADNOCELN
{
	private bool CEKAFPAFLKP;

	public GJKBMAMJKND()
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

	[CompilerGenerated]
	private void BBLLFDBGIAO()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
	}

	public override void BLPDIPMOJAA()
	{
		base.BLPDIPMOJAA();
		JKFOMDOOEEJ.IDLGIOCPGGO(JMIBAFKJDJF: true);
	}

	public override void PJGMCHGLMAD()
	{
		if (!CEKAFPAFLKP)
		{
			CEKAFPAFLKP = true;
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
			{
				CEKAFPAFLKP = false;
				JKFOMDOOEEJ.IDLGIOCPGGO(JMIBAFKJDJF: false);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(40070, new GBNGNGKDJFD.ENCJFDHMJJH
				{
					DFINMOLOEBI = this
				});
			});
		}
	}

	public override List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		List<uint> list = BNBIEELLEML.DEPBNNPGCDC(JNDFOMBONDE);
		if (list.Count <= 0)
		{
			return new List<JJMMCMGCCEC>();
		}
		if (list.IndexOf(910u) > -1)
		{
			return new List<JJMMCMGCCEC>
			{
				new JJMMCMGCCEC(this, () =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
				}, 910u)
			};
		}
		return new List<JJMMCMGCCEC>
		{
			new JJMMCMGCCEC(this, PJGMCHGLMAD, 611u)
		};
	}

	[CompilerGenerated]
	private void MPIJAJONLIL()
	{
		CEKAFPAFLKP = false;
		JKFOMDOOEEJ.IDLGIOCPGGO(JMIBAFKJDJF: false);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(40070, new GBNGNGKDJFD.ENCJFDHMJJH
		{
			DFINMOLOEBI = this
		});
	}
}
