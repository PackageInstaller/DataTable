using System.Collections.Generic;
using UnityEngine;

public class Skill15097 : ActiveSkillCtrl, ITrigger
{
	private float _forcePercentToTarget;

	private int _currentCount = 1;

	private GridVector _targetGrid;

	private BaseUnitCtrl _targetCtrl;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercentToTarget = int.Parse(skill.skBase.SkillParameter[0]);
		_currentCount = 1;
		BattleEventSystem.Inst.AddEventListener(4, OnUnitDead, this);
		BattleEventSystem.Inst.AddEventListener(0, OnBattleRound, this);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = null;
		GridVector gridVector = null;
		_targetGrid = null;
		_targetCtrl = null;
		int num = 0;
		for (int i = 0; i < targets.Count; i++)
		{
			int num2 = targets.get_Item(i).model.pos.ManhattanDistanceTo(_unit.model.pos);
			if (num2 > num)
			{
				num = num2;
				gridVector = targets.get_Item(i).model.pos;
				baseUnitCtrl = targets.get_Item(i);
			}
		}
		if (gridVector == null || baseUnitCtrl == null)
		{
			return;
		}
		for (int j = 0; j < 10; j++)
		{
			ManhattanSearch(gridVector, j, baseUnitCtrl);
			if (_targetGrid != null)
			{
				break;
			}
		}
		if (!(_targetGrid == null))
		{
			MovePerformPlanData(data, _targetGrid, hitPos);
		}
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (_currentCount > 0 && battleUnitDeadEvtParam.casterDynamicId == _unit.model.dynamicId && battleUnitDeadEvtParam.skillId == SkillInfo.skBase.ID)
		{
			EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
			enterExtraActionParam.Attacker = _unit;
			battleUnitDeadEvtParam.PerformData.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
			RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 2, null, finishOnTrigger: false);
		}
	}

	public void OnBattleRound(int id, IParam param)
	{
		_currentCount = 1;
	}

	private void ManhattanSearch(GridVector originPos, int distance, BaseUnitCtrl target)
	{
		int num;
		int num2;
		int num3;
		if (target.model.faceTo == FaceTo.Left)
		{
			num = distance;
			num2 = distance * -1;
			num3 = -1;
		}
		else
		{
			num = distance * -1;
			num2 = distance;
			num3 = 1;
		}
		int num4 = distance * -1;
		for (int i = num; i != num2; i += num3)
		{
			for (int j = num4; j <= distance; j++)
			{
				if (j == 0 && i == 0)
				{
					continue;
				}
				int num5 = Mathf.Abs(i) + Mathf.Abs(j);
				if (num5 <= distance)
				{
					GridVector gridVector = new GridVector(originPos.x + i, originPos.y + j);
					if (CheckPosCanMove(gridVector))
					{
						_targetGrid = gridVector;
						_targetCtrl = target;
						break;
					}
				}
			}
			if (_targetGrid != null)
			{
				break;
			}
		}
	}

	private bool CheckPosCanMove(GridVector checkPos)
	{
		MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(checkPos);
		if (byPos == null)
		{
			return false;
		}
		if (byPos.curUnit == _unit.model)
		{
			return true;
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

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(4, OnUnitDead, this);
		BattleEventSystem.Inst.RemoveEventListener(0, OnBattleRound, this);
	}

	private void MovePerformPlanData(PerformData data, GridVector targetGrid, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, _targetCtrl, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		GridVector pos = _unit.model.pos;
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = _unit;
		battleData.SetMovePos(pos, targetGrid);
		battleData.PreExcute();
		data.AppendPerform(battleData);
		FaceToData.RawFaceToPos(data, _unit, _targetCtrl.model.pos);
		TriggerParam battleData2 = BattleDataPool.Inst.GetBattleData<TriggerParam>();
		battleData2.SetGridVectorToList(targetGrid);
		battleData2.SetGridVectorToList(pos);
		RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 1, battleData2, finishOnTrigger: false);
		CameraFollowData battleData3 = BattleDataPool.Inst.GetBattleData<CameraFollowData>();
		battleData3.Target = _unit;
		data.AppendPerform(battleData3);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercentToTarget);
		DamageCheck.GetSkillDamageData(data, _unit, _targetCtrl, SkillInfo.skBase.DamageCount, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		switch (index)
		{
		case 2:
			_currentCount = 0;
			break;
		case 0:
			break;
		default:
			_unit.model.UpdatePosition(param.GridVectorList.get_Item(0));
			break;
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		switch (index)
		{
		case 2:
			_currentCount = 1;
			break;
		case 0:
			break;
		default:
			_unit.model.UpdatePosition(param.GridVectorList.get_Item(1));
			break;
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		switch (index)
		{
		case 2:
			_currentCount = 0;
			break;
		case 0:
			_unit.view.FaceToTarget(_targetCtrl.model.pos);
			break;
		default:
			_unit.model.UpdateOriginPosition();
			break;
		}
	}
}
