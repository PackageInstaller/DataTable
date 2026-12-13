using BlackJack.ConfigData;

namespace behaviac;

public class CompareValue_BlackJack_ConfigData_AITargetFlag : ICompareValue<AITargetFlag>
{
	public override bool _0024HTc(AITargetFlag _1, AITargetFlag _1)
	{
		return _1 == _1;
	}

	public override bool _0024iTc(AITargetFlag _1, AITargetFlag _1)
	{
		return _1 != _1;
	}

	public override bool _0024ITc(AITargetFlag _1, AITargetFlag _1)
	{
		return _1 > _1;
	}

	public override bool _0024jTc(AITargetFlag _1, AITargetFlag _1)
	{
		return _1 >= _1;
	}

	public override bool _0024JTc(AITargetFlag _1, AITargetFlag _1)
	{
		return _1 < _1;
	}

	public override bool _0024kTc(AITargetFlag _1, AITargetFlag _1)
	{
		return _1 <= _1;
	}
}
