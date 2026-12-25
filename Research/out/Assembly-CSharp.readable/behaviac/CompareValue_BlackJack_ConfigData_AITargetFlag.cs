using BlackJack.ConfigData;

namespace behaviac;

public class CompareValue_BlackJack_ConfigData_AITargetFlag : ICompareValue<AITargetFlag>
{
	public override bool _0024YYc(AITargetFlag p1, AITargetFlag p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(AITargetFlag p1, AITargetFlag p2)
	{
		return p1 != p2;
	}

	public override bool _0024ZYc(AITargetFlag p1, AITargetFlag p2)
	{
		return p1 > p2;
	}

	public override bool _0024azc(AITargetFlag p1, AITargetFlag p2)
	{
		return p1 >= p2;
	}

	public override bool _0024Azc(AITargetFlag p1, AITargetFlag p2)
	{
		return p1 < p2;
	}

	public override bool _0024bzc(AITargetFlag p1, AITargetFlag p2)
	{
		return p1 <= p2;
	}
}
