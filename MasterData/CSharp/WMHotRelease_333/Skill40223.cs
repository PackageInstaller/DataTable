using System;
using UnityEngine;

public class Skill40223 : PassiveSkillCtrl
{
	private SkillFlag _triggerAddMoveValueFlag;

	private SkillEventListener _skillEventListener;

	private int _addWeaponForce;

	private int _repairHpPercent = 5;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		int num = int.Parse(_skill.skBase.SkillParameter[0]);
		_addWeaponForce = Mathf.FloorToInt((float)(unit.model.GetOrigin(AttributeType.WeaponForce) * num) * 0.01f);
		_repairHpPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_triggerAddMoveValueFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 1);
		_skillEventListener.RawAddListener(performData, 85);
		CheckHpAndChangeAttr(performData, _unit.model.Hp, isBattleStart: true);
	}

	private void CheckHpAndChangeAttr(PerformData performData, int newHp, bool isBattleStart = false)
	{
		int num = _unit.model.MaxHp;
		if ((float)newHp > Convert.ToSingle((float)num * 0.5f) && !_triggerAddMoveValueFlag.GetFlag())
		{
			RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, AttributeType.MoveValue, 1);
			RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, AttributeType.WeaponForce, _addWeaponForce);
			if (!isBattleStart)
			{
				RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 1, null, finishOnTrigger: false);
			}
			_triggerAddMoveValueFlag.RawSetFlag(performData, value: true);
		}
		else if ((float)newHp <= Convert.ToSingle((float)num * 0.5f) && _triggerAddMoveValueFlag.GetFlag())
		{
			RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
			if (!isBattleStart)
			{
				RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, AttributeType.MoveValue, 1);
				RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, AttributeType.WeaponForce, _addWeaponForce);
			}
			_triggerAddMoveValueFlag.RawSetFlag(performData, value: false);
		}
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId == _dynamicId && unitHpAndArmorChangeEvtParam.NewHp != unitHpAndArmorChangeEvtParam.OldHp)
		{
			CheckHpAndChangeAttr(unitHpAndArmorChangeEvtParam.PerformData, unitHpAndArmorChangeEvtParam.NewHp);
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _unit.model.dynamicId || (battleUnitActEndAddBuff.Type != PerformProcessType.Attack && battleUnitActEndAddBuff.Type != PerformProcessType.Skill))
		{
			return;
		}
		if (battleUnitActEndAddBuff.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.skBase.SkillType != SkillType.Attack)
			{
				return;
			}
		}
		if (!((float)(int)_unit.model.Hp > Convert.ToSingle((float)(int)_unit.model.MaxHp * 0.5f)))
		{
			int value = Mathf.FloorToInt((float)((int)_unit.model.MaxHp * _repairHpPercent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, value, onlyArmor: false);
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_unit.model.AttackRangeChange(1);
		}
		else
		{
			_unit.model.AttackRangeRevert();
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 1);
		_skillEventListener.RawRemoveListener(performData, 85);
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
