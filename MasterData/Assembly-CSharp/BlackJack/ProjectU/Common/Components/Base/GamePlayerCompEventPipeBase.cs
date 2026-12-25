using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompEventPipeBase : GamePlayerCompBase, IGamePlayerCompEventPipeBase, IGameEventPipeBase, IGamePlayerComp
{
	protected GameEventPipe m_pipe;

	public GamePlayerCompEventPipeBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		m_pipe = _0024YWd();
		return true;
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
	}

	protected virtual GameEventPipe _0024YWd()
	{
		throw new NotImplementedException();
	}

	public void _0024RtD(IGameEventPipeListener p1)
	{
		m_pipe._0024KId(p1);
	}

	public void _0024stD(IGameEventPipeListener p1)
	{
		m_pipe._0024lId(p1);
	}

	public virtual void _0024StD(GameEvent p1)
	{
		m_pipe._0024LId(p1);
	}
}
