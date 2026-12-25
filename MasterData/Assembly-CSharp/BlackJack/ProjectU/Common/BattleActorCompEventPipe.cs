namespace BlackJack.ProjectU.Common;

public class BattleActorCompEventPipe(IBattleActorCompOwner p1) : BattleActorCompBase(p1), IBattleActorCompEventPipe, IBattleActorEventPipe, IBattleActorComp, ICommonActorComp
{
	protected LogicEventPipe m_pipe = new LogicEventPipeDefault();

	public void _0024MGC(ILogicEventListener p1)
	{
		m_pipe._0024zPC(p1);
	}

	public void _0024nGC(ILogicEventListener p1)
	{
		m_pipe._0024ZPC(p1);
	}

	public void _0024NGC(LogicEvent p1)
	{
		m_pipe._0024aqC(p1);
	}
}
