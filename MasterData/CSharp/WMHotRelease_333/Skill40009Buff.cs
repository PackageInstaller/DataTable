using UnityEngine;

public class Skill40009Buff : PassiveSkillCtrl
{
	private int _eachGridAddPercent;

	private int _maxPercent;

	private SkillCounter _curPercentCounter;

	private int _addPercent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_eachGridAddPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_maxPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(3, OnUnitReachGrid, this);
		_curPercentCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_curPercentCounter.SetTimes(0);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 3);
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.isChangePos && battleReachGridEvtParam.dynamicId == _unit.model.dynamicId && _curPercentCounter.GetCounterTimes() < _maxPercent && !battleReachGridEvtParam.toPos.IsInvalid && !battleReachGridEvtParam.leavePos.IsInvalid)
		{
			int num = battleReachGridEvtParam.toPos.ManhattanDistanceTo(battleReachGridEvtParam.leavePos);
			int b = num * _eachGridAddPercent;
			int a = _maxPercent - _curPercentCounter.GetCounterTimes();
			_addPercent = Mathf.Min(a, b);
			if (_addPercent != 0)
			{
				int changeValue = Mathf.RoundToInt((float)(_unit.model.GetOrigin(AttributeType.MotorValue) * _addPercent) * 0.01f);
				RawChangeAttributeCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, _dynamicId, _unit, AttributeType.MotorValue, changeValue);
				_curPercentCounter.RawChangeCount(battleReachGridEvtParam.PerformData, isSet: false, _addPercent);
			}
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 3);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		SkillComponentManager.Inst.ClearComponent(_curPercentCounter);
	}
}
