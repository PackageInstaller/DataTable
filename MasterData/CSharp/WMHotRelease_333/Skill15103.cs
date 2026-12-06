using System;
using System.Collections.Generic;

public class Skill15103 : ActiveSkillCtrl
{
	private int _forcePercent = 100;

	private int _summonCardId = 10150;

	private int _targetStatusId = 504;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_summonCardId = int.Parse(skill.skBase.SkillParameter[1]);
		_targetStatusId = int.Parse(skill.skBase.SkillParameter[2]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		GridVector pos = MapGridLayout.inst.gridData.cameraGrid.pos;
		GridVector gridVector = null;
		if (CheckPosCanMoveOrSummon(pos))
		{
			gridVector = pos;
		}
		else
		{
			for (int i = 1; i < 10; i++)
			{
				GridVector gridVector2 = ManhattanSearch(pos, i);
				if (gridVector2 != null)
				{
					gridVector = gridVector2;
					break;
				}
			}
		}
		GridVector pos2 = _unit.model.pos;
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.IsTimelineMove = false;
		battleData.BeMovedUnit = _unit;
		battleData.SetMovePos(pos2, gridVector);
		battleData.AddEffect("VFX_BL004_xiao", pos2);
		battleData.AddEffect("VFX_BL004_chu", gridVector);
		battleData.PreExcute();
		data.AppendPerform(battleData);
		BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = new BattleUnitLeaveEvtParam();
		battleUnitLeaveEvtParam.dynamicId = _unit.model.dynamicId;
		battleUnitLeaveEvtParam.leavePos = pos2;
		battleUnitLeaveEvtParam.toPos = gridVector;
		battleUnitLeaveEvtParam.PerformData = data;
		BattleEventSystem.Inst.DispatchEvent(22, battleUnitLeaveEvtParam);
		BattleReachGridEvtParam battleReachGridEvtParam = new BattleReachGridEvtParam();
		battleReachGridEvtParam.dynamicId = _unit.model.dynamicId;
		battleReachGridEvtParam.grids = new List<GridVector> { gridVector };
		battleReachGridEvtParam.isChangePos = true;
		battleReachGridEvtParam.leavePos = pos2;
		battleReachGridEvtParam.toPos = gridVector;
		battleReachGridEvtParam.PerformData = data;
		BattleEventSystem.Inst.DispatchEvent(3, battleReachGridEvtParam);
		CameraFollowData battleData2 = BattleDataPool.Inst.GetBattleData<CameraFollowData>();
		battleData2.Target = _unit;
		data.AppendPerform(battleData2);
		HitEffectData battleData3 = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData3.Init(_unit, targets, "hit", isRepair: false);
		data.AppendPerform(battleData3);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int j = 0; j < targets.Count; j++)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(j);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
			DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: true, SkillInfo.ID, (j != 0) ? string.Empty : "damage", needCheckAddAttack: true, hitPos);
			if (baseUnitCtrl.model.IsDead)
			{
				RawSummonCommand.CreateAndExcute(data, _unit, baseUnitCtrl.model.pos, SkillInfo.ID, _summonCardId, isMonster: true, _unit.model.Info.Elite, _unit.model.Info.level);
			}
			else
			{
				if (!baseUnitCtrl.BuffContainer.CheckHadBuff(_targetStatusId))
				{
					continue;
				}
				GridVector pos3 = baseUnitCtrl.model.pos;
				for (int k = 1; k < 10; k++)
				{
					GridVector gridVector3 = ManhattanSearch(pos3, k);
					if (gridVector3 != null)
					{
						RawSummonCommand.CreateAndExcute(data, _unit, gridVector3, SkillInfo.ID, _summonCardId, isMonster: true, _unit.model.Info.Elite, _unit.model.Info.level);
						break;
					}
				}
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private bool CheckPosCanMoveOrSummon(GridVector checkPos)
	{
		MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(checkPos);
		if (byPos == null)
		{
			return false;
		}
		if (byPos.hasUnit || !byPos.data.isAttackRange)
		{
			return false;
		}
		if (!byPos.data.HasEffect(GridEffect.DX01))
		{
			return false;
		}
		return true;
	}

	private GridVector ManhattanSearch(GridVector originPos, int distance)
	{
		for (int num = originPos.x + distance; num > originPos.x; num--)
		{
			for (int num2 = originPos.y; num2 > originPos.y - distance; num2--)
			{
				if (Math.Abs(num - originPos.x) + Math.Abs(num2 - originPos.y) == distance)
				{
					GridVector gridVector = new GridVector(num, num2);
					if (CheckPosCanMoveOrSummon(gridVector))
					{
						return gridVector;
					}
				}
			}
		}
		for (int num3 = originPos.x; num3 > originPos.x - distance; num3--)
		{
			for (int i = originPos.y - distance; i < originPos.y; i++)
			{
				if (Math.Abs(num3 - originPos.x) + Math.Abs(i - originPos.y) == distance)
				{
					GridVector gridVector2 = new GridVector(num3, i);
					if (CheckPosCanMoveOrSummon(gridVector2))
					{
						return gridVector2;
					}
				}
			}
		}
		for (int j = originPos.x - distance; j < originPos.x; j++)
		{
			for (int k = originPos.y; k < originPos.y + distance; k++)
			{
				if (Math.Abs(j - originPos.x) + Math.Abs(k - originPos.y) == distance)
				{
					GridVector gridVector3 = new GridVector(j, k);
					if (CheckPosCanMoveOrSummon(gridVector3))
					{
						return gridVector3;
					}
				}
			}
		}
		for (int l = originPos.x; l < originPos.x + distance; l++)
		{
			for (int num4 = originPos.y + distance; num4 > originPos.y; num4--)
			{
				if (Math.Abs(l - originPos.x) + Math.Abs(num4 - originPos.y) == distance)
				{
					GridVector gridVector4 = new GridVector(l, num4);
					if (CheckPosCanMoveOrSummon(gridVector4))
					{
						return gridVector4;
					}
				}
			}
		}
		return null;
	}
}
