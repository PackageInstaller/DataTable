public class Skill40085Buff : PassiveSkillCtrl, IPassiveSkillCD
{
	private int _probability;

	private int _percent;

	private int _probabilityForDead;

	private int _repairPercent;

	private int _maxCount;

	private SkillCounter _curCounter;

	private SkillCDCtrl _cdCtrl;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_probability = int.Parse(_skill.skBase.SkillParameter[0]);
		_percent = int.Parse(_skill.skBase.SkillParameter[1]);
		_cdCtrl = new SkillCDCtrl();
		_cdCtrl.Init(_unit.model.dynamicId, _skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_probabilityForDead = int.Parse(_skill.skBase.SkillParameter[2]);
		_repairPercent = int.Parse(_skill.skBase.SkillParameter[3]);
		_maxCount = int.Parse(_skill.skBase.SkillParameter[4]);
		_curCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_curCounter.SetTimes(_maxCount);
		_skillEventListener.AddEventInfo(39, OnBeforeDead, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 39);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (_cdCtrl.CooldownRound <= 0 && beforeDamageParam.Target.model.dynamicId == _dynamicId && (int)_unit.model.Armor > 0)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(beforeDamageParam.PerformData);
			if (probabilityTriggerData.GetIsTriggerByProbability(_probability))
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.DamageChangePercent += _percent;
				TriggerData battleData = BattleDataPool.Inst.GetBattleData<TriggerData>();
				battleData.Init(_unit, null, TriggerFrom.PassiveSkill, _skill.ID, 1, null);
				battleData.PreExcute();
				beforeDamageParam.PerformData.AppendPerform(battleData);
			}
		}
	}

	private void OnBeforeDead(int id, IParam param)
	{
		if (_curCounter.GetCounterTimes() <= 0)
		{
			return;
		}
		BeforeUnitDeadEvtParam beforeUnitDeadEvtParam = param as BeforeUnitDeadEvtParam;
		if (beforeUnitDeadEvtParam.dynamicId == _unit.model.dynamicId)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(beforeUnitDeadEvtParam.PerformData);
			if (probabilityTriggerData.GetIsTriggerByProbability(_probabilityForDead))
			{
				int value = (int)((float)((int)_unit.model.MaxHp * _repairPercent) * 0.01f);
				RawPassiveRepairCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, _unit, _unit, value, onlyArmor: false);
				_curCounter.RawChangeCount(beforeUnitDeadEvtParam.PerformData, isSet: false, -1);
			}
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 1)
		{
			_cdCtrl.AfterSkillTrigger();
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 1)
		{
			_cdCtrl.SetSkillReady();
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
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 39);
	}

	public override void Clear()
	{
		base.Clear();
		_cdCtrl.Clear();
		_skillEventListener.Clear();
		_curCounter.Clear();
	}
}
