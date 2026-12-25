using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompMission : GuildCompMissionBase, IGuildCompMission, IGuildCompMissionBase, IGuildCompBase, IGuildMissionBase, IGuildMission
{
	protected IGuildCompBasic m_compBasic;

	protected IGuildContextEnv m_contextEnv;

	public GuildCompMission(IGuildCompOwner p1, IGuildMissionDataContainer p2, IGuildContextEnv p3)
		: base(p1, p2, p3)
	{
		m_contextEnv = p3;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compBasic = m_owner._0024cdC() as IGuildCompBasic;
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

	public override bool Tick()
	{
		base.Tick();
		return true;
	}
}
