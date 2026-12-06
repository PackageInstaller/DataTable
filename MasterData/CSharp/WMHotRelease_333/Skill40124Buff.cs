public class Skill40124Buff : PassiveSkillCtrl
{
	private SkillCounter _roundCounter;

	private int _maxRound;

	private int _skill1 = 10094;

	private int _skill2 = 10095;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_maxRound = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_skillEventListener.AddEventInfo(15, OnUnitActEnd, this);
		_roundCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_roundCounter.SetTimes(0);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
		_skillEventListener.RawAddListener(performData, 15);
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && _roundCounter.GetCounterTimes() == 0 && battleUnitActEndAddBuff.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			int iD = skillCheckParam.SkillInfo.ID;
			if (_skill1 == iD || _skill2 == iD)
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
				_roundCounter.RawChangeCount(battleUnitActEndAddBuff.PerformData, isSet: true, _maxRound);
			}
		}
	}

	private void OnUnitActEnd(int eventId, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId == _unit.model.dynamicId && _roundCounter.GetCounterTimes() > 0)
		{
			_roundCounter.RawChangeCount(battleUnitActEndEvtParam.PerformData, isSet: false, -1);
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
		_skillEventListener.RawRemoveListener(performData, 85);
		_skillEventListener.RawRemoveListener(performData, 15);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_roundCounter.Clear();
	}
}
