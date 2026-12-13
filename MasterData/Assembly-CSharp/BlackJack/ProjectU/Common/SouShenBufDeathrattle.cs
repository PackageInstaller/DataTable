namespace BlackJack.ProjectU.Common;

public class SouShenBufDeathrattle : SouShenBufTriggerEffect
{
	public SouShenBufDeathrattle(int _1, ISouShenBufEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024VvC(BattleEvent _1)
	{
		if (_1 == null)
		{
			m_env._0024JWC(m_conf.P1, m_owner as BattleSouShenCard);
		}
	}
}
