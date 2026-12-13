namespace BlackJack.ProjectU.Common;

public class BattleCompSouShenBattleEventPipe(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompSouShenBattleEventPipe, IBattleCompBase
{
	protected SouShenBattleEventPipe m_pipe = new SouShenBattleEventPipe();

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		m_pipe._0024xLA(m_owner._0024ZyC());
		return true;
	}

	public void _0024WsC(ISouShenBattleEventListener _1)
	{
		m_pipe._0024xLA(_1);
	}

	public void _0024xsC(ISouShenBattleEventListener _1)
	{
		m_pipe._0024XLA(_1);
	}

	public void _0024XsC(BattleEvent _1)
	{
		m_pipe._0024yLA(_1);
	}
}
