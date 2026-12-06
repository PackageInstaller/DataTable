using GameLogic.GameModules.CombatModule;

namespace behaviac;

public class CompareValue_GameLogic_GameModules_CombatModule_CharacterCamp : ICompareValue<CharacterCamp>
{
	public override bool Equal(CharacterCamp lhs, CharacterCamp rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(CharacterCamp lhs, CharacterCamp rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(CharacterCamp lhs, CharacterCamp rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(CharacterCamp lhs, CharacterCamp rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(CharacterCamp lhs, CharacterCamp rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(CharacterCamp lhs, CharacterCamp rhs)
	{
		return lhs <= rhs;
	}
}
