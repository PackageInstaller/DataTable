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
		m_pipe = _0024WVd();
		return true;
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
	}

	protected virtual GameEventPipe _0024WVd()
	{
		throw new NotImplementedException();
	}

	public void _0024PsD(IGameEventPipeListener _1)
	{
		m_pipe._0024IHd(_1);
	}

	public void _0024qsD(IGameEventPipeListener _1)
	{
		m_pipe._0024jHd(_1);
	}

	public virtual void _0024QsD(GameEvent _1)
	{
		m_pipe._0024JHd(_1);
	}
}
