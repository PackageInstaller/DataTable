using System.Collections.Generic;

public class Skill10077 : ActiveSkillCtrl
{
	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
		enterExtraActionParam.Attacker = _unit;
		data.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
