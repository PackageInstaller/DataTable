using System.Collections.Generic;
using UnityEngine;

public class Skill10121 : ActiveSkillCtrl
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
		previewUnit.IsTraverse = false;
		WMInt defense = baseUnitCtrl.model.Defense;
		int a = (int)defense / 50 * 5;
		a = Mathf.Min(a, 50);
		previewUnit.DamageChangePercent += a;
		if (SkillInfo.Lv == 4 && baseUnitCtrl.model.ArmySpecify == ArmySpecify.Light)
		{
			previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
		}
		int attackCount = 1;
		int iD = SkillInfo.ID;
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, attackCount, isAoe: false, iD, "damage", needCheckAddAttack: true, hitPos);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	public override void Clear()
	{
		base.Clear();
	}
}
