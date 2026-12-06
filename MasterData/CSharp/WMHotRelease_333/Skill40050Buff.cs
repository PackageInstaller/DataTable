public class Skill40050Buff : PassiveSkillCtrl
{
	private int _statusId;

	private int _targetSkillId;

	private int _addRange;

	private SkillEventListener _skillEventListener;

	private SkillCounter _addRangeDuration;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusId = int.Parse(_skill.skBase.SkillParameter[0]);
		_targetSkillId = int.Parse(_skill.skBase.SkillParameter[1]);
		_addRange = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_addRangeDuration = SkillComponentManager.Inst.GetComponent<SkillCounter>();
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 67);
		BattleEventSystem.Inst.AddEventListener(15, OnUnitActEnd, this);
	}

	private void OnStatusAdd(int eventId, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _dynamicId && onStatusAddParam.StatusId == _statusId)
		{
			for (int i = 0; i < _skill.skBase.BuffData.Count; i++)
			{
				RawAddBuffCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(i));
			}
			ChangeShotRangeData.RawChangeShootRange(onStatusAddParam.PerformData, _unit, _addRange, _targetSkillId);
			_addRangeDuration.RawChangeCount(onStatusAddParam.PerformData, isSet: true, 2);
		}
	}

	private void OnUnitActEnd(int eventId, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId == _dynamicId && _addRangeDuration.GetCounterTimes() != 0)
		{
			_addRangeDuration.RawChangeCount(battleUnitActEndEvtParam.PerformData, isSet: false, -1);
			if (_addRangeDuration.GetCounterTimes() == 0)
			{
				ChangeShotRangeData.RawChangeShootRange(battleUnitActEndEvtParam.PerformData, _unit, -_addRange, _targetSkillId);
			}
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
		_skillEventListener.RawRemoveListener(performData, 67);
		BattleEventSystem.Inst.RemoveEventListener(15, OnUnitActEnd, this);
		if (_addRangeDuration.GetCounterTimes() != 0)
		{
			ChangeShotRangeData.RawChangeShootRange(performData, _unit, -_addRange, _targetSkillId);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
