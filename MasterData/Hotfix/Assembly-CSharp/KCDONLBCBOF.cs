using CommonFrameWork;

public class KCDONLBCBOF : HNFCJLGPKNG
{
	public override bool KBIDEAIHBBI(uint IHCHOJFOAAJ)
	{
		foreach (GKJIJCBHLCJ item in LKPKEOCIFAI.ALGLLADMOEN.GetList())
		{
			if (item.CICBJAGANKJ == IHCHOJFOAAJ && item.OPLCEEHMELG != 0)
			{
				return true;
			}
		}
		return false;
	}

	public override void FFJMGGBPBJD(uint IHCHOJFOAAJ)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUserImportLetterDialog, IHCHOJFOAAJ);
	}
}
