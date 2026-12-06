using UnityEngine;

public class Skill40227 : PassiveSkillCtrl, IPassiveSkillCD
{
	private int _armorCheckPercent = 30;

	private int _roundCount = 3;

	private SkillCDCtrl _cdCtrl;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_armorCheckPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_roundCount = int.Parse(_skill.skBase.SkillParameter[1]);
		_cdCtrl = new SkillCDCtrl();
		_cdCtrl.Init(_dynamicId, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(59, OnAfterDamage, this);
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
		_skillEventListener.RawAddListener(performData, 59);
		_skillEventListener.RawAddListener(performData, 1);
	}

	private void OnAfterDamage(int id, IParam param)
	{
		if (_cdCtrl.CooldownRound <= 0)
		{
			OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
			if (onAfterDamageEventParam.target.model.dynamicId == _dynamicId && (onAfterDamageEventParam.damageType == DamageType.AttackDamage || onAfterDamageEventParam.damageType == DamageType.SkillDamage))
			{
				RawAddBuffCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(2));
				RawTriggerCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
			}
		}
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		if (_cdCtrl.CooldownRound > 0)
		{
			return;
		}
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if ((unitHpAndArmorChangeEvtParam.DamageType == DamageType.AttackDamage || unitHpAndArmorChangeEvtParam.DamageType == DamageType.SkillDamage) && unitHpAndArmorChangeEvtParam.DynamicId == _dynamicId)
		{
			int num = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _armorCheckPercent) * 0.01f);
			if (unitHpAndArmorChangeEvtParam.NewArmor < num)
			{
				RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(3));
			}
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
		_skillEventListener.RawRemoveListener(performData, 1);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_cdCtrl.Clear();
	}
}
