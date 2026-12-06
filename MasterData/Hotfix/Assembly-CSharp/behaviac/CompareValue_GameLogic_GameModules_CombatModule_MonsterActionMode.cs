using GameLogic.GameModules.CombatModule;

namespace behaviac;

public class CompareValue_GameLogic_GameModules_CombatModule_MonsterActionMode : ICompareValue<MonsterActionMode>
{
	public override bool Equal(MonsterActionMode lhs, MonsterActionMode rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(MonsterActionMode lhs, MonsterActionMode rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(MonsterActionMode lhs, MonsterActionMode rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(MonsterActionMode lhs, MonsterActionMode rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(MonsterActionMode lhs, MonsterActionMode rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(MonsterActionMode lhs, MonsterActionMode rhs)
	{
		return lhs <= rhs;
	}
}
