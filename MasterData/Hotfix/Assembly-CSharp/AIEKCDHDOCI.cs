using CommonFrameWork;
using GF2.Message;

public class AIEKCDHDOCI : ALKJCEAAIKF
{
	public override AOHIDBHLLJC PGCPEMEDFHF
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	private void MOAMPBFLCDD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
		OMAIPODKIIE();
	}

	protected override void OFELCHAIOGD()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1305u, MOAMPBFLCDD);
	}

	protected override void LKMIJANHBGE()
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1305u, MOAMPBFLCDD);
	}
}
