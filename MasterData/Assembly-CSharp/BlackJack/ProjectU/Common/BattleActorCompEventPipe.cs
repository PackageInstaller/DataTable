namespace BlackJack.ProjectU.Common;

public class BattleActorCompEventPipe(IBattleActorCompOwner _1) : BattleActorCompBase(_1), IBattleActorCompEventPipe, IBattleActorEventPipe, IBattleActorComp, ICommonActorComp
{
	protected LogicEventPipe m_pipe = new LogicEventPipeDefault();

	public void _0024rFC(ILogicEventListener _1)
	{
		m_pipe._0024ApC(_1);
	}

	public void _0024RFC(ILogicEventListener _1)
	{
		m_pipe._0024bpC(_1);
	}

	public void _0024sFC(LogicEvent _1)
	{
		m_pipe._0024BpC(_1);
	}
}
