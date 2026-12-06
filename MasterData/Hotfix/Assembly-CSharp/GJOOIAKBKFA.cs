using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class GJOOIAKBKFA : ALKJCEAAIKF
{
	public override AOHIDBHLLJC PGCPEMEDFHF => AOHIDBHLLJC.MakeCarrierCard;

	protected override void OFELCHAIOGD()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(301080u, IGMMPKFEOLE);
	}

	private void IGMMPKFEOLE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		uint num2 = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (HFHHKHIGFJG.NOEIMFAHLLL != 0 && HFHHKHIGFJG.NOEIMFAHLLL != num)
		{
			LoggerHelper.Error($"<color=red>[Tutorial] [策划Bug] gunId不匹配! 当前:{num}   等待:{HFHHKHIGFJG.NOEIMFAHLLL}   {HFHHKHIGFJG}</color>");
		}
		else if (HFHHKHIGFJG.LAGALMLBGML != 0L && HFHHKHIGFJG.LAGALMLBGML != num2)
		{
			LoggerHelper.Error($"<color=red>[Tutorial] [策划Bug] wishId不匹配! 当前:{num2}   等待:{HFHHKHIGFJG.LAGALMLBGML}   {HFHHKHIGFJG}</color>");
		}
		else
		{
			OMAIPODKIIE();
		}
	}

	protected override void LKMIJANHBGE()
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301080u, IGMMPKFEOLE);
	}
}
