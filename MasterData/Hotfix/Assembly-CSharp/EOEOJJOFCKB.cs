using CommonFrameWork;
using GF2.Message;

public class EOEOJJOFCKB : ECBEDNOMCAB
{
	private void JIENBHIFLOE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((int)DKMPBDOFJNA.NGKDJOAJPGD == 11224)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelBlockActivityTourMainPanel, null, null);
			GBOCOPHBCHL();
		}
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<JPEAOPCAEDK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		bool flag = LCHDHKPOFMB.OEBLPCEKBCC(IEMBGKKIHJK: false);
		Singleton<MessageSystemEx>.Instance.AddListener(1146u, JIENBHIFLOE);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.RefreshActorMainPanelState, null, null);
		if (flag)
		{
			GBOCOPHBCHL();
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourStartDialog);
		}
	}

	private void GBOCOPHBCHL()
	{
		Singleton<JPEAOPCAEDK>.Instance.HLLNNKDGONC<CEJCGMAEDGF>();
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<JPEAOPCAEDK> FFFGAJGEOLP, global::LKIEDBJHDOG<JPEAOPCAEDK> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1146u, JIENBHIFLOE);
	}
}
