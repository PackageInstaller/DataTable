using BlackJack.ConfigData;

namespace behaviac;

public class CompareValue_BlackJack_ConfigData_TeamMemberAIType : ICompareValue<TeamMemberAIType>
{
	public override bool _0024YYc(TeamMemberAIType p1, TeamMemberAIType p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(TeamMemberAIType p1, TeamMemberAIType p2)
	{
		return p1 != p2;
	}

	public override bool _0024ZYc(TeamMemberAIType p1, TeamMemberAIType p2)
	{
		return p1 > p2;
	}

	public override bool _0024azc(TeamMemberAIType p1, TeamMemberAIType p2)
	{
		return p1 >= p2;
	}

	public override bool _0024Azc(TeamMemberAIType p1, TeamMemberAIType p2)
	{
		return p1 < p2;
	}

	public override bool _0024bzc(TeamMemberAIType p1, TeamMemberAIType p2)
	{
		return p1 <= p2;
	}
}
