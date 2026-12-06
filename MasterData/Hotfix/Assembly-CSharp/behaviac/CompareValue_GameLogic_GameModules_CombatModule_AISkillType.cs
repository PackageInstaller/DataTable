using GameLogic.GameModules.CombatModule;

namespace behaviac;

public class CompareValue_GameLogic_GameModules_CombatModule_AISkillType : ICompareValue<AISkillType>
{
	public override bool Equal(AISkillType lhs, AISkillType rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(AISkillType lhs, AISkillType rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(AISkillType lhs, AISkillType rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(AISkillType lhs, AISkillType rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(AISkillType lhs, AISkillType rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(AISkillType lhs, AISkillType rhs)
	{
		return lhs <= rhs;
	}
}
