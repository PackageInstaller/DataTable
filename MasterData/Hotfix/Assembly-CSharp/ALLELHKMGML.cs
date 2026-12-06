using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class ALLELHKMGML : ALKJCEAAIKF
{
	public override AOHIDBHLLJC PGCPEMEDFHF
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	private void HOMNCMGBHLB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		long num2 = (long)DKMPBDOFJNA.NGKDJOAJPGD;
		if (HFHHKHIGFJG.NOEIMFAHLLL != 0 && HFHHKHIGFJG.NOEIMFAHLLL != num)
		{
			LoggerHelper.Error($"<color=red>[Tutorial] [策划Bug] gunId不匹配! 当前:{num}   等待:{HFHHKHIGFJG.NOEIMFAHLLL}   {HFHHKHIGFJG}</color>");
		}
		else if (HFHHKHIGFJG.LAGALMLBGML != 0L && HFHHKHIGFJG.LAGALMLBGML != num2)
		{
			LoggerHelper.Error($"<color=red>[Tutorial] [策划Bug] talentGroupId不匹配! 当前:{num2}   等待:{HFHHKHIGFJG.LAGALMLBGML}   {HFHHKHIGFJG}</color>");
		}
		else
		{
			OMAIPODKIIE();
		}
	}

	protected override void OFELCHAIOGD()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(301079u, HOMNCMGBHLB);
	}

	protected override void LKMIJANHBGE()
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301079u, HOMNCMGBHLB);
	}
}
