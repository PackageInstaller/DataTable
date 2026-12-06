using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class ICMOFDGFKAO : ALKJCEAAIKF
{
	public override AOHIDBHLLJC PGCPEMEDFHF => AOHIDBHLLJC.EsQuestComplete;

	public override bool JGPFGEPBHFO => true;

	public override bool HHDHKACBPJN => true;

	protected override void LKMIJANHBGE()
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(3000604u, NOEGJFECEKI);
	}

	private void NOEGJFECEKI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (HFHHKHIGFJG.NOEIMFAHLLL != 0 && HFHHKHIGFJG.NOEIMFAHLLL != num)
		{
			LoggerHelper.Error($"<color=red>[Tutorial] [策划Bug] questId不匹配! 当前:{num}   等待:{HFHHKHIGFJG.NOEIMFAHLLL}   {HFHHKHIGFJG}</color>");
		}
		else
		{
			OMAIPODKIIE();
		}
	}

	protected override void OFELCHAIOGD()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(GKOJEFOGDGD.OnEsQuestDisplayComplete, NOEGJFECEKI);
	}
}
