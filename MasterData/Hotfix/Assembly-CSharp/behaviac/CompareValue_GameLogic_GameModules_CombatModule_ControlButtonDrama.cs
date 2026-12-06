using GameLogic.GameModules.CombatModule;

namespace behaviac;

public class CompareValue_GameLogic_GameModules_CombatModule_ControlButtonDrama : ICompareValue<ControlButtonDrama>
{
	public override bool Equal(ControlButtonDrama lhs, ControlButtonDrama rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(ControlButtonDrama lhs, ControlButtonDrama rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(ControlButtonDrama lhs, ControlButtonDrama rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(ControlButtonDrama lhs, ControlButtonDrama rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(ControlButtonDrama lhs, ControlButtonDrama rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(ControlButtonDrama lhs, ControlButtonDrama rhs)
	{
		return lhs <= rhs;
	}
}
