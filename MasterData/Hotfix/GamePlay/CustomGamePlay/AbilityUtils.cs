#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;
using cfg;
using cfg.common;

namespace CustomGamePlay;

public static class AbilityUtils
{
	public enum ETriggerAbilityResult
	{
		AbilityInvalid,
		FailedBecauseUsageCount,
		FailedBecauseIsActivating,
		FailedButPreInput,
		FailedBecauseConflict,
		Succeed
	}

	public enum AbilityExecuteType
	{
		Executable,
		ExecutableWithInterruption,
		NotExecutable,
		NotExecutableButAcceptPreInput
	}

	public enum AbilitySPCondition
	{
		None,
		ForbiddenFireEndReload,
		SprintEndReload
	}

	public static void TryTriggerEmotes(World world, Entity entity, int emotesIndex = 0)
	{
		SpecialMoveComponent component = entity.GetComponent<SpecialMoveComponent, Game>();
		if (component != null)
		{
			component.EmotesTriggered = 1;
			component.EmotesIndex = emotesIndex;
		}
	}

	public static ETriggerAbilityResult TryTriggerAbilityBySlotWithParam(World world, Entity entity, EAbilitySlotType abilitySlotType, int intParam = 0)
	{
		if (!entity.IsAutonomousEntity(world))
		{
			return ETriggerAbilityResult.AbilityInvalid;
		}
		if (!(GetAbilitySlotAbility(world, entity.ID, abilitySlotType) is AbilityBase abilityBase))
		{
			return ETriggerAbilityResult.AbilityInvalid;
		}
		if (abilityBase.GetCDModule().GetUsageCount() == 0)
		{
			return ETriggerAbilityResult.FailedBecauseUsageCount;
		}
		if (abilityBase.IsActivating())
		{
			return ETriggerAbilityResult.FailedBecauseIsActivating;
		}
		AbilityExecuteType abilityExecuteType = CheckAbilityExecutable(world, entity, abilityBase);
		if (abilityExecuteType == AbilityExecuteType.NotExecutable)
		{
			return ETriggerAbilityResult.FailedBecauseConflict;
		}
		if (abilitySlotType == EAbilitySlotType.Emotes)
		{
			SpecialMoveComponent component = entity.GetComponent<SpecialMoveComponent, Game>();
			component.EmotesTriggered = 1;
			component.EmotesIndex = intParam;
		}
		if (!TryTriggerAbilitySlot(world, entity.ID, abilitySlotType))
		{
			if (abilityExecuteType == AbilityExecuteType.NotExecutableButAcceptPreInput)
			{
				return ETriggerAbilityResult.FailedButPreInput;
			}
			return ETriggerAbilityResult.FailedBecauseConflict;
		}
		return ETriggerAbilityResult.Succeed;
	}

	public static bool CheckExecutable(World world, uint ownerEntityID, IAbilityCore mAbility, FAbilityActiveReasonParam abilityActiveReasonParam)
	{
		List<IAbilityCore> list = CollectionPool<List<IAbilityCore>, IAbilityCore>.Get();
		AbilityExecuteType abilityExecuteType = CheckAbilityExecutable(world, ownerEntityID, mAbility, list);
		bool result = false;
		AbilityCfg abilityCfg = mAbility.GetAbilityCfg();
		if (abilityCfg == null)
		{
			return false;
		}
		switch (abilityExecuteType)
		{
		case AbilityExecuteType.Executable:
			result = true;
			break;
		case AbilityExecuteType.ExecutableWithInterruption:
		{
			bool isClientAsk = abilityCfg.AbilityType == EAbilityType.VirtualAbility;
			foreach (IAbilityCore item in list)
			{
				item.TryCancelAbility(world, ownerEntityID, isClientAsk);
			}
			list.Clear();
			result = true;
			break;
		}
		case AbilityExecuteType.NotExecutableButAcceptPreInput:
			if (!abilityActiveReasonParam.FromPreInput && world.IsRunningClient())
			{
				Entity entity = world.GetEntity(ownerEntityID);
				PawnUtil.GetPlayerEntityByRoleEntity(world, entity).GetComponent<PlayerInputComponent, Game>().AbilityTriggerInfo = new AbilityTriggerInfo(entity.ID, abilityActiveReasonParam);
			}
			break;
		}
		CollectionPool<List<IAbilityCore>, IAbilityCore>.Release(list);
		return result;
	}

	public static AbilityExecuteType CheckAbilityExecutable(World world, uint targetEntityID, IAbilityCore newAbility, List<IAbilityCore> waitingCancelAbility = null)
	{
		if (world == null)
		{
			return AbilityExecuteType.NotExecutable;
		}
		Entity entity = world.GetEntity(targetEntityID);
		if (entity == null)
		{
			return AbilityExecuteType.NotExecutable;
		}
		return CheckAbilityExecutable(world, entity, newAbility, waitingCancelAbility);
	}

