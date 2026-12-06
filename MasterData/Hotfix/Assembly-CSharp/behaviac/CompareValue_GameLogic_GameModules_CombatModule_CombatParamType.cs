using GameLogic.GameModules.CombatModule;

namespace behaviac;

public class CompareValue_GameLogic_GameModules_CombatModule_CombatParamType : ICompareValue<CombatParamType>
{
	public override bool Equal(CombatParamType lhs, CombatParamType rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(CombatParamType lhs, CombatParamType rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(CombatParamType lhs, CombatParamType rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(CombatParamType lhs, CombatParamType rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(CombatParamType lhs, CombatParamType rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(CombatParamType lhs, CombatParamType rhs)
	{
		return lhs <= rhs;
	}
}
