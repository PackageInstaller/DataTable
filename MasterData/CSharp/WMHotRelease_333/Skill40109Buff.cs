public class Skill40109Buff : PassiveSkillCtrl
{
	private int _basePercent;

	private int _probability;

	private int _precent;

	private int _count;

	private SkillEventListener _skillEventListener;

	private SkillCounter _counter;

	private SkillFlag _skillFlag;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_basePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_probability = int.Parse(_skill.skBase.SkillParameter[1]);
		_precent = int.Parse(_skill.skBase.SkillParameter[2]);
		_count = int.Parse(_skill.skBase.SkillParameter[3]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(59, OnAfterDamage, this);
		_counter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_skillFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 59);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId != _unit.model.dynamicId || beforeDamageParam.Type == DamageType.DotDamage)
		{
			return;
		}
		PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
		previewUnit.DamageChangePercent -= _basePercent;
		if (_counter.GetCounterTimes() == _count)
		{
			previewUnit.DamageChangePercent -= _precent;
			_counter.RawChangeCount(beforeDamageParam.PerformData, isSet: true, 0);
			_skillFlag.RawSetFlag(beforeDamageParam.PerformData, value: true);
			return;
		}
		ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(beforeDamageParam.PerformData);
		if (probabilityTriggerData.GetIsTriggerByProbability(_probability))
		{
			_counter.RawChangeCount(beforeDamageParam.PerformData, isSet: true, 0);
			previewUnit.DamageChangePercent -= _precent;
			_skillFlag.RawSetFlag(beforeDamageParam.PerformData, value: true);
		}
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.target.model.dynamicId == _dynamicId && onAfterDamageEventParam.damageType != DamageType.DotDamage)
		{
			if (_skillFlag.GetFlag())
			{
				_skillFlag.RawSetFlag(onAfterDamageEventParam.PerformData, value: false);
			}
			else
			{
				_counter.RawChangeCount(onAfterDamageEventParam.PerformData, isSet: false, 1);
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
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 59);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
