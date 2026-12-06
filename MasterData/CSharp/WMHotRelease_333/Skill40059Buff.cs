using UnityEngine;

public class Skill40059Buff : PassiveSkillCtrl
{
	private AttributeType _attribute;

	private int _eachGridAddPercent;

	private int _maxPercent;

	private int _statusID;

	private SkillCounter _curPercentCounter;

	private int _addPercent;

	private int _statusDynamicId;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_attribute = (AttributeType)int.Parse(_skill.skBase.SkillParameter[0]);
		_eachGridAddPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_maxPercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_statusID = int.Parse(_skill.skBase.SkillParameter[3]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_skillEventListener.AddEventInfo(3, OnUnitReachGrid, this);
		_curPercentCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_curPercentCounter.SetTimes(0);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
		_skillEventListener.RawAddListener(performData, 3);
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _statusID && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			RawAddBuffCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId == _statusID && !(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			BaseSkillStatus status = _unit.BuffContainer.GetStatus(_skill.skBase.BuffData.get_Item(0).Id);
			if (status != null)
			{
				RawRemoveBuffCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
			}
		}
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.isChangePos && battleReachGridEvtParam.dynamicId == _unit.model.dynamicId && !battleReachGridEvtParam.isForceChangePos && _curPercentCounter.GetCounterTimes() < _maxPercent && !battleReachGridEvtParam.toPos.IsInvalid && !battleReachGridEvtParam.leavePos.IsInvalid)
		{
			int num = battleReachGridEvtParam.toPos.ManhattanDistanceTo(battleReachGridEvtParam.leavePos);
			int b = num * _eachGridAddPercent;
			int a = _maxPercent - _curPercentCounter.GetCounterTimes();
			_addPercent = Mathf.Min(a, b);
			if (_addPercent != 0)
			{
				int changeValue = Mathf.RoundToInt((float)(_unit.model.GetOrigin(_attribute) * _addPercent) * 0.01f);
				RawChangeAttributeCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, _dynamicId, _unit, _attribute, changeValue);
				_curPercentCounter.RawChangeCount(battleReachGridEvtParam.PerformData, isSet: false, _addPercent);
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusID) && _unit.BuffContainer.CheckHadBuff(_skill.skBase.BuffData.get_Item(0).Id))
		{
			RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusID))
		{
			RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 3);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_curPercentCounter.Clear();
	}
}
