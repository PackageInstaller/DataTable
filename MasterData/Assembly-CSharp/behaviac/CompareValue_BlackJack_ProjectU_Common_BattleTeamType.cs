using BlackJack.ProjectU.Common;

namespace behaviac;

public class CompareValue_BlackJack_ProjectU_Common_BattleTeamType : ICompareValue<BattleTeamType>
{
	public override bool _0024YYc(BattleTeamType p1, BattleTeamType p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(BattleTeamType p1, BattleTeamType p2)
	{
		return p1 != p2;
	}

	public override bool _0024ZYc(BattleTeamType p1, BattleTeamType p2)
	{
		return p1 > p2;
	}

	public override bool _0024azc(BattleTeamType p1, BattleTeamType p2)
	{
		return p1 >= p2;
	}

	public override bool _0024Azc(BattleTeamType p1, BattleTeamType p2)
	{
		return p1 < p2;
	}

	public override bool _0024bzc(BattleTeamType p1, BattleTeamType p2)
	{
		return p1 <= p2;
	}
}
