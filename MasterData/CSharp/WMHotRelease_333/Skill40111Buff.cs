using System;
using System.Collections.Generic;
using UnityEngine;

public class Skill40111Buff : PassiveSkillCtrl, IDefenseAreaSkill
{
	private int _criticalHpPercent;

	private int _reducePercent;

	private float _addPercent_1;

	private float _addPercent_2;

	private int _weaponForcePercent;

	private SkillFlag _ignoreAreaLimit;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_criticalHpPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_reducePercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_addPercent_1 = Convert.ToSingle(_skill.skBase.SkillParameter[2]);
		_addPercent_2 = Convert.ToSingle(_skill.skBase.SkillParameter[3]);
		_weaponForcePercent = int.Parse(_skill.skBase.SkillParameter[4]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_ignoreAreaLimit = SkillComponentManager.Inst.GetComponent<SkillFlag>();
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId != _unit.model.dynamicId || (beforeDamageParam.Type != DamageType.SkillDamage && beforeDamageParam.Type != DamageType.AttackDamage && beforeDamageParam.Type != DamageType.AttackBackDamage && beforeDamageParam.Type != DamageType.TargetCombo))
		{
			return;
		}
		int num = (int)_unit.model.Hp + (int)_unit.model.Armor;
		int num2 = (int)_unit.model.MaxHp + (int)_unit.model.MaxArmor;
		int num3 = ((!((float)num > Convert.ToSingle((float)(num2 * _criticalHpPercent) * 0.01f))) ? Mathf.FloorToInt((1f - (float)num * 1f / (float)num2) * _addPercent_2 / (float)_reducePercent * 1f * 100f) : Mathf.FloorToInt((1f - (float)num * 1f / (float)num2) * _addPercent_1 / (float)_reducePercent * 1f * 100f));
		PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
		previewUnit.DamageChangePercent += num3;
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(_unit.model.unitForce, exceptBlock: true);
		if (allAliveUnitByType.Count == 0 || beforeDamageParam.Type != DamageType.TargetCombo)
		{
			return;
		}
		int num4 = 0;
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			if (allAliveUnitByType.get_Item(i).model.DefenceArea == DefenceArea.XiBoLiYa || _ignoreAreaLimit.GetFlag())
			{
				num4++;
			}
		}
		float num5 = (float)(_unit.model.GetOrigin(AttributeType.WeaponForce) * _weaponForcePercent) * 0.01f * (float)num4;
		previewUnit.AttributeDic.get_Item(AttributeType.WeaponForce) += num5;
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
		_ignoreAreaLimit.Clear();
	}

	public void UnlockLimit()
	{
		_ignoreAreaLimit.SetFlag(flag: true);
	}

	public void UnlockLimitInBattle(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: true);
	}

	public void RevertLimit(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: false);
	}
}
