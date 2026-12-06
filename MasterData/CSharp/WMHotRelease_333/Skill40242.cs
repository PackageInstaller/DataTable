using System.Collections.Generic;
using UnityEngine;

public class Skill40242 : PassiveSkillCtrl, IPassiveSkillCD
{
	private SkillEventListener _skillEventListener;

	private SkillCDCtrl _cdCtrl;

	private SkillCounter _attackerId;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_cdCtrl = new SkillCDCtrl();
		_cdCtrl.Init(_dynamicId, skill);
		_attackerId = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(47, OnProcessEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_attackerId.SetTimes(-1);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 47);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		if (_cdCtrl.CooldownRound > 0)
		{
			return;
		}
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type) && beforeDamageParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
			if (!(unitCtrl == null) && (beforeDamageParam.SkillId == -1 || unitCtrl.skillCtrl.GetActiveSkill(beforeDamageParam.SkillId).SkillInfo.skBase.SkillRangeType == SkillRangeType.Single))
			{
				_attackerId.RawChangeCount(beforeDamageParam.PerformData, isSet: true, beforeDamageParam.AttackerId);
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.IsDodge = true;
				RawTriggerCommand.CreateAndExcute(beforeDamageParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
			}
		}
	}

	private void OnProcessEnd(int id, IParam param)
	{
		BattleProcessEndParam battleProcessEndParam = param as BattleProcessEndParam;
		if (_attackerId.GetCounterTimes() != battleProcessEndParam.Actor.model.dynamicId || (battleProcessEndParam.Type != PerformProcessType.Attack && battleProcessEndParam.Type != PerformProcessType.Skill))
		{
			return;
		}
		_attackerId.RawChangeCount(battleProcessEndParam.PerformData, isSet: true, -1);
		GridVector targetUnitPos = GetTargetUnitPos();
		if (targetUnitPos == null)
		{
			return;
		}
		GridVector gridVector = null;
		for (int i = 1; i < 10; i++)
		{
			GridVector gridVector2 = ManhattanSearch(targetUnitPos, i);
			if (gridVector2 != null)
			{
				gridVector = gridVector2;
				break;
			}
		}
		if (!(gridVector == null))
		{
			CreateMovePerformData(battleProcessEndParam.PerformData, gridVector);
		}
	}

	private GridVector GetTargetUnitPos()
	{
		GridVector result = null;
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
		int num = 100000;
		for (int i = 0; i < skillTargets.Count; i++)
		{
			int num2 = skillTargets.get_Item(i).model.pos.ManhattanDistanceTo(_unit.model.pos);
			if (num2 < num)
			{
				num = num2;
				result = skillTargets.get_Item(i).model.pos;
			}
		}
		return result;
	}

	private GridVector ManhattanSearch(GridVector originPos, int distance)
	{
		GridVector result = null;
		int num = distance * -1;
		int num2 = -1;
		int num3 = distance * -1;
		for (int i = distance; i != num; i += num2)
		{
			for (int j = num3; j <= distance; j++)
			{
				if (j == 0 && i == 0)
				{
					continue;
				}
				int num4 = Mathf.Abs(i) + Mathf.Abs(j);
				if (num4 <= distance)
				{
					GridVector gridVector = new GridVector(originPos.x + i, originPos.y + j);
					if (CheckPosCanMove(gridVector))
					{
						result = gridVector;
						break;
					}
				}
			}
		}
		return result;
	}

	private bool CheckPosCanMove(GridVector checkPos)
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
		if (!byPos.data.HasEffect(GridEffect.DX03))
		{
			return false;
		}
		return true;
	}

	private void CreateMovePerformData(PerformData performData, GridVector targetPos)
	{
		GridVector pos = _unit.model.pos;
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.IsTimelineMove = false;
		battleData.BeMovedUnit = _unit;
		battleData.SetMovePos(pos, targetPos);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = new BattleUnitLeaveEvtParam();
		battleUnitLeaveEvtParam.dynamicId = _unit.model.dynamicId;
		battleUnitLeaveEvtParam.leavePos = pos;
		battleUnitLeaveEvtParam.toPos = targetPos;
		battleUnitLeaveEvtParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(22, battleUnitLeaveEvtParam);
		BattleReachGridEvtParam battleReachGridEvtParam = new BattleReachGridEvtParam();
		battleReachGridEvtParam.dynamicId = _unit.model.dynamicId;
		battleReachGridEvtParam.grids = new List<GridVector> { targetPos };
		battleReachGridEvtParam.isChangePos = true;
		battleReachGridEvtParam.leavePos = pos;
		battleReachGridEvtParam.toPos = targetPos;
		battleReachGridEvtParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(3, battleReachGridEvtParam);
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_cdCtrl.AfterSkillTrigger();
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_cdCtrl.SetSkillReady();
	}

	public SkillCDCtrl GetCDCtrl()
	{
		return _cdCtrl;
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 47);
	}

	public override void Clear()
	{
		base.Clear();
		_cdCtrl.Clear();
		_skillEventListener.Clear();
	}
}
