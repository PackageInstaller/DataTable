using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompEventPipeBase : GuildCompBase, IGuildCompEventPipeBase, IGuildCompBase, IGuildEventPipeBase
{
	protected GameEventPipe m_pipe;

	protected GuildCompEventPipeBase(IGuildCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_pipe = new GameEventPipeLarge();
		return true;
	}

	public override bool PostInit()
	{
		if (!base.PostInit())
		{
			return false;
		}
		return true;
	}

	public void _0024lcC(IGameEventPipeListener p1)
	{
		m_pipe._0024KId(p1);
	}

	public void _0024LcC(IGameEventPipeListener p1)
	{
		m_pipe._0024lId(p1);
	}

	public void _0024mcC(GameEvent p1)
	{
		m_pipe._0024LId(p1);
	}
}
