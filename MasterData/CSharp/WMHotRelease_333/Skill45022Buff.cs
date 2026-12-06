public class Skill45022Buff : PassiveSkillCtrl
{
	private int _maxCount;

	private SkillCounter _curCounter;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_maxCount = int.Parse(_skill.skBase.SkillParameter[0]);
		_curCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_curCounter.SetTimes(_maxCount);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(46, OnFirstStrikeCheck, this);
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 46);
		_skillEventListener.RawAddListener(performData, 0);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	private void OnFirstStrikeCheck(int id, IParam param)
	{
		if (_curCounter.GetCounterTimes() > 0)
		{
			FirstStrikeCheckParam firstStrikeCheckParam = param as FirstStrikeCheckParam;
			if (firstStrikeCheckParam.Target.model.dynamicId == _unit.model.dynamicId && (int)_unit.model.MotorValue > (int)firstStrikeCheckParam.Attacker.model.MotorValue && WeaponSelectAndAttackHelper.CheckTargetIsValid(_unit, firstStrikeCheckParam.Attacker, firstStrikeCheckParam.Attacker.model.pos, attackBack: true))
			{
				firstStrikeCheckParam.PerformData.IsFirstStrike = true;
				_curCounter.RawChangeCount(firstStrikeCheckParam.PerformData, isSet: false, -1);
			}
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		_curCounter.SetTimes(_maxCount);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 46);
		_skillEventListener.RawRemoveListener(performData, 0);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_curCounter.Clear();
	}
}
