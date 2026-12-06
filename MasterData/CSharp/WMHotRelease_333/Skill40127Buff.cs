public class Skill40127Buff : PassiveSkillCtrl
{
	private int _statusID;

	private int _moveValue;

	private int _needRange;

	private SkillCounter _distance;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusID = int.Parse(_skill.skBase.SkillParameter[0]);
		_moveValue = int.Parse(_skill.skBase.SkillParameter[1]);
		_needRange = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_distance = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(47, OnProcessEnd, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(3, OnUnitReachGrid, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 47);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 3);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.dynamicId == _dynamicId)
		{
			int value = battleReachGridEvtParam.toPos.ManhattanDistanceTo(battleReachGridEvtParam.leavePos);
			if (battleReachGridEvtParam.PerformData != null)
			{
				_distance.RawChangeCount(battleReachGridEvtParam.PerformData, isSet: false, value);
			}
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Attacker.model.dynamicId == _unit.model.dynamicId)
		{
			_distance.RawChangeCount(battleUnitActEndAddBuff.PerformData, isSet: true, 0);
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId && (beforeDamageParam.Type == DamageType.AttackDamage || beforeDamageParam.Type == DamageType.SkillDamage) && _distance.GetCounterTimes() >= _needRange)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageAppendBuff.Add(_skill.skBase.BuffData.get_Item(1));
		}
	}

	private void OnProcessEnd(int id, IParam param)
	{
		BattleProcessEndParam battleProcessEndParam = param as BattleProcessEndParam;
		if (battleProcessEndParam.Actor.model.dynamicId == _unit.model.dynamicId && battleProcessEndParam.Type == PerformProcessType.Skill && battleProcessEndParam.SkillId == 20109)
		{
			SkillStatus101 skillStatus = _unit.BuffContainer.GetStatus(_statusID) as SkillStatus101;
			skillStatus.AddMoveValue(_moveValue);
		}
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _statusID && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			RawAddBuffCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 47);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 3);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_distance.Clear();
	}
}
