using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompMission : GuildCompMissionBase, IGuildCompMission, IGuildCompMissionBase, IGuildCompBase, IGuildMissionBase, IGuildMission
{
	protected IGuildCompBasic m_compBasic;

	protected IGuildContextEnv m_contextEnv;

	public GuildCompMission(IGuildCompOwner _1, IGuildMissionDataContainer _1, IGuildContextEnv _1)
		: base(_1, _1, _1)
	{
		m_contextEnv = _1;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compBasic = m_owner._0024hcC() as IGuildCompBasic;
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
