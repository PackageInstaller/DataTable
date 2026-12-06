using System.Collections.Generic;

public class SkillAttack : SkillPerformLogic
{
	private int _forcePercent = 100;

	private bool _needCheckAddAttack = true;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
		if (performData.StaticParam != null && performData.StaticParam.Length > 0)
		{
			_needCheckAddAttack = performData.StaticParam[0] == "1";
		}
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		int damageCount = PerformData.DamageCount;
		int skillId = PerformData.SkillId;
		DamageCheck.GetSkillDamageData(data, _unit, targets.get_Item(0), damageCount, isAoe: false, skillId, "damage", _needCheckAddAttack, hitPos);
		return PerformData.NextPerform[0];
	}
}
