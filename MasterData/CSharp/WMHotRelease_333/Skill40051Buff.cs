using UnityEngine;

public class Skill40051Buff : PassiveSkillCtrl
{
	private int _statusId;

	private int _percent;

	private SkillEventListener _skillEventListener;

	private SkillCounter _skillCounter;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusId = int.Parse(_skill.skBase.SkillParameter[0]);
		_percent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_skillEventListener.AddEventInfo(3, OnUnitReachGrid, this);
		_skillEventListener.AddEventInfo(21, OnRoundEnd, this);
		_skillCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_skillCounter.SetTimes(0);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 68);
		_skillEventListener.RawAddListener(performData, 3);
		_skillEventListener.RawAddListener(performData, 21);
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _dynamicId && onStatusEndParam.StatusId == _statusId)
		{
			int counterTimes = _skillCounter.GetCounterTimes();
			int value = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * (_percent * counterTimes)) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit, _unit, value, onlyArmor: true);
		}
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
		_skillEventListener.RawRemoveListener(performData, 68);
		_skillEventListener.RawRemoveListener(performData, 3);
		_skillEventListener.RawRemoveListener(performData, 21);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_skillCounter.Clear();
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.dynamicId == _dynamicId && !battleReachGridEvtParam.isForceChangePos && !battleReachGridEvtParam.isSkillMove && battleReachGridEvtParam.PerformData != null)
		{
			int value = battleReachGridEvtParam.toPos.ManhattanDistanceTo(battleReachGridEvtParam.leavePos);
			_skillCounter.RawChangeCount(battleReachGridEvtParam.PerformData, isSet: false, value);
		}
	}

	private void OnRoundEnd(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		_skillCounter.SetTimes(0);
	}
}
