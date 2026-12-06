using GameLogic.GameModules.CombatModule;

namespace behaviac;

public class CompareValue_GameLogic_GameModules_CombatModule_AISmoothType : ICompareValue<AISmoothType>
{
	public override bool Equal(AISmoothType lhs, AISmoothType rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(AISmoothType lhs, AISmoothType rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(AISmoothType lhs, AISmoothType rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(AISmoothType lhs, AISmoothType rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(AISmoothType lhs, AISmoothType rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(AISmoothType lhs, AISmoothType rhs)
	{
		return lhs <= rhs;
	}
}
