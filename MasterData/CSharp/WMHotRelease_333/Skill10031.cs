using System.Collections.Generic;
using UnityEngine;

public class Skill10031 : ActiveSkillCtrl
{
	private int _forcePercent = 100;

	private int _eachAddDestroy = 10;

	private List<int> _buffId = new List<int> { 28, 91 };

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		GridVector pos = _unit.model.pos;
		int num = pos.ManhattanDistanceTo(hitPos);
		int origin = _unit.model.GetOrigin(AttributeType.Destroy);
		int num2 = Mathf.RoundToInt((float)(origin * num * _eachAddDestroy) * 0.01f);
		previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += num2;
		previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
		DamageCheck.GetSkillDamageData(data, _unit, target, 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
