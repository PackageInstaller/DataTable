public class Skill45045Buff : PassiveSkillCtrl, IPassiveSkillCD
{
	private SkillCDCtrl _cdCtrl;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_cdCtrl = new SkillCDCtrl();
		_cdCtrl.Init(_dynamicId, _skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(10, OnBattleTurnBegin, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 10);
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		if (_cdCtrl.CooldownRound <= 0)
		{
			BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
			if (battleTurnEvtParam.turn == _unit.model.unitForce)
			{
				RawAddBuffCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
				_cdCtrl.AfterSkillTrigger();
			}
		}
	}

	public SkillCDCtrl GetCDCtrl()
	{
		return _cdCtrl;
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
		_skillEventListener.RawRemoveListener(performData, 10);
	}

	public override void Clear()
	{
		base.Clear();
		_cdCtrl.Clear();
		_skillEventListener.Clear();
	}
}
