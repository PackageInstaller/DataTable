using GameLogic.GameModules.CombatModule;

namespace behaviac;

public class CompareValue_GameLogic_GameModules_CombatModule_TargetType : ICompareValue<TargetType>
{
	public override bool Equal(TargetType lhs, TargetType rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(TargetType lhs, TargetType rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(TargetType lhs, TargetType rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(TargetType lhs, TargetType rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(TargetType lhs, TargetType rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(TargetType lhs, TargetType rhs)
	{
		return lhs <= rhs;
	}
}
