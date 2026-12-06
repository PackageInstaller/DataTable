public class Skill40093Buff : PassiveSkillCtrl, IPassiveSkillCD
{
	private SkillCDCtrl _cdCtrl;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_cdCtrl = new SkillCDCtrl();
		_cdCtrl.Init(_unit.model.dynamicId, _skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(59, OnAfterDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 59);
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (_cdCtrl.CooldownRound > 0 || onAfterDamageEventParam.target.model.dynamicId != _dynamicId || onAfterDamageEventParam.damageType == DamageType.DotDamage)
		{
			return;
		}
		PreviewUnit previewUnit = null;
		if (onAfterDamageEventParam.attacker == null)
		{
			if (onAfterDamageEventParam.PerformData.PreviewUnits.ContainsKey(-1))
			{
				previewUnit = onAfterDamageEventParam.PerformData.PreviewUnits.get_Item(-1);
			}
		}
		else
		{
			previewUnit = onAfterDamageEventParam.PerformData.PreviewUnits.get_Item(onAfterDamageEventParam.attacker.model.dynamicId);
		}
		if (previewUnit == null || (!DamageHelper.IsDodge(previewUnit) && !previewUnit.IsImmune))
		{
			StatusData statusData = _skill.skBase.BuffData.get_Item(0);
			BaseSkillStatus status = _unit.BuffContainer.GetStatus(statusData.Id);
			if (status != null)
			{
				RawRemoveBuffCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, null, status.StatusId);
			}
			RawAddBuffCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
			RawTriggerCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_cdCtrl.AfterSkillTrigger();
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_cdCtrl.SetSkillReady();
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
		_skillEventListener.RawRemoveListener(performData, 59);
	}

	public override void Clear()
	{
		base.Clear();
		_cdCtrl.Clear();
		_skillEventListener.Clear();
	}
}
