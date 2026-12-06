using System.Collections.Generic;

public class Skill10083 : ActiveSkillCtrl
{
	private int _forcePercent = 100;

	private int _splasForcePercent = 50;

	private SkillSearchUnitAroundPos _searchComponent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_splasForcePercent = int.Parse(skill.skBase.SkillParameter[1]);
		_searchComponent = new SkillSearchUnitAroundPos(1, isManhattan: true);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		if (!baseUnitCtrl.model.isBigUnit)
		{
			GridBombPerformData battleData = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
			battleData.TimelineEvent = "bombOnGrids";
			List<GridVector> list = _searchComponent.OnSearchGridPos(hitPos);
			list.Add(hitPos);
			battleData.CreateRandomBomb(_unit, list, string.Empty);
			data.AppendPerform(battleData);
		}
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		bool needTimelineEvent = true;
		List<BaseUnitCtrl> splashTargets = FindTargetHelper.GetSplashTargets(_unit, baseUnitCtrl, hitPos, 1, ArmyType.Land);
		for (int i = 0; i < splashTargets.Count; i++)
		{
			BaseUnitCtrl target2 = splashTargets.get_Item(i);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.AttributeDic.set_Item(AttributeType.ForcePercent, (float)_splasForcePercent);
			RawSplashAttackCommand.CreateAndExcute(data, _unit, target2, needTimelineEvent, "VFX_huopao_M_hurt.prefab");
			needTimelineEvent = false;
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}
}
