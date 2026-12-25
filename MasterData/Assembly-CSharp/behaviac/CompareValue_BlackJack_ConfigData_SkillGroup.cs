using BlackJack.ConfigData;

namespace behaviac;

public class CompareValue_BlackJack_ConfigData_SkillGroup : ICompareValue<SkillGroup>
{
	public override bool _0024YYc(SkillGroup p1, SkillGroup p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(SkillGroup p1, SkillGroup p2)
	{
		return p1 != p2;
	}

	public override bool _0024ZYc(SkillGroup p1, SkillGroup p2)
	{
		return p1 > p2;
	}

	public override bool _0024azc(SkillGroup p1, SkillGroup p2)
	{
		return p1 >= p2;
	}

	public override bool _0024Azc(SkillGroup p1, SkillGroup p2)
	{
		return p1 < p2;
	}

	public override bool _0024bzc(SkillGroup p1, SkillGroup p2)
	{
		return p1 <= p2;
	}
}
