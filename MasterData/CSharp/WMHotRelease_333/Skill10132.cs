using System.Collections.Generic;
using UnityEngine;

public class Skill10132 : ActiveSkillCtrl
{
	private int _forcePercent = 50;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetPhases(data, targets, hitPos);
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, skillPerform, damageType);
		_phaseList.Clear();
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		int num = Mathf.FloorToInt((float)_unit.model.GetOrigin(AttributeType.Destroy) * 0.5f);
		previewUnit.AttributeDic.get_Item(AttributeType.Destroy) -= num;
		if ((int)baseUnitCtrl.model.Armor == 0)
		{
			previewUnit.DamageChangePercent += 25;
		}
		int attackCount = 1;
		int iD = SkillInfo.ID;
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, attackCount, isAoe: false, iD, "damage", needCheckAddAttack: true, hitPos);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
