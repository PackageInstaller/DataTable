using GameLogic.GameModules.CombatModule;

namespace behaviac;

public class CompareValue_GameLogic_GameModules_CombatModule_AICounterUpdateType : ICompareValue<AICounterUpdateType>
{
	public override bool Equal(AICounterUpdateType lhs, AICounterUpdateType rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(AICounterUpdateType lhs, AICounterUpdateType rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(AICounterUpdateType lhs, AICounterUpdateType rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(AICounterUpdateType lhs, AICounterUpdateType rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(AICounterUpdateType lhs, AICounterUpdateType rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(AICounterUpdateType lhs, AICounterUpdateType rhs)
	{
		return lhs <= rhs;
	}
}
