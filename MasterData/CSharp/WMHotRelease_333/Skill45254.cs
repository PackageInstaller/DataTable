public class Skill45254 : PassiveSkillCtrl, IPassiveSkillCD
{
	private SkillEventListener _skillEventListener;

	private SkillCDCtrl _cdCtrl;

	private int _buffId = 88;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_cdCtrl = new SkillCDCtrl();
		_cdCtrl.Init(_dynamicId, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
		_skillEventListener.RawAddListener(performData, 67);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 85);
		_skillEventListener.RawRemoveListener(performData, 67);
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId && battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack && battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack && _cdCtrl.CooldownRound <= 0)
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
			RawTriggerCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_cdCtrl.AfterSkillTrigger();
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_cdCtrl.SetSkillReady();
	}

	public SkillCDCtrl GetCDCtrl()
	{
		return _cdCtrl;
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _buffId && !(onStatusAddParam.Target == null) && (onStatusAddParam.Target.model.dynamicId == _dynamicId || (onStatusAddParam.Target.model.pos.ManhattanDistanceTo(_unit.model.pos) <= 3 && !onStatusAddParam.Target.model.IsEnemyForce(_unit.model.unitForce))))
		{
			ICounter counter = onStatusAddParam.Target.BuffContainer.GetStatus(_buffId) as ICounter;
			counter.ChangeCount(1);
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

	public override void Clear()
	{
		base.Clear();
		_cdCtrl.Clear();
		_skillEventListener.Clear();
	}
}
