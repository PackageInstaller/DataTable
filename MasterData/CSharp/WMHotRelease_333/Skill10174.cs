using System.Collections.Generic;
using UnityEngine;

public class Skill10174 : ActiveSkillCtrl, ITrigger
{
	private int _targetStatusId = 521;

	private int _reduceArmorPercent = 60;

	private List<int> _record = new List<int>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_targetStatusId = int.Parse(skill.skBase.SkillParameter[0]);
		_reduceArmorPercent = int.Parse(skill.skBase.SkillParameter[1]);
		BattleEventSystem.Inst.AddEventListener(1, OnUnitHPAndArmorChange, this);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, skillPerform, damageType, _phaseList);
		HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData.Init(_unit, targets, "hit", isRepair: true, hitOnShield: false);
		data.AppendPerform(battleData);
		int num = Mathf.FloorToInt((float)(int)_unit.model.Armor * (float)_reduceArmorPercent * 0.01f);
		RawChangeAttributeCommand.CreateAndExcute(data, _unit.model.dynamicId, _unit, AttributeType.Armor, -num);
		RefreshHpBarData.RawRefreshHpBar(data, _unit);
		ResetSkillCD(data);
		if (baseUnitCtrl.model.ActiveSkill.Count > 0 && baseUnitCtrl.model.ActiveSkill.get_Item(0).skBase.CDType == SkillCDType.CD)
		{
			SkillInfo skillInfo = baseUnitCtrl.model.ActiveSkill.get_Item(0);
			int cD = (baseUnitCtrl.skillCtrl.GetActiveSkill(skillInfo.ID).CDCtrl as SkillCDCtrl).GetCD();
			ChangeActiveSkillCDData.RawSetActiveSkillReady(data, baseUnitCtrl, skillInfo.ID);
			ChangeActiveSkillCDData.RawChangeActiveSkillMaxCD(data, _unit, SkillInfo.ID, cD);
			ChangeActiveSkillCDData.RawChangeActiveSkillCD(data, _unit, SkillInfo.ID, cD);
		}
		foreach (BaseSkillStatus item in baseUnitCtrl.BuffContainer.GetCanDisperseStatus(isPositive: false))
		{
			RawRemoveBuffCommand.CreateAndExcute(data, baseUnitCtrl, null, item.StatusId);
		}
		if (_unit.BuffContainer.CheckHadBuff(_targetStatusId))
		{
			EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
			enterExtraActionParam.Attacker = _unit;
			data.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void ResetSkillCD(PerformData data)
	{
		int maxCD = (CDCtrl as SkillCDCtrl).MaxCD;
		ChangeActiveSkillCDData.RawChangeActiveSkillMaxCD(data, _unit, SkillInfo.ID, -maxCD);
		ChangeActiveSkillCDData.RawSetActiveSkillReady(data, _unit, SkillInfo.ID);
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId == _unit.model.dynamicId && unitHpAndArmorChangeEvtParam.NewArmor != unitHpAndArmorChangeEvtParam.OldArmor)
		{
			if (unitHpAndArmorChangeEvtParam.NewArmor <= 0)
			{
				RawTriggerCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, null, finishOnTrigger: false);
			}
			else if (unitHpAndArmorChangeEvtParam.OldArmor <= 0 && unitHpAndArmorChangeEvtParam.NewArmor > 0)
			{
				RawTriggerCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 1, null, finishOnTrigger: false);
			}
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			InActive();
		}
		else
		{
			Active();
		}
		UpdateSelfActiveSkillState();
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			Active();
		}
		else
		{
			InActive();
		}
		UpdateSelfActiveSkillState();
	}

	private void UpdateSelfActiveSkillState()
	{
		if (_unit.UnitAI.State != AIState.AIIdleState)
		{
			BattleUI.inst.SelectUnitUIAnim.UpdateSelfActiveSkillState(_unit, SkillInfo);
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(1, OnUnitHPAndArmorChange, this);
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int num = _record.Undo();
		if (num != -1 && num == 0)
		{
			ResetSkillCD(performData);
		}
	}

	public override void Record()
	{
		base.Record();
		_record.Record(CDCtrl.GetCD());
	}
}
