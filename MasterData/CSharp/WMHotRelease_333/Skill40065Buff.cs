using UnityEngine;

public class Skill40065Buff : PassiveSkillCtrl
{
	private int _statusID;

	private AttributeType _attribute;

	private int _addPercent;

	private SkillCounter _curPercentCounter;

	private int _maxPercent;

	private BuffHalo _buffHalo;

	private int _count;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusID = int.Parse(_skill.skBase.SkillParameter[0]);
		_attribute = (AttributeType)int.Parse(_skill.skBase.SkillParameter[1]);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_maxPercent = int.Parse(_skill.skBase.SkillParameter[3]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(unit, CheckEnterUnit, Enter, Leave);
		_curPercentCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_curPercentCounter.SetTimes(0);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _statusID && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			_buffHalo.Excute(onStatusAddParam.PerformData);
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId == _statusID && !(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			_buffHalo.Disable(onStatusEndParam.PerformData);
		}
	}

	private bool CheckEnterUnit(BaseUnitCtrl target, GridVector targetPos)
	{
		return SkillTargetsHelper.IsSkillTarget(_unit.model, _skill.skBase, _unit.model.pos, target);
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		if (_curPercentCounter.GetCounterTimes() < _maxPercent)
		{
			_curPercentCounter.RawChangeCount(performData, isSet: false, _addPercent);
			int changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(_attribute) * _addPercent) * 0.01f);
			RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, _attribute, changeValue);
		}
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		if (_curPercentCounter.GetCounterTimes() > 0)
		{
			int changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(_attribute) * _addPercent) * 0.01f);
			RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, _attribute, changeValue);
			_curPercentCounter.RawChangeCount(performData, isSet: false, -_addPercent);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_buffHalo.Disable(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_buffHalo.Excute(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
	}

	public override void Clear()
	{
		base.Clear();
		_buffHalo.Clear();
		_buffHalo = null;
		_skillEventListener.Clear();
		_curPercentCounter.Clear();
	}
}
