namespace behaviac;

public class CompareValue_EBattleTarget : ICompareValue<EBattleTarget>
{
	public override bool Equal(EBattleTarget lhs, EBattleTarget rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(EBattleTarget lhs, EBattleTarget rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(EBattleTarget lhs, EBattleTarget rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(EBattleTarget lhs, EBattleTarget rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(EBattleTarget lhs, EBattleTarget rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(EBattleTarget lhs, EBattleTarget rhs)
	{
		return lhs <= rhs;
	}
}
