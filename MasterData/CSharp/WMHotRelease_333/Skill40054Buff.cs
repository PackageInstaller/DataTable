public class Skill40054Buff : PassiveSkillCtrl
{
	private int _distance;

	private int _addPercent;

	private int _statusId;

	private int _secondDistance;

	private SkillFlag _haveStatusFlag;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance = int.Parse(_skill.skBase.SkillParameter[0]);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_statusId = int.Parse(_skill.skBase.SkillParameter[2]);
		_secondDistance = int.Parse(_skill.skBase.SkillParameter[3]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_haveStatusFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_haveStatusFlag.SetFlag(flag: false);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 50);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId != _dynamicId)
		{
			return;
		}
		BaseUnitCtrl baseUnitCtrl = null;
		GridVector hitPos;
		if (performCheckParam.Type == PerformProcessType.Attack)
		{
			AttackCheckParam attackCheckParam = performCheckParam.CheckParm as AttackCheckParam;
			baseUnitCtrl = attackCheckParam.Target;
			hitPos = attackCheckParam.hitPos;
		}
		else
		{
			if (performCheckParam.Type != PerformProcessType.Skill)
			{
				return;
			}
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.skBase.SkillRangeType != SkillRangeType.Single)
			{
				return;
			}
			baseUnitCtrl = skillCheckParam.SkillTargets.get_Item(0);
			hitPos = skillCheckParam.hitPos;
		}
		int num = ((!_haveStatusFlag.GetFlag()) ? _distance : _secondDistance);
		if (_unit.model.pos.ManhattanDistanceTo(hitPos) <= num && !baseUnitCtrl.model.IsDead && (int)baseUnitCtrl.model.Hp > 0)
		{
			RawAttackCommand.CreateAndExcute(performCheckParam.PerformData, _unit, baseUnitCtrl, _addPercent, DamageType.AttackDamage, string.Empty, needCheckTargetDead: true);
		}
	}

	private void OnStatusAdd(int eventId, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _dynamicId && onStatusAddParam.StatusId == _statusId && !_haveStatusFlag.GetFlag())
		{
			_haveStatusFlag.RawSetFlag(onStatusAddParam.PerformData, value: true);
		}
	}

	private void OnStatusEnd(int eventId, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId == _statusId && !(onStatusEndParam.Target == null))
		{
			_haveStatusFlag.RawSetFlag(onStatusEndParam.PerformData, value: false);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusId))
		{
			if (!_haveStatusFlag.GetFlag())
			{
				_haveStatusFlag.RawSetFlag(performData, value: true);
			}
		}
		else if (_haveStatusFlag.GetFlag())
		{
			_haveStatusFlag.RawSetFlag(performData, value: false);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 50);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_haveStatusFlag.Clear();
	}
}
