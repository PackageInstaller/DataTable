using System.Collections.Generic;
using UnityEngine;

public class Skill15001 : PreWarningSkillCtrl
{
	private GameObject _effBone43;

	private GameObject _effBone42;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
		RawAddBuffCommand.CreateAndExcute(data, _unit, _unit, SkillInfo.skBase.BuffData.get_Item(0));
		SkillStatus382 skillStatus = _unit.BuffContainer.GetStatus(SkillInfo.skBase.BuffData.get_Item(0).Id) as SkillStatus382;
		if (_effBone43 == null)
		{
			_effBone43 = CreateChargeEff("VFX_fire_hold", "bone43");
			_effBone42 = CreateChargeEff("VFX_fire_hold", "bone42");
			_effBone43.SetActive(value: false);
			_effBone42.SetActive(value: false);
		}
		skillStatus.SetChargeEffects(_effBone42);
		skillStatus.SetChargeEffects(_effBone43);
		List<GridVector> warningRange = CalcWarningGrids();
		skillStatus.SetWarningRange(warningRange);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
