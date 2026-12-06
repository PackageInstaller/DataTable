using GameLogic.GameModules.CombatModule;

namespace behaviac;

public class CompareValue_GameLogic_GameModules_CombatModule_MonsterWatchOnType : ICompareValue<MonsterWatchOnType>
{
	public override bool Equal(MonsterWatchOnType lhs, MonsterWatchOnType rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(MonsterWatchOnType lhs, MonsterWatchOnType rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(MonsterWatchOnType lhs, MonsterWatchOnType rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(MonsterWatchOnType lhs, MonsterWatchOnType rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(MonsterWatchOnType lhs, MonsterWatchOnType rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(MonsterWatchOnType lhs, MonsterWatchOnType rhs)
	{
		return lhs <= rhs;
	}
}
