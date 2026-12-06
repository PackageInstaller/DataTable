public class Skill40103Buff : PassiveSkillCtrl
{
	private int _probability;

	private int _count;

	private SkillCounter _curCounter;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_probability = int.Parse(_skill.skBase.SkillParameter[0]);
		if (_skill.skBase.SkillParameter.Length >= 2)
		{
			_count = int.Parse(_skill.skBase.SkillParameter[1]);
		}
		_curCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_curCounter.SetTimes(0);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _dynamicId || (battleUnitActEndAddBuff.Type != PerformProcessType.Attack && battleUnitActEndAddBuff.Type != PerformProcessType.Skill) || (battleUnitActEndAddBuff.Type == PerformProcessType.Skill && (!(battleUnitActEndAddBuff.CheckParm is SkillCheckParam skillCheckParam) || skillCheckParam.Attacker.model.dynamicId != _unit.model.dynamicId || skillCheckParam.SkillInfo.skBase.SkillType != SkillType.Attack)))
		{
			return;
		}
		ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(battleUnitActEndAddBuff.PerformData);
		if (!probabilityTriggerData.GetIsTriggerByProbability(_probability))
		{
			if (_count > 0)
			{
				if (_curCounter.GetCounterTimes() < _count)
				{
					_curCounter.RawChangeCount(battleUnitActEndAddBuff.PerformData, isSet: false, 1);
					return;
				}
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
				_curCounter.RawChangeCount(battleUnitActEndAddBuff.PerformData, isSet: true, 0);
			}
		}
		else
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
			_curCounter.RawChangeCount(battleUnitActEndAddBuff.PerformData, isSet: false, 1);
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
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_curCounter.Clear();
	}
}
