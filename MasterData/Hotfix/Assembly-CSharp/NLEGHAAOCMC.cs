using CommonFrameWork;

public class NLEGHAAOCMC : ECBEDNOMCAB
{
	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<JPEAOPCAEDK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		DebugCenter.Instance.MLOELOEPCIB(1f);
		if (Singleton<CKLDCNIBFAG>.Instance.LONKMFKJALA() == ELEDEFGDLKB.GameEnd)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourEndWarnTipDialog);
		}
		else if (Singleton<HNODGCDADKL>.Instance.KIOALEFJLPO.Count == 0)
		{
			Singleton<HNODGCDADKL>.Instance.EMCHLGBDLPF();
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourSettlementDialog);
		}
	}
}
