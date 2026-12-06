using System.Collections.Generic;
using UnityEngine;

public class SkillAttackM20MP : SkillPerformLogic
{
	private int _forcePercent = 100;

	private int _addDestroy = 1;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
		int origin = unit.model.GetOrigin(AttributeType.Destroy);
		_addDestroy = Mathf.FloorToInt((float)origin * 0.2f);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		int num = Mathf.FloorToInt((float)_forcePercent * 1f / (float)targets.Count);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, num);
			previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += _addDestroy;
			previewUnit.IgnoreDodge = true;
			string timelineEvent = string.Empty;
			if (i == 0)
			{
				timelineEvent = "damage";
			}
			DamageCheck.GetSkillDamageData(data, _unit, targets.get_Item(i), 1, isAoe: false, PerformData.SkillId, timelineEvent, needCheckAddAttack: true, hitPos);
		}
		return PerformData.NextPerform[0];
	}
}
