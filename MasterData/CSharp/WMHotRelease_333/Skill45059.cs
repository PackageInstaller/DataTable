public class Skill45059 : PassiveSkillCtrl
{
	private int _frontChangeForcePercent;

	private int _behindChangeForcePercent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_frontChangeForcePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_behindChangeForcePercent = int.Parse(_skill.skBase.SkillParameter[1]);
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
		if (beforeDamageParam.Target.model.dynamicId != _unit.model.dynamicId || (beforeDamageParam.Type != DamageType.AttackDamage && beforeDamageParam.Type != DamageType.SkillDamage && beforeDamageParam.Type != DamageType.BeatBackDamage && beforeDamageParam.Type != DamageType.AttackBackDamage && beforeDamageParam.Type != DamageType.Splash && beforeDamageParam.Type != DamageType.Warning && beforeDamageParam.Type != DamageType.TargetCombo && beforeDamageParam.Type != DamageType.AddDamage))
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (unitCtrl == null)
		{
			return;
		}
		Face virtualFaceTo = FaceHelper.GetVirtualFaceTo(_unit, unitCtrl);
		if (virtualFaceTo != Face.Side)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			if (virtualFaceTo == Face.Front)
			{
				previewUnit.DamageChangePercent += _frontChangeForcePercent;
			}
			else
			{
				previewUnit.DamageChangePercent += _behindChangeForcePercent;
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
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
