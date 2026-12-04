#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Diagnostics;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

public class AbilityBase : IAbilityBase, IResetable, IAbilityCore, IAbilitySync
{
	private const int BigSkillChangeModelId = 1;

	protected AbilityCfg? m_AbilityCfg;

	protected bool IsEnable;

	protected World? OwnerWorld;

	protected int CurrentStack;

	protected List<(FPredictionKey, float)> waitingNotifyPredictionKeys = new List<(FPredictionKey, float)>();

	private FAbilityActiveReasonParam m_ActiveReasonParam;

	private AbilityPhaseFSMMgr phaseFSMMgr = new AbilityPhaseFSMMgr();

	private const float PredictionKeyTimeout = 8f;

	private EAbilityRunningType m_RunningType;

	protected Action<AbilityBase> OnDeActiveAbilityCallback;

	private IAbilityCDModule _cdModule;

	public bool IsValidAfterRebuild;

	public uint OwnerEntityID { get; private set; }

	public uint CasterEntityID { get; private set; }

	public EAbilityState CurrentState { get; private set; }

	public int AbilityID => m_AbilityCfg?.AbilityID ?? 0;

	public uint CurrentPhaseID => (uint)(phaseFSMMgr?.CurrentPhase?.AbilityPhaseID).GetValueOrDefault();

	public bool IsActivating()
	{
		EAbilityState currentState = CurrentState;
		if ((uint)(currentState - 1) <= 2u)
		{
			return true;
		}
		return false;
	}

	public IAbilityCDModule GetCDModule()
	{
		return _cdModule;
	}

	public void TryCancelAbility(World world, uint cancelSourceEntityId, bool isClientAsk = false)
	{
		if (m_AbilityCfg == null || !IsActivating())
		{
			return;
		}
		if (m_RunningType == EAbilityRunningType.Server)
		{
			TryCancelAbility_Server(isClientAsk);
		}
		else if (isClientAsk)
		{
			ClientCancelAbilityImpl();
			if (isClientAsk)
			{
				ClientSendCancelAbilityToServer(cancelSourceEntityId);
			}
		}
	}

	private void TryCancelAbility_Server(bool isClientAsk)
	{
		if (m_RunningType == EAbilityRunningType.Server && PreCancel())
		{
			CancelAbilityPhaseManually();
			SendCancelInfoToClient(isClientAsk);
			DeActiveResetFlagsAndMsgEvents();
		}
	}

	public void SetAbilityEnable(bool state)
	{
		IsEnable = state;
	}

	public bool IsConfirmed()
	{
		if (m_AbilityCfg == null)
		{
			return false;
		}
		return waitingNotifyPredictionKeys.Count == 0;
	}

