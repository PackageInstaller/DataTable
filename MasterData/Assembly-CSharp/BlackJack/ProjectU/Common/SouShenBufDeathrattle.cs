namespace BlackJack.ProjectU.Common;

public class SouShenBufDeathrattle : SouShenBufTriggerEffect
{
	public SouShenBufDeathrattle(int p1, ISouShenBufEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024wwC(BattleEvent p1)
	{
		if (p1 == null)
		{
			m_env._0024kXC(m_conf.P1, m_owner as BattleSouShenCard);
		}
	}
}
