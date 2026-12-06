using System.Collections.Generic;

public class SkillStatus494 : BaseSkillStatus, ITrigger
{
	private AIState _aiState = AIState.None;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(52, OnProcessInterruptCheck, this);
		InitEventListenerInfo(85, OnAfterActedAddBuff, this);
		InitEventListenerInfo(13, OnUnitBeforeShowWalkablePos, this);
		_aiState = AIState.None;
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 52);
		AddEventListener(performData, 85);
		AddEventListener(performData, 13);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 52);
		RemoveEventListener(performData, 85);
		RemoveEventListener(performData, 13);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 1, null, finishOnTrigger: false);
	}

	private void OnUnitBeforeShowWalkablePos(int id, IParam param)
	{
		BeforeUpdateWalkablePosParam beforeUpdateWalkablePosParam = param as BeforeUpdateWalkablePosParam;
		if (beforeUpdateWalkablePosParam.DynamicId == Target.model.dynamicId)
		{
			beforeUpdateWalkablePosParam.DisableMove = true;
		}
	}

	private void OnProcessInterruptCheck(int id, IParam param)
	{
		ProcessInterruptCheckParam processInterruptCheckParam = param as ProcessInterruptCheckParam;
		if ((processInterruptCheckParam.Type == PerformProcessType.AttackBack || processInterruptCheckParam.Type == PerformProcessType.SkillBack) && processInterruptCheckParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			processInterruptCheckParam.IsInterrupt = true;
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack && battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack && battleUnitActEndAddBuff.Attacker.model.dynamicId == Target.model.dynamicId)
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target, battleUnitActEndAddBuff.ProcessAttacker, statusInfo.AppendStatus.get_Item(0));
		}
	}

	public override bool BeforeAddLayer(PerformData performData, int add)
	{
		if (_layer == 2)
		{
			int value = (int)Target.model.MaxHp + (int)Target.model.MaxArmor;
			RawPassiveRepairCommand.CreateAndExcute(performData, Target, Target, value, onlyArmor: false);
			ChangeActiveSkillCDData.RawSetActiveSkillReady(performData, Target, Target.model.ActiveSkill.get_Item(0).ID);
			ActiveSkillCtrl chargeSkill = Target.skillCtrl.GetChargeSkill();
			SkillChargeCtrl skillChargeCtrl = chargeSkill.CDCtrl as SkillChargeCtrl;
			if (skillChargeCtrl.Power < skillChargeCtrl.MaxPower)
			{
				ChargeSkillFullPerformData.Create(performData, skillChargeCtrl);
			}
			RawRemoveBuffCommand.CreateAndExcute(performData, Target, null, StatusId);
			return false;
		}
		return true;
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			SetActiveSkillState(isActive: false);
			ChangeAIState(isRevert: false);
		}
		else
		{
			SetActiveSkillState(isActive: true);
			ChangeAIState(isRevert: true);
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			SetActiveSkillState(isActive: true);
			ChangeAIState(isRevert: true);
		}
		else
		{
			SetActiveSkillState(isActive: false);
			ChangeAIState(isRevert: false);
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}

	private void SetActiveSkillState(bool isActive)
	{
		Dictionary<int, ActiveSkillCtrl> allActiveSkill = Target.skillCtrl.GetAllActiveSkill();
		foreach (KeyValuePair<int, ActiveSkillCtrl> item in allActiveSkill)
		{
			if (isActive)
			{
				item.Value.Active();
			}
			else
			{
				item.Value.InActive();
			}
		}
	}

	private void ChangeAIState(bool isRevert)
	{
		if (isRevert)
		{
			if (Target.model.unitForcesData.CanOperate)
			{
				Target.UnitAI.RevertAIState(AIState.AITeleportState);
				Target.OriginAI.RevertAIState(AIState.AISearchState);
			}
			else
			{
				Target.UnitAI.RevertAIState(AIState.AISearchState);
				Target.OriginAI.RevertAIState(AIState.AITeleportState);
			}
		}
		else
		{
			if (Target.model.unitForcesData.CanOperate)
			{
				Target.UnitAI.ChangeAIState(AIState.AITeleportState, typeof(AIStunTeleportState));
			}
			Target.UnitAI.ChangeAIState(AIState.AISearchState, typeof(AIStunSearchState));
		}
	}

	public override void OnUndoDestroy(PerformData performData)
	{
		base.OnUndoDestroy(performData);
		ChangeAIState(isRevert: false);
	}
}
