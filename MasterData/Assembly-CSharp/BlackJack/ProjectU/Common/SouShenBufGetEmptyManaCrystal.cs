namespace BlackJack.ProjectU.Common;

public class SouShenBufGetEmptyManaCrystal : SouShenBufTriggerEffect
{
	public int ManaCrystalNum => m_conf.P1;

	public SouShenBufGetEmptyManaCrystal(int p1, ISouShenBufEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024wwC(BattleEvent p1)
	{
		if (_0024CkA() is BattlePlayerCardGroup battlePlayerCardGroup)
		{
			if (ManaCrystalNum <= 0)
			{
				DebugUtility._0024WDb("SouShenBufGetEmptyManaCrystal buff, P1 <= 0");
			}
			else
			{
				battlePlayerCardGroup._0024EXC(ManaCrystalNum);
			}
		}
	}
}
