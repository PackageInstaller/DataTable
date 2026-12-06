public class Skill40076Buff : PassiveSkillCtrl
{
	private int _statusId;

	private int _percent;

	private int _distance;

	private int _maxCount;

	private SkillCounter _curCountCounter;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusId = int.Parse(_skill.skBase.SkillParameter[0]);
		_percent = int.Parse(_skill.skBase.SkillParameter[1]);
		_distance = int.Parse(_skill.skBase.SkillParameter[2]);
		_maxCount = int.Parse(_skill.skBase.SkillParameter[3]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_curCountCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_curCountCounter.SetTimes(0);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 43);
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _statusId && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			_curCountCounter.RawChangeCount(onStatusAddParam.PerformData, isSet: true, _maxCount);
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		if (_curCountCounter.GetCounterTimes() <= 0)
		{
			return;
		}
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId != _unit.model.dynamicId)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (!(unitCtrl == null) && unitCtrl.model.pos.ManhattanDistanceTo(_unit.model.pos) <= _distance && (beforeDamageParam.SkillId == -1 || unitCtrl.skillCtrl.GetActiveSkill(beforeDamageParam.SkillId).SkillInfo.skBase.SkillRangeType == SkillRangeType.Single))
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(beforeDamageParam.PerformData);
			if (probabilityTriggerData.GetIsTriggerByProbability(_percent))
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.IsDodge = true;
				_curCountCounter.RawChangeCount(beforeDamageParam.PerformData, isSet: false, -1);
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
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 67);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_curCountCounter.Clear();
	}
}
