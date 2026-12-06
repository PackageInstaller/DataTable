using System.Collections.Generic;
using UnityEngine;

public class Skill20121 : ActiveSkillCtrl, ITrigger
{
	private List<GridVector> _gridVectors = new List<GridVector>();

	private List<int> _fillSort = new List<int> { 0, 1, -1, 2, -2 };

	private bool _isSetTimelineEvent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage, _phaseList);
		GetMovePos(dynamicParam);
		for (int i = 0; i < targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			GridVector gridVector = _gridVectors.get_Item(i);
			PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
			if (!_isSetTimelineEvent)
			{
				battleData.TimelineEvent = "setMove";
			}
			_isSetTimelineEvent = true;
			battleData.DataType = PerformDataType.None;
			battleData.BeMovedUnit = baseUnitCtrl;
			battleData.IsTimelineMove = false;
			int num = i;
			GridVector gridVector2 = _gridVectors.get_Item(i);
			while (!CheckGridValid(gridVector, baseUnitCtrl))
			{
				num++;
				if (num == _gridVectors.Count - 1)
				{
					Debug.LogError("20121查找位置出现错误");
					break;
				}
				gridVector = _gridVectors.get_Item(num);
			}
			if (gridVector2 != gridVector)
			{
				_gridVectors.set_Item(i, gridVector);
				_gridVectors.set_Item(num, gridVector2);
			}
			battleData.SetMovePos(baseUnitCtrl.model.pos, _gridVectors.get_Item(i));
			baseUnitCtrl.model.UpdatePosition(_gridVectors.get_Item(i));
			data.AppendPerform(battleData);
			TriggerData battleData2 = BattleDataPool.Inst.GetBattleData<TriggerData>();
			TriggerParam battleData3 = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData3.IntValue = baseUnitCtrl.model.dynamicId;
			battleData3.GridVector = _gridVectors.get_Item(i);
			battleData2.Init(_unit, null, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, battleData3);
			battleData2.PreExcute();
			data.AppendPerform(battleData2);
		}
		_isSetTimelineEvent = false;
		EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
		enterExtraActionParam.Attacker = _unit;
		data.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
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

	private void GetMovePos(SkillDynamicParam dynamicParam)
	{
		_gridVectors.Clear();
		GridVector pos = _unit.model.pos;
		switch (dynamicParam.SkillDir)
		{
		case IndicatorDir.Top:
		{
			for (int m = 0; m < _fillSort.Count; m++)
			{
				for (int n = 1; n <= 3; n++)
				{
					GridVector zero4 = GridVector.zero;
					zero4.x = pos.x + m;
					zero4.y = pos.y + n;
					_gridVectors.Add(zero4);
				}
			}
			break;
		}
		case IndicatorDir.Bottom:
		{
			for (int k = 0; k < _fillSort.Count; k++)
			{
				for (int num = -1; num >= -3; num--)
				{
					GridVector zero2 = GridVector.zero;
					zero2.x = pos.x + k;
					zero2.y = pos.y + num;
					_gridVectors.Add(zero2);
				}
			}
			break;
		}
		case IndicatorDir.Left:
		{
			for (int l = 0; l < _fillSort.Count; l++)
			{
				for (int num2 = -1; num2 >= -3; num2--)
				{
					GridVector zero3 = GridVector.zero;
					zero3.x = pos.x + num2;
					zero3.y = pos.y + l;
					_gridVectors.Add(zero3);
				}
			}
			break;
		}
		case IndicatorDir.Right:
		{
			for (int i = 0; i < _fillSort.Count; i++)
			{
				for (int j = 1; j <= 3; j++)
				{
					GridVector zero = GridVector.zero;
					zero.x = pos.x + j;
					zero.y = pos.y + i;
					_gridVectors.Add(zero);
				}
			}
			break;
		}
		}
	}

	private bool CheckGridValid(GridVector movePos, BaseUnitCtrl target)
	{
		MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(movePos);
		if (byPos == null)
		{
			return false;
		}
		if (byPos.data.IsCannotStay(target.model))
		{
			return false;
		}
		return true;
	}
}
