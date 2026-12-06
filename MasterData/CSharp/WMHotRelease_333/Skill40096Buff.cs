using UnityEngine;

public class Skill40096Buff : PassiveSkillCtrl
{
	private int _value;

	private int _damagePercent;

	private int _maxdamageDerate;

	private int _hpTriggerPercent;

	private int _armorTriggermotorPercent;

	private int _motorValuePercent;

	private int _changgeMotorValue;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_value = int.Parse(_skill.skBase.SkillParameter[0]);
		_damagePercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_maxdamageDerate = int.Parse(_skill.skBase.SkillParameter[2]);
		_hpTriggerPercent = int.Parse(_skill.skBase.SkillParameter[3]);
		_armorTriggermotorPercent = int.Parse(_skill.skBase.SkillParameter[4]);
		_motorValuePercent = int.Parse(_skill.skBase.SkillParameter[5]);
		_changgeMotorValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.MotorValue) * _motorValuePercent) * 0.01f);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(84, AfterCalculateDamage, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 84);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 1);
		RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.MotorValue, _changgeMotorValue);
	}

	private void AfterCalculateDamage(int id, IParam param)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = param as AfterCalculateDamageParam;
		if (afterCalculateDamageParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			float num = _unit.model.GetDynamic(AttributeType.MotorValue) - afterCalculateDamageParam.Attacker.model.GetDynamic(AttributeType.MotorValue);
			if (!(num <= 0f) && (float)afterCalculateDamageParam.DamageValue < (float)((int)_unit.model.MaxHp * _hpTriggerPercent) * 0.01f)
			{
				afterCalculateDamageParam.PerformData.PreviewUnits.get_Item(afterCalculateDamageParam.Attacker.model.dynamicId).IsDodge = true;
			}
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId != _unit.model.dynamicId)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (!(unitCtrl == null))
		{
			float num = _unit.model.GetDynamic(AttributeType.MotorValue) - unitCtrl.model.GetDynamic(AttributeType.MotorValue);
			if (!(num <= 0f))
			{
				int num2 = Mathf.FloorToInt(num / (float)_value);
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.DamageChangePercent -= Mathf.Min(num2 * _damagePercent, _maxdamageDerate);
			}
		}
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId == _dynamicId && unitHpAndArmorChangeEvtParam.NewArmor != unitHpAndArmorChangeEvtParam.OldArmor)
		{
			int num = Mathf.RoundToInt((float)(int)_unit.model.MaxArmor * 0.01f * (float)_armorTriggermotorPercent);
			if (unitHpAndArmorChangeEvtParam.OldArmor > num && unitHpAndArmorChangeEvtParam.NewArmor <= num)
			{
				RawRevertAttributeCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _dynamicId, _unit, AttributeType.MotorValue, _changgeMotorValue);
			}
			else if (unitHpAndArmorChangeEvtParam.OldArmor <= num && unitHpAndArmorChangeEvtParam.NewArmor > num)
			{
				RawChangeAttributeCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _dynamicId, _unit, AttributeType.MotorValue, _changgeMotorValue);
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		int num = Mathf.RoundToInt((float)(int)_unit.model.MaxArmor * 0.01f * (float)_armorTriggermotorPercent);
		if ((int)_unit.model.Armor > num)
		{
			RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, AttributeType.MotorValue, _changgeMotorValue);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		int num = Mathf.RoundToInt((float)(int)_unit.model.MaxArmor * 0.01f * (float)_armorTriggermotorPercent);
		if ((int)_unit.model.Armor > num)
		{
			RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, AttributeType.MotorValue, _changgeMotorValue);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 84);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 1);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
