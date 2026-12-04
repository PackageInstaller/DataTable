using IQIGame.Onigao.Logic;

namespace behaviac;

public class CompareValue_IQIGame_Onigao_Logic_ETargetRelation : ICompareValue<ETargetRelation>
{
	public override bool Equal(ETargetRelation lhs, ETargetRelation rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(ETargetRelation lhs, ETargetRelation rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(ETargetRelation lhs, ETargetRelation rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(ETargetRelation lhs, ETargetRelation rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(ETargetRelation lhs, ETargetRelation rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(ETargetRelation lhs, ETargetRelation rhs)
	{
		return lhs <= rhs;
	}
}
