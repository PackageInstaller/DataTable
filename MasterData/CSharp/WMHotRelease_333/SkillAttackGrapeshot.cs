using System.Collections.Generic;

public class SkillAttackGrapeshot : SkillPerformLogic
{
	private int _forcePercent = 100;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		data.CanAttackBack = false;
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		previewUnit.SetAttributeInfo.Add(AttributeType.Destroy, 0f);
		DamageCheck.GetSkillDamageData(data, _unit, targets.get_Item(0), PerformData.DamageCount, isAoe: false, PerformData.SkillId, "damage", needCheckAddAttack: true, hitPos);
		return PerformData.NextPerform[0];
	}
}
