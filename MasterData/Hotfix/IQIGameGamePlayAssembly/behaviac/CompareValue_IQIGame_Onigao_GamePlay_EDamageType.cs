using IQIGame.Onigao.GamePlay;

namespace behaviac;

public class CompareValue_IQIGame_Onigao_GamePlay_EDamageType : ICompareValue<EDamageType>
{
	public override bool Equal(EDamageType lhs, EDamageType rhs)
	{
		return lhs == rhs;
	}

	public override bool NotEqual(EDamageType lhs, EDamageType rhs)
	{
		return lhs != rhs;
	}

	public override bool Greater(EDamageType lhs, EDamageType rhs)
	{
		return lhs > rhs;
	}

	public override bool GreaterEqual(EDamageType lhs, EDamageType rhs)
	{
		return lhs >= rhs;
	}

	public override bool Less(EDamageType lhs, EDamageType rhs)
	{
		return lhs < rhs;
	}

	public override bool LessEqual(EDamageType lhs, EDamageType rhs)
	{
		return lhs <= rhs;
	}
}
