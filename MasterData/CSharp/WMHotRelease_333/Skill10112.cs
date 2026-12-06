using System.Collections.Generic;
using UnityEngine;

public class Skill10112 : ActiveSkillCtrl, ITrigger
{
	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetPhases(data, targets, hitPos);
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage, _phaseList);
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		bool flag = CheckRoundPos(baseUnitCtrl, out var nearestPos);
		if (CheckCanDrag(baseUnitCtrl) && flag)
		{
			GridVector pos = baseUnitCtrl.model.pos;
			PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
			battleData.DataType = PerformDataType.None;
			battleData.TimelineEvent = "setMove";
			battleData.BeMovedUnit = baseUnitCtrl;
			battleData.IsTimelineMove = false;
			battleData.SetMovePos(baseUnitCtrl.model.pos, nearestPos);
			baseUnitCtrl.model.UpdatePosition(nearestPos);
			battleData.AddEffect("VFX_warp01", baseUnitCtrl.model.OriginPos);
			battleData.AddEffect("VFX_warp02", nearestPos);
			data.AppendPerform(battleData);
			TriggerData battleData2 = BattleDataPool.Inst.GetBattleData<TriggerData>();
			TriggerParam battleData3 = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData3.IntValue = baseUnitCtrl.model.dynamicId;
			battleData3.GridVector = nearestPos;
			battleData2.Init(_unit, null, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, battleData3);
			battleData2.PreExcute();
			data.AppendPerform(battleData2);
			BattleUnitDisplacementEndEvtParam eventParamData = BattleDataPool.Inst.GetEventParamData<BattleUnitDisplacementEndEvtParam>();
			eventParamData.InitiatorId = _unit.model.dynamicId;
			eventParamData.RecipientId = baseUnitCtrl.model.dynamicId;
			eventParamData.LeavePos = pos;
			eventParamData.ToPos = nearestPos;
			eventParamData.IsActive = false;
			eventParamData.PerformData = data;
			BattleEventSystem.Inst.DispatchEvent(12, eventParamData);
		}
		if (_unit.model.IsEnemyForce(baseUnitCtrl.model))
		{
			RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
			return;
		}
		string text = "0";
		do
		{
			text = _skillLogicDic.get_Item(text).CreatePerform(data, targets, hitPos);
		}
		while (!(text == "-1"));
		if (SkillInfo.Lv == 4)
		{
			RawAddBuffCommand.CreateAndExcute(data, _unit, baseUnitCtrl, SkillInfo.skBase.BuffData.get_Item(0));
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(param.IntValue);
		unitCtrl.model.UpdatePosition(param.GridVector);
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(param.IntValue);
		unitCtrl.model.RevertToOriginPosition();
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(param.IntValue);
		unitCtrl.model.UpdateOriginPosition();
	}

	private bool CheckGridValid(GridVector movePos, BaseUnitCtrl target)
	{
		MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(movePos);
		if (byPos == null)
		{
			return false;
		}
		if (byPos.hasUnit)
		{
			return false;
		}
		if (byPos.data.IsCannotStay(target.model))
		{
			return false;
		}
		return true;
	}

	private bool CheckRoundPos(BaseUnitCtrl target, out GridVector nearestPos)
	{
		GridVector pos = _unit.model.pos;
		int num = pos.ManhattanDistanceTo(target.model.pos);
		nearestPos = GridVector.INVALID;
		for (int i = 1; i < num; i++)
		{
			GridVector nearestPos2 = GetNearestPos(i, pos, target);
			if (!nearestPos2.IsInvalid)
			{
				nearestPos = nearestPos2;
				return true;
			}
		}
		return false;
	}

	private GridVector GetNearestPos(int range, GridVector centerPos, BaseUnitCtrl target)
	{
		int num = int.MaxValue;
		GridVector zero = GridVector.zero;
		bool flag = false;
		GridVector zero2 = GridVector.zero;
		for (int i = -range; i <= range; i++)
		{
			for (int j = -range; j <= range; j++)
			{
				if (Mathf.Abs(i) + Mathf.Abs(j) != range)
				{
					continue;
				}
				zero2.x = centerPos.x + i;
				zero2.y = centerPos.y + j;
				if (CheckGridValid(zero2, target))
				{
					int num2 = zero2.ManhattanDistanceTo(target.model.pos);
					if (num2 < num)
					{
						num = num2;
						flag = true;
						zero.Copy(zero2);
					}
				}
			}
		}
		if (flag)
		{
			return zero;
		}
		return GridVector.INVALID;
	}

	private bool CheckCanDrag(BaseUnitCtrl target)
	{
		if (target.model.ArmySpecify == ArmySpecify.Heavy)
		{
			return false;
		}
		if (target.UnitAI is ISPGMode iSPGMode && iSPGMode.GetSPGMode() == SelfPropelledArtilleryMode.SetUp)
		{
			return false;
		}
		return true;
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
