using System.Collections.Generic;
using UnityEngine;

public class SkillAttackAPDS : SkillPerformLogic
{
	private int _forcePercent = 100;

	private int _addDestroy = 1;

	private int _addDamagePercent;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
		if (performData.SkillParam.Length == 2)
		{
			_addDamagePercent = int.Parse(performData.SkillParam[1]);
		}
		int origin = unit.model.GetOrigin(AttributeType.Destroy);
		_addDestroy = Mathf.FloorToInt((float)origin * 0.5f);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += _addDestroy;
		previewUnit.DamageChangePercent += _addDamagePercent;
		DamageCheck.GetSkillDamageData(data, _unit, targets.get_Item(0), PerformData.DamageCount, isAoe: false, PerformData.SkillId, "damage", needCheckAddAttack: true, hitPos);
		return PerformData.NextPerform[0];
	}
}
