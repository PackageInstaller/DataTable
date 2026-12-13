using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompEventPipeBase : GamePlayerCompBase, IGamePlayerCompEventPipeBase, IGameEventPipeBase, IGamePlayerComp
{
	protected GameEventPipe m_pipe;

	public GamePlayerCompEventPipeBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "EventPipe";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_pipe = _0024Srd();
		return true;
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
	}

	protected virtual GameEventPipe _0024Srd()
	{
		throw new NotImplementedException();
	}

	public void _0024ZMD(IGameEventPipeListener _1)
	{
		m_pipe._0024Gdd(_1);
	}

	public void _0024anD(IGameEventPipeListener _1)
	{
		m_pipe._0024hdd(_1);
	}

	public virtual void _0024AnD(GameEvent _1)
	{
		m_pipe._0024Hdd(_1);
	}
}
