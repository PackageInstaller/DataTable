using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class HGBBMONKCAB : ALKJCEAAIKF
{
	public override AOHIDBHLLJC PGCPEMEDFHF => AOHIDBHLLJC.ClickPlayAvg;

	public override bool JGPFGEPBHFO => true;

	public override bool HHDHKACBPJN => true;

	private void IEDHLNADNLD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		if (HFHHKHIGFJG.NOEIMFAHLLL != 0 && HFHHKHIGFJG.NOEIMFAHLLL != num)
		{
			LoggerHelper.Error($"<color=red>[Tutorial] [策划Bug] avgPlotId不匹配! 当前:{num}   等待:{HFHHKHIGFJG.NOEIMFAHLLL}   {HFHHKHIGFJG}</color>");
		}
		else
		{
			OMAIPODKIIE();
		}
	}

	protected override void LKMIJANHBGE()
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301059u, IEDHLNADNLD);
	}

	protected override void OFELCHAIOGD()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(301059u, IEDHLNADNLD);
	}
}
