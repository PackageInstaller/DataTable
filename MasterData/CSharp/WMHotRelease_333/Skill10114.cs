using System.Collections.Generic;

public class Skill10114 : AssaultSkillCtrl
{
	private int _forcePercent = 100;

	private int _addForcePercent = 50;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_addForcePercent = int.Parse(skill.skBase.SkillParameter[1]);
	}

	protected override void GetAssaultPerform(PerformData data)
	{
		GetPhases(data, _targets, null);
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl baseUnitCtrl = ((_targets == null || _targets.Count <= 0) ? null : _targets.get_Item(0));
		PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, skillPerform, damageType);
		_phaseList.Clear();
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = _unit;
		GridVector pos = _unit.model.pos;
		GridVector moveToPos = _moveToPos;
		battleData.SetMovePos(pos, moveToPos);
		_unit.model.UpdatePosition(moveToPos);
		data.AppendPerform(battleData);
		if (SkillInfo.skBase.NeedGridBombPerform)
		{
			GridBombPerformData battleData2 = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
			battleData2.TimelineEvent = "bombOnGrids";
			battleData2.CreateLinePathBomb(_unit, pos, moveToPos);
			data.AppendPerform(battleData2);
		}
		if (_targets.Count == 0)
		{
			return;
		}
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		List<BaseUnitCtrl> list = SkillTargetsHelper.PassiveGetSkillTargets(_unit.model, _unit.model.pos, RangeGrids, SkillInfo.skBase.SkillTargets, SkillInfo.skBase.SkillType, MapGridType.Skill, GridRangeType.AttackRange, SkillInfo.skBase.rangeGridsFilter);
		if (list.Count <= 2)
		{
			DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: false, GridVector.INVALID);
		}
		else
		{
			DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, GridVector.INVALID);
		}
		if (list.Count == 1)
		{
			AddAttack(data, previewUnit, baseUnitCtrl, needCheckAddAttack: false);
			AddAttack(data, previewUnit, baseUnitCtrl, needCheckAddAttack: true);
		}
		else if (list.Count == 2)
		{
			AddAttack(data, previewUnit, list.get_Item(0), needCheckAddAttack: true);
			AddAttack(data, previewUnit, list.get_Item(1), needCheckAddAttack: true);
		}
		else if (list.Count == 3)
		{
			for (int i = 0; i < list.Count; i++)
			{
				BaseUnitCtrl baseUnitCtrl2 = list.get_Item(i);
				if (baseUnitCtrl2.model.dynamicId != baseUnitCtrl.model.dynamicId)
				{
					AddAttack(data, previewUnit, baseUnitCtrl2, needCheckAddAttack: true);
				}
			}
		}
		else
		{
			int count = list.Count;
			int num = 0;
			for (int j = 0; j < count; j++)
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
				int randomInt = probabilityTriggerData.GetRandomInt(0, list.Count);
				BaseUnitCtrl baseUnitCtrl3 = list.get_Item(randomInt);
				if (baseUnitCtrl3.model.dynamicId == _unit.model.dynamicId)
				{
					list.RemoveAt(randomInt);
					continue;
				}
				list.RemoveAt(randomInt);
				AddAttack(data, previewUnit, baseUnitCtrl3, needCheckAddAttack: true);
				num++;
				if (num == 2)
				{
					break;
				}
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void AddAttack(PerformData data, PreviewUnit previewAttacker, BaseUnitCtrl target, bool needCheckAddAttack)
	{
		previewAttacker.RefreshAttribute(_unit);
		previewAttacker.SetAttribute(AttributeType.ForcePercent, _addForcePercent);
		DamageCheck.GetSkillDamageData(data, _unit, target, 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack, GridVector.INVALID, DamageType.AddDamage);
	}
}
