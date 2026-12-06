using System.Collections.Generic;
using UnityEngine;

public class SkillAttackTSHEField : SkillPerformLogic
{
	private int _forcePercent = 100;

	private int _subDestroy = 1;

	private int _addDamagePercent = 30;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
		int origin = unit.model.GetOrigin(AttributeType.Destroy);
		_subDestroy = Mathf.FloorToInt((float)origin * 0.2f) * -1;
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
			previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += _subDestroy;
			if ((int)baseUnitCtrl.model.Armor == 0)
			{
				previewUnit.DamageChangePercent += _addDamagePercent;
			}
			DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: false, PerformData.SkillId, "damage", needCheckAddAttack: true, hitPos);
		}
		return PerformData.NextPerform[0];
	}
}
