namespace BlackJack.ProjectU.Common;

public class SouShenBufTriggerEffect : SouShenBufBase
{
	public SouShenBufTriggerEffect(int _1, ISouShenBufEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024tQC(BattleEvent _1)
	{
		m_env._0024HsC(m_conf.P5, m_owner as BattleSouShenCard);
	}
}
