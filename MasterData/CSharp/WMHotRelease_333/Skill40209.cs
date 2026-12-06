using UnityEngine;

public class Skill40209 : PassiveSkillCtrl, IPassiveSkillCD
{
	private int _percent;

	private int _addCharge;

	private SkillCDCtrl _cdCtrl;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_percent = int.Parse(_skill.skBase.SkillParameter[0]);
		_addCharge = int.Parse(_skill.skBase.SkillParameter[1]);
		_cdCtrl = new SkillCDCtrl();
		_cdCtrl.Init(_dynamicId, skill);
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
		if (_cdCtrl.CooldownRound > 0)
		{
			return;
		}
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.target.model.dynamicId == _unit.model.dynamicId)
		{
			int value = Mathf.FloorToInt((float)(int)_unit.model.MaxArmor * 0.01f * (float)_percent);
			RawPassiveRepairCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, _unit, value, onlyArmor: true);
			RawTriggerCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
			ActiveSkillCtrl chargeSkill = _unit.skillCtrl.GetChargeSkill();
			if (chargeSkill != null)
			{
				ChargePowerData.RawChargePower(onAfterDamageEventParam.PerformData, _unit, chargeSkill.SkillInfo.ID, _addCharge);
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
		_skillEventListener.RawRemoveListener(performData, 59);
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

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_cdCtrl.Clear();
	}
}
