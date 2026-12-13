namespace BlackJack.ProjectU.Common;

public class BattleCompSouShenBattleEventPipe(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompSouShenBattleEventPipe, IBattleCompBase
{
	protected SouShenBattleEventPipe m_pipe = new SouShenBattleEventPipe();

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		m_pipe._0024BmA(m_owner._0024Bdd());
		return true;
	}

	public void _0024zWC(ISouShenBattleEventListener _1)
	{
		m_pipe._0024BmA(_1);
	}

	public void _0024ZWC(ISouShenBattleEventListener _1)
	{
		m_pipe._0024cmA(_1);
	}

	public void _0024axC(BattleEvent _1)
	{
		m_pipe._0024CmA(_1);
	}
}