	public static AbilityExecuteType CheckAbilityExecutable(World world, Entity entity, IAbilityCore newAbility, List<IAbilityCore> waitingCancelAbility = null, bool openDebugInfo = false)
	{
		if (entity == null)
		{
			return AbilityExecuteType.NotExecutable;
		}
		AbilityComponent component = entity.GetComponent<AbilityComponent, Game>();
		if (component == null)
		{
			return AbilityExecuteType.NotExecutable;
		}
		List<IAbilityCore> abilityBases = component.AbilityCompData.AbilityBases;
		if (newAbility == null || abilityBases == null)
		{
			return AbilityExecuteType.NotExecutable;
		}
		AbilityExecuteType abilityExecuteType = AbilityExecuteType.Executable;
		bool flag = false;
		foreach (IAbilityCore item in abilityBases)
		{
			if (flag)
			{
				break;
			}
			if (item.AbilityID != newAbility.AbilityID && item.IsActivating())
			{
				abilityExecuteType = CheckAbilityExecutableType(world, newAbility, item, openDebugInfo);
				switch (abilityExecuteType)
				{
				case AbilityExecuteType.ExecutableWithInterruption:
					waitingCancelAbility?.Add(item);
					break;
				case AbilityExecuteType.NotExecutable:
					flag = true;
					break;
				case AbilityExecuteType.NotExecutableButAcceptPreInput:
					flag = true;
					break;
				}
			}
		}
		return abilityExecuteType;
	}

	public static bool SPConditionResult(World world, int index)
	{
		AbilitySettingClientComponent singletonComponent = world.GetSingletonComponent<AbilitySettingClientComponent>();
		return ((AbilitySPCondition)index) switch
		{
			AbilitySPCondition.ForbiddenFireEndReload => singletonComponent.FireEndReload, 
			AbilitySPCondition.SprintEndReload => singletonComponent.SprintEndReload, 
			_ => false, 
		};
	}

	public static void SetAbilitySprintEndReloadSetting(World world, bool value)
	{
		if (world.IsRunningClient())
		{
			world.GetSingletonComponent<AbilitySettingClientComponent>().SprintEndReload = value;
		}
	}

	public static void SetAbilityForbiddenFireEndReloadSetting(World world, bool value)
	{
		if (world.IsRunningClient())
		{
			world.GetSingletonComponent<AbilitySettingClientComponent>().FireEndReload = value;
		}
	}

	public static (AbilityExecuteType, bool) SpConditionCheck(World world, AbilityCfg currentAbilityCfg, AbilityCfg newAbilityCfg, bool openDebugInfo = false)
	{
		if (world.IsRunningClient() && currentAbilityCfg.AbilityRegisterSPCondition != null && newAbilityCfg.AbilityListenSPCondition != 0 && currentAbilityCfg.AbilityRegisterSPCondition.Contains(newAbilityCfg.AbilityListenSPCondition))
		{
			if (SPConditionResult(world, newAbilityCfg.AbilityListenSPCondition))
			{
				if (newAbilityCfg.AbilitySPConditionSuccessLogic != 0)
				{
					return (AbilityExecuteType.ExecutableWithInterruption, false);
				}
				return (AbilityExecuteType.ExecutableWithInterruption, true);
			}
			if (newAbilityCfg.AbilitySPConditionFallback != 0)
			{
				return (AbilityExecuteType.NotExecutable, false);
			}
			return (AbilityExecuteType.NotExecutable, true);
		}
		return (AbilityExecuteType.NotExecutable, false);
	}

	public static AbilityExecuteType CheckAbilityExecutableType(World world, IAbilityCore newAbility, IAbilityCore currentAbility, bool openDebugInfo = false)
	{
		AbilityCfg abilityCfg = currentAbility.GetAbilityCfg();
		if (abilityCfg == null)
		{
			return AbilityExecuteType.Executable;
		}
		AbilityCfg abilityCfg2 = newAbility.GetAbilityCfg();
		if (abilityCfg2 == null)
		{
			return AbilityExecuteType.NotExecutable;
		}
		(AbilityExecuteType, bool) tuple = SpConditionCheck(world, abilityCfg, abilityCfg2, openDebugInfo);
		if (tuple.Item2)
		{
			return tuple.Item1;
		}
		AbilityLayer abilityLayer = abilityCfg.AbilityLayer;
		AbilityLayer abilityLayer2 = abilityCfg2.AbilityLayer;
		if (abilityLayer2 == AbilityLayer.None || abilityLayer == AbilityLayer.None)
		{
			return AbilityExecuteType.Executable;
		}
		if ((abilityLayer2 & abilityLayer) != abilityLayer && (abilityLayer & abilityLayer2) != abilityLayer2)
		{
			return AbilityExecuteType.Executable;
		}
		if (abilityCfg2.AbilityPriority >= abilityCfg.AbilityPriority || currentAbility.CanBeInterrupted())
		{
			return AbilityExecuteType.ExecutableWithInterruption;
		}
		if (currentAbility.CanAcceptPreInput() && newAbility.CanBePreInput())
		{
			return AbilityExecuteType.NotExecutableButAcceptPreInput;
		}
		return AbilityExecuteType.NotExecutable;
	}

