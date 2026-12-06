using System.Collections.Generic;

public class SkillAttackIgnoreDefense : SkillPerformLogic
{
	private int _forcePercent = 100;

	private int _ignorePercent;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
		_ignorePercent = int.Parse(performData.SkillParam[1]);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		if (_ignorePercent >= 100)
		{
			previewUnit.IgnoreDefense = true;
		}
		else
		{
			previewUnit.IgnoreDefensePercent = _ignorePercent;
		}
		DamageCheck.GetSkillDamageData(data, _unit, targets.get_Item(0), PerformData.DamageCount, isAoe: false, PerformData.SkillId, "damage", needCheckAddAttack: true, hitPos);
		return PerformData.NextPerform[0];
	}
}
