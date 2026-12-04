using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public static class AICombatUtility
{
	public static void MarkCurrentRoleTarget(World world, ESelectRoleDirtyType eSelectRoleDirtyType, uint roleEntityId)
	{
		if (MarkCurrentRoleTargetDirtyImpl(world, roleEntityId, out AICombatComponent combatComponent))
		{
			combatComponent.CurrentRoleTargetDirty = true;
			if (combatComponent.SelectRoleDirtyType != eSelectRoleDirtyType)
			{
				combatComponent.SelectRoleDirtyType = eSelectRoleDirtyType;
			}
		}
	}

	private static bool MarkCurrentRoleTargetDirtyImpl(World world, uint roleEntityId, out AICombatComponent combatComponent)
	{
		combatComponent = null;
		Entity entity = world.GetEntity(roleEntityId);
		if (entity == null)
		{
			return false;
		}
		combatComponent = entity.GetComponent<AICombatComponent>();
		if (combatComponent == null)
		{
			return false;
		}
		return true;
	}

	public static bool IsCombatState(World world, uint EntityId)
	{
		Entity entity = world.GetEntity(EntityId);
		if (entity == null)
		{
			return false;
		}
		AIReplicationStateComponent component = entity.GetComponent<AIReplicationStateComponent>();
		if (component == null)
		{
			return false;
		}
		return component.CurrentCombatState == AICombatSate.Combat;
	}

	public static bool CanReceiveNoiseEvent(World world, uint EntityId, AIStimulus hearStimuli)
	{
		Entity entity = world.GetEntity(EntityId);
		if (entity == null)
		{
			return false;
		}
		AIReplicationStateComponent component = entity.GetComponent<AIReplicationStateComponent>();
		if (component == null)
		{
			return false;
		}
		if (component.CurrentCombatState == AICombatSate.Combat)
		{
			return (hearStimuli.Flags & 1) == 0;
		}
		return true;
	}

	public static void ForceEnterCombat(World world, AICombatComponent combatComponent, AIReplicationStateComponent replicationComponent)
	{
		if (combatComponent != null && replicationComponent.CurrentCombatState != AICombatSate.Combat)
		{
			SetCombatState(world, combatComponent, replicationComponent, AICombatSate.Combat);
			SetGaugeValue(combatComponent, replicationComponent, combatComponent.CombatGauge + combatComponent.EnterCombatIncreaseGauge);
		}
	}

	public static void ForceEnterReady(World world, AICombatComponent combatComponent, AIReplicationStateComponent replicationComponent)
	{
		if (combatComponent != null && replicationComponent != null && replicationComponent.CurrentCombatState != AICombatSate.Ready)
		{
			SetCombatState(world, combatComponent, replicationComponent, AICombatSate.Ready, forceSet: true);
			SetGaugeValue(combatComponent, replicationComponent, combatComponent.ReadyGauge);
		}
	}

	public static void ForceEnterIdle(World world, AICombatComponent combatComponent, AIReplicationStateComponent replicationComponent)
	{
		if (combatComponent != null && replicationComponent.CurrentCombatState != AICombatSate.Idle)
		{
			if (combatComponent.ShouldInvestigationWhenIdle)
			{
				SetCombatState(world, combatComponent, replicationComponent, AICombatSate.Investigation, forceSet: true);
			}
			else
			{
				SetCombatState(world, combatComponent, replicationComponent, AICombatSate.Idle, forceSet: true);
			}
			SetGaugeValue(combatComponent, replicationComponent, combatComponent.MinGauge);
		}
	}

	public static void SetCombatState(World world, AICombatComponent combatComponent, AIReplicationStateComponent replicationComponent, AICombatSate newState, bool forceSet = false)
	{
		combatComponent.PreCombatState = (forceSet ? newState : replicationComponent.CurrentCombatState);
		if (replicationComponent.CurrentCombatState != newState)
		{
			combatComponent.OnCombatStateChange?.Invoke(replicationComponent.CurrentCombatState, newState);
		}
		replicationComponent.CurrentCombatState = newState;
		if (combatComponent.PreCombatState == AICombatSate.Combat && replicationComponent.CurrentCombatState != AICombatSate.Combat)
		{
			combatComponent.OnExitCombat?.Invoke(combatComponent.PreCombatState, replicationComponent.CurrentCombatState);
		}
		if (combatComponent.PreCombatState != AICombatSate.Combat && replicationComponent.CurrentCombatState == AICombatSate.Combat)
		{
			combatComponent.OnEnterCombat?.Invoke(combatComponent.PreCombatState, replicationComponent.CurrentCombatState);
			SetGaugeValue(combatComponent, replicationComponent, replicationComponent.CurrentGauge + combatComponent.EnterCombatIncreaseGauge);
		}
		if (combatComponent.PreCombatState != AICombatSate.Guard && replicationComponent.CurrentCombatState == AICombatSate.Guard)
		{
			combatComponent.OnEnterCombatGuard?.Invoke(combatComponent.PreCombatState, replicationComponent.CurrentCombatState);
		}
		if (replicationComponent.CurrentCombatState == AICombatSate.Combat)
		{
			combatComponent.UpdateCombat?.Invoke();
		}
		else if (replicationComponent.CurrentCombatState == AICombatSate.Guard)
		{
			combatComponent.UpdateCombatGuard?.Invoke();
		}
		else if (replicationComponent.CurrentCombatState == AICombatSate.Ready)
		{
			combatComponent.UpdateReady?.Invoke();
		}
		else if (replicationComponent.CurrentCombatState == AICombatSate.Idle)
		{
			combatComponent.UpdateIdle?.Invoke();
		}
		else if (replicationComponent.CurrentCombatState == AICombatSate.Investigation)
		{
			combatComponent.UpdateIdle?.Invoke();
		}
	}

	public static void SetGaugeValue(AICombatComponent combatComponent, AIReplicationStateComponent replicationComponent, float newValue, bool distanceLimit = true)
	{
		replicationComponent.CurrentGauge = math.clamp(newValue, combatComponent.MinGauge, combatComponent.MaxGauge);
	}

	public static bool IsSpecialState(Entity requestEntity, EAISpecialState state, EAISpecialStateMatchType matchType = EAISpecialStateMatchType.All)
	{
		if (requestEntity == null)
		{
			return false;
		}
		AIReplicationStateComponent component = requestEntity.GetComponent<AIReplicationStateComponent>();
		if (component == null)
		{
			return false;
		}
		return matchType switch
		{
			EAISpecialStateMatchType.All => (component.SpecialState | state) == component.SpecialState, 
			EAISpecialStateMatchType.Any => (component.SpecialState & state) != 0, 
			_ => false, 
		};
	}

	public static bool EnterSpecialState(World world, Entity requestEntity, uint sender, uint receiver, AISpecialStateChecker? exitChecker = null, params object[] args)
	{
		if (requestEntity == null)
		{
			return false;
		}
		AISpecialStateComponent component = requestEntity.GetComponent<AISpecialStateComponent>();
		if (IsSpecialState(requestEntity, (EAISpecialState)args[0], EAISpecialStateMatchType.Any))
		{
			return false;
		}
		EnterAIStateCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<EnterAIStateCommandArgs>();
		oneObject.Init((int)args[0]);
		PassiveSkillUtils.DoCommand(world, sender, receiver, CommandID.EEnterAIState, oneObject);
		if (exitChecker != null)
		{
			component.Checkers.Add(new FAISpecialStateExitWrapper
			{
				Checker = exitChecker,
				Receiver = receiver,
				Sender = sender,
				RequestEntityId = requestEntity.ID,
				Args = args
			});
		}
		return true;
	}

	public static bool ExitSpecialState(World world, Entity requestEntity, uint sender, uint receiver, params object[] args)
	{
		if (requestEntity == null)
		{
			return false;
		}
		requestEntity.GetComponent<AISpecialStateComponent>();
		if (!IsSpecialState(requestEntity, (EAISpecialState)args[0], EAISpecialStateMatchType.Any))
		{
			return false;
		}
		OutAIStateCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<OutAIStateCommandArgs>();
		oneObject.Init((int)args[0]);
		PassiveSkillUtils.DoCommand(world, sender, receiver, CommandID.EOutAIState, oneObject);
		return true;
	}
}
