using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompEventPipeBase : GuildCompBase, IGuildCompEventPipeBase, IGuildCompBase, IGuildEventPipeBase
{
	protected GameEventPipe m_pipe;

	protected GuildCompEventPipeBase(IGuildCompOwner _1)
		: base(_1)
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

	public void _0024qbC(IGameEventPipeListener _1)
	{
		m_pipe._0024IHd(_1);
	}

	public void _0024QbC(IGameEventPipeListener _1)
	{
		m_pipe._0024jHd(_1);
	}

	public void _0024rbC(GameEvent _1)
	{
		m_pipe._0024JHd(_1);
	}
}
