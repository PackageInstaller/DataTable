using System.Collections.Generic;
using UnityEngine;

public class Skill15088 : ActiveSkillCtrl
{
	private int _repairPercent = 30;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_repairPercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, GetTimelineName(SkillInfo), DamageType.SkillDamage);
		int repairValue = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _repairPercent) * 0.01f);
		RepairCheck.GetRepairDataWithValue(data, _unit, _unit, DamageType.RecoverArmor, repairValue, needTimelineEvent: true);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
