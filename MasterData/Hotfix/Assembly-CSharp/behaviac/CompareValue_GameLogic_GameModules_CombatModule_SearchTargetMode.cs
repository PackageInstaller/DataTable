using GameLogic.GameModules.CombatModule;

namespace behaviac;

public class CompareValue_GameLogic_GameModules_CombatModule_SearchTargetMode : ICompareValue<SearchTargetMode>
{
	public override bool Equal(SearchTargetMode lhs, SearchTargetMode rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(SearchTargetMode lhs, SearchTargetMode rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(SearchTargetMode lhs, SearchTargetMode rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(SearchTargetMode lhs, SearchTargetMode rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(SearchTargetMode lhs, SearchTargetMode rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(SearchTargetMode lhs, SearchTargetMode rhs)
	{
		return lhs <= rhs;
	}
}
