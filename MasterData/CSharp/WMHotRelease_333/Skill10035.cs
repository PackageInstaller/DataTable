using System.Collections.Generic;
using UnityEngine;

public class Skill10035 : ActiveSkillCtrl
{
	private int _forcePercent = 100;

	private int _addDamagePercent = 100;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_addDamagePercent = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		int origin = _unit.model.GetOrigin(AttributeType.Destroy);
		int num = Mathf.FloorToInt((float)origin * 0.15f);
		previewUnit.AttributeDic.get_Item(AttributeType.Destroy) -= num;
		if (baseUnitCtrl.model.ArmySoldier == ArmySoldier.AirFighter)
		{
			previewUnit.DamageChangePercent += 25;
		}
		if (baseUnitCtrl.model.ArmySoldier == ArmySoldier.AirBomber)
		{
			previewUnit.DamageChangePercent += _addDamagePercent;
		}
		if (SkillInfo.Lv == 4)
		{
			previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
		}
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		if (_unit.model.CommandSkill != null)
		{
			int iD = _unit.model.CommandSkill.ID;
			ChangeActiveSkillCDData.RawSetActiveSkillReady(data, _unit, iD);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
