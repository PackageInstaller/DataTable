using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class IDEKBDHOADD : ALKJCEAAIKF
{
	public override AOHIDBHLLJC PGCPEMEDFHF
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	private void KDOADJMGEEB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		if (HFHHKHIGFJG.NOEIMFAHLLL != 0 && HFHHKHIGFJG.NOEIMFAHLLL != num)
		{
			LoggerHelper.Error($"<color=red>[Tutorial] [策划Bug] storyId不匹配! 当前:{num}   等待:{HFHHKHIGFJG.NOEIMFAHLLL}   {HFHHKHIGFJG}</color>");
		}
		else
		{
			OMAIPODKIIE();
		}
	}

	protected override void OFELCHAIOGD()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(301074u, KDOADJMGEEB);
	}

	protected override void LKMIJANHBGE()
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301074u, KDOADJMGEEB);
	}
}
