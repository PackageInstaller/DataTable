public class Skill40225 : PassiveSkillCtrl
{
	private int _cd;

	private SkillCounter _cdCounter;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_cd = int.Parse(_skill.skBase.SkillParameter[0]);
		_cdCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_skillEventListener.AddEventInfo(47, OnProcessEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 0);
		_skillEventListener.RawAddListener(performData, 47);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
	}

	private void OnBattleRound(int id, IParam param)
	{
		if (_cdCounter.GetCounterTimes() > 0)
		{
			BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
			_cdCounter.RawChangeCount(battleRoundEvtParam.PerformData, isSet: false, -1);
		}
	}

	private void OnProcessEnd(int id, IParam param)
	{
		if (_cdCounter.GetCounterTimes() <= 0)
		{
			BattleProcessEndParam battleProcessEndParam = param as BattleProcessEndParam;
			if (battleProcessEndParam.Actor.model.dynamicId == _dynamicId && battleProcessEndParam.Type == PerformProcessType.Skill)
			{
				RawAddBuffCommand.CreateAndExcute(battleProcessEndParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(2));
				_cdCounter.RawChangeCount(battleProcessEndParam.PerformData, isSet: true, _cd);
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
		_skillEventListener.RawRemoveListener(performData, 0);
		_skillEventListener.RawRemoveListener(performData, 47);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_cdCounter.Clear();
	}
}
