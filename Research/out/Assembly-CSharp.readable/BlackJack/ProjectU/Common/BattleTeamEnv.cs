namespace BlackJack.ProjectU.Common;

public class BattleTeamEnv : BattleTeamBase
{
	public BattleTeamEnv(int p1, BattleTeamType p2, IBattleTeamEnv p3)
		: base(p1, p2, p3)
	{
		_0024diA(ControllerId.ControllerId_None);
	}

	public void _0024TIA()
	{
		foreach (BattleActorBase teamMember in m_teamMembers)
		{
			teamMember._0024zjC();
		}
	}

	public override bool _0024QvC()
	{
		return false;
	}
}
