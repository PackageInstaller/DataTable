public class Skill40126Buff : PassiveSkillCtrl
{
	private int _forcePercent = 75;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(95, OnCheckTriggerAttackBack, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 95);
		_skillEventListener.RawAddListener(performData, 43);
	}

	private void OnCheckTriggerAttackBack(int eventId, IParam param)
	{
		AttackBackCheckParam attackBackCheckParam = param as AttackBackCheckParam;
		if (attackBackCheckParam.Target.model.dynamicId == _dynamicId && WeaponSelectAndAttackHelper.IsInMainWeaponRange(attackBackCheckParam.Target.model, attackBackCheckParam.Attacker.model) && attackBackCheckParam.Attacker.model.ArmyTypes.Contains(ArmyType.Air))
		{
			attackBackCheckParam.IsTrigger = true;
		}
	}

	private void OnBeforeDamage(int eventId, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _dynamicId && beforeDamageParam.Type == DamageType.AttackBackDamage && beforeDamageParam.Target.model.ArmyTypes.Contains(ArmyType.Air))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			if (beforeDamageParam.Target.model.ArmyTypes.Contains(ArmyType.Air))
			{
				previewUnit.DamageChangePercent += _forcePercent;
			}
			previewUnit.IgnoreDodge = true;
			if (beforeDamageParam.Target.model.ArmySpecify == ArmySpecify.Light)
			{
				previewUnit.DamageAppendBuff.Add(_skill.skBase.BuffData.get_Item(0));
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
		_skillEventListener.RawRemoveListener(performData, 95);
		_skillEventListener.RawRemoveListener(performData, 43);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
