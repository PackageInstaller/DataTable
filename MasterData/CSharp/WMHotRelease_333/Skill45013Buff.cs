using System.Collections.Generic;
using UnityEngine;

public class Skill45013Buff : PassiveSkillCtrl
{
	private int _percent;

	private SkillEventListener _skillEventListener;

	private int _addWeaponForceValue;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_percent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 1);
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId == _unit.model.dynamicId)
		{
			int oldArmor = unitHpAndArmorChangeEvtParam.OldArmor;
			if ((int)_unit.model.Armor == 0 && oldArmor > 0)
			{
				int num = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.WeaponForce) * _percent) * 0.01f);
				RawChangeAttributeCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _dynamicId, _unit, AttributeType.WeaponForce, num);
				TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
				battleData.IntValue = num;
				RawTriggerCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, battleData, finishOnTrigger: false);
			}
			else if ((int)_unit.model.Armor > 0 && oldArmor == 0)
			{
				RawRevertAttributeCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _dynamicId, _unit, AttributeType.WeaponForce, _addWeaponForceValue);
				RawTriggerCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 1, null, finishOnTrigger: false);
			}
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		switch (index)
		{
		case 0:
		{
			Dictionary<int, ActiveSkillCtrl> allActiveSkill = _unit.skillCtrl.GetAllActiveSkill();
			foreach (KeyValuePair<int, ActiveSkillCtrl> item in allActiveSkill)
			{
				item.Value.SetSkillReady();
			}
			_addWeaponForceValue += param.IntValue;
			break;
		}
		case 1:
			_addWeaponForceValue = 0;
			break;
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
		_skillEventListener.RawRemoveListener(performData, 1);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
