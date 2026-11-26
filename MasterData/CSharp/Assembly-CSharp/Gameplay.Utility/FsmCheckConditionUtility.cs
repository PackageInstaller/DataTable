using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Gameplay.Utility;

public static class FsmCheckConditionUtility
{
	public static bool StateRunningCheckConditions(this Fsm fsm, bool checkAnimCondition)
	{
		foreach (FsmStateData anyState in fsm.fsmConfig.anyStates)
		{
			if (fsm.CheckStateConditions(anyState, fsm.GetCurrentState().config, checkAnimCondition))
			{
				return true;
			}
		}
		if (fsm.CheckStateConditions(fsm.GetCurrentState().config, null, checkAnimCondition))
		{
			return true;
		}
		return false;
	}

	public static bool StateRunningCheckConditionsParallel(this Fsm fsm, bool checkAnimCondition)
	{
		foreach (FsmStateData anyState in fsm.fsmConfig.anyStates)
		{
			if (fsm.CheckStateConditionsParallel(anyState, fsm.GetCurrentState().config, checkAnimCondition))
			{
				return true;
			}
		}
		if (fsm.CheckStateConditionsParallel(fsm.GetCurrentState().config, null, checkAnimCondition))
		{
			return true;
		}
		return false;
	}

	public static bool StateRunningCheckConditionsParallelOp(this Fsm fsm, bool checkAnimCondition, bool immediate = false)
	{
		foreach (IFsmState anyState in fsm.anyStates)
		{
			if (fsm.CheckStateConditionsParallelOp(anyState, fsm.currentState.config, checkAnimCondition, immediate))
			{
				return true;
			}
		}
		if (fsm.CheckStateConditionsParallelOp(fsm.currentState, null, checkAnimCondition, immediate))
		{
			return true;
		}
		return false;
	}

