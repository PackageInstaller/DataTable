namespace BlackJack.ProjectU.Common;

public class BattleCompSouShenBattleEventPipe(IBattleCompOwner p1) : BattleCompBase(p1), IBattleCompSouShenBattleEventPipe, IBattleCompBase
{
	protected SouShenBattleEventPipe m_pipe = new SouShenBattleEventPipe();

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		m_pipe._0024RmA(m_owner._0024Ded());
		return true;
	}

	public void _0024ZXC(ISouShenBattleEventListener p1)
	{
		m_pipe._0024RmA(p1);
	}

	public void _0024ayC(ISouShenBattleEventListener p1)
	{
		m_pipe._0024smA(p1);
	}

	public void _0024AyC(BattleEvent p1)
	{
		m_pipe._0024SmA(p1);
	}
}