	public static void AddAbilityToEntity(World world, uint targetEntityId, uint casterEntityId, int abilityId, int abilityLevel, bool isServerPawnSetup = false)
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			AddAbilityToEntity_Server(world, targetEntityId, casterEntityId, abilityId, abilityLevel, isServerPawnSetup);
		}
		else
		{
			AddAbilityToEntity_Client(world, targetEntityId, casterEntityId, abilityId, abilityLevel);
		}
	}

	public static void AddVirtualAbilityToEntity(World world, uint targetEntityId, uint casterEntityId, int abilityId, int abilityLevel)
	{
		if (world.IsRunningClient())
		{
			RealAddAbilityToEntity(world, targetEntityId, casterEntityId, abilityId, abilityLevel);
		}
	}

	public static void RemoveAbilityFromEntity(World world, uint targetEntityId, uint casterEntityId, int abilityId)
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			RemoveAbilityToEntity_Server(world, targetEntityId, casterEntityId, abilityId);
		}
		else
		{
			RemoveAbilityToEntity_Client(world, targetEntityId, casterEntityId, abilityId);
		}
	}

	public static void EquipAbilityToEntity(World world, uint targetEntityId, EAbilitySlotType abilitySlotType, IAbilityCore abilityBase)
	{
		if (abilityBase == null)
		{
			return;
		}
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return;
		}
		AbilitySlotComponent component = entity.GetComponent<AbilitySlotComponent, Game>();
		if (component != null)
		{
			AbilitySlot abilitySlot = component.RoleAbilitySlots[(int)abilitySlotType];
			if (abilitySlot != null)
			{
				abilitySlot.EquipAbility(abilityBase);
				return;
			}
			AbilitySlot oneObject = CommonObjectPool.Instance().GetOneObject<AbilitySlot>();
			oneObject.Init(world, targetEntityId, abilityBase, abilitySlotType);
			component.RoleAbilitySlots[(int)abilitySlotType] = oneObject;
		}
	}

	public static bool TryTriggerAbilitySlot(World world, uint targetEntityId, EAbilitySlotType abilitySlotType, bool isIgnoreCd = false, bool fromPreInput = false, EAbilityActiveReason reason = EAbilityActiveReason.AbilitySlotActive, EAbilityInputAction inputAction = EAbilityInputAction.OtherInvoke, bool isForce = false)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return false;
		}
		if (world.IsRunningClient() && !world.IsStandalone && (!entity.HasTag(1001) || !entity.IsAutonomousEntity(world)))
		{
			return false;
		}
		AbilitySlotComponent component = entity.GetComponent<AbilitySlotComponent, Game>();
		if (component == null)
		{
			return false;
		}
		AbilitySlot abilitySlot = component.RoleAbilitySlots[(int)abilitySlotType];
		if (abilitySlot == null)
		{
			return false;
		}
		if (!isForce && !abilitySlot.CheckAvailable())
		{
			return false;
		}
		FAbilityActiveReasonParam abilityActiveReasonParam = new FAbilityActiveReasonParam
		{
			AbilityActiveReason = reason,
			AbilitySlotType = abilitySlotType,
			TriggerEntity = targetEntityId,
			IsIgnoreCd = isIgnoreCd,
			InputAction = inputAction,
			FromPreInput = fromPreInput
		};
		return abilitySlot.TryTriggerBindingAbility(abilityActiveReasonParam) == EAbilityTriggerResult.SUCCESS;
	}

	public static IAbilityCore? GetAbilitySlotAbility(World world, uint targetEntityID, EAbilitySlotType abilitySlotType)
	{
		return world.GetEntity(targetEntityID)?.GetComponent<AbilitySlotComponent, Game>()?.RoleAbilitySlots[(int)abilitySlotType]?.BindingAbility;
	}

	public static AbilityInputHandler? GetAbilityInputHandler(World world, uint targetEntityID, EAbilitySlotType abilitySlotType)
	{
		return world.GetEntity(targetEntityID)?.GetComponent<AbilitySlotComponent, Game>()?.RoleAbilitySlots[(int)abilitySlotType]?.InputHandler;
	}

	public static EAbilityPhaseInputType GetAbilityInputTypeBySlot(World world, uint targetEntityID, EAbilitySlotType abilitySlotType)
	{
		return GetAbilitySlotAbility(world, targetEntityID, abilitySlotType)?.GetAbilityInputType() ?? EAbilityPhaseInputType.Default;
	}

	public static void TryCancelAbilityBySlot(World world, uint targetEntityID, uint cancelSourceEntityId, EAbilitySlotType slotType, bool isClientAsk = false)
	{
		GetAbilitySlotAbility(world, targetEntityID, slotType)?.TryCancelAbility(world, cancelSourceEntityId, isClientAsk);
	}

	public static void TryCancelActivatingAbility(World world, uint targetEntityId)
	{
		if (!world.IsRunningDedicatedServer() && !world.IsStandalone)
		{
			return;
		}
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return;
		}
		AbilityComponent component = entity.GetComponent<AbilityComponent>();
		if (component == null)
		{
			return;
		}
		foreach (IAbilityCore abilityBasis in component.AbilityCompData.AbilityBases)
		{
			if (abilityBasis.IsActivating())
			{
				abilityBasis.TryCancelAbility(world, entity.ID);
			}
		}
	}

	public static bool IsActivatingAnyAbility(World world, uint targetEntityId)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return false;
		}
		AbilityComponent component = entity.GetComponent<AbilityComponent>();
		if (component == null)
		{
			return false;
		}
		foreach (IAbilityCore abilityBasis in component.AbilityCompData.AbilityBases)
		{
			if (abilityBasis.IsActivating())
			{
				return true;
			}
		}
		return false;
	}

	public static ILogicTimeLineBase GetAbilityLogicTimelineBaseWithContext(World world, string timelineName, FTimelineContext timelineContext, AbilityPhase parentAbilityPhase)
	{
		if (!world.GetSingletonComponent<EditorTimelineSingletonComponent>().EditorLogicTimelineDataBases.TryGetValue(timelineName, out EditorLogicTimelineDataBase value))
		{
			Log.Error("[Timeline]AbilityTimeline don't have abilityTimeline '" + timelineName + "',Please Check");
			return null;
		}
		ILogicTimeLineBase logicTimeLineBase = value.LogicTimeLineBase;
		if (logicTimeLineBase == null)
		{
			Log.Error("[Timeline]AbilityTimeline prefab is null '" + timelineName + "',Please check Logic");
			return null;
		}
		ILogicTimeLineBase logicTimeLineBase2 = logicTimeLineBase.CopyTimeline();
		logicTimeLineBase2.BindingContext(world, timelineContext, parentAbilityPhase);
		logicTimeLineBase2.RefreshEndFrame();
		return logicTimeLineBase2;
	}

	private static AbilitySlot GetAbilitySlot(World world, uint targetEntityID, EAbilitySlotType slotType)
	{
		Entity entity = world.GetEntity(targetEntityID);
		if (entity == null)
		{
			return null;
		}
		AbilitySlotComponent component = entity.GetComponent<AbilitySlotComponent, Game>();
		if (component == null)
		{
			return null;
		}
		AbilitySlot abilitySlot = component.RoleAbilitySlots[(int)slotType];
		if (abilitySlot == null)
		{
			return null;
		}
		return abilitySlot;
	}

	public static ESkillActionType GetSkillActionByID(World world, int skillActionID, BDSource BDSource = default(BDSource))
	{
		if (world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbSkillActionConfig.DataMap.TryGetValue(skillActionID, out var value))
		{
			return (ESkillActionType)value.ActionType;
		}
		return ESkillActionType.None;
	}

	public static bool CheckVirtualAbilityAvailableBySlot(World world, uint roleEntityID, EAbilitySlotType slotType)
	{
		if (!(GetAbilitySlotAbility(world, roleEntityID, slotType) is VirtualAbilityBase virtualAbilityBase))
		{
			return true;
		}
		AbilitySlot abilitySlot = GetAbilitySlot(world, roleEntityID, slotType);
		if (abilitySlot == null)
		{
			return true;
		}
		if (!abilitySlot.CheckAvailable())
		{
			return false;
		}
		if (!virtualAbilityBase.CheckAvailable())
		{
			return false;
		}
		return true;
	}

	public static void FinishVirtualAbilityBySlot_Client(World world, uint targetEntityId, EAbilitySlotType abilitySlotType)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity != null && world.IsRunningClient() && entity.HasTag(1001) && entity.IsAutonomousEntity(world))
		{
			(GetAbilitySlotAbility(world, targetEntityId, abilitySlotType) as VirtualAbilityBase)?.FinishVirtualAbility();
		}
	}

	public static void RestoreAbilityStatusWhenRoundSwitch(World world, uint entityId)
	{
		if (!world.IsRunningClient() || world.IsStandalone)
		{
			RestoreAbilityBySlot(world, entityId, EAbilitySlotType.BigSkill);
			RestoreAbilityBySlot(world, entityId, EAbilitySlotType.Dash);
		}
	}

	private static void RestoreAbilityBySlot(World world, uint entityId, EAbilitySlotType slotType)
	{
		if (!world.IsRunningClient() || world.IsStandalone)
		{
			AbilitySlot abilitySlot = GetAbilitySlot(world, entityId, slotType);
			if (abilitySlot != null && abilitySlot.BindingAbility is AbilityBase abilityBase)
			{
				abilityBase.TryCancelAbility(world, entityId);
				abilityBase.GetCDModule().RefillUsageCount();
				abilityBase.ProactiveRepAbilityData();
			}
		}
	}

	public static bool TryGetConditionCheckAbilityList(World world, uint entityId, int checkType, List<int> paramList, EGamePlayTagMatchType matchType, ref List<AbilityBase> abilityBaseList)
	{
		Entity entity = world.GetEntity(entityId);
		if (entity == null)
		{
			return false;
		}
		AbilityComponent component = entity.GetComponent<AbilityComponent, Game>();
		if (component == null)
		{
			return false;
		}
		abilityBaseList.Clear();
		switch (checkType)
		{
		case 0:
		{
			for (int j = 0; j < component.AbilityCompData.AbilityBases.Count; j++)
			{
				if (component.AbilityCompData.AbilityBases[j] is AbilityBase abilityBase)
				{
					AbilityCfg abilityCfg = abilityBase.GetAbilityCfg();
					if (abilityCfg != null && paramList.Contains(abilityCfg.AbilityID))
					{
						abilityBaseList.Add(abilityBase);
					}
				}
			}
			break;
		}
		case 1:
		{
			GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
			obj.AddTagListToContainer(world, paramList);
			for (int k = 0; k < component.AbilityCompData.AbilityBases.Count; k++)
			{
				if (component.AbilityCompData.AbilityBases[k] is AbilityBase abilityBase2)
				{
					AbilityCfg abilityCfg2 = abilityBase2.GetAbilityCfg();
					if (abilityCfg2 != null && abilityCfg2.AbilityTag.HasTagByMatchType(world, obj, matchType))
					{
						abilityBaseList.Add(abilityBase2);
					}
				}
			}
			CommonObjectPool.Instance().RecycleToPool(ref obj);
			break;
		}
		case 2:
		{
			for (int i = 0; i < paramList.Count; i++)
			{
				if (GetAbilitySlotAbility(world, entityId, (EAbilitySlotType)paramList[i]) is AbilityBase item)
				{
					abilityBaseList.Add(item);
				}
			}
			break;
		}
		}
		return true;
	}

	public static EAbilityInputAction GetWaitingInputAction(EAbilityPhaseInputType inputType)
	{
		if ((uint)(inputType - 1) > 1u)
		{
			_ = 999;
			return EAbilityInputAction.ReleaseSkill;
		}
		return EAbilityInputAction.ExitPrepare;
	}

	public static void AddAbilityToEntityClientNotify(World world, uint targetEntityId, uint casterEntityId, int abilityId, int abilityLevel)
	{
		AbilityBase args = RealAddAbilityToEntity(world, targetEntityId, casterEntityId, abilityId, abilityLevel) as AbilityBase;
		world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(9107u, targetEntityId, args);
	}

	public static void RemoveAbilityFromEntityClientNotify(World world, uint targetEntityId, uint casterEntityId, int abilityId)
	{
		RealRemoveAbilityFromEntity(world, targetEntityId, casterEntityId, abilityId);
	}

	private static void AddAbilityToEntity_Server(World world, uint targetEntityId, uint casterEntityId, int abilityId, int abilityLevel, bool isServerPawnSetup = false)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return;
		}
		RealAddAbilityToEntity(world, targetEntityId, casterEntityId, abilityId, abilityLevel);
		if (world.IsStandalone)
		{
			return;
		}
		if (!isServerPawnSetup)
		{
			ActorRemoteEvent_SendAbilityInfoNotify oneObject = CommonObjectPool.Instance().GetOneObject<ActorRemoteEvent_SendAbilityInfoNotify>();
			oneObject.AbilityID = abilityId;
			oneObject.AbilityOperation = EAbilityOperation.Add;
			oneObject.targetEntityID = targetEntityId;
			oneObject.CasterEntityID = casterEntityId;
			oneObject.AbilityLevel = abilityLevel;
			Entity entity2 = world.GetEntity(targetEntityId);
			if (entity2 != null)
			{
				entity2.GetComponent<ActorEventComponent>()?.AddActorRemoteEvent(world, world.GetEntity(targetEntityId), oneObject);
			}
		}
		else
		{
			PawnAbilitySetupParam item = new PawnAbilitySetupParam
			{
				CasterEntityID = casterEntityId,
				TargetEntityID = targetEntityId,
				AbilityID = abilityId,
				AbilityLevel = abilityLevel
			};
			entity.GetComponent<PawnSetupParamComponent>()?.SetupAbilityList.Add(item);
		}
	}

	private static void AddAbilityToEntity_Client(World world, uint targetEntityId, uint casterEntityId, int abilityId, int abilityLevel)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SendAbilityInfoReliable>.Index) is SendAbilityInfoReliable sendAbilityInfoReliable)
		{
			sendAbilityInfoReliable.CasterEntityID = casterEntityId;
			sendAbilityInfoReliable.TargetEntityID = targetEntityId;
			sendAbilityInfoReliable.OperationType = EAbilityOperation.Add;
			sendAbilityInfoReliable.AbilityID = abilityId;
			sendAbilityInfoReliable.AbilityLevel = abilityLevel;
			ReliableEventUtil.ClientSendReliableEvent(world, sendAbilityInfoReliable);
		}
	}

	public static void AddAbilityToEntity_ClientEntitySetup(World world, PawnAbilitySetupParam abilitySetupParam)
	{
		AbilityBase args = RealAddAbilityToEntity(world, abilitySetupParam.TargetEntityID, abilitySetupParam.CasterEntityID, abilitySetupParam.AbilityID, abilitySetupParam.AbilityLevel) as AbilityBase;
		world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(9107u, abilitySetupParam.TargetEntityID, args);
	}

	private static IAbilityCore? RealAddAbilityToEntity(World world, uint targetEntityId, uint casterEntityId, int abilityId, int abilityLevel)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return null;
		}
		AbilityComponent component = entity.GetComponent<AbilityComponent, Game>();
		if (component == null)
		{
			return null;
		}
		if (!component.AbilityCompData.AbilityDic.ContainsKey(abilityId))
		{
			AbilityConfig abilityConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAbilityConfig.Get(abilityId, abilityLevel);
			if (abilityConfig == null)
			{
				return null;
			}
			IAbilityCore abilityCore = null;
			abilityCore = ((abilityConfig.AbilityType != 4) ? ((IAbilityCore)CommonObjectPool.Instance().GetOneObject<AbilityBase>()) : ((IAbilityCore)CommonObjectPool.Instance().GetOneObject<VirtualAbilityBase>()));
			abilityCore.Init(world, abilityId, targetEntityId, casterEntityId, abilityLevel);
			component.AddAbility(abilityCore);
			return abilityCore;
		}
		IAbilityCore abilityCore2 = component.AbilityCompData.AbilityDic[abilityId];
		if (abilityCore2 is AbilityBase abilityBase)
		{
			abilityBase.OverLapStack(1);
		}
		return abilityCore2;
	}

	private static void RemoveAbilityToEntity_Server(World world, uint targetEntityId, uint casterEntityId, int abilityId)
	{
		RealRemoveAbilityFromEntity(world, targetEntityId, casterEntityId, abilityId);
		if (!world.IsStandalone)
		{
			ActorRemoteEvent_SendAbilityInfoNotify oneObject = CommonObjectPool.Instance().GetOneObject<ActorRemoteEvent_SendAbilityInfoNotify>();
			oneObject.AbilityID = abilityId;
			oneObject.AbilityOperation = EAbilityOperation.Remove;
			oneObject.targetEntityID = targetEntityId;
			oneObject.CasterEntityID = casterEntityId;
			Entity entity = world.GetEntity(targetEntityId);
			if (entity != null)
			{
				entity.GetComponent<ActorEventComponent>()?.AddActorRemoteEvent(world, world.GetEntity(targetEntityId), oneObject);
			}
		}
	}

	private static void RemoveAbilityToEntity_Client(World world, uint targetEntityId, uint casterEntityId, int abilityId)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SendAbilityInfoReliable>.Index) is SendAbilityInfoReliable sendAbilityInfoReliable)
		{
			sendAbilityInfoReliable.CasterEntityID = casterEntityId;
			sendAbilityInfoReliable.TargetEntityID = targetEntityId;
			sendAbilityInfoReliable.OperationType = EAbilityOperation.Remove;
			sendAbilityInfoReliable.AbilityID = abilityId;
			ReliableEventUtil.ClientSendReliableEvent(world, sendAbilityInfoReliable);
		}
	}

	private static void RealRemoveAbilityFromEntity(World world, uint targetEntityId, uint casterEntityId, int abilityId, Action<AbilityBase> deactiveCallBack = null)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return;
		}
		AbilityComponent component = entity.GetComponent<AbilityComponent, Game>();
		if (component == null || !component.AbilityCompData.AbilityDic.ContainsKey(abilityId))
		{
			return;
		}
		IAbilityCore abilityCore = component.AbilityCompData.AbilityDic[abilityId];
		AbilitySlotComponent component2 = entity.GetComponent<AbilitySlotComponent, Game>();
		if (component2 != null)
		{
			int slotType = (int)abilityCore.GetAbilityCfg().SlotType;
			if (slotType < component2.RoleAbilitySlots.Count)
			{
				AbilitySlot abilitySlot = component2.RoleAbilitySlots[slotType];
				if ((abilitySlot?.BindingAbility?.AbilityID).GetValueOrDefault() == abilityId)
				{
					abilitySlot?.UnEquipAbility();
				}
			}
		}
		abilityCore.OnRemove();
		component.RemoveAbility(abilityCore);
	}

	public static bool CheckInputCanTriggerAbility_Client(World world, uint targetEntityID, EAbilitySlotType abilitySlotType, EAbilityInputAction inputAction)
	{
		IAbilityCore abilitySlotAbility = GetAbilitySlotAbility(world, targetEntityID, abilitySlotType);
		if (abilitySlotAbility == null)
		{
			return false;
		}
		if (inputAction == EAbilityInputAction.OtherInvoke)
		{
			return true;
		}
		if (abilitySlotAbility.GetAbilityInputType() == EAbilityPhaseInputType.Ready)
		{
			return inputAction == EAbilityInputAction.ReleaseSkill;
		}
		return false;
	}

	public static void TryHandleInputActionAbilitySlot_Client(World world, uint targetEntityId, EAbilitySlotType abilitySlotType, EAbilityInputAction inputAction)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null || (world.IsRunningClient() && !world.IsStandalone && (!entity.HasTag(1001) || !entity.IsAutonomousEntity(world))))
		{
			return;
		}
		AbilitySlotComponent component = entity.GetComponent<AbilitySlotComponent, Game>();
		if (component != null)
		{
			AbilitySlot abilitySlot = component.RoleAbilitySlots[(int)abilitySlotType];
			if (abilitySlot != null && abilitySlot.IsActivating())
			{
				abilitySlot.HandleInputAction(inputAction);
			}
		}
	}

	public static void RebuildAbilityByForceRepInfo(World world, VersionList<FAbilityForceRepInfo> abilityForceRepInfo)
	{
		IMatcher matcher = Matcher.AllOf(ComponentIndex<Game, AbilityComponent>.value);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(matcher);
		for (int i = 0; i < entities.Length; i++)
		{
			foreach (IAbilityCore abilityBasis in entities[i].GetComponent<AbilityComponent, Game>().AbilityCompData.AbilityBases)
			{
				if (abilityBasis is AbilityBase abilityBase)
				{
					abilityBase.IsValidAfterRebuild = false;
				}
			}
		}
		foreach (FAbilityForceRepInfo item in abilityForceRepInfo)
		{
			RebuildSingleAbilityByForceRepInfo(world, item);
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		for (int j = 0; j < entities.Length; j++)
		{
			list.Clear();
			Entity entity = entities[j];
			foreach (IAbilityCore abilityBasis2 in entity.GetComponent<AbilityComponent, Game>().AbilityCompData.AbilityBases)
			{
				if (abilityBasis2 is AbilityBase { IsValidAfterRebuild: false } abilityBase2)
				{
					list.Add(abilityBase2.AbilityID);
				}
			}
			foreach (int item2 in list)
			{
				RealRemoveAbilityFromEntity(world, entity.ID, entity.ID, item2);
			}
		}
		CollectionPool<List<int>, int>.Release(list);
	}

	public static void RebuildSingleAbilityByForceRepInfo(World world, FAbilityForceRepInfo abilityForceRepInfo)
	{
		Entity entity = world.GetEntity(abilityForceRepInfo.OwnerEntityID);
		Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		if (entity == null || tables.TbAbilityConfig.Get(abilityForceRepInfo.AbilityID, abilityForceRepInfo.Level) == null)
		{
			return;
		}
		AbilityComponent component = entity.GetComponent<AbilityComponent, Game>();
		if (component == null)
		{
			return;
		}
		AbilityBase abilityBase = null;
		if (component.AbilityCompData.AbilityDic.TryGetValue(abilityForceRepInfo.AbilityID, out IAbilityCore value))
		{
			abilityBase = value as AbilityBase;
			if (abilityBase != null)
			{
				abilityBase.RefreshDataByForceRepInfo(ref abilityForceRepInfo);
				abilityBase.IsValidAfterRebuild = true;
			}
		}
		else
		{
			abilityBase = CommonObjectPool.Instance().GetOneObject<AbilityBase>();
			abilityBase.Init(world, abilityForceRepInfo.AbilityID, abilityForceRepInfo.OwnerEntityID, abilityForceRepInfo.CasterEntityID, abilityForceRepInfo.Level);
			abilityBase.RefreshDataByForceRepInfo(ref abilityForceRepInfo);
			abilityBase.IsValidAfterRebuild = true;
			component.AddAbility(abilityBase);
		}
		world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(9107u, abilityForceRepInfo.OwnerEntityID, abilityBase);
	}

	public static uint AllocPredictionKey(World world, uint OwnerEntityID, EAbilityInputAction inputAction, uint NetId, EAbilitySlotType slotType, bool isTrigger)
	{
		Entity entity = world.GetEntity(OwnerEntityID);
		if (entity == null)
		{
			return 0u;
		}
		if ((world.IsRunningDedicatedServer() || world.IsStandalone) && !entity.HasTag(35))
		{
			return 0u;
		}
		if (!entity.IsAutonomousEntity(world))
		{
			return 0u;
		}
		Entity playerEntityByRoleEntity = PawnUtil.GetPlayerEntityByRoleEntity(world, entity);
		if (playerEntityByRoleEntity == null)
		{
			return 0u;
		}
		PlayerInputComponent component = playerEntityByRoleEntity.GetComponent<PlayerInputComponent, Game>();
		uint result = new FPredictionKey((uint)slotType, isTrigger ? 1u : 0u, component.SkillVersionNum, NetId, (uint)inputAction);
		component.SkillVersionIncrease();
		return result;
	}

	public static void FillPredictionKeyClient(World world, uint OwnerEntityID, FPredictionKey predictionKey)
	{
		if (!world.IsRunningDedicatedServer() && !world.IsStandalone)
		{
			Entity entity = world.GetEntity(OwnerEntityID);
			if (entity != null && entity.IsAutonomousEntity(world))
			{
				PawnUtil.GetPlayerEntityByRoleEntity(world, entity)?.GetComponent<PlayerInputComponent, Game>().SkillFPredictionKeys.Add(predictionKey);
			}
		}
	}

	public static bool TryHandlePredictionKey_Server(World world, uint targetEntityId, FPredictionKey predictionKey)
	{
		if (!world.IsRunningDedicatedServer() && !world.IsStandalone)
		{
			return false;
		}
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return false;
		}
		int slot = (int)predictionKey.Slot;
		AbilitySlotComponent component = entity.GetComponent<AbilitySlotComponent, Game>();
		if (component == null)
		{
			return false;
		}
		AbilitySlot abilitySlot = component.RoleAbilitySlots[slot];
		if (abilitySlot == null)
		{
			return false;
		}
		if (predictionKey.Trigger == 1)
		{
			return TryTriggerAbilitySlotByPredictionKey_Server(world, abilitySlot, targetEntityId, predictionKey);
		}
		HandleAbilityInputAction_Server(world, abilitySlot, (EAbilityInputAction)predictionKey.SkillState);
		return true;
	}

	private static bool TryTriggerAbilitySlotByPredictionKey_Server(World world, AbilitySlot slot, uint targetEntityId, FPredictionKey predictionKey)
	{
		if (!world.IsRunningDedicatedServer() && !world.IsStandalone)
		{
			return false;
		}
		FAbilityActiveReasonParam abilityActiveReasonParam = new FAbilityActiveReasonParam
		{
			AbilityActiveReason = EAbilityActiveReason.AbilitySlotActive,
			AbilitySlotType = (EAbilitySlotType)predictionKey.Slot,
			TriggerEntity = targetEntityId,
			IsIgnoreCd = false,
			PredictionKey = predictionKey,
			InputAction = (EAbilityInputAction)predictionKey.SkillState,
			FromPreInput = false
		};
		EAbilityTriggerResult eAbilityTriggerResult = TryTriggerAbilitySlotByPredictionKey_Server_Impl(world, slot, abilityActiveReasonParam);
		if (eAbilityTriggerResult != EAbilityTriggerResult.SUCCESS)
		{
			(slot.BindingAbility as IAbilitySync)?.SendAbilityTriggerFailedToClient(abilityActiveReasonParam, eAbilityTriggerResult);
		}
		return eAbilityTriggerResult == EAbilityTriggerResult.SUCCESS;
	}

	private static EAbilityTriggerResult TryTriggerAbilitySlotByPredictionKey_Server_Impl(World world, AbilitySlot slot, FAbilityActiveReasonParam abilityActiveReasonParam)
	{
		if (!slot.CheckAvailable())
		{
			return EAbilityTriggerResult.SLOT_NOT_AVAILABLE;
		}
		return slot.TryTriggerBindingAbility(abilityActiveReasonParam);
	}

	private static void HandleAbilityInputAction_Server(World world, AbilitySlot slot, EAbilityInputAction inputAction)
	{
		slot.BindingAbility?.HandleInput(inputAction);
	}
}
