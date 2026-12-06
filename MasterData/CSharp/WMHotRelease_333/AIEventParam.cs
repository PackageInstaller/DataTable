using System.Collections.Generic;

public class AIEventParam
{
	public static void SetMovePerformProcessParam(BaseUnitCtrl unit, BaseUnitCtrl target, bool setActed = true)
	{
		GridVector target2 = unit.AutoFindWalkablePosToTarget(target.model.pos);
		SetMoveToCertainGridParam(unit, target2, setActed);
	}

	public static void SetMoveToGridPerformProcessParam(BaseUnitCtrl unit, GridVector target, bool setActed = true)
	{
		GridVector target2 = unit.AutoFindWalkablePosToTarget(target);
		SetMoveToCertainGridParam(unit, target2, setActed);
	}

	public static void SetMoveToCertainGridParam(BaseUnitCtrl unit, GridVector target, bool setActed = true)
	{
		unit.view.FaceToTarget(target);
		PerformData performData = ReadyEnemyMoveComponent.PrepareMove(unit, target, setActed);
		GridEffectCheck.TriggerGridEffect(unit, performData, beforePerform: true, target);
		if (performData.PreviewUnits.get_Item(unit.model.dynamicId).ArmorAndHp > 0 && target != unit.model.pos)
		{
			BattleWarningCheck.Check(performData, unit, target);
		}
		unit.model.UpdateOriginPosition();
		unit.model.UpdateOriginFaceTo();
		SetPerformProcessParam(unit, performData, PerformProcessType.Move);
	}

	public static void SetAttackPerformProcessParam(BaseUnitCtrl unit, BaseUnitCtrl target)
	{
		if (MapCtrl.inst.hasFOW && !BattleFogOfWarLogic.inst.IsUnitVisible(unit.model))
		{
			SetIdlePerformProcessParam(unit);
			return;
		}
		unit.view.FaceToTarget(target);
		BaseUnitCtrl baseUnitCtrl = target;
		ReplaceAttackedParam eventParamData = BattleDataPool.Inst.GetEventParamData<ReplaceAttackedParam>();
		eventParamData.OriginTarget = target;
		BattleEventSystem.Inst.DispatchEvent(109, eventParamData);
		if (eventParamData.ReplaceTarget != null)
		{
			PerformData performData = new PerformData();
			baseUnitCtrl = eventParamData.ReplaceTarget;
			ExchangeUnitPosData exchangeUnitPosData = ReplaceAttackedFriendLogic.ExchangeUnitPosData(performData, target, eventParamData.ReplaceTarget);
			exchangeUnitPosData.PreExcute();
			performData.AppendPerform(exchangeUnitPosData);
			ReadyAimComponent.PrepareAim(performData, unit, baseUnitCtrl);
			ReadyAttackComponent.PrepareAttack(performData, unit, baseUnitCtrl, baseUnitCtrl.model.pos);
			SetPerformProcessParam(unit, performData, PerformProcessType.Attack);
		}
		else
		{
			PerformData performData2 = ReadyAimComponent.PrepareAim(unit, baseUnitCtrl);
			ReadyAttackComponent.PrepareAttack(performData2, unit, baseUnitCtrl, baseUnitCtrl.model.pos);
			SetPerformProcessParam(unit, performData2, PerformProcessType.Attack);
		}
		BattleDataPool.Inst.ClearEventParamData(eventParamData);
	}

	public static void SetRepairPerformProcessParam(BaseUnitCtrl unit, BaseUnitCtrl target)
	{
		unit.view.FaceToTarget(target);
		PerformData performData = ReadyAimComponent.PrepareAim(unit, target);
		ReadyRepairComponent.PrepareRepair(performData, unit, target);
		SetPerformProcessParam(unit, performData, PerformProcessType.Reapir);
	}

