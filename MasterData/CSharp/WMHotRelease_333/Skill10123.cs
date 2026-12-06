using System.Collections.Generic;

public class Skill10123 : ActiveSkillCtrl
{
	private int _damagePercent = 1;

	private int _splashPercent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_damagePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_splashPercent = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetPhases(data, targets, hitPos);
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl target = ((targets.Count != 0) ? targets.get_Item(0) : null);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, skillPerform, damageType, _phaseList);
		_phaseList.Clear();
		GridVector pos = _unit.model.pos;
		List<GridVector> redPos = SkillIndicator.GetSkillRange(_unit.model, SkillInfo.skBase, pos).GetRedPos(pos);
		if (SkillInfo.skBase.NeedGridBombPerform)
		{
			GridBombPerformData battleData = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
			battleData.TimelineEvent = "bombOnGrids";
			battleData.CreateRandomBomb(_unit, redPos, string.Empty);
			data.AppendPerform(battleData);
		}
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		list.AddRange(targets);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, _damagePercent);
			if ((int)baseUnitCtrl.model.Armor <= 0)
			{
				previewUnit.DamageChangePercent += 25;
			}
			if (baseUnitCtrl.model.ArmySoldier == ArmySoldier.Barbette)
			{
				previewUnit.DamageChangePercent += 50;
			}
			string timelineEvent = string.Empty;
			if (i == 0)
			{
				timelineEvent = "damage";
			}
			DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: true, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
		}
		if (dynamicParam != null)
		{
			IndicatorDir skillDir = dynamicParam.SkillDir;
			GridVector zero = GridVector.zero;
			bool needSplashEvent = true;
			for (int j = 0; j < redPos.Count; j++)
			{
				GridVector gridVector = redPos.get_Item(j);
				if (skillDir == IndicatorDir.Left || skillDir == IndicatorDir.Right)
				{
					zero.x = gridVector.x;
					zero.y = gridVector.y + 1;
					if (SplashTarget(data, zero, needSplashEvent, list))
					{
						needSplashEvent = false;
					}
					zero.x = gridVector.x;
					zero.y = gridVector.y - 1;
					if (SplashTarget(data, zero, needSplashEvent, list))
					{
						needSplashEvent = false;
					}
				}
				else
				{
					zero.x = gridVector.x + 1;
					zero.y = gridVector.y;
					if (SplashTarget(data, zero, needSplashEvent, list))
					{
						needSplashEvent = false;
					}
					zero.x = gridVector.x - 1;
					zero.y = gridVector.y;
					if (SplashTarget(data, zero, needSplashEvent, list))
					{
						needSplashEvent = false;
					}
				}
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private bool SplashTarget(PerformData data, GridVector pos, bool needSplashEvent, List<BaseUnitCtrl> damageTargetsRecord)
	{
		BaseUnitCtrl unitOnGrid = GetUnitOnGrid(pos);
		if (unitOnGrid == null)
		{
			return false;
		}
		if (damageTargetsRecord.Contains(unitOnGrid))
		{
			return false;
		}
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.AttributeDic.set_Item(AttributeType.ForcePercent, (float)_splashPercent);
		if ((int)unitOnGrid.model.Armor <= 0)
		{
			previewUnit.DamageChangePercent += 25;
		}
		if (unitOnGrid.model.ArmySoldier == ArmySoldier.Barbette)
		{
			previewUnit.DamageChangePercent += 50;
		}
		damageTargetsRecord.Add(unitOnGrid);
		RawSplashAttackCommand.CreateAndExcute(data, _unit, unitOnGrid, needSplashEvent, string.Empty);
		return true;
	}

	private BaseUnitCtrl GetUnitOnGrid(GridVector pos)
	{
		MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(pos);
		if (byPos == null)
		{
			return null;
		}
		if (!byPos.hasUnit)
		{
			return null;
		}
		if (!byPos.curUnit.ArmyTypes.Contains(ArmyType.Land))
		{
			return null;
		}
		if (!byPos.curUnit.IsEnemyForce(_unit.model))
		{
			return null;
		}
		return UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
	}
}
