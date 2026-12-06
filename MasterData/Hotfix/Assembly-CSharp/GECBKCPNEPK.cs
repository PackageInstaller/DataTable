using CommonFrameWork;
using GF2.Message;

public class GECBKCPNEPK : ACBPBAFIGED
{
	public override void AOHFNECFOOE()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(HEODNAMEOGK.OnGuildWarExploreWaitInput, LFGKCCNCJJG);
	}

	public override bool NDPNBENBNIG()
	{
		LLLAEFENGBB lLLAEFENGBB = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<LLLAEFENGBB>(LODPNJFOIBN.UIGuildWarMainPanel);
		if (lLLAEFENGBB != null)
		{
			return !lLLAEFENGBB.NCIIEPGNGMK();
		}
		return false;
	}

	public GECBKCPNEPK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldloc 1 (out-of-bounds)*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	private void LFGKCCNCJJG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (NDPNBENBNIG())
		{
			PCLKPBIJAPE();
		}
	}

	public override void CMCICNKIAHA()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(HEODNAMEOGK.OnGuildWarExploreWaitInput, LFGKCCNCJJG);
	}
}