	public static void SetMoveAndRepairPerformProcessParam(BaseUnitCtrl unit, BaseUnitCtrl target, bool isMainWeapon)
	{
		unit.view.FaceToTarget(target);
		GridVector target2 = ((!isMainWeapon) ? unit.GetWalkablePosBySecondWeapon(target) : unit.GetWalkablePosByMainWeapon(target));
		PerformData performData = ReadyEnemyMoveComponent.PrepareMove(unit, target2, setActed: false);
		if (performData.PreviewUnits.get_Item(unit.model.dynamicId).ArmorAndHp > 0)
		{
			ReadyAimComponent.PrepareAimFinal(performData, unit, target);
			ReadyRepairComponent.PrepareRepair(performData, unit, target);
		}
		unit.model.UpdateOriginPosition();
		unit.model.UpdateOriginFaceTo();
		SetPerformProcessParam(unit, performData, PerformProcessType.Reapir);
	}

	public static void SetMoveAndAttackPerformProcessParam(BaseUnitCtrl unit, BaseUnitCtrl target, bool isMainWeapon)
	{
		unit.view.FaceToTarget(target);
		GridVector gridVector = ((!isMainWeapon) ? unit.GetWalkablePosBySecondWeapon(target) : unit.GetWalkablePosByMainWeapon(target));
		if (MapCtrl.inst.hasFOW && !BattleFogOfWarLogic.inst.IsUnitVisible(unit.model) && gridVector != unit.model.pos)
		{
			SetMoveToCertainGridParam(unit, gridVector);
			return;
		}
		PerformData performData = ReadyEnemyMoveComponent.PrepareMove(unit, gridVector, setActed: false);
		if (performData.PreviewUnits.get_Item(unit.model.dynamicId).ArmorAndHp > 0)
		{
			ReplaceAttackedParam eventParamData = BattleDataPool.Inst.GetEventParamData<ReplaceAttackedParam>();
			eventParamData.OriginTarget = target;
			BattleEventSystem.Inst.DispatchEvent(109, eventParamData);
			if (eventParamData.ReplaceTarget != null)
			{
				ExchangeUnitPosData exchangeUnitPosData = ReplaceAttackedFriendLogic.ExchangeUnitPosData(performData, target, eventParamData.ReplaceTarget);
				exchangeUnitPosData.PreExcute();
				performData.AppendPerform(exchangeUnitPosData);
				target = eventParamData.ReplaceTarget;
				ReadyAimComponent.PrepareAimFinal(performData, unit, target);
				ReadyAttackComponent.PrepareAttack(performData, unit, target, target.model.pos);
			}
			else
			{
				ReadyAimComponent.PrepareAimFinal(performData, unit, target);
				ReadyAttackComponent.PrepareAttack(performData, unit, target, target.model.pos);
			}
			BattleDataPool.Inst.ClearEventParamData(eventParamData);
		}
		unit.model.UpdateOriginPosition();
		unit.model.UpdateOriginFaceTo();
		SetPerformProcessParam(unit, performData, PerformProcessType.Attack);
	}

	public static void SetMoveAndAttackPerformProcessParam(BaseUnitCtrl unit, BaseUnitCtrl target, GridVector movePos)
	{
		if (MapCtrl.inst.hasFOW && !BattleFogOfWarLogic.inst.IsUnitVisible(unit.model) && movePos != unit.model.pos)
		{
			SetMoveToCertainGridParam(unit, movePos);
			return;
		}
		unit.view.FaceToTarget(target);
		PerformData performData = ReadyEnemyMoveComponent.PrepareMove(unit, movePos, setActed: false);
		if (performData.PreviewUnits.get_Item(unit.model.dynamicId).ArmorAndHp > 0)
		{
			ReplaceAttackedParam eventParamData = BattleDataPool.Inst.GetEventParamData<ReplaceAttackedParam>();
			eventParamData.OriginTarget = target;
			BattleEventSystem.Inst.DispatchEvent(109, eventParamData);
			if (eventParamData.ReplaceTarget != null)
			{
				ExchangeUnitPosData exchangeUnitPosData = ReplaceAttackedFriendLogic.ExchangeUnitPosData(performData, target, eventParamData.ReplaceTarget);
				exchangeUnitPosData.PreExcute();
				performData.AppendPerform(exchangeUnitPosData);
				target = eventParamData.ReplaceTarget;
				ReadyAttackComponent.PrepareAttack(performData, unit, target, target.model.pos);
			}
			else
			{
				ReadyAttackComponent.PrepareAttack(performData, unit, target, target.model.pos);
			}
			BattleDataPool.Inst.ClearEventParamData(eventParamData);
		}
		unit.model.UpdateOriginPosition();
		unit.model.UpdateOriginFaceTo();
		SetPerformProcessParam(unit, performData, PerformProcessType.Attack);
	}

