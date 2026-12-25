using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompTeam : GamePlayerCompTeamBase, IGamePlayerCompTeam, IGamePlayerCompTeamBase, IGamePlayerComp, IGamePlayerTeamBase, IGamePlayerTeam
{
	private SectionTeam _0024tFb;

	public GamePlayerCompTeam(IGamePlayerCompOwner p1)
		: base(p1)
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

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public override void _0024KDD()
	{
		base._0024KDD();
		_0024tFb = null;
	}

	public ISectionTeam _0024lDD()
	{
		return _0024tFb;
	}

	public void _0024LDD(SectionTeam p1)
	{
		_0024tFb = p1;
		m_teamSimpleInfo = new TeamSimpleInfo
		{
			GameFunctionType = p1.FunctionType,
			SectionId = p1.SectionId,
			TeamId = p1.InstanceId,
			Authority = p1.Setting.Authority
		};
	}
}
