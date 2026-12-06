using System.Collections.Generic;

public class SkillAttackHVAP : SkillPerformLogic
{
	private int _forcePercent = 100;

	private int _subDefense;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
		_subDefense = int.Parse(performData.SkillParam[1]);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		BaseUnitCtrl target = targets.get_Item(0);
		previewUnit.TargetDefenseChangePercent += _subDefense;
		DamageCheck.GetSkillDamageData(data, _unit, target, PerformData.DamageCount, isAoe: false, PerformData.SkillId, "damage", needCheckAddAttack: true, hitPos);
		return PerformData.NextPerform[0];
	}
}
