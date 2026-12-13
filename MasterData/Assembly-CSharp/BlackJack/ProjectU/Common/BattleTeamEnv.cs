namespace BlackJack.ProjectU.Common;

public class BattleTeamEnv : BattleTeamBase
{
	public BattleTeamEnv(int _1, BattleTeamType _1, IBattleTeamEnv _1)
		: base(_1, _1, _1)
	{
		_0024RHA(ControllerId.ControllerId_None);
	}

	public void _0024iIA()
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			teamMember._0024HeC();
		}
	}

	public override bool _0024SPC()
	{
		return false;
	}
}