	public void Init(World world, int abilityID, uint ownerEntityID, uint casterEntityId, int abilityLevel)
	{
		m_AbilityCfg = LoadAbilityCfg(world, abilityID, abilityLevel);
		OwnerEntityID = ownerEntityID;
		CasterEntityID = casterEntityId;
		OwnerWorld = world;
		if (m_AbilityCfg.AbilityType == EAbilityType.MonsterAbility)
		{
			AbilityCDModule_Monster oneObject = CommonObjectPool.Instance().GetOneObject<AbilityCDModule_Monster>();
			_cdModule = oneObject;
		}
		else
		{
			AbilityCDModule_Role oneObject2 = CommonObjectPool.Instance().GetOneObject<AbilityCDModule_Role>();
			oneObject2.Init(OwnerWorld, OwnerEntityID, m_AbilityCfg);
			_cdModule = oneObject2;
		}
		waitingNotifyPredictionKeys.Clear();
		CurrentState = EAbilityState.Init;
		ApplyInitGamePlayTag();
		RegisterAbilityTrigger();
		InitAddPassiveSkill();
		Entity entity = world.GetEntity(OwnerEntityID);
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			m_RunningType = EAbilityRunningType.Server;
		}
		else if (PawnUtil.IsRole(entity) && entity.IsAutonomousEntity(world))
		{
			m_RunningType = EAbilityRunningType.AutonomousClient;
		}
		else
		{
			m_RunningType = EAbilityRunningType.OtherClient;
		}
		phaseFSMMgr.Init(this, OwnerWorld, m_AbilityCfg, OwnerEntityID, m_AbilityCfg.NetID, m_AbilityCfg.SlotType);
		CurrentState = EAbilityState.Prepare;
	}

	public uint AllocPredictionKey(EAbilityInputAction inputAction, bool isTrigger)
	{
		return AbilityUtils.AllocPredictionKey(OwnerWorld, OwnerEntityID, inputAction, (uint)m_AbilityCfg.NetID, m_AbilityCfg.SlotType, isTrigger);
	}

	public EAbilityTriggerResult TryActiveAbility(World world, FAbilityActiveReasonParam abilityActiveReasonParam)
	{
		if (m_AbilityCfg == null || OwnerWorld == null)
		{
			Log.Error($"[Ability]AbilityCfg is null,Please Check front Logic or LogError, slot:{abilityActiveReasonParam.AbilitySlotType}");
			return EAbilityTriggerResult.SYS_ERROR;
		}
		Entity entity = world.GetEntity(OwnerEntityID);
		if (entity == null)
		{
			return EAbilityTriggerResult.SYS_ERROR;
		}
		if (PawnUtil.IsDead(entity))
		{
			return EAbilityTriggerResult.DEAD;
		}
		if (IsActivating())
		{
			return EAbilityTriggerResult.IS_ACTIVATING;
		}
		if (m_RunningType != EAbilityRunningType.Server)
		{
			if (m_RunningType != EAbilityRunningType.AutonomousClient)
			{
				return EAbilityTriggerResult.SYS_ERROR;
			}
			uint predictionKey = AllocPredictionKey(abilityActiveReasonParam.InputAction, isTrigger: true);
			abilityActiveReasonParam.PredictionKey = predictionKey;
		}
		bool isDebug = false;
		EAbilityTriggerResult eAbilityTriggerResult = CheckActiveCondition(abilityActiveReasonParam.IsIgnoreCd, isDebug);
		if (eAbilityTriggerResult != EAbilityTriggerResult.SUCCESS)
		{
			return eAbilityTriggerResult;
		}
		eAbilityTriggerResult = CheckPreActive(world, abilityActiveReasonParam);
		if (eAbilityTriggerResult != EAbilityTriggerResult.SUCCESS)
		{
			return eAbilityTriggerResult;
		}
		CurrentState = EAbilityState.PreActive;
		_cdModule.OnAbilityActive();
		NotifyAbilityTriggerToPeer(abilityActiveReasonParam);
		ActiveAbility(abilityActiveReasonParam, passConfirmedCheck: false);
		SendActiveInfoEvent(abilityActiveReasonParam);
		return EAbilityTriggerResult.SUCCESS;
	}

	public bool CanAcceptPreInput()
	{
		if (phaseFSMMgr.IsActivating)
		{
			return phaseFSMMgr.CanAcceptPreInput;
		}
		return false;
	}

	public bool CanBePreInput()
	{
		if (m_AbilityCfg == null || m_AbilityCfg.SlotType == EAbilitySlotType.Emotes)
		{
			return false;
		}
		return true;
	}

	public bool CanBeInterrupted()
	{
		if (phaseFSMMgr.IsActivating)
		{
			return phaseFSMMgr.CanBeInterrupted;
		}
		return false;
	}

	public AbilityCfg? GetAbilityCfg()
	{
		return m_AbilityCfg;
	}

	public IAbilityPhase? GetCurrentShowAbilityPhase()
	{
		return phaseFSMMgr.GetCurrentListenAbilityPhase();
	}

	public EAbilityPhaseInputType GetAbilityInputType()
	{
		if (!IsActivating())
		{
			if (CheckCD(OwnerWorld) != EAbilityTriggerResult.SUCCESS)
			{
				return EAbilityPhaseInputType.CoolDown;
			}
			return EAbilityPhaseInputType.Ready;
		}
		return phaseFSMMgr.GetCurrentListenAbilityPhase()?.GetInputType() ?? EAbilityPhaseInputType.Default;
	}

	public void TriggerPublicCdOutside(float cdTime)
	{
		if (OwnerWorld != null)
		{
			_cdModule.TriggerPublicCDOutSide(cdTime);
		}
	}

	public FAbilityRemainingTimeInfo GetRemainingTimeInfo()
	{
		return _cdModule.GetRemainingTimeInfo();
	}

	public void RegisterOnAbilityDeactiveCallback(Action<AbilityBase> callback)
	{
		OnDeActiveAbilityCallback = (Action<AbilityBase>)Delegate.Combine(OnDeActiveAbilityCallback, callback);
	}

	public void UnRegisterOnAbilityDeactiveCallback(Action<AbilityBase> callback)
	{
		OnDeActiveAbilityCallback = (Action<AbilityBase>)Delegate.Remove(OnDeActiveAbilityCallback, callback);
	}

	public void OverLapStack(int stackNum)
	{
		int currentStack = CurrentStack;
		CurrentStack += stackNum;
		OnStackChange(currentStack, CurrentStack);
	}

	private void OnStackChange(int oldStack, int newStack)
	{
	}

	public void Execute()
	{
		if (m_AbilityCfg == null || OwnerWorld == null)
		{
			return;
		}
		if (IsConfirmed())
		{
			_cdModule.OnExecute(out var isCdStatuseChange);
			if (isCdStatuseChange)
			{
				SendPhaseChangeMsgServiceEvent();
			}
		}
		if (phaseFSMMgr.IsActivating)
		{
			phaseFSMMgr.Execute();
			if (!phaseFSMMgr.IsActivating)
			{
				DeActiveResetFlagsAndMsgEvents();
			}
		}
		if (m_RunningType == EAbilityRunningType.AutonomousClient)
		{
			for (int num = waitingNotifyPredictionKeys.Count - 1; num >= 0; num--)
			{
				if (OwnerWorld.CommandFrameTime > waitingNotifyPredictionKeys[num].Item2 + 8f)
				{
					waitingNotifyPredictionKeys.RemoveAt(num);
					_cdModule.ClearPreConsumeUsageCount();
					if (IsActivating())
					{
						ClientCancelAbilityPredictionTimeout();
					}
				}
			}
		}
		if (m_RunningType == EAbilityRunningType.Server && IsActivating())
		{
			CheckCancelAbility_Execute();
		}
	}

	private void CheckCancelAbility_Execute()
	{
		if (m_RunningType == EAbilityRunningType.Server && phaseFSMMgr.IsActivating && phaseFSMMgr.CurrentPhase.GetCancelType() == EAbilityPhaseCancelType.Death)
		{
			Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
			if (entity != null && entity.HasTag(17))
			{
				TryCancelAbility(OwnerWorld, OwnerEntityID);
			}
		}
	}

	public void HandleInput(EAbilityInputAction inputAction)
	{
		if (IsActivating() && phaseFSMMgr.IsActivating)
		{
			phaseFSMMgr.HandleInput(inputAction);
			if (!phaseFSMMgr.IsActivating)
			{
				DeActiveResetFlagsAndMsgEvents();
			}
		}
	}

	public void OnPhaseChange(IAbilityPhase? oldPhase, IAbilityPhase? newPhase)
	{
		if (oldPhase != null && oldPhase.GetPhaseCfg().CdFreezeMode == EAbilityCdFreezeMode.FreezeCdUntilPhaseEnd)
		{
			_cdModule.UnfreezeCd();
		}
		if (newPhase == null)
		{
			return;
		}
		if (newPhase.GetOverrideCDTime() > 0f)
		{
			_cdModule.SetCDTime(newPhase.GetOverrideCDTime());
		}
		AbilityPhaseCfg phaseCfg = newPhase.GetPhaseCfg();
		int consumeUsage = phaseCfg.ConsumeUsage;
		if (consumeUsage > 0 && !m_ActiveReasonParam.IsIgnoreCd)
		{
			if (m_RunningType == EAbilityRunningType.Server || m_RunningType == EAbilityRunningType.OtherClient)
			{
				_cdModule.ChangeAbilityUseCount(-consumeUsage, isTriggerNotify: false);
			}
			else if (m_RunningType == EAbilityRunningType.AutonomousClient)
			{
				if (IsConfirmed())
				{
					_cdModule.ChangeAbilityUseCount(-consumeUsage, isTriggerNotify: false);
				}
				else
				{
					_cdModule.ChangeAbilityUseCount_Pre(consumeUsage);
				}
			}
			CheckAbilityVisuals();
		}
		if (phaseCfg.CdFreezeMode == EAbilityCdFreezeMode.FreezeCdUntilPhaseEnd)
		{
			_cdModule.FreezeCdForDuration(newPhase.GetTimelineLength());
		}
		else if (phaseCfg.CdFreezeMode == EAbilityCdFreezeMode.FixedFreezeCd)
		{
			_cdModule.FreezeCdForDuration(phaseCfg.FixedFreezeCdTime);
		}
		SendEnterCdEvent();
		SendPhaseChangeMsgServiceEvent();
	}

	private void CheckAbilityVisuals()
	{
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (OwnerWorld.IsRunningDedicatedServer() || OwnerWorld.IsStandalone || (entity != null && entity.IsAutonomousEntity(OwnerWorld)))
		{
			switch (m_AbilityCfg.SlotType)
			{
			case EAbilitySlotType.BigSkill:
			{
				if (entity == null || !PawnUtil.IsRole(entity))
				{
					break;
				}
				RoleAndWeaponSkinComponent component2 = entity.GetComponent<RoleAndWeaponSkinComponent, Game>();
				if (component2 != null && component2.RoleSkin != null)
				{
					List<int> specialForm = component2.RoleSkin.SpecialForm;
					if (specialForm != null && specialForm.Contains(1))
					{
						float duration = component2.RoleSkin.Duration;
						PawnUtil.ChangeModelState(OwnerWorld, entity, 1, duration);
					}
				}
				break;
			}
			case EAbilitySlotType.Emotes:
			{
				Entity entity2 = OwnerWorld.GetEntity(OwnerEntityID);
				if (entity2 != null && PawnUtil.IsRole(entity2))
				{
					RoleAvatarStateComponent component = entity2.GetComponent<RoleAvatarStateComponent, Game>();
					if (component == null)
					{
						return;
					}
					component.WeaponModelState = 1;
					entity2.ModifyComponent<RoleAvatarStateComponent, Game>(1);
				}
				break;
			}
			}
		}
		if (m_RunningType != EAbilityRunningType.OtherClient || m_AbilityCfg.SlotType != EAbilitySlotType.Emotes)
		{
			return;
		}
		Entity entity3 = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity3 != null && PawnUtil.IsRole(entity3))
		{
			SpecialMoveComponent component3 = entity3.GetComponent<SpecialMoveComponent, Game>();
			if (component3 != null)
			{
				component3.EmotesIndex = m_ActiveReasonParam.IntParam;
			}
		}
	}

	private void SendEnterCdEvent()
	{
		FAbilityEnterCdEventParam args = new FAbilityEnterCdEventParam
		{
			CdTime = _cdModule.CdTime,
			AbilityCdTime = m_AbilityCfg.CdTime,
			EnterCdReason = EAbilityEnterCdReason.AbilityCd,
			EntityId = OwnerEntityID,
			SlotType = m_AbilityCfg.SlotType
		};
		(OwnerWorld?.GetService<IMessageSystem>("MessageService"))?.DoBroadCast(9102u, OwnerEntityID, args);
	}

	private void SendPhaseChangeMsgServiceEvent()
	{
		if (m_AbilityCfg.AbilityType != EAbilityType.MonsterAbility)
		{
			FAbilityPhaseChangeEventParam args = new FAbilityPhaseChangeEventParam
			{
				Ability = this
			};
			OwnerWorld.GetService<IMessageSystem>("MessageService")?.DoBroadCast(9106u, OwnerEntityID, args);
		}
	}

	private void ClientCancelAbilityPredictionTimeout()
	{
		ClientCancelAbilityImpl();
	}

	private void ClientCancelAbilityImpl()
	{
		CancelAbilityPhaseManually();
		DeActiveResetFlagsAndMsgEvents();
	}

	public void ClientCancelAbilityWhenEntityActorShutdown()
	{
		if (m_AbilityCfg != null)
		{
			CancelAbilityPhaseManually();
		}
	}

	public void Reset()
	{
		CommonObjectPool.Instance().RecycleToPool(ref m_AbilityCfg);
		OwnerEntityID = 0u;
		CasterEntityID = 0u;
		IsEnable = true;
		CurrentState = EAbilityState.Init;
		waitingNotifyPredictionKeys.Clear();
		m_RunningType = EAbilityRunningType.Server;
		IsValidAfterRebuild = false;
		CommonObjectPool.Instance().RecycleToPool(ref _cdModule);
		phaseFSMMgr.Reset();
	}

	public virtual bool IsDisable()
	{
		if (OwnerWorld?.GetEntity(OwnerEntityID) == null)
		{
			return true;
		}
		if (GamePlayStaticUtils.IsInStatusEffect(OwnerWorld, OwnerEntityID, EStatusEffectType.Freeze))
		{
			return true;
		}
		if (GamePlayStaticUtils.IsInStatusEffect(OwnerWorld, OwnerEntityID, EStatusEffectType.Stun))
		{
			return true;
		}
		return false;
	}

	public void OnRemove()
	{
		OnRemovePassiveSkillGroup();
		RemoveInitGamePlayTag();
		_cdModule.OnRemove();
	}

	protected virtual EAbilityTriggerResult CheckPreActive(World world, FAbilityActiveReasonParam abilityActiveReasonParam)
	{
		if (!AbilityUtils.CheckExecutable(world, OwnerEntityID, this, abilityActiveReasonParam))
		{
			return EAbilityTriggerResult.NOT_EXECUTABLE;
		}
		return EAbilityTriggerResult.SUCCESS;
	}

	protected virtual void ActiveAbility(FAbilityActiveReasonParam abilityActiveReasonParam, bool passConfirmedCheck)
	{
		if (OwnerWorld != null && m_AbilityCfg != null)
		{
			CurrentState = EAbilityState.Active;
			m_ActiveReasonParam = abilityActiveReasonParam;
			_cdModule.SetCDTime(m_AbilityCfg.CdTime);
			if (m_RunningType != EAbilityRunningType.AutonomousClient)
			{
				ActiveTriggerPublicCD();
			}
			if (OwnerWorld.IsRunningDedicatedServer())
			{
				GameSkillEvent oneObject = CommonObjectPool.Instance().GetOneObject<GameSkillEvent>();
				oneObject.EntityId = OwnerEntityID;
				oneObject.SourceId = AbilityID;
				oneObject.isUltraSkill = m_AbilityCfg.SlotType == EAbilitySlotType.BigSkill;
				oneObject.isAbilitySkill = true;
				oneObject.abilitySlotType = m_AbilityCfg.SlotType;
				GameStatisEventUtil.AddEvent(OwnerWorld, oneObject);
			}
			phaseFSMMgr.Activate(abilityActiveReasonParam.InputAction);
		}
	}

	protected virtual bool PreCancel()
	{
		CurrentState = EAbilityState.PreCancel;
		return true;
	}

	protected virtual void CancelAbilityPhaseManually()
	{
		phaseFSMMgr.TryCancel();
	}

	protected void DeActiveResetFlagsAndMsgEvents()
	{
		CurrentState = EAbilityState.Prepare;
		m_ActiveReasonParam = default;
		OnDeActiveAbilityCallback?.Invoke(this);
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if ((OwnerWorld.IsRunningDedicatedServer() || OwnerWorld.IsStandalone || (entity != null && entity.IsAutonomousEntity(OwnerWorld))) && m_AbilityCfg.SlotType == EAbilitySlotType.Emotes && entity != null && PawnUtil.IsRole(entity))
		{
			RoleAvatarStateComponent component = entity.GetComponent<RoleAvatarStateComponent, Game>();
			if (component == null)
			{
				return;
			}
			component.WeaponModelState = 0;
			entity.ModifyComponent<RoleAvatarStateComponent, Game>(1);
		}
		FAbilityDeactiveEventParam args = new FAbilityDeactiveEventParam
		{
			Ability = this
		};
		OwnerWorld.GetService<IMessageSystem>("MessageService")?.DoBroadCast(9101u, OwnerEntityID, args);
		SendPhaseChangeMsgServiceEvent();
	}

	private void RegisterAbilityTrigger()
	{
		if (OwnerWorld != null && m_AbilityCfg != null && m_AbilityCfg.AbilityType == EAbilityType.AbilitySlot)
		{
			AbilityUtils.EquipAbilityToEntity(OwnerWorld, OwnerEntityID, m_AbilityCfg.SlotType, this);
		}
	}

	private EAbilityTriggerResult CheckActiveCondition(bool isIgnoreCd, bool isDebug = false)
	{
		EAbilityTriggerResult eAbilityTriggerResult = EAbilityTriggerResult.SYS_ERROR;
		if (!isIgnoreCd)
		{
			eAbilityTriggerResult = CheckCD(OwnerWorld, isDebug);
			if (eAbilityTriggerResult != EAbilityTriggerResult.SUCCESS)
			{
				return eAbilityTriggerResult;
			}
		}
		if (!IsConfirmed())
		{
			return EAbilityTriggerResult.NOT_CONFIRMED;
		}
		eAbilityTriggerResult = CheckBlock();
		if (eAbilityTriggerResult != EAbilityTriggerResult.SUCCESS)
		{
			return eAbilityTriggerResult;
		}
		return EAbilityTriggerResult.SUCCESS;
	}

	public EAbilityTriggerResult CheckCD(World world, bool isDebug = false)
	{
		return _cdModule.CheckCd(world, isDebug);
	}

	private EAbilityTriggerResult CheckBlock()
	{
		EAbilityTriggerResult eAbilityTriggerResult = CheckBlockByTag();
		if (eAbilityTriggerResult != EAbilityTriggerResult.SUCCESS)
		{
			return eAbilityTriggerResult;
		}
		return CheckBlockByID();
	}

	private EAbilityTriggerResult CheckBlockByTag()
	{
		if (m_AbilityCfg == null || OwnerWorld == null || m_AbilityCfg.AbilityTag.Count == 0)
		{
			return EAbilityTriggerResult.SYS_ERROR;
		}
		AbilityComponent abilityComponent = OwnerWorld.GetEntity(OwnerEntityID)?.GetComponent<AbilityComponent, Game>();
		if (abilityComponent == null)
		{
			Log.Error($"[Ability] OwnerEntity{OwnerEntityID}, don't have component AbilityComponent, Please Check");
			return EAbilityTriggerResult.SYS_ERROR;
		}
		for (int i = 0; i < abilityComponent.AbilityCompData.AbilityBases.Count; i++)
		{
			IAbilityCore abilityCore = abilityComponent.AbilityCompData.AbilityBases[i];
			if (abilityCore.IsActivating())
			{
				AbilityCfg abilityCfg = abilityCore.GetAbilityCfg();
				if (abilityCfg != null && abilityCfg.BlockTags.HasAnyTags(OwnerWorld, m_AbilityCfg.AbilityTag))
				{
					return EAbilityTriggerResult.TAG_BLOCK;
				}
			}
		}
		return EAbilityTriggerResult.SUCCESS;
	}

	private EAbilityTriggerResult CheckBlockByID()
	{
		return EAbilityTriggerResult.SUCCESS;
	}

	private AbilityCfg LoadAbilityCfg(World world, int abilityID, int abilityLevel)
	{
		AbilityCfg oneObject = CommonObjectPool.Instance().GetOneObject<AbilityCfg>();
		oneObject.Init(world, abilityID, abilityLevel);
		return oneObject;
	}

	private void InitAddPassiveSkill()
	{
		if (m_AbilityCfg != null && OwnerWorld != null && (OwnerWorld.IsRunningDedicatedServer() || OwnerWorld.IsStandalone))
		{
			List<int> initPassiveGroupID = m_AbilityCfg.InitPassiveGroupID;
			for (int i = 0; i < initPassiveGroupID.Count; i++)
			{
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = OwnerEntityID;
				passiveGroupFromParams.TargetEntityID = OwnerEntityID;
				passiveGroupFromParams.PassiveGroupID = initPassiveGroupID[i];
				PassiveGroupFromParams pParams = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(OwnerWorld, pParams);
			}
		}
	}

	private void OnRemovePassiveSkillGroup()
	{
		if (m_AbilityCfg != null && OwnerWorld != null && (OwnerWorld.IsRunningDedicatedServer() || OwnerWorld.IsStandalone))
		{
			List<int> onRemovePassiveGroupID = m_AbilityCfg.OnRemovePassiveGroupID;
			for (int i = 0; i < onRemovePassiveGroupID.Count; i++)
			{
				PassiveSkillUtils.RemovePassiveSkillGroup(OwnerWorld, OwnerEntityID, OwnerEntityID, onRemovePassiveGroupID[i]);
			}
		}
	}

	private void ActiveTriggerPublicCD()
	{
		if (m_AbilityCfg == null || OwnerWorld == null)
		{
			return;
		}
		AbilityComponent abilityComponent = OwnerWorld.GetEntity(OwnerEntityID)?.GetComponent<AbilityComponent, Game>();
		AbilitySlotComponent abilitySlotComponent = OwnerWorld.GetEntity(OwnerEntityID)?.GetComponent<AbilitySlotComponent, Game>();
		if (abilityComponent == null || abilitySlotComponent == null)
		{
			Log.Error($"[Ability] OwnerEntity{OwnerEntityID},don't have component AbilityComponent or abilitySlotComponent,Please Check");
			return;
		}
		foreach (KeyValuePair<int, float> item in m_AbilityCfg.ActiveTriggerPublicCdForID)
		{
			if (abilityComponent.AbilityCompData.AbilityDic.TryGetValue(item.Key, out IAbilityCore value) && value is AbilityBase abilityBase)
			{
				abilityBase.TriggerPublicCdOutside(item.Value);
			}
		}
		Dictionary<EAbilitySlotType, float> activeTriggerPublicCdForSlot = m_AbilityCfg.ActiveTriggerPublicCdForSlot;
		foreach (KeyValuePair<EAbilitySlotType, float> item2 in activeTriggerPublicCdForSlot)
		{
			EAbilitySlotType key = item2.Key;
			if (AbilityUtils.GetAbilitySlotAbility(OwnerWorld, OwnerEntityID, key) is AbilityBase abilityBase2)
			{
				abilityBase2.TriggerPublicCdOutside(item2.Value);
			}
		}
		if (m_AbilityCfg.PublicCdForSlotType != 1)
		{
			return;
		}
		uint playerEntityId = OwnerWorld.GetEntity(OwnerEntityID).GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId;
		List<uint> roleEntityIds = OwnerWorld.GetEntity(playerEntityId).GetComponent<PlayerRoleComponent, Game>().RoleEntityIds;
		for (int i = 0; i < roleEntityIds.Count; i++)
		{
			if (roleEntityIds[i] == OwnerEntityID)
			{
				continue;
			}
			foreach (KeyValuePair<EAbilitySlotType, float> item3 in activeTriggerPublicCdForSlot)
			{
				EAbilitySlotType key2 = item3.Key;
				if (AbilityUtils.GetAbilitySlotAbility(OwnerWorld, roleEntityIds[i], key2) is AbilityBase abilityBase3)
				{
					abilityBase3.TriggerPublicCdOutside(item3.Value);
				}
			}
		}
	}

	private void ApplyInitGamePlayTag()
	{
		if (m_AbilityCfg != null && OwnerWorld != null && (OwnerWorld.IsRunningDedicatedServer() || OwnerWorld.IsStandalone))
		{
			for (int i = 0; i < m_AbilityCfg.InitGamePlayTagList.Count; i++)
			{
				GamePlayStaticUtils.AddGamePlayTag(OwnerWorld, OwnerEntityID, m_AbilityCfg.InitGamePlayTagList[i]);
			}
		}
	}

	private void RemoveInitGamePlayTag()
	{
		if (m_AbilityCfg != null && OwnerWorld != null && (OwnerWorld.IsRunningDedicatedServer() || OwnerWorld.IsStandalone))
		{
			for (int i = 0; i < m_AbilityCfg.InitGamePlayTagList.Count; i++)
			{
				GamePlayStaticUtils.RemoveGamePlayTag(OwnerWorld, OwnerEntityID, m_AbilityCfg.InitGamePlayTagList[i]);
			}
		}
	}

	[Conditional("DEBUG_ABILITY")]
	private void DebugAbilityPrint(string msg)
	{
		if (((EntityIdentity)OwnerEntityID).EntityType == 12)
		{
			Log.Error(msg);
		}
	}

	public FAbilityForceRepInfo GetAbilityForceRepInfo()
	{
		if (m_AbilityCfg == null)
		{
			return default;
		}
		return new FAbilityForceRepInfo
		{
			AbilityID = m_AbilityCfg.AbilityID,
			OwnerEntityID = OwnerEntityID,
			CasterEntityID = CasterEntityID,
			IsEnable = IsEnable,
			CurrentStack = CurrentStack,
			LastActiveTime = _cdModule.LastActiveTime,
			CdRepInfo = _cdModule.GetAbilityForceRepInfo(),
			Level = m_AbilityCfg.Level
		};
	}

	public void RefreshDataByForceRepInfo(ref FAbilityForceRepInfo repInfo)
	{
		OwnerEntityID = repInfo.OwnerEntityID;
		CasterEntityID = repInfo.CasterEntityID;
		IsEnable = repInfo.IsEnable;
		CurrentStack = repInfo.CurrentStack;
		_cdModule.LastActiveTime = repInfo.LastActiveTime;
		_cdModule.RefreshDataByForceRepInfo(ref repInfo.CdRepInfo);
		_cdModule.RefreshMaxUsageCount();
	}

	public void ProactiveRepAbilityData()
	{
		BattleRepAbilityNotifyKeyMsg oneObject = CommonObjectPool.Instance().GetOneObject<BattleRepAbilityNotifyKeyMsg>();
		oneObject.RepInfo = GetAbilityForceRepInfo();
		BattleKeyInfoUtils.AddBattleKeyInfoNotify(OwnerWorld, oneObject);
	}

	public void ClientActiveAbilityByReceiveNotify(ref FAbilityActiveReasonParam reasonParam, ActorRemoteEvent_SendAbilityInfoNotify notify)
	{
		if (m_AbilityCfg == null)
		{
			return;
		}
		if (m_RunningType == EAbilityRunningType.AutonomousClient && notify.AbilityActiveReasonParam.PredictionKey != 0 && RemovePredictionKeyFromList(notify.AbilityActiveReasonParam.PredictionKey))
		{
			OnServerConfirmed(notify);
			return;
		}
		if (IsActivating())
		{
			ClientCancelAbilityImpl();
		}
		ActiveAbility(reasonParam, passConfirmedCheck: true);
		SendActiveInfoEvent(reasonParam);
	}

	private bool RemovePredictionKeyFromList(uint predictionKey)
	{
		for (int i = 0; i < waitingNotifyPredictionKeys.Count; i++)
		{
			if ((uint)waitingNotifyPredictionKeys[i].Item1 == predictionKey)
			{
				waitingNotifyPredictionKeys.RemoveAt(i);
				return true;
			}
		}
		return false;
	}

	public void ClientTriggerAbilityFailedByReceiveNotify(ActorRemoteEvent_SendAbilityInfoNotify notify)
	{
		if (OwnerWorld != null && m_AbilityCfg != null && m_RunningType == EAbilityRunningType.AutonomousClient)
		{
			if (RemovePredictionKeyFromList(notify.AbilityActiveReasonParam.PredictionKey) && m_ActiveReasonParam.PredictionKey == notify.AbilityActiveReasonParam.PredictionKey)
			{
				ClientCancelAbilityImpl();
			}
			_cdModule.ClearPreConsumeUsageCount();
			OnServerConfirmed(notify);
		}
	}

	private void OnServerConfirmed(ActorRemoteEvent_SendAbilityInfoNotify notify)
	{
		_cdModule.UsageCount = notify.UsageCount;
		_cdModule.CDTimeHandle = notify.CdTimeHandle;
		_cdModule.OnServerConfirm();
		if (notify.AbilityOperation == EAbilityOperation.TriggerFailed)
		{
			_cdModule.CdTime = notify.CDTime;
			_cdModule.BaseCDTime = notify.BaseCDTime;
			_cdModule.PublicCD = notify.PublicCD;
		}
		_cdModule.LastActiveTime = notify.LastActiveTime;
		ActiveTriggerPublicCD();
		SendEnterCdEvent();
	}

	public void ClientCancelAbilityByReceiveNotify()
	{
		ClientCancelAbilityImpl();
	}

	private void SendActiveInfoEvent(FAbilityActiveReasonParam abilityActiveReasonParam)
	{
		if (OwnerWorld != null && OwnerWorld.GetEntity(OwnerEntityID) != null && m_AbilityCfg != null)
		{
			IMessageSystem service = OwnerWorld.GetService<IMessageSystem>("MessageService");
			FAbilityActiveEventParam fAbilityActiveEventParam = new FAbilityActiveEventParam
			{
				FAbilityActiveReasonParam = abilityActiveReasonParam,
				AbilityID = m_AbilityCfg.AbilityID,
				CarrierID = OwnerEntityID,
				CDTime = _cdModule.CdTime
			};
			service?.DoBroadCast(args1: fAbilityActiveEventParam, eventID: 9100u, sourceEntityID: OwnerEntityID);
			SendEnterCdEvent();
			if (m_RunningType == EAbilityRunningType.Server)
			{
				OnAbilityTriggerCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<OnAbilityTriggerCommandArgs>();
				oneObject.Init(this);
				PassiveSkillUtils.DoCommand(OwnerWorld, OwnerEntityID, OwnerEntityID, CommandID.EOnAbilityTrigger, oneObject);
			}
		}
	}

	public void NotifyAbilityTriggerToPeer(FAbilityActiveReasonParam abilityActiveReasonParam)
	{
		if (m_RunningType == EAbilityRunningType.Server)
		{
			SendAbilityTriggerToClient(abilityActiveReasonParam);
		}
		else if (m_RunningType == EAbilityRunningType.AutonomousClient)
		{
			FillPredictionKeyClient(abilityActiveReasonParam);
		}
	}

	private void FillPredictionKeyClient(FAbilityActiveReasonParam abilityActiveReasonParam)
	{
		AbilityUtils.FillPredictionKeyClient(OwnerWorld, OwnerEntityID, abilityActiveReasonParam.PredictionKey);
		waitingNotifyPredictionKeys.Add((abilityActiveReasonParam.PredictionKey, OwnerWorld.CommandFrameTime));
	}

	private void SendAbilityTriggerToClient(FAbilityActiveReasonParam abilityActiveReasonParam, bool isDebug = false)
	{
		if (m_RunningType != EAbilityRunningType.Server || m_AbilityCfg == null || OwnerWorld == null)
		{
			return;
		}
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity == null || OwnerWorld.IsStandalone)
		{
			return;
		}
		ActorRemoteEvent_SendAbilityInfoNotify oneObject = CommonObjectPool.Instance().GetOneObject<ActorRemoteEvent_SendAbilityInfoNotify>();
		oneObject.AbilityID = m_AbilityCfg.AbilityID;
		oneObject.AbilityOperation = EAbilityOperation.Trigger;
		oneObject.targetEntityID = OwnerEntityID;
		oneObject.CasterEntityID = CasterEntityID;
		oneObject.AbilityActiveReasonParam = abilityActiveReasonParam;
		oneObject.CdTimeHandle = _cdModule.CDTimeHandle;
		oneObject.PublicCD = _cdModule.PublicCD;
		oneObject.CDTime = _cdModule.CdTime;
		oneObject.BaseCDTime = _cdModule.BaseCDTime;
		oneObject.UsageCount = _cdModule.UsageCount;
		oneObject.LastActiveTime = _cdModule.LastActiveTime;
		if (m_AbilityCfg.SlotType == EAbilitySlotType.Emotes && PawnUtil.IsRole(entity))
		{
			SpecialMoveComponent component = entity.GetComponent<SpecialMoveComponent, Game>();
			if (component != null)
			{
				oneObject.AbilityActiveReasonParam.IntParam = component.EmotesIndex;
			}
		}
		OwnerWorld.GetEntity(OwnerEntityID).GetComponent<ActorEventComponent>()?.AddActorRemoteEvent(OwnerWorld, OwnerWorld.GetEntity(OwnerEntityID), oneObject);
	}

	public void SendAbilityTriggerFailedToClient(FAbilityActiveReasonParam abilityActiveReasonParam, EAbilityTriggerResult failReason, bool isDebug = true)
	{
		if (m_RunningType == EAbilityRunningType.Server && m_AbilityCfg != null)
		{
			Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
			if (entity != null && !entity.HasTag(35) && !OwnerWorld.IsStandalone)
			{
				ActorRemoteEvent_SendAbilityInfoNotify oneObject = CommonObjectPool.Instance().GetOneObject<ActorRemoteEvent_SendAbilityInfoNotify>();
				oneObject.AbilityID = m_AbilityCfg.AbilityID;
				oneObject.AbilityOperation = EAbilityOperation.TriggerFailed;
				oneObject.targetEntityID = OwnerEntityID;
				oneObject.CasterEntityID = CasterEntityID;
				oneObject.AbilityActiveReasonParam = abilityActiveReasonParam;
				oneObject.CdTimeHandle = _cdModule.CDTimeHandle;
				oneObject.PublicCD = _cdModule.PublicCD;
				oneObject.CDTime = _cdModule.CdTime;
				oneObject.BaseCDTime = _cdModule.BaseCDTime;
				oneObject.UsageCount = _cdModule.UsageCount;
				oneObject.LastActiveTime = _cdModule.LastActiveTime;
				OwnerWorld.GetEntity(OwnerEntityID).GetComponent<ActorEventComponent>()?.AddActorRemoteEvent(OwnerWorld, OwnerWorld.GetEntity(OwnerEntityID), oneObject);
			}
		}
	}

	private void SendCancelInfoToClient(bool isClientAsk)
	{
		if (m_RunningType == EAbilityRunningType.Server && !OwnerWorld.IsStandalone)
		{
			ActorRemoteEvent_SendAbilityInfoNotify oneObject = CommonObjectPool.Instance().GetOneObject<ActorRemoteEvent_SendAbilityInfoNotify>();
			oneObject.AbilityID = m_AbilityCfg.AbilityID;
			oneObject.AbilityOperation = EAbilityOperation.Cancel;
			oneObject.targetEntityID = OwnerEntityID;
			oneObject.CasterEntityID = CasterEntityID;
			oneObject.IsAutonomousIgnore = isClientAsk;
			Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
			if (entity != null)
			{
				entity.GetComponent<ActorEventComponent>()?.AddActorRemoteEvent(OwnerWorld, OwnerWorld.GetEntity(OwnerEntityID), oneObject);
			}
		}
	}

	private void ClientSendCancelAbilityToServer(uint casterEntityID)
	{
		if (m_RunningType == EAbilityRunningType.AutonomousClient && !OwnerWorld.IsStandalone && ReliableMsgManager.Alloc(ReliableEventIndex<ClientCancelAbilityReliable>.Index) is ClientCancelAbilityReliable clientCancelAbilityReliable)
		{
			clientCancelAbilityReliable.TargetEntityID = OwnerEntityID;
			clientCancelAbilityReliable.CasterEntityID = casterEntityID;
			clientCancelAbilityReliable.AbilityID = AbilityID;
			ReliableEventUtil.ClientSendReliableEvent(OwnerWorld, clientCancelAbilityReliable);
		}
	}

	public void OtherClientHandlePhaseChangeNotify(ActorRemoteEvent_SendAbilityInfoNotify notify)
	{
		if (OwnerWorld != null && m_RunningType == EAbilityRunningType.OtherClient)
		{
			phaseFSMMgr.OtherClientHandlePhaseChangeNotify(notify.AbilityPhaseChangeInfo);
		}
	}
}