	public static void SetMoveAndSkillPerformProcessParam(BaseUnitCtrl unit, GridVector moveTarget, List<BaseUnitCtrl> targets, SkillInfo skill, SkillDynamicParam dynamicParam = null, GridVector hitPos = null)
	{
		if (MapCtrl.inst.hasFOW && !BattleFogOfWarLogic.inst.IsUnitVisible(unit.model) && moveTarget != unit.model.pos)
		{
			SetMoveToCertainGridParam(unit, moveTarget);
			return;
		}
		unit.view.FaceToTarget(moveTarget);
		PerformData performData = ReadyEnemyMoveComponent.PrepareMove(unit, moveTarget, setActed: false);
		if (performData.PreviewUnits.get_Item(unit.model.dynamicId).ArmorAndHp > 0)
		{
			if (skill.skBase.SkillType == SkillType.Attack && skill.skBase.IsNeedTarget)
			{
				BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
				if (SkillTargetsHelper.GetSkillTargets(unit.model, skill.skBase, moveTarget).Contains(baseUnitCtrl))
				{
					ReplaceAttackedParam eventParamData = BattleDataPool.Inst.GetEventParamData<ReplaceAttackedParam>();
					eventParamData.OriginTarget = baseUnitCtrl;
					BattleEventSystem.Inst.DispatchEvent(109, eventParamData);
					if (eventParamData.ReplaceTarget != null)
					{
						ExchangeUnitPosData exchangeUnitPosData = ReplaceAttackedFriendLogic.ExchangeUnitPosData(performData, baseUnitCtrl, eventParamData.ReplaceTarget);
						exchangeUnitPosData.PreExcute();
						performData.AppendPerform(exchangeUnitPosData);
						targets.Clear();
						targets.Add(eventParamData.ReplaceTarget);
						if (hitPos == null)
						{
							hitPos = FindTargetHelper.FindNearestHitPos(eventParamData.ReplaceTarget.model, moveTarget);
						}
						ReadyIssueComponent.PrepareIssue(performData, unit, targets, skill, dynamicParam, hitPos);
					}
					else
					{
						if (hitPos == null)
						{
							hitPos = FindTargetHelper.FindNearestHitPos(baseUnitCtrl.model, moveTarget);
						}
						ReadyIssueComponent.PrepareIssue(performData, unit, targets, skill, dynamicParam, hitPos);
					}
					BattleDataPool.Inst.ClearEventParamData(eventParamData);
				}
			}
			else
			{
				ReadyIssueComponent.PrepareIssue(performData, unit, targets, skill, dynamicParam, hitPos);
			}
		}
		unit.model.UpdateOriginPosition();
		unit.model.UpdateOriginFaceTo();
		SetPerformProcessParam(unit, performData, PerformProcessType.Skill, skill);
	}

	public static void SetSPGSetupPerformProcessParam(BaseUnitCtrl unit)
	{
		PerformData data = ReadySPGSetupComponent.PrepareSetup(unit);
		SetPerformProcessParam(unit, data, PerformProcessType.SPGSetUp);
	}

