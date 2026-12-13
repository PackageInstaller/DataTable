namespace BlackJack.ProjectU.Common;

public class SouShenBufGetEmptyManaCrystal : SouShenBufTriggerEffect
{
	public int ManaCrystalNum => m_conf.P1;

	public SouShenBufGetEmptyManaCrystal(int _1, ISouShenBufEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024tQC(BattleEvent _1)
	{
		if (_0024iJA() is BattlePlayerCardGroup battlePlayerCardGroup)
		{
			if (ManaCrystalNum <= 0)
			{
				DebugUtility._0024Pdb("SouShenBufGetEmptyManaCrystal buff, P1 <= 0");
			}
			else
			{
				battlePlayerCardGroup._0024BsC(ManaCrystalNum);
			}
		}
	}
}
