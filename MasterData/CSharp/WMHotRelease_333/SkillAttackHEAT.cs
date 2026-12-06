using System.Collections.Generic;
using UnityEngine;

public class SkillAttackHEAT : SkillPerformLogic
{
	private int _forcePercent = 100;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		previewUnit.IsTraverse = false;
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		int num = (int)baseUnitCtrl.model.Defense / 50;
		int num2 = Mathf.Min(50, num * 5);
		previewUnit.DamageChangePercent += num2;
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, PerformData.DamageCount, isAoe: false, PerformData.SkillId, "damage", needCheckAddAttack: true, hitPos);
		return PerformData.NextPerform[0];
	}
}
