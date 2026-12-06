using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class ONMHMLGMBMJ : KODADNOCELN
{
	public override List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		List<uint> list = BNBIEELLEML.DEPBNNPGCDC(JNDFOMBONDE);
		if (list.Count <= 0)
		{
			return new List<JJMMCMGCCEC>();
		}
		if (list.IndexOf(906u) > -1)
		{
			return new List<JJMMCMGCCEC>
			{
				new JJMMCMGCCEC(this, () =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
				}, 906u)
			};
		}
		return new List<JJMMCMGCCEC>
		{
			new JJMMCMGCCEC(this, PJGMCHGLMAD, 607u)
		};
	}

	[CompilerGenerated]
	private void NCMMCOKBEGM()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
	}

	public override void PJGMCHGLMAD()
	{
		Singleton<DFPIPJGBAHF>.Instance.MOEEIJKEIHH();
	}

	public ONMHMLGMBMJ()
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
