using System.Collections.Generic;

public class SkillStatus109 : BaseSkillStatus, ITrigger
{
	private int _nextRound;

	private AIState _aiState = AIState.None;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(52, OnProcessInterruptCheck, this);
		_aiState = AIState.None;
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 52);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 52);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 1, null, finishOnTrigger: false);
	}

	private void OnProcessInterruptCheck(int id, IParam param)
	{
		ProcessInterruptCheckParam processInterruptCheckParam = param as ProcessInterruptCheckParam;
		if ((processInterruptCheckParam.Type == PerformProcessType.AttackBack || processInterruptCheckParam.Type == PerformProcessType.SkillBack) && processInterruptCheckParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			processInterruptCheckParam.IsInterrupt = true;
		}
	}

	private void OnForceAttackCheck(int id, IParam param)
	{
		ForceActionCheckParam forceActionCheckParam = param as ForceActionCheckParam;
		if (RoundManager.inst.CurCorpsTurn.forces == Target.model.unitForce && RoundManager.inst.CurCorpsTurn.corpsIndex == Target.model.unitForcesData.corpsIndex && !Target.UnitAI.AlreadyActed && forceActionCheckParam.Attacker == null)
		{
			forceActionCheckParam.Attacker = Target;
			forceActionCheckParam.Type = PerformProcessType.Idle;
		}
	}

	public virtual void PreExcuteTrigger(int index, TriggerParam param)
	{
		switch (index)
		{
		case 0:
			SetActiveSkillState(isActive: false);
			ChangeAIState(isRevert: false);
			break;
		case 1:
			SetActiveSkillState(isActive: true);
			ChangeAIState(isRevert: true);
			break;
		}
	}

	public virtual void RevertTrigger(int index, TriggerParam param)
	{
		switch (index)
		{
		case 0:
			SetActiveSkillState(isActive: true);
			ChangeAIState(isRevert: true);
			break;
		case 1:
			SetActiveSkillState(isActive: false);
			ChangeAIState(isRevert: false);
			break;
		}
	}

	public virtual void ExcuteTrigger(int index, TriggerParam param)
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
		else if (Target.model.unitForcesData.CanOperate)
		{
			Target.UnitAI.ChangeAIState(AIState.AITeleportState, typeof(AIStunTeleportState));
		}
		else
		{
			Target.UnitAI.ChangeAIState(AIState.AISearchState, typeof(AIStunSearchState));
		}
	}

	public override void OnUndoDestroy(PerformData performData)
	{
		base.OnUndoDestroy(performData);
		ChangeAIState(isRevert: false);
	}
}
