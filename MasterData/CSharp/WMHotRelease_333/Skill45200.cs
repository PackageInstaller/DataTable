public class Skill45200 : PassiveSkillCtrl
{
	private int _statusId = 88;

	private int _addTimes;

	private int _damageAddPercent;

	private SkillFlag _haveStatus;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_damageAddPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_addTimes = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		if (_skill.ID == 45200)
		{
			_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
			_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		}
		_haveStatus = SkillComponentManager.Inst.GetComponent<SkillFlag>();
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 85);
		_skillEventListener.RawRemoveListener(performData, 43);
		if (_skill.ID == 45200)
		{
			_skillEventListener.RawRemoveListener(performData, 67);
			_skillEventListener.RawRemoveListener(performData, 68);
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (!(unitCtrl == null) && !_unit.model.IsEnemyForce(unitCtrl.model) && beforeDamageParam.Type == DamageType.TargetCombo && unitCtrl.model.dynamicId == _unit.model.dynamicId)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.AttributeDic.get_Item(AttributeType.ForcePercent) += _damageAddPercent;
		}
	}

	private void OnStatusAdd(int eventId, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _statusId && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _dynamicId && !_haveStatus.GetFlag())
		{
			RawCounterCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, _addTimes, TriggerFrom.Buff, _statusId, finishOnCount0: false);
			_haveStatus.RawSetFlag(onStatusAddParam.PerformData, value: true);
		}
	}

	private void OnStatusEnd(int eventId, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId == _statusId)
		{
			_haveStatus.RawSetFlag(onStatusEndParam.PerformData, value: false);
		}
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId && battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack && battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack)
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(1).Id);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
	}

	public override void Clear()
	{
		base.Clear();
		SkillComponentManager.Inst.ClearComponent(_skillEventListener);
		SkillComponentManager.Inst.ClearComponent(_haveStatus);
	}
}
