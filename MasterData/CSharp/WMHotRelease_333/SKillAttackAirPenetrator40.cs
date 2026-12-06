using System.Collections.Generic;
using UnityEngine;

public class SKillAttackAirPenetrator40 : SkillPerformLogic
{
	private int _forcePercent = 100;

	private int _eachAddDestroy = 15;

	private int _statusId = 234;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		BaseUnitCtrl target = targets.get_Item(0);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		GridVector pos = _unit.model.pos;
		int num = pos.ManhattanDistanceTo(hitPos);
		if (num > 1 && !_unit.BuffContainer.CheckHadBuff(_statusId))
		{
			int origin = _unit.model.GetOrigin(AttributeType.Destroy);
			int num2 = Mathf.RoundToInt((float)(origin * _eachAddDestroy) * 0.01f);
			previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += num2;
		}
		DamageCheck.GetSkillDamageData(data, _unit, target, PerformData.DamageCount, isAoe: false, PerformData.SkillId, "damage", needCheckAddAttack: true, hitPos);
		return PerformData.NextPerform[0];
	}
}
