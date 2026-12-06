using System;
using System.Collections.Generic;

public class BuffRoundDuration : ITrigger
{
	private CallBackVoid _onUnitActEnd;

	private int _statusId = -1;

	private int _casterId;

	private BaseUnitModel _selfModel;

	private MapGridItemCtrl _gridTarget;

	private int _leftActionCount;

	private bool _hasDuration;

	private List<BuffExtraRemoveCondition> _extraRemoveCondition = new List<BuffExtraRemoveCondition>();

	private SkillEventListener _skillEventListener;

	private int _skillEventListenerId = -1;

	private Dictionary<ExtraRemoveCondition, string> _extraRemoveConditionsRecord;

	private List<int> _durationRecord = new List<int>();

	public void Start(BaseUnitCtrl target, MapGridItemCtrl gridTarget, int statusId, int duration, CallBackVoid onUnitActEnd, Dictionary<ExtraRemoveCondition, string> extraRemoveConditions, int casterId = -1)
	{
		if (target != null)
		{
			_selfModel = target.model;
		}
		_gridTarget = gridTarget;
		_statusId = statusId;
		_onUnitActEnd = onUnitActEnd;
		_casterId = casterId;
		_hasDuration = duration > 0;
		_extraRemoveConditionsRecord = extraRemoveConditions;
		AddListenerAndConditions(duration, extraRemoveConditions);
	}

	private void AddListenerAndConditions(int duration, Dictionary<ExtraRemoveCondition, string> extraRemoveConditions)
	{
		if (_hasDuration)
		{
			_leftActionCount = duration;
			if (_gridTarget != null)
			{
				InitEventListenerInfo(0, OnBattleRoundForGrid, this);
			}
			else
			{
				InitEventListenerInfo(15, OnUnitActEnd, this);
			}
		}
		AnalyzeExtraRemoveConditions(extraRemoveConditions);
	}

	public void Excute(PerformData performData)
	{
		if (_hasDuration)
		{
			if (_gridTarget != null)
			{
				_skillEventListener.RawAddListener(performData, 0);
			}
			else
			{
				_skillEventListener.RawAddListener(performData, 15);
			}
		}
		for (int i = 0; i < _extraRemoveCondition.Count; i++)
		{
			_extraRemoveCondition.get_Item(i).Active(performData);
		}
	}

	private void InitEventListenerInfo(int id, Action<int, IParam> func, object obj)
	{
		if (_skillEventListener == null)
		{
			_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
			_skillEventListenerId = _skillEventListener.Id;
		}
		_skillEventListener.AddEventInfo(id, func, obj);
	}

	private void AnalyzeExtraRemoveConditions(Dictionary<ExtraRemoveCondition, string> extraRemoveConditions)
	{
		if (extraRemoveConditions == null || extraRemoveConditions.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<ExtraRemoveCondition, string> extraRemoveCondition in extraRemoveConditions)
		{
			string typeName = "BuffExtraRemoveCondition" + (int)extraRemoveCondition.Key;
			BuffExtraRemoveCondition battleData = BattleDataPool.Inst.GetBattleData<BuffExtraRemoveCondition>(typeName);
			battleData.Init(_casterId, _statusId, _selfModel.dynamicId, _gridTarget, extraRemoveCondition.Value);
			_extraRemoveCondition.Add(battleData);
		}
	}

	private void OnBattleRoundForGrid(int eventId, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (_hasDuration)
		{
			_leftActionCount--;
			if (_leftActionCount <= 0)
			{
				RawRemoveBuffCommand.CreateAndExcute(battleRoundEvtParam.PerformData, null, _gridTarget, _statusId);
			}
		}
	}

	private void OnUnitActEnd(int eventId, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (_selfModel != null && battleUnitActEndEvtParam.dynamicId != _selfModel.dynamicId)
		{
			return;
		}
		if (_onUnitActEnd != null)
		{
			_onUnitActEnd();
		}
		if (_hasDuration)
		{
			int num = _leftActionCount - 1;
			if (num <= 0)
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(_selfModel.dynamicId);
				RawRemoveBuffCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, unitCtrl, _gridTarget, _statusId);
			}
			else
			{
				BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(battleUnitActEndEvtParam.dynamicId);
				RawTriggerCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, unitCtrl2, TriggerFrom.BuffDuration, _statusId, 0, null, finishOnTrigger: false);
			}
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		_leftActionCount--;
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		_leftActionCount++;
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void OnDisable(PerformData performData)
	{
		if (_hasDuration)
		{
			if (_gridTarget != null)
			{
				_skillEventListener.RawRemoveListener(performData, 0);
			}
			else
			{
				_skillEventListener.RawRemoveListener(performData, 15);
			}
		}
		for (int i = 0; i < _extraRemoveCondition.Count; i++)
		{
			_extraRemoveCondition.get_Item(i).InActive(performData);
		}
	}

	public void OnClear()
	{
		if (_skillEventListener != null)
		{
			_skillEventListener.Clear();
		}
		for (int i = 0; i < _extraRemoveCondition.Count; i++)
		{
			BuffExtraRemoveCondition buffExtraRemoveCondition = _extraRemoveCondition.get_Item(i);
			buffExtraRemoveCondition.Clear();
			BattleDataPool.Inst.ClearBattleData(buffExtraRemoveCondition);
		}
		_extraRemoveCondition.Clear();
	}

	public void AddDuration(int duration)
	{
		if (_hasDuration)
		{
			_leftActionCount += duration;
		}
	}

	public void SetDuration(int duration)
	{
		if (_hasDuration)
		{
			_leftActionCount = duration;
		}
	}

	public int GetCurrentDuration()
	{
		return _leftActionCount;
	}

	public bool GetHasDuration()
	{
		return _hasDuration;
	}

	public void Undo(PerformData performData)
	{
		int num = _durationRecord.Undo();
		if (num != -1)
		{
			SetDuration(num);
		}
	}

	public void Record()
	{
		_durationRecord.Record(_leftActionCount);
	}

	public void OnUndoDestroy(PerformData performData)
	{
		if (_skillEventListenerId != -1 && _skillEventListener != null)
		{
			_skillEventListener.SetId(_skillEventListenerId);
		}
		AddListenerAndConditions(_leftActionCount, _extraRemoveConditionsRecord);
		Excute(performData);
	}
}
