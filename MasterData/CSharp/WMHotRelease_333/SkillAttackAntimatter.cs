using System.Collections.Generic;

public class SkillAttackAntimatter : SkillPerformLogic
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
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		previewUnit.DamageChangeValue += baseUnitCtrl.model.MaxArmor;
		previewUnit.SetAttributeInfo.Add(AttributeType.Destroy, (int)baseUnitCtrl.model.Defense);
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, PerformData.DamageCount, isAoe: false, PerformData.SkillId, "damage", needCheckAddAttack: true, hitPos);
		return PerformData.NextPerform[0];
	}
}
