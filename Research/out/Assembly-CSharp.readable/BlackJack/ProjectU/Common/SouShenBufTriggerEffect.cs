namespace BlackJack.ProjectU.Common;

public class SouShenBufTriggerEffect : SouShenBufBase
{
	public SouShenBufTriggerEffect(int p1, ISouShenBufEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024wwC(BattleEvent p1)
	{
		m_env._0024KXC(m_conf.P5, m_owner as BattleSouShenCard);
	}
}
