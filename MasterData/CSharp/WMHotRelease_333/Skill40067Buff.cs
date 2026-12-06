public class Skill40067Buff : PassiveSkillCtrl
{
	private int _probability;

	private int _percent;

	private int _addCount;

	private int _buffId = 204;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_probability = int.Parse(_skill.skBase.SkillParameter[0]);
		_percent = int.Parse(_skill.skBase.SkillParameter[1]);
		_addCount = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 43);
	}

	private void OnStatusAdd(int eventId, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId && onStatusAddParam.StatusId == _buffId)
		{
			WarningFieldStatus200 warningFieldStatus = _unit.BuffContainer.GetStatus(_buffId) as WarningFieldStatus200;
			warningFieldStatus.AddMaxCount(_addCount);
		}
	}

	public void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId && beforeDamageParam.Type == DamageType.Warning && LogicUtils.CheckIsTriggerByProbability(_probability))
		{
			beforeDamageParam.PerformData.PreviewUnits.get_Item(_unit.model.dynamicId).AttributeDic.set_Item(AttributeType.ForcePercent, (float)_percent);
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
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 43);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