	private static bool IsIgnoreTransition(long transitionId, List<long> ignoreTransitionIdList)
	{
		foreach (long ignoreTransitionId in ignoreTransitionIdList)
		{
			if (transitionId == ignoreTransitionId)
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckStateLagTime(Fsm fsm, FsmTransitionData conditionConfig)
	{
		return fsm.currentState.time * 1000f >= (float)conditionConfig.lagTime;
	}

	public static bool CheckStateCondition(Fsm fsm, FsmTransitionData conditionConfig)
	{
		bool flag = true;
		for (int i = 0; i < conditionConfig.condition.Count; i++)
		{
			if (!flag)
			{
				break;
			}
			FsmConditionData fsmConditionData = conditionConfig.condition.get_Item(i);
			switch (fsm.GetParameterType(fsmConditionData.index))
			{
			case EAnimatorControllerParameterType.Bool:
				flag &= fsm.CheckBoolCondition(fsmConditionData);
				break;
			case EAnimatorControllerParameterType.Float:
				flag &= fsm.CheckFloatCondition(fsmConditionData);
				break;
			case EAnimatorControllerParameterType.Int:
				flag &= fsm.CheckIntCondition(fsmConditionData);
				break;
			case EAnimatorControllerParameterType.Trigger:
				flag &= fsm.CheckTriggerCondition(fsmConditionData);
				break;
			}
		}
		return flag;
	}

	public static bool CheckStateAnimCondition(Fsm fsm, FsmTransitionData transitionData)
	{
		bool flag = true;
		for (int i = 0; i < transitionData.animCondition.Count; i++)
		{
			if (!flag)
			{
				break;
			}
			FsmAnimConditionData fsmAnimConditionData = transitionData.animCondition.get_Item(i);
			flag &= fsmAnimConditionData.name == fsm.globalData.currentAnimStateName && fsm.globalData.currentStateNotifyType == fsmAnimConditionData.stateNotifyType;
		}
		return flag;
	}

	public static bool CheckStateConditions(this Fsm fsm, FsmBaseStateData fsmStateData, FsmBaseStateData ignoreFsmStateData, bool checkAnimCondition)
	{
		for (int i = 0; i < fsmStateData.transitionIds.Count; i++)
		{
			long num = fsmStateData.transitionIds.get_Item(i);
			FsmTransitionData fsmTransitionData = fsm.transitions.get_Item(num);
			if ((ignoreFsmStateData != null && IsIgnoreTransition(num, ignoreFsmStateData.transitionIds)) || (checkAnimCondition && fsmTransitionData.ignoreAnimationEventCheck))
			{
				continue;
			}
			bool flag = CheckStateCondition(fsm, fsmTransitionData);
			if (checkAnimCondition)
			{
				flag &= CheckStateAnimCondition(fsm, fsmTransitionData);
			}
			else if (fsmTransitionData.animCondition.Count > 0)
			{
				flag = false;
			}
			if (!flag)
			{
				continue;
			}
			IFsmState state = fsm.GetState<IFsmState>(fsmTransitionData.toStateId);
			if (state.stateDataType == StateDataType.StateMachine)
			{
				FsmStateMachineData fsmStateMachineData = state.config as FsmStateMachineData;
				IFsmState state2 = fsm.GetState<IFsmState>(fsmStateMachineData.entryStateId);
				flag &= fsm.CheckStateConditions(state2.config, null, checkAnimCondition);
				if (flag)
				{
					return true;
				}
			}
			if (state.stateDataType == StateDataType.NewExitState)
			{
				FsmStateData fsmStateData2 = state.config as FsmStateData;
				IFsmState state3 = fsm.GetState<IFsmState>(fsmStateData2.parentId);
				flag &= fsm.CheckStateConditions(state3.config, null, checkAnimCondition);
				if (flag)
				{
					return true;
				}
			}
			if (!flag || !fsm.ChangeState(fsmTransitionData.toStateId))
			{
				continue;
			}
			for (int j = 0; j < fsmTransitionData.condition.Count; j++)
			{
				FsmConditionData fsmConditionData = fsmTransitionData.condition.get_Item(j);
				if (fsm.GetParameterType(fsmConditionData.index) == EAnimatorControllerParameterType.Trigger)
				{
					fsm.globalData.UnsetTrigger(fsmConditionData.index);
				}
			}
			return true;
		}
		return false;
	}

	public static bool CheckStateConditionsParallel(this Fsm fsm, FsmBaseStateData fsmStateData, FsmBaseStateData ignoreFsmStateData, bool checkAnimCondition)
	{
		for (int i = 0; i < fsmStateData.transitionIds.Count; i++)
		{
			long num = fsmStateData.transitionIds.get_Item(i);
			FsmTransitionData fsmTransitionData = fsm.transitions.get_Item(num);
			if ((ignoreFsmStateData != null && IsIgnoreTransition(num, ignoreFsmStateData.transitionIds)) || (checkAnimCondition && fsmTransitionData.ignoreAnimationEventCheck))
			{
				continue;
			}
			bool flag = CheckStateCondition(fsm, fsmTransitionData);
			if (checkAnimCondition)
			{
				flag &= CheckStateAnimCondition(fsm, fsmTransitionData);
			}
			else if (fsmTransitionData.animCondition.Count > 0)
			{
				flag = false;
			}
			if (!flag)
			{
				continue;
			}
			IFsmState state = fsm.GetState<IFsmState>(fsmTransitionData.toStateId);
			if (state.stateDataType == StateDataType.StateMachine)
			{
				FsmStateMachineData fsmStateMachineData = state.config as FsmStateMachineData;
				IFsmState state2 = fsm.GetState<IFsmState>(fsmStateMachineData.entryStateId);
				flag &= fsm.CheckStateConditionsParallel(state2.config, null, checkAnimCondition);
				if (flag)
				{
					return true;
				}
			}
			if (state.stateDataType == StateDataType.NewExitState)
			{
				FsmStateData fsmStateData2 = state.config as FsmStateData;
				IFsmState state3 = fsm.GetState<IFsmState>(fsmStateData2.parentId);
				flag &= fsm.CheckStateConditionsParallel(state3.config, null, checkAnimCondition);
				if (flag)
				{
					return true;
				}
			}
			if (!flag || !fsm.ChangeStateParallel(fsmTransitionData.toStateId))
			{
				continue;
			}
			for (int j = 0; j < fsmTransitionData.condition.Count; j++)
			{
				FsmConditionData fsmConditionData = fsmTransitionData.condition.get_Item(j);
				if (fsm.GetParameterType(fsmConditionData.index) == EAnimatorControllerParameterType.Trigger)
				{
					fsm.globalData.UnsetTrigger(fsmConditionData.index);
				}
			}
			return true;
		}
		return false;
	}

	public static bool CheckStateConditionsParallelOp(this Fsm fsm, IFsmState fsmStateData, FsmBaseStateData ignoreFsmStateData, bool checkAnimCondition, bool immediate = false)
	{
		if (fsmStateData.runtimeData == null)
		{
			return false;
		}
		return fsmStateData.runtimeData.CheckStateConditionsParallelOp(ignoreFsmStateData, checkAnimCondition, immediate);
	}

	public static bool CheckBoolCondition(this Fsm fsm, FsmConditionData condition)
	{
		bool flag = fsm.GetBool(condition.index);
		switch (condition.mode)
		{
		case AnimConditionMode.If:
			if (!flag)
			{
				return false;
			}
			break;
		case AnimConditionMode.IfNot:
			if (flag)
			{
				return false;
			}
			break;
		}
		return true;
	}

	public static bool CheckTriggerCondition(this Fsm fsm, FsmConditionData condition)
	{
		bool trigger = fsm.GetTrigger(condition.index);
		switch (condition.mode)
		{
		case AnimConditionMode.If:
			if (!trigger)
			{
				return false;
			}
			break;
		case AnimConditionMode.IfNot:
			if (trigger)
			{
				return false;
			}
			break;
		}
		return true;
	}

	public static bool CheckFloatCondition(this Fsm fsm, FsmConditionData condition)
	{
		MyFloat myFloat = fsm.GetFloat(condition.index);
		switch (condition.mode)
		{
		case AnimConditionMode.Greater:
			if (myFloat < condition.threshold)
			{
				return false;
			}
			break;
		case AnimConditionMode.Less:
			if (myFloat > condition.threshold)
			{
				return false;
			}
			break;
		}
		return true;
	}

	public static bool CheckIntCondition(this Fsm fsm, FsmConditionData condition)
	{
		int integer = fsm.GetInteger(condition.index);
		switch (condition.mode)
		{
		case AnimConditionMode.Greater:
			if (integer < (int)condition.threshold)
			{
				return false;
			}
			break;
		case AnimConditionMode.Less:
			if (integer > (int)condition.threshold)
			{
				return false;
			}
			break;
		case AnimConditionMode.Equals:
			if (integer != (int)condition.threshold)
			{
				return false;
			}
			break;
		case AnimConditionMode.NotEqual:
			if (integer == (int)condition.threshold)
			{
				return false;
			}
			break;
		}
		return true;
	}

	public static void InitGlobalParameters(this Fsm fsm)
	{
		int num = 0;
		for (int i = 0; i < fsm.fsmConfig.globalParameters.Count; i++)
		{
			GlobalParameter globalParameter = fsm.fsmConfig.globalParameters.get_Item(i);
			fsm.globalData.parameterIndexDic.Add(globalParameter.name, num);
			fsm.globalData.paramterTypeIndexDic.Add(num, globalParameter.type);
			switch (globalParameter.type)
			{
			case EAnimatorControllerParameterType.Bool:
				fsm.globalData.boolParameters.Add(globalParameter.name.GetHashCode(), globalParameter.defaultBool);
				fsm.globalData.boolParas[num] = globalParameter.defaultBool;
				fsm.globalData.animatorGlobalType.Add(globalParameter.name.GetHashCode(), EAnimatorControllerParameterType.Bool);
				fsm.globalData.animatorGlobalTypeParas[num] = EAnimatorControllerParameterType.Bool;
				break;
			case EAnimatorControllerParameterType.Float:
				fsm.globalData.floatParameters.Add(globalParameter.name.GetHashCode(), globalParameter.defaultFloat.ToFloat());
				fsm.globalData.floatParas[num] = globalParameter.defaultFloat.ToFloat();
				fsm.globalData.animatorGlobalType.Add(globalParameter.name.GetHashCode(), EAnimatorControllerParameterType.Float);
				fsm.globalData.animatorGlobalTypeParas[num] = EAnimatorControllerParameterType.Float;
				break;
			case EAnimatorControllerParameterType.Int:
				fsm.globalData.intParameters.Add(globalParameter.name.GetHashCode(), globalParameter.defaultInt);
				fsm.globalData.intParas[num] = globalParameter.defaultInt;
				fsm.globalData.animatorGlobalType.Add(globalParameter.name.GetHashCode(), EAnimatorControllerParameterType.Int);
				fsm.globalData.animatorGlobalTypeParas[num] = EAnimatorControllerParameterType.Int;
				break;
			case EAnimatorControllerParameterType.Trigger:
				if (globalParameter.defaultBool)
				{
					fsm.globalData.triggerParameters.Add(globalParameter.name.GetHashCode());
				}
				fsm.globalData.triggerParas[num] = globalParameter.defaultBool;
				fsm.globalData.animatorGlobalType.Add(globalParameter.name.GetHashCode(), EAnimatorControllerParameterType.Trigger);
				fsm.globalData.animatorGlobalTypeParas[num] = EAnimatorControllerParameterType.Trigger;
				break;
			case EAnimatorControllerParameterType.Custom:
				fsm.globalData.floatParameters.Add(globalParameter.name.GetHashCode(), globalParameter.defaultFloat.ToFloat());
				fsm.globalData.floatParas[num] = globalParameter.defaultFloat.ToFloat();
				fsm.globalData.stringParameters.Add(globalParameter.name.GetHashCode(), globalParameter.defaultString);
				fsm.globalData.stringParas[num] = globalParameter.defaultString;
				fsm.globalData.animatorGlobalType.Add(globalParameter.name.GetHashCode(), EAnimatorControllerParameterType.Custom);
				fsm.globalData.animatorGlobalTypeParas[num] = EAnimatorControllerParameterType.Custom;
				break;
			}
			num++;
		}
		fsm.globalData.Hit = fsm.GetIndex("Hit");
		fsm.globalData.HeavyHit = fsm.GetIndex("HeavyHit");
		fsm.globalData.KnockUp = fsm.GetIndex("KnockUp");
		fsm.globalData.Run = fsm.GetIndex("Run");
		fsm.globalData.Engage = fsm.GetIndex("Engage");
		fsm.globalData.LandOnType = fsm.GetIndex("LandOnType");
		fsm.globalData.SocialActionId = fsm.GetIndex("SocialActionId");
		fsm.globalData.TakeOff = fsm.GetIndex("TakeOff");
		fsm.globalData.LandOn = fsm.GetIndex("LandOn");
		fsm.globalData.Social = fsm.GetIndex("Social");
		fsm.globalData.CurrentMoveType = fsm.GetIndex("CurrentMoveType");
		fsm.globalData.CanWaterSurface = fsm.GetIndex("CanWaterSurface");
		fsm.globalData.CanGround = fsm.GetIndex("CanGround");
		fsm.globalData.CanAir = fsm.GetIndex("CanAir");
		fsm.globalData.LagTime = fsm.GetIndex("LagTime");
		fsm.globalData.SkillLagTime = fsm.GetIndex("SkillLagTime");
		fsm.globalData.FlyVerticalDir = fsm.GetIndex("FlyVerticalDir");
		fsm.globalData.ObstacleCrossing = fsm.GetIndex("ObstacleCrossing");
		fsm.globalData.Breaking = fsm.GetIndex("Breaking");
		fsm.globalData.Idle = fsm.GetIndex("Idle");
		fsm.globalData.WeakBreak = fsm.GetIndex("WeakBreak");
		fsm.globalData.Swim = fsm.GetIndex("Swim");
		fsm.globalData.SwimTrigger = fsm.GetIndex("SwimTrigger");
		fsm.globalData.HookFly = fsm.GetIndex("HookFly");
		fsm.globalData.Glide = fsm.GetIndex("Glide");
		fsm.globalData.Perform = fsm.GetIndex("Perform");
		fsm.globalData.SpecialIdle = fsm.GetIndex("SpecialIdle");
		fsm.globalData.FastRun = fsm.GetIndex("FastRun");
		fsm.globalData.OverHurt = fsm.GetIndex("OverHurt");
		fsm.globalData.Dead = fsm.GetIndex("Dead");
		fsm.globalData.Rescue = fsm.GetIndex("Rescue");
		fsm.globalData.MoveDirection = fsm.GetIndex("MoveDirection");
		fsm.globalData.isDead = fsm.GetIndex("isDead");
		fsm.globalData.OnGround = fsm.GetIndex("OnGround");
		fsm.globalData.CanMove = fsm.GetIndex("CanMove");
		fsm.globalData.IsEvadeBack = fsm.GetIndex("IsEvadeBack");
		fsm.globalData.PartyWindArea = fsm.GetIndex("PartyWindArea");
		fsm.globalData.Caress = fsm.GetIndex("Caress");
		fsm.globalData.Stand = fsm.GetIndex("Stand");
		fsm.globalData.Turn = fsm.GetIndex("Turn");
		fsm.globalData.InBattle = fsm.GetIndex("InBattle");
		fsm.globalData.IsKiboCatchAim = fsm.GetIndex("IsKiboCatchAim");
		fsm.globalData.CutStone = fsm.GetIndex("CutStone");
		fsm.globalData.Flying = fsm.GetIndex("Flying");
		fsm.globalData.Dismount = fsm.GetIndex("Dismount");
		fsm.globalData.OnJointStrikeSkill = fsm.GetIndex("OnJointStrikeSkill");
		fsm.globalData.MoveToPoint = fsm.GetIndex("MoveToPoint");
		fsm.globalData.LastUpVelocity = fsm.GetIndex("LastUpVelocity");
		fsm.globalData.Ghost = fsm.GetIndex("Ghost");
		fsm.globalData.Entry = fsm.GetIndex("Entry");
		fsm.globalData.HoldEgg = fsm.GetIndex("HoldEgg");
		fsm.globalData.EggTakeUpStart = fsm.GetIndex("EggTakeUpStart");
		fsm.globalData.CheckWater = fsm.GetIndex("CheckWater");
		fsm.globalData.CheckGround = fsm.GetIndex("CheckGround");
		fsm.globalData.Jump = fsm.GetIndex("Jump");
		fsm.globalData.DoubleJump = fsm.GetIndex("DoubleJump");
		fsm.globalData.Evade = fsm.GetIndex("Evade");
		fsm.globalData.FlySprint = fsm.GetIndex("FlySprint");
		fsm.globalData.Sprint = fsm.GetIndex("Sprint");
		fsm.globalData.Skill = fsm.GetIndex("Skill");
		fsm.globalData.FlightTravelEvade = fsm.GetIndex("FlightTravelEvade");
		fsm.globalData.FlightTravelRush = fsm.GetIndex("FlightTravelRush");
		fsm.globalData.PartyHit = fsm.GetIndex("PartyHit");
	}

	public static void UpdateSwimParameter(this Entity entity, Vector3 targetPos)
	{
		if (!(entity is AliveEntity { state: not null } aliveEntity) || aliveEntity.data.animator == null || !aliveEntity.data.controlProperty.show)
		{
			return;
		}
		bool flag = MountUtil.IsMoveTypeInAir(aliveEntity.data.controlProperty.currentMoveType);
		if (!aliveEntity.data.characterControlProperty.IsInWater() | flag)
		{
			if (aliveEntity.data.characterControlProperty.swim)
			{
				aliveEntity.state.SetBool(aliveEntity.state.globalData.Swim, v: false);
				aliveEntity.data.animator.SetBool(AnimParamHash.Swim, value: false);
				aliveEntity.data.characterControlProperty.swim = false;
			}
		}
		else if (aliveEntity.data.entityType == EEntityType.Mount || aliveEntity.data.entityType == EEntityType.Pet || aliveEntity.data.entityType == EEntityType.Monster)
		{
			KiBoSwimCheck(aliveEntity, targetPos);
		}
		else
		{
			CharacterSwimCheck(aliveEntity, targetPos);
		}
	}

	private static void CharacterSwimCheck(AliveEntity aliveEntity, Vector3 targetPos)
	{
		if (aliveEntity.data.characterControlProperty.PreCheckSwimming() && aliveEntity.data.characterControlProperty.CanSwimming(targetPos) && !aliveEntity.state.IsSwimming())
		{
			aliveEntity.state.SetBool(aliveEntity.state.globalData.Swim, v: true);
			aliveEntity.data.animator.SetBool(AnimParamHash.Swim, value: true);
			aliveEntity.data.characterControlProperty.swim = true;
			aliveEntity.state.SetTrigger(aliveEntity.state.globalData.SwimTrigger);
		}
		if (aliveEntity.state != null && aliveEntity.state.IsSwimming() && aliveEntity.data.characterControlProperty.waterDepth <= aliveEntity.data.characterControlProperty.leaveSwimmingDepthRatio * aliveEntity.characterMovement.height)
		{
			aliveEntity.state.SetBool(aliveEntity.state.globalData.Swim, v: false);
			aliveEntity.data.animator.SetBool(AnimParamHash.Swim, value: false);
			aliveEntity.data.characterControlProperty.swim = false;
		}
	}

	private static void KiBoSwimCheck(AliveEntity aliveEntity, Vector3 targetPos)
	{
		if (!aliveEntity.data.controlProperty.CanWaterSurface)
		{
			if (aliveEntity.data.characterControlProperty.swim)
			{
				aliveEntity.state.SetBool(aliveEntity.state.globalData.Swim, v: false);
				aliveEntity.data.animator.SetBool(AnimParamHash.Swim, value: false);
				aliveEntity.data.characterControlProperty.swim = false;
			}
			return;
		}
		if (aliveEntity.data.characterControlProperty.PreCheckSwimming() && (aliveEntity.data.characterControlProperty.CanSwimming(targetPos) || !aliveEntity.data.controlProperty.CanGround))
		{
			aliveEntity.state.SetBool(aliveEntity.state.globalData.Swim, v: true);
			aliveEntity.data.animator.SetBool(AnimParamHash.Swim, value: true);
			aliveEntity.data.characterControlProperty.swim = true;
		}
		if (aliveEntity.data.characterControlProperty.swim && aliveEntity.state != null && aliveEntity.data.characterControlProperty.waterDepth <= aliveEntity.data.characterControlProperty.leaveSwimmingDepthRatio * aliveEntity.characterMovement.height)
		{
			aliveEntity.state.SetBool(aliveEntity.state.globalData.Swim, v: false);
			aliveEntity.data.animator.SetBool(AnimParamHash.Swim, value: false);
			aliveEntity.data.characterControlProperty.swim = false;
		}
	}

	public static void ResetAllTrigger(this Fsm fsm)
	{
		fsm.globalData.ResetAllTrigger();
	}
}
