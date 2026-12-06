using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class DLHIMNNFGEC : ALKJCEAAIKF
{
	public override AOHIDBHLLJC PGCPEMEDFHF
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override void LKMIJANHBGE()
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301077u, EEPBKIDGCAP);
	}

	private void EEPBKIDGCAP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		if (HFHHKHIGFJG.NOEIMFAHLLL != 0 && HFHHKHIGFJG.NOEIMFAHLLL != num)
		{
			LoggerHelper.Error($"<color=red>[Tutorial] [策划Bug] weaponId不匹配! 当前:{num}   等待:{HFHHKHIGFJG.NOEIMFAHLLL}   {HFHHKHIGFJG}</color>");
		}
		else
		{
			OMAIPODKIIE();
		}
	}

	protected override void OFELCHAIOGD()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(301077u, EEPBKIDGCAP);
	}
}
