using System.Collections.Generic;

public class Skill20124 : ActiveSkillCtrl
{
	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
	}

	public override void GetSkillPerform(PerformData data, List<MapGridItemCtrl> targets, SkillDynamicParam dynamicParam = null)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, SkillInfo.skBase.skillPerform, DamageType.None);
		for (int i = 0; i < targets.Count; i++)
		{
			RawAddBuffCommand.CreateAndExcute(data, _unit, targets.get_Item(i), SkillInfo.skBase.BuffData.get_Item(0));
			RawAddBuffCommand.CreateAndExcute(data, _unit, targets.get_Item(i), SkillInfo.skBase.BuffData.get_Item(1));
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
