using GameLogic.GameModules.CombatModule;

namespace behaviac;

public class CompareValue_GameLogic_GameModules_CombatModule_CounterParam : ICompareValue<CounterParam>
{
	public override bool Equal(CounterParam lhs, CounterParam rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(CounterParam lhs, CounterParam rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(CounterParam lhs, CounterParam rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(CounterParam lhs, CounterParam rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(CounterParam lhs, CounterParam rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(CounterParam lhs, CounterParam rhs)
	{
		return lhs <= rhs;
	}
}
