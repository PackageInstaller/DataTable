using System;
using System.Collections.Generic;
using UnityEngine;

public class Skill10051 : ActiveSkillCtrl, ITrigger
{
	private int _cardId = 1997;

	private int _maxDuration;

	private int _repairPercent;

	private float _attriPercent = 0.5f;

	private Dictionary<AttributeType, int> _setAttribute = new Dictionary<AttributeType, int>();

	public int MaxDuration => _maxDuration;

	public int RepairPercent => _repairPercent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_repairPercent = Convert.ToInt32(skill.skBase.SkillParameterValue[0]);
		_maxDuration = Convert.ToInt32(skill.skBase.SkillParameterValue[1]);
		BattleEventSystem.Inst.AddEventListener(8, OnRoleEnter, this);
	}

	public void SetSkillInfo(int cardId, float attriPercent)
	{
		_cardId = cardId;
		_attriPercent = attriPercent;
	}

	public void RevertSkillInfo()
	{
		_cardId = 1997;
		_attriPercent = 0.5f;
	}

	public override void GetSkillPerform(PerformData data, List<MapGridItemCtrl> targets, SkillDynamicParam dynamicParam = null)
	{
		base.GetSkillPerform(data, targets, dynamicParam);
		MapGridItemCtrl mapGridItemCtrl = targets.get_Item(0);
		int value = Mathf.FloorToInt((float)(int)_unit.model.MaxHp * _attriPercent);
		int value2 = Mathf.FloorToInt((float)(int)_unit.model.WeaponForce * _attriPercent);
		int value3 = Mathf.FloorToInt((float)(int)_unit.model.Defense * _attriPercent);
		_setAttribute.Add(AttributeType.Hp, value);
		_setAttribute.Add(AttributeType.WeaponForce, value2);
		_setAttribute.Add(AttributeType.Defense, value3);
		_setAttribute.Add(AttributeType.MoveValue, 0);
		int elite = _unit.model.Info.Elite;
		int level = _unit.model.Info.level;
		RawSummonCommand.CreateAndExcute(data, _unit, mapGridItemCtrl.gridPos, SkillInfo.ID, _cardId, isMonster: false, elite, level, 1, _setAttribute);
		_setAttribute.Clear();
		EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
		enterExtraActionParam.Attacker = _unit;
		enterExtraActionParam.TeleportState = AIState.SPG_ExtraActionTeleportState;
		data.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
	}

	protected override void CheckAddGridBuff(PerformData data, List<MapGridItemCtrl> targets)
	{
	}

	private void OnRoleEnter(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		if (battleRoleEnterEvtParam.CasterDynamicId == _unit.model.dynamicId)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId);
			if (unitCtrl.model.cardId == 1997)
			{
				RawAddBuffCommand.CreateAndExcute(battleRoleEnterEvtParam.PerformData, _unit, unitCtrl, SkillInfo.skBase.BuffData.get_Item(0));
			}
			else
			{
				RawAddBuffCommand.CreateAndExcute(battleRoleEnterEvtParam.PerformData, _unit, unitCtrl, SkillInfo.skBase.BuffData.get_Item(1));
			}
			TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData.IntList.Add(battleRoleEnterEvtParam.DynamicId);
			battleData.IntList.Add(_cardId);
			battleData.FloatValue = _attriPercent;
			RawTriggerCommand.CreateAndExcute(battleRoleEnterEvtParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, battleData, finishOnTrigger: false);
		}
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(8, OnRoleEnter, this);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		RevertSkillInfo();
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		SetSkillInfo(param.IntList.get_Item(1), param.FloatValue);
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