	public static void SetSPGHidePerformProcessParam(BaseUnitCtrl unit)
	{
		PerformData data = ReadySPGHideComponent.PrepareHide(unit);
		SetPerformProcessParam(unit, data, PerformProcessType.SPGHide);
	}

	public static void SetMoveAndSetupPerformProcessParam(BaseAI ai, BaseUnitCtrl unit, BaseUnitCtrl target)
	{
		unit.view.FaceToTarget(target);
		GridVector walkablePosByMainWeapon = unit.GetWalkablePosByMainWeapon(target);
		PerformData performData = ReadyEnemyMoveComponent.PrepareMove(unit, walkablePosByMainWeapon, setActed: false);
		if (performData.PreviewUnits.get_Item(unit.model.dynamicId).ArmorAndHp > 0)
		{
			ReadySPGSetupComponent.PrepareSetup(performData, unit);
		}
		unit.model.UpdateOriginPosition();
		unit.model.UpdateOriginFaceTo();
		SetPerformProcessParam(unit, performData, PerformProcessType.SPGSetUp);
	}

	public static void SetMoveToGridAndAttackPerformProcessParam(BaseUnitCtrl unit, BaseUnitCtrl target, GridVector targetGrid)
	{
		SetMoveAndAttackPerformProcessParam(unit, target, targetGrid);
	}

