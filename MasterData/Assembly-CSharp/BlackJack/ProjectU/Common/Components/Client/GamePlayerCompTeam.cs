using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompTeam : GamePlayerCompTeamBase, IGamePlayerCompTeam, IGamePlayerCompTeamBase, IGamePlayerComp, IGamePlayerTeamBase, IGamePlayerTeam
{
	private SectionTeam _0024Vfb;

	public GamePlayerCompTeam(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		return true;
	}

	public override void _0024ICD()
	{
		base._0024ICD();
		_0024Vfb = null;
	}

	public ISectionTeam _0024jCD()
	{
		return _0024Vfb;
	}

	public void _0024JCD(SectionTeam _1)
	{
		_0024Vfb = _1;
		m_teamSimpleInfo = new TeamSimpleInfo
		{
			GameFunctionType = _1.FunctionType,
			SectionId = _1.SectionId,
			TeamId = _1.InstanceId,
			Authority = _1.Setting.Authority
		};
	}
}
