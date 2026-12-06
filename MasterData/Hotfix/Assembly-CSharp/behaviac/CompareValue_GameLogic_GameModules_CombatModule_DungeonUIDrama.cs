using GameLogic.GameModules.CombatModule;

namespace behaviac;

public class CompareValue_GameLogic_GameModules_CombatModule_DungeonUIDrama : ICompareValue<DungeonUIDrama>
{
	public override bool Equal(DungeonUIDrama lhs, DungeonUIDrama rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(DungeonUIDrama lhs, DungeonUIDrama rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(DungeonUIDrama lhs, DungeonUIDrama rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(DungeonUIDrama lhs, DungeonUIDrama rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(DungeonUIDrama lhs, DungeonUIDrama rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(DungeonUIDrama lhs, DungeonUIDrama rhs)
	{
		return lhs <= rhs;
	}
}