	public static void SetIssuePerformProcessParam(BaseUnitCtrl unit, List<BaseUnitCtrl> targets, SkillInfo skillInfo, SkillDynamicParam dynamicParam = null, GridVector hitPos = null)
	{
		if (MapCtrl.inst.hasFOW && !BattleFogOfWarLogic.inst.IsUnitVisible(unit.model))
		{
			SetIdlePerformProcessParam(unit);
			return;
		}
		bool flag = targets != null && targets.Count > 0;
		if (flag)
		{
			unit.view.FaceToTarget(targets.get_Item(0));
		}
		PerformData performParam;
		if (skillInfo.skBase.SkillType == SkillType.Attack && skillInfo.skBase.IsNeedTarget && flag)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
			ReplaceAttackedParam eventParamData = BattleDataPool.Inst.GetEventParamData<ReplaceAttackedParam>();
			eventParamData.OriginTarget = baseUnitCtrl;
			BattleEventSystem.Inst.DispatchEvent(109, eventParamData);
			if (eventParamData.ReplaceTarget != null)
			{
				targets.Clear();
				targets.Add(eventParamData.ReplaceTarget);
				if (hitPos == null)
				{
					hitPos = FindTargetHelper.FindNearestHitPos(eventParamData.ReplaceTarget.model, unit.model.pos);
				}
				performParam = ReadyIssueComponent.PrepareIssue(unit, targets, skillInfo, dynamicParam, hitPos);
				ExchangeUnitPosData exchangeUnitPosData = ReplaceAttackedFriendLogic.ExchangeUnitPosData(performParam, baseUnitCtrl, eventParamData.ReplaceTarget);
				exchangeUnitPosData.PreExcute();
				performParam.AppendPerform(exchangeUnitPosData);
			}
			else
			{
				if (hitPos == null)
				{
					hitPos = FindTargetHelper.FindNearestHitPos(baseUnitCtrl.model, unit.model.pos);
				}
				performParam = ReadyIssueComponent.PrepareIssue(unit, targets, skillInfo, dynamicParam, hitPos);
			}
			BattleDataPool.Inst.ClearEventParamData(eventParamData);
		}
		else
		{
			performParam = ReadyIssueComponent.PrepareIssue(unit, targets, skillInfo, dynamicParam, null);
		}
		BeforeSkillIssueParam eventParamData2 = BattleDataPool.Inst.GetEventParamData<BeforeSkillIssueParam>();
		eventParamData2.unit = unit;
		eventParamData2.skill = skillInfo;
		BattleEventSystem.Inst.DispatchEvent(112, eventParamData2);
		BattleEventTrigger.inst.TriggerEvent(112, null, () =>
		{
			SetPerformProcessParam(unit, performParam, PerformProcessType.Skill, skillInfo);
		});
	}

	public static void SetIssuePerformProcessParam(BaseUnitCtrl unit, List<MapGridItemCtrl> gridTargets, SkillInfo skillInfo, SkillDynamicParam dynamicParam = null)
	{
		if (MapCtrl.inst.hasFOW && !BattleFogOfWarLogic.inst.IsUnitVisible(unit.model))
		{
			SetIdlePerformProcessParam(unit);
			return;
		}
		if (gridTargets != null && gridTargets.Count > 0)
		{
			unit.view.FaceToTarget(gridTargets.get_Item(0).gridPos);
		}
		PerformData data = ReadyGridIssueComponent.PrepareIssue(unit, gridTargets, skillInfo.ID, dynamicParam);
		SetPerformProcessParam(unit, data, PerformProcessType.Skill, skillInfo);
	}

	public static void SetMoveAndSkillPerformProcessParam(BaseUnitCtrl unit, GridVector moveTarget, List<MapGridItemCtrl> gridTargets, SkillInfo skill, SkillDynamicParam dynamicParam = null)
	{
		if (MapCtrl.inst.hasFOW && !BattleFogOfWarLogic.inst.IsUnitVisible(unit.model) && moveTarget != unit.model.pos)
		{
			SetMoveToCertainGridParam(unit, moveTarget);
			return;
		}
		unit.view.FaceToTarget(moveTarget);
		PerformData performData = ReadyEnemyMoveComponent.PrepareMove(unit, moveTarget, setActed: false);
		unit.model.UpdateOriginPosition();
		unit.model.UpdateOriginFaceTo();
		if (performData.PreviewUnits.get_Item(unit.model.dynamicId).ArmorAndHp > 0)
		{
			if (gridTargets != null && gridTargets.Count > 0)
			{
				unit.view.FaceToTarget(gridTargets.get_Item(0).gridPos);
			}
			ReadyGridIssueComponent.PrepareIssue(performData, unit, gridTargets, skill.ID, dynamicParam);
			SetPerformProcessParam(unit, performData, PerformProcessType.Skill, skill);
		}
	}

	public static void SetAppendSkillPerformProcessParam(BaseUnitCtrl unit, List<BaseUnitCtrl> targets, SkillInfo skillInfo, SkillDynamicParam dynamicParam = null)
	{
		SetIssuePerformProcessParam(unit, targets, skillInfo, dynamicParam);
	}

	public static void SetAIToActedAndOptinEnd(BaseUnitCtrl unit)
	{
		PerformData performData = ReadyEnemyMoveComponent.PrepareMove(unit, unit.model.pos, setActed: true);
		if (performData == null || performData.GetPerformList().Count == 0)
		{
			SetIdlePerformProcessParam(unit);
		}
		else
		{
			SetPerformProcessParam(unit, performData, PerformProcessType.Idle);
		}
	}

	public static void SetIdlePerformProcessParam(BaseUnitCtrl unit)
	{
		PerformProcessEndParam performProcessEndParam = new PerformProcessEndParam();
		performProcessEndParam.Unit = unit;
		performProcessEndParam.ProcessType = PerformProcessType.Idle;
		GameCtrl.inst.AddStateToQueue(BattleStateType.ProcessEndState, performProcessEndParam);
		GameCtrl.inst.AddStateToQueue(BattleStateType.EndCheckState, null);
		GameCtrl.inst.AddStateToQueue(BattleStateType.SelectUnitState, null);
		SetAIToActionState(unit);
		GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.OptionEnd, null);
	}

	public static void SetPerformProcessParam(BaseUnitCtrl unit, PerformData data, PerformProcessType processType, SkillInfo skillInfo = null)
	{
		BeforeProcessEndParam eventParamData = BattleDataPool.Inst.GetEventParamData<BeforeProcessEndParam>();
		eventParamData.actor = unit;
		eventParamData.PerformData = data;
		BattleEventSystem.Inst.DispatchEvent(97, eventParamData);
		GameCtrl.inst.ClearStateQueue();
		GameCtrl.inst.AddStateToQueue(BattleStateType.PerformState, data);
		bool flag = data.ExtraAction != BattleStateType.NoneState && data.PreviewUnits.get_Item(unit.model.dynamicId).ArmorAndHp > 0 && !unit.model.IsDead;
		PerformProcessEndParam performProcessEndParam = new PerformProcessEndParam();
		performProcessEndParam.Unit = unit;
		performProcessEndParam.PerformData = data;
		performProcessEndParam.ProcessType = processType;
		performProcessEndParam.SkillId = skillInfo?.ID ?? (-1);
		performProcessEndParam.hasExtraAction = flag;
		performProcessEndParam.setNotActed = data.setNotActed;
		GameCtrl.inst.AddStateToQueue(BattleStateType.ProcessEndState, performProcessEndParam);
		GameCtrl.inst.AddStateToQueue(BattleStateType.EndCheckState, null);
		if (flag)
		{
			GameCtrl.inst.AddStateToQueue(data.ExtraAction, data.ExtraActionParam);
		}
		else if (MapCtrl.inst.mapData.battleMode == BattleMode.AdvancedWars)
		{
			GameCtrl.inst.AddStateToQueue(BattleStateType.AdvancedWarsSelectUnitState, null);
		}
		else
		{
			GameCtrl.inst.AddStateToQueue(BattleStateType.SelectUnitState, null);
		}
		SetAIToActionState(unit);
		GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.OptionEnd, null);
	}

	public static void CommandSetPerformProcessParam(BaseUnitCtrl unit, PerformData data, PerformProcessType processType, SkillInfo skillInfo = null)
	{
		GameCtrl.inst.ClearStateQueue();
		GameCtrl.inst.AddStateToQueue(BattleStateType.PerformState, data);
		PerformProcessEndParam performProcessEndParam = new PerformProcessEndParam();
		performProcessEndParam.Unit = unit;
		performProcessEndParam.PerformData = data;
		performProcessEndParam.ProcessType = processType;
		performProcessEndParam.SkillId = skillInfo?.ID ?? (-1);
		performProcessEndParam.setNotActed = data.setNotActed;
		GameCtrl.inst.AddStateToQueue(BattleStateType.CommandEndState, performProcessEndParam);
		GameCtrl.inst.AddStateToQueue(BattleStateType.EndCheckState, null);
		if (data.ExtraAction == BattleStateType.NoneState || data.PreviewUnits.get_Item(unit.model.dynamicId).ArmorAndHp <= 0 || unit.model.IsDead)
		{
			GameCtrl.inst.AddStateToQueue(BattleStateType.SelectUnitState, null);
		}
		else
		{
			GameCtrl.inst.AddStateToQueue(data.ExtraAction, data.ExtraActionParam);
		}
		SetAIToActionState(unit);
		GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.OptionEnd, null);
	}

	private static void SetAIToActionState(BaseUnitCtrl unit)
	{
		unit.UnitAI.SetNextState(GetSetAIStateParam(AIState.AIActionState));
	}

	public static AIStateParam GetSetAIStateParam(AIState state, object param = null, AIState followingState = AIState.None, object followingParam = null)
	{
		AIStateParam aIStateParam = new AIStateParam();
		aIStateParam.TargetState = state;
		aIStateParam.TargetStateParam = param;
		if (followingState > AIState.None)
		{
			aIStateParam.FollowingState = new AIStateParam();
			aIStateParam.FollowingState.TargetState = followingState;
			aIStateParam.FollowingState.TargetStateParam = followingParam;
		}
		return aIStateParam;
	}
}
