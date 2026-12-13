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

	public void _0024uWc(IGameEventPipeListener _1)
	{
		m_pipe._0024Gdd(_1);
	}

	public void _0024UWc(IGameEventPipeListener _1)
	{
		m_pipe._0024hdd(_1);
	}

	public void _0024vWc(GameEvent _1)
	{
		m_pipe._0024Hdd(_1);
	}
}
