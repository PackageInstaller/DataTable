using BlackJack.ConfigData;

namespace behaviac;

public class CompareValue_BlackJack_ConfigData_SkillGroup : ICompareValue<SkillGroup>
{
	public override bool _0024HTc(SkillGroup _1, SkillGroup _1)
	{
		return _1 == _1;
	}

	public override bool _0024iTc(SkillGroup _1, SkillGroup _1)
	{
		return _1 != _1;
	}

	public override bool _0024ITc(SkillGroup _1, SkillGroup _1)
	{
		return _1 > _1;
	}

	public override bool _0024jTc(SkillGroup _1, SkillGroup _1)
	{
		return _1 >= _1;
	}

	public override bool _0024JTc(SkillGroup _1, SkillGroup _1)
	{
		return _1 < _1;
	}

	public override bool _0024kTc(SkillGroup _1, SkillGroup _1)
	{
		return _1 <= _1;
	}
}
