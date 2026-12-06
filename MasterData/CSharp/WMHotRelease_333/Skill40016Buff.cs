public class Skill40016Buff : PassiveSkillCtrl
{
	private int _probability;

	private int _reflectPercent;

	private bool _needInterrupt;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_probability = int.Parse(_skill.skBase.SkillParameter[0]);
		_reflectPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId != _unit.model.dynamicId)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (unitCtrl == null || !unitCtrl.model.ArmyTypes.Contains(ArmyType.Air) || !DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type))
		{
			return;
		}
		if (beforeDamageParam.Type == DamageType.SkillDamage)
		{
			ActiveSkillCtrl activeSkill = unitCtrl.skillCtrl.GetActiveSkill(beforeDamageParam.SkillId);
			if (activeSkill == null || activeSkill.SkillInfo.skBase.SkillRangeType != SkillRangeType.Single)
			{
				return;
			}
		}
		ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(beforeDamageParam.PerformData);
		if (probabilityTriggerData.GetIsTriggerByProbability(_probability))
		{
			_needInterrupt = true;
			beforeDamageParam.PerformData.CanAttackBack = false;
			RawImgTipCommand.CreateAndExcute(beforeDamageParam.PerformData, _unit, ImgTipType.Tanfan);
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.IsImmune = true;
			RawOnlyPerformCommand.CreateAndExcute(beforeDamageParam.PerformData, _unit, "AttackPassive_1", needInterceptPerform: false);
			DamageCheck.DamageDataWithoutTimeline(beforeDamageParam.PerformData, _unit, unitCtrl, DamageType.BeatBackDamage, _reflectPercent, string.Empty);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
