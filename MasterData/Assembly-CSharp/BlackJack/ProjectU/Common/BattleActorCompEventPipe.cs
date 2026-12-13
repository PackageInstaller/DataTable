namespace BlackJack.ProjectU.Common;

public class BattleActorCompEventPipe(IBattleActorCompOwner _1) : BattleActorCompBase(_1), IBattleActorCompEventPipe, IBattleActorEventPipe, IBattleActorComp, ICommonActorComp
{
	protected LogicEventPipe m_pipe = new LogicEventPipeDefault();

	public void _0024vbC(ILogicEventListener _1)
	{
		m_pipe._0024eKC(_1);
	}

	public void _0024VbC(ILogicEventListener _1)
	{
		m_pipe._0024EKC(_1);
	}

	public void _0024wbC(LogicEvent _1)
	{
		m_pipe._0024fKC(_1);
	}
}
