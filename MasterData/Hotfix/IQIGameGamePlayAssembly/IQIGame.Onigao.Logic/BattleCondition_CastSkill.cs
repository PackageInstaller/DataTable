using System.Collections.Generic;

namespace IQIGame.Onigao.Logic;

public class BattleCondition_CastSkill : BattleCondition
{
	private ESkillType _skillType;

	public override EBattleCheckType checkType => EBattleCheckType.CastSkill;

	protected override void OnInitialize(IReadOnlyList<int> param)
	{
		base.OnInitialize(param);
		_skillType = (ESkillType)(1 << param.get_Item(0));
	}

	protected override bool OnCheck(Battle battle, Unit unit, object param1, object param2)
	{
		if (unit != null && param1 is Skill skill)
		{
			return (skill.skillType & _skillType) > ESkillType.None;
		}
		return false;
	}
}
