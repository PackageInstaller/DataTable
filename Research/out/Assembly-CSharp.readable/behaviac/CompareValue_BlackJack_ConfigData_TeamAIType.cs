using BlackJack.ConfigData;

namespace behaviac;

public class CompareValue_BlackJack_ConfigData_TeamAIType : ICompareValue<TeamAIType>
{
	public override bool _0024YYc(TeamAIType p1, TeamAIType p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(TeamAIType p1, TeamAIType p2)
	{
		return p1 != p2;
	}

	public override bool _0024ZYc(TeamAIType p1, TeamAIType p2)
	{
		return p1 > p2;
	}

	public override bool _0024azc(TeamAIType p1, TeamAIType p2)
	{
		return p1 >= p2;
	}

	public override bool _0024Azc(TeamAIType p1, TeamAIType p2)
	{
		return p1 < p2;
	}

	public override bool _0024bzc(TeamAIType p1, TeamAIType p2)
	{
		return p1 <= p2;
	}
}
