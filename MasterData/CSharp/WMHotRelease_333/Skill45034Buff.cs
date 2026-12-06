public class Skill45034Buff : PassiveSkillCtrl
{
	private SkillCounter _immunizationTimesCounter;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_immunizationTimesCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_immunizationTimesCounter.SetTimes(0);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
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
		if (MapCtrl.inst.mapWeather.curWeather == Weather.Sandstorms && beforeDamageParam.Target.model.dynamicId == _unit.model.dynamicId && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type) && _immunizationTimesCounter.GetCounterTimes() != 0)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageChangePercent -= 50;
			_immunizationTimesCounter.RawChangeCount(beforeDamageParam.PerformData, isSet: false, -1);
		}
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
