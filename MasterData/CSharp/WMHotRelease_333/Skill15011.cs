using System.Collections.Generic;

public class Skill15011 : ActiveSkillCtrl
{
	private int _forcePercent = 100;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		RawSetAttributeCommand.CreateAndExcute(data, _unit.model.dynamicId, _unit, AttributeType.Hp, 0);
		RawUnitDeadCommand.CreateAndExcute(data, _unit, _unit.model.dynamicId, DamageType.None, forceDead: true, SkillInfo.ID);
		SkillIndicatorData skillRange = SkillIndicator.GetSkillRange(_unit.model, _unit.model.pos, SkillType.Attack, MapGridType.Bomb, SkillInfo.skBase.gridRangeType, SkillInfo.skBase.rangeGridsFilter, RangeGrids);
		List<GridVector> redPos = skillRange.GetRedPos(_unit.model.pos);
		GridBombPerformData battleData = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
		battleData.TimelineEvent = "bombOnGrids";
		battleData.CreateRandomBomb(_unit, redPos, string.Empty);
		data.AppendPerform(battleData);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			data.TryAddPreviewUnit(baseUnitCtrl);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
			string timelineEvent = string.Empty;
			if (i == 0)
			{
				timelineEvent = "damage";
			}
			DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: true, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}
}
