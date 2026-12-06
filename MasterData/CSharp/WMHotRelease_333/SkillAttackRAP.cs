using System.Collections.Generic;

public class SkillAttackRAP : SkillPerformLogic
{
	private int _forcePercent = 100;

	private int _splashPercent = 75;

	private SkillSearchUnitAroundPos _searchComponent;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
		_searchComponent = new SkillSearchUnitAroundPos(1, isManhattan: true);
		_splashPercent = int.Parse(performData.StaticParam[0]);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, PerformData.DamageCount, isAoe: false, PerformData.SkillId, "damage", needCheckAddAttack: true, hitPos);
		bool needTimelineEvent = true;
		List<int> list = _searchComponent.OnSearch(baseUnitCtrl.model.pos);
		for (int i = 0; i < list.Count; i++)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(list.get_Item(i));
			if (unitCtrl.model.ArmyTypes.Contains(ArmyType.Land) && _unit.model.IsEnemyForce(unitCtrl.model))
			{
				previewUnit.RefreshAttribute(_unit);
				previewUnit.AttributeDic.set_Item(AttributeType.ForcePercent, (float)_splashPercent);
				RawSplashAttackCommand.CreateAndExcute(data, _unit, unitCtrl, needTimelineEvent, "VFX_huopao_M_hurt.prefab");
				needTimelineEvent = false;
			}
		}
		return PerformData.NextPerform[0];
	}
}
