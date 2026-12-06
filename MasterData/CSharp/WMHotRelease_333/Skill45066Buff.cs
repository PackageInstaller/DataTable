public class Skill45066Buff : PassiveSkillCtrl
{
	private SkillCounter _immunizationTimesCounter;

	private int _statusId;

	private int _addPercent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusId = int.Parse(_skill.skBase.SkillParameter[1]);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_immunizationTimesCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_immunizationTimesCounter.SetTimes(0);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 0);
	}

	private void OnBattleRound(int arg1, IParam arg2)
	{
		_immunizationTimesCounter.SetTimes(int.Parse(_skill.skBase.SkillParameter[0]));
	}

	private void OnBeforeDamage(int eventId, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId)
		{
			BaseSkillStatus status = beforeDamageParam.Target.BuffContainer.GetStatus(_statusId);
			if (status != null)
			{
				int num = status.GetLayer() * _addPercent;
				previewUnit.DamageChangePercent += num;
			}
		}
		else if (beforeDamageParam.Target.model.dynamicId == _unit.model.dynamicId && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type) && _immunizationTimesCounter.GetCounterTimes() != 0)
		{
			previewUnit.DamageChangePercent -= 50;
			_immunizationTimesCounter.RawChangeCount(beforeDamageParam.PerformData, isSet: false, -1);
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
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 0);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_immunizationTimesCounter.Clear();
	}
}
