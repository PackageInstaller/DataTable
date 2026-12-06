using System.Collections.Generic;
using UnityEngine;

public class Skill15104 : ActiveSkillCtrl
{
	private int _forcePercent = 180;

	private int _addDamagePercent = 50;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_addDamagePercent = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		previewUnit.IsTraverse = false;
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		int num = (int)baseUnitCtrl.model.Defense / 50;
		int num2 = Mathf.Min(50, num * 5);
		previewUnit.DamageChangePercent += num2;
		previewUnit.DamageChangePercent += ((_unit.model.pos.ManhattanDistanceTo(baseUnitCtrl.model.pos) == 1) ? _addDamagePercent : 0);
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
