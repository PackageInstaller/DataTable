using System.Collections.Generic;
using UnityEngine;

public class SkillAttackPTAB : SkillPerformLogic
{
	private int _forcePercent = 100;

	private int _addDestroy;

	private int _addDamagePercent;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
		int origin = unit.model.GetOrigin(AttributeType.Destroy);
		_addDestroy = Mathf.FloorToInt((float)origin * 0.3f);
		if (performData.SkillParam.Length == 2)
		{
			_addDamagePercent = int.Parse(performData.SkillParam[1]);
		}
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
			previewUnit.IgnoreDodge = true;
			if (baseUnitCtrl.model.ArmySpecify == ArmySpecify.Medium)
			{
				previewUnit.DamageChangePercent += _addDamagePercent;
			}
			previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += _addDestroy;
			DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: false, PerformData.SkillId, "damage", needCheckAddAttack: true, hitPos);
		}
		return PerformData.NextPerform[0];
	}
}
