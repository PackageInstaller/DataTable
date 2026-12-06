public class Skill40117Buff : PassiveSkillCtrl
{
	private int _onBattleRoundCount;

	private int _battleEndCount;

	private int _battleStartCount;

	private StatusData status;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		status = new StatusData(_skill.skBase.BuffData.get_Item(0));
		_onBattleRoundCount = int.Parse(_skill.skBase.SkillParameter[0]);
		_battleEndCount = int.Parse(_skill.skBase.SkillParameter[1]);
		if (_skill.Lv >= 1)
		{
			_battleStartCount = int.Parse(_skill.skBase.SkillParameter[2]);
		}
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_skillEventListener.AddEventInfo(91, OnActedEndTriggerBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 0);
		_skillEventListener.RawAddListener(performData, 91);
		if (_skill.Lv >= 1)
		{
			status.Layer = _battleStartCount;
			RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, status);
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		status.Layer = _onBattleRoundCount;
		RawAddBuffCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, _unit, status);
	}

	private void OnActedEndTriggerBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId && battleUnitActEndAddBuff.Type != PerformProcessType.Attack && battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack && battleUnitActEndAddBuff.Type != PerformProcessType.Skill && battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack)
		{
			status.Layer = _battleEndCount;
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, status);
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
		_skillEventListener.RawRemoveListener(performData, 0);
		_skillEventListener.RawRemoveListener(performData, 91);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
