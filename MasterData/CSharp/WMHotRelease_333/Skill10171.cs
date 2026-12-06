using System.Collections.Generic;

public class Skill10171 : AssaultSkillCtrl
{
	private const int _targetStatusId = 518;

	private int _forcePercent;

	private int _addForcePercentRatio = 10;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_addForcePercentRatio = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		GridVector pos = _unit.model.pos;
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = _unit;
		battleData.SetMovePos(pos, _moveToPos);
		data.AppendPerform(battleData);
		if (SkillInfo.skBase.NeedGridBombPerform)
		{
			List<GridVector> redPos = SkillIndicator.GetSkillRange(_unit.model, SkillInfo.skBase, pos).GetRedPos(pos);
			GridBombPerformData battleData2 = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
			battleData2.TimelineEvent = "bombOnGrids";
			battleData2.CreateDiffuseBomb(_unit, redPos, pos);
			data.AppendPerform(battleData2);
		}
		if (targets.Count > 0)
		{
			PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
			int forcePercent = _forcePercent;
			int num = 0;
			if (_unit.BuffContainer.CheckHadBuff(518))
			{
				num += targets.Count * _addForcePercentRatio;
			}
			for (int i = 0; i < targets.Count; i++)
			{
				previewUnit.RefreshAttribute(_unit);
				previewUnit.SetAttribute(AttributeType.ForcePercent, forcePercent);
				previewUnit.IgnoreDodge = true;
				previewUnit.DamageChangePercent += num;
				string timelineEvent = string.Empty;
				if (i == 0)
				{
					timelineEvent = "damage";
				}
				DamageCheck.GetSkillDamageData(data, _unit, targets.get_Item(i), 1, isAoe: false, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
			}
		}
		battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = _unit;
		battleData.SetMovePos(pos, _desPos);
		_unit.model.UpdatePosition(_desPos);
		data.AppendPerform(battleData);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}
}
