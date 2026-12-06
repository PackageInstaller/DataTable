using System.Collections.Generic;
using UnityEngine;

public class Skill10029 : ActiveSkillCtrl
{
	private int _forcePercent = 100;

	private int _addDamagePercent = 100;

	private List<int> _buffId = new List<int> { 38, 91 };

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
		int origin = _unit.model.GetOrigin(AttributeType.Destroy);
		int num = Mathf.FloorToInt((float)origin * 0.5f);
		previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += num;
		previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
		if (_unit.BuffContainer.CheckHadBuff(_buffId))
		{
			previewUnit.DamageChangePercent += _addDamagePercent;
		}
		DamageCheck.GetSkillDamageData(data, _unit, target, 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
