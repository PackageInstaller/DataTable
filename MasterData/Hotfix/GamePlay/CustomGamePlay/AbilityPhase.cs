#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class AbilityPhase : IAbilityPhase, IResetable
{
	private int _abilityPhaseID;

	private AbilityPhaseConfig _tbConfig;

	private AbilityPhaseCfg _mCfg;

	private uint _ownerEntityID;

	private int _abilityID;

	private World _ownerWorld;

	private bool IsServerBot;

	protected float LastActiveTime;

	protected float ActiveTimer;

	protected ILogicTimeLineBase? m_ActiveTimelineBase;

	public EventRunnerContext context = new EventRunnerContext();

	private int _netId;

	private EAbilitySlotType _abilitySlotType;

	private bool _HasStopSkillDominate;

	private bool IsEnterMoveState;

	public int AbilityPhaseID => _abilityPhaseID;

	public bool CanAcceptPreInput { get; set; }

	public bool CanBeInterrupted { get; set; }

	public EAbilityPhaseStatus Status { get; private set; }

	public EAbilityPhaseSyncType SyncType { get; private set; }

	public bool IsActivating()
	{
		if (Status != EAbilityPhaseStatus.Active)
		{
			return Status == EAbilityPhaseStatus.WaitNotify;
		}
		return true;
	}

	public void ResetStatus()
	{
		Status = EAbilityPhaseStatus.DeActive;
	}

	public float GetOverrideCDTime()
	{
		return _mCfg.OverrideCdTime;
	}

	public float GetActiveTimer()
	{
		return ActiveTimer;
	}

	public EAbilityPhaseInputType GetInputType()
	{
		return _mCfg.InputType;
	}

	public AbilityPhaseCfg GetPhaseCfg()
	{
		return _mCfg;
	}

	public float GetActiveTime()
	{
		return ActiveTimer;
	}

	public EAbilityPhaseCancelType GetCancelType()
	{
		return (EAbilityPhaseCancelType)(_tbConfig?.EventCancelType ?? 0);
	}

	public float GetTimelineLength()
	{
		return m_ActiveTimelineBase?.Length ?? 0f;
	}

	public void Init(World world, int abilityPhaseID, uint ownerEntityID, int AbilityId, int netId, EAbilitySlotType abilitySlotType, bool isLastPhase)
	{
		_tbConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAbilityPhaseConfig.Get(abilityPhaseID);
		if (_tbConfig == null)
		{
			Log.Error($"[AbilityPhase] AbilityPhase doesn't contains AbilityPhase{abilityPhaseID}, Please Check");
			return;
		}
		Status = EAbilityPhaseStatus.Init;
		_abilityPhaseID = abilityPhaseID;
		_ownerEntityID = ownerEntityID;
		_ownerWorld = world;
		CanAcceptPreInput = false;
		CanBeInterrupted = false;
		context.Init(this);
		_netId = netId;
		_abilitySlotType = abilitySlotType;
		_HasStopSkillDominate = false;
		_mCfg.Init(_tbConfig);
		_abilityID = AbilityId;
		InitActiveSkillAction();
		InitTimeline();
		Status = EAbilityPhaseStatus.DeActive;
		Entity entity = _ownerWorld.GetEntity(_ownerEntityID);
		if (entity == null)
		{
			Log.Error($"[AbilityPhase] AbilityPhase {abilityPhaseID} cannot find entity {_ownerEntityID}, Please Check");
			return;
		}
		IsServerBot = world.IsRunningDedicatedServer() && entity.HasTag(35);
		if (world.IsRunningDedicatedServer())
		{
			EAbilityPhaseInputType inputType = GetInputType();
			bool flag = ((inputType == EAbilityPhaseInputType.Default || inputType == EAbilityPhaseInputType.Duration) ? true : false);
			if (flag & isLastPhase)
			{
				SyncType = EAbilityPhaseSyncType.Server_NoNotify;
			}
			else
			{
				SyncType = EAbilityPhaseSyncType.Server_Notify;
			}
		}
		else if (entity.IsAutonomousEntity(_ownerWorld) || _ownerWorld.IsStandalone)
		{
			SyncType = EAbilityPhaseSyncType.AutonomousClient;
		}
		else
		{
			EAbilityPhaseInputType inputType = GetInputType();
			bool flag = ((inputType == EAbilityPhaseInputType.Default || inputType == EAbilityPhaseInputType.Duration) ? true : false);
			if (flag & isLastPhase)
			{
				SyncType = EAbilityPhaseSyncType.OtherClient_NoWait;
			}
			else
			{
				SyncType = EAbilityPhaseSyncType.OtherClient_Wait;
			}
		}
	}

	public void Reset()
	{
		_abilityPhaseID = 0;
		_tbConfig = null;
		_mCfg = default;
		CanAcceptPreInput = false;
		CanBeInterrupted = false;
		_ownerEntityID = 0u;
		_ownerWorld = null;
		Status = EAbilityPhaseStatus.None;
		SyncType = EAbilityPhaseSyncType.AutonomousClient;
		IsServerBot = false;
		_abilityID = 0;
		LastActiveTime = 0f;
		ActiveTimer = 0f;
		IsEnterMoveState = false;
		if (m_ActiveTimelineBase != null)
		{
			m_ActiveTimelineBase.UnRegisterOnCompleteEvent(OnTimelineExecuteComplete);
			CommonObjectPool.Instance().RecycleToPool(ref m_ActiveTimelineBase);
			m_ActiveTimelineBase = null;
		}
		context.Reset();
	}

	private void OnTimelineExecuteComplete(FLogicTimelineCompleteEventInfo completeEventInfo)
	{
		if (SyncType == EAbilityPhaseSyncType.OtherClient_Wait)
		{
			Status = EAbilityPhaseStatus.WaitNotify;
			return;
		}
		OnDeActivePhase();
		Status = EAbilityPhaseStatus.Succ;
	}

	public void OnEnterPhase()
	{
		OnActivePhase();
	}

	private void InitActiveSkillAction()
	{
		if (_tbConfig != null)
		{
			_ = _ownerWorld;
		}
	}

	private void InitTimeline()
	{
		if (_tbConfig != null && _ownerWorld != null && !string.IsNullOrEmpty(_tbConfig.ActiveExecuteTimeline))
		{
			FTimelineContext timelineContext = new FTimelineContext
			{
				CasterEntityID = _ownerEntityID,
				OwnerEntityID = _ownerEntityID,
				AbilityID = _abilityID
			};
			m_ActiveTimelineBase = AbilityUtils.GetAbilityLogicTimelineBaseWithContext(_ownerWorld, _tbConfig.ActiveExecuteTimeline, timelineContext, this);
			if (m_ActiveTimelineBase != null && _mCfg.SkillDeActiveType == EAbilityDeActiveType.SkillActionFinish)
			{
				m_ActiveTimelineBase.RegisterOnCompleteEvent(OnTimelineExecuteComplete);
			}
		}
	}

	public void OnActivePhase()
	{
		if (_ownerWorld != null && _tbConfig != null)
		{
			LastActiveTime = (float)_ownerWorld.CommandFrame * _ownerWorld.ConstantCommandFrameInterval;
			Status = EAbilityPhaseStatus.Active;
			ActiveTimer = 0f;
			IsEnterMoveState = false;
			ActiveAddPassiveGroup();
			ActiveSkillAction();
			ActiveTimeline();
			if (_tbConfig != null && _ownerWorld != null && _mCfg.SkillDeActiveType == EAbilityDeActiveType.SkillActionFinish && m_ActiveTimelineBase == null)
			{
				TryCancel();
			}
		}
	}

	private void ActiveAddPassiveGroup()
	{
		if (_tbConfig != null && _ownerWorld != null && (_ownerWorld.IsRunningDedicatedServer() || _ownerWorld.IsStandalone))
		{
			List<int> activePassiveGroup = _tbConfig.ActivePassiveGroup;
			for (int i = 0; i < activePassiveGroup.Count; i++)
			{
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = _ownerEntityID;
				passiveGroupFromParams.TargetEntityID = _ownerEntityID;
				passiveGroupFromParams.PassiveGroupID = activePassiveGroup[i];
				PassiveGroupFromParams pParams = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(_ownerWorld, pParams);
			}
		}
	}

	private void ActiveSkillAction()
	{
		if (_tbConfig == null || _ownerWorld == null)
		{
			return;
		}
		FSkillActionExecuteParam executeParam = new FSkillActionExecuteParam
		{
			SkillActionExecuteWay = ESkillActionExecuteWay.Ability,
			AbilityPhase = this
		};
		TbSkillActionConfig tbSkillActionConfig = _ownerWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbSkillActionConfig;
		for (int i = 0; i < _tbConfig.ActiveSkillActionList.Count; i++)
		{
			int key = _tbConfig.ActiveSkillActionList[i];
			if (tbSkillActionConfig.DataMap.TryGetValue(key, out var value))
			{
				PassiveSkillUtils.ExcuteSkillAction(_ownerWorld, _ownerEntityID, _ownerEntityID, _ownerEntityID, value, executeParam);
			}
		}
	}

	private void ActiveTimeline()
	{
		m_ActiveTimelineBase?.SetRunnerContext(context);
		m_ActiveTimelineBase?.PlayFromStart(_ownerWorld);
	}

	public void TryCancel()
	{
		CancelTimeline();
		OnDeActivePhase();
	}

	private void StopSkillDominateState()
	{
		if (!_HasStopSkillDominate && _abilitySlotType == EAbilitySlotType.BigSkill)
		{
			WeaponManagerUtil.SetIsSkillDominateState(_ownerWorld, _ownerWorld.GetEntity(_ownerEntityID), isSkillDominate: false);
		}
	}

	private void CancelTimeline()
	{
		if (m_ActiveTimelineBase != null && _ownerWorld != null)
		{
			m_ActiveTimelineBase.Stop(_ownerWorld);
		}
	}

	public void Execute()
	{
		if (_tbConfig == null || _ownerWorld == null)
		{
			Status = EAbilityPhaseStatus.Cancel;
			return;
		}
		ActiveTimer += _ownerWorld.CurrentFrameCommandFrameInterval;
		CanAcceptPreInput = ActiveTimer >= _mCfg.AcceptPreInputTimeReverse;
		CanBeInterrupted = ActiveTimer >= _mCfg.SkillLogicTime;
		if (CanBeInterrupted)
		{
			StopSkillDominateState();
		}
		if (_mCfg.MaxDurationTime > 0f && ActiveTimer >= _mCfg.MaxDurationTime)
		{
			EndSkill(isSucc: true);
		}
		else if (_mCfg.InputType == EAbilityPhaseInputType.WaitMoveConfig && (SyncType == EAbilityPhaseSyncType.AutonomousClient || IsServerBot))
		{
			ExecuteCheckMoveConfig();
		}
	}

	private void ExecuteCheckMoveConfig()
	{
		Entity entity = _ownerWorld.GetEntity(_ownerEntityID);
		if (entity != null)
		{
			int byIndex = _tbConfig.InputTypeParamB.GetByIndex(0);
			int byIndex2 = _tbConfig.InputTypeParamB.GetByIndex(1);
			MoveFSMState_Base moveFSMState_Base = null;
			uint valueOrDefault = (((byIndex2 != 0) ? MoveUtil.GetCurrentMoveState(entity) : MoveUtil.GetCurrentAdditiveMoveState(entity))?.MovementConfigBase?.moveConfigID).GetValueOrDefault();
			if (valueOrDefault == byIndex && !IsEnterMoveState)
			{
				IsEnterMoveState = true;
			}
			else if (valueOrDefault != byIndex && IsEnterMoveState)
			{
				FillPredictionKeyClient(EAbilityInputAction.ClientPhaseConfirm);
				EndSkill(isSucc: true);
			}
		}
	}

	public void HandleInput(EAbilityInputAction inputAction)
	{
		EAbilityPhaseSyncType syncType = SyncType;
		if ((uint)syncType <= 2u)
		{
			switch (_mCfg.InputType)
			{
			case EAbilityPhaseInputType.Prepare:
			case EAbilityPhaseInputType.Charge:
				HandleInput_PrepareOrCharge(inputAction);
				break;
			case EAbilityPhaseInputType.ClickCancel:
				HandleInput_ClickCancel(inputAction);
				break;
			case EAbilityPhaseInputType.WaitMoveConfig:
				HandleInput_WaitMoveConfig(inputAction);
				break;
			case EAbilityPhaseInputType.Duration:
				break;
			}
		}
	}

	private void HandleInput_PrepareOrCharge(EAbilityInputAction inputAction)
	{
		if (IsChargeFinish(inputAction))
		{
			EndSkill(isSucc: true);
			if (SyncType == EAbilityPhaseSyncType.AutonomousClient)
			{
				FillPredictionKeyClient(inputAction);
			}
		}
		else if (IsChargeCancel(inputAction))
		{
			EndSkill(isSucc: false);
			if (SyncType == EAbilityPhaseSyncType.AutonomousClient)
			{
				FillPredictionKeyClient(inputAction);
			}
		}
	}

	private void HandleInput_ClickCancel(EAbilityInputAction inputAction)
	{
		if (IsChargeCancel(inputAction))
		{
			EndSkill(isSucc: false);
			if (SyncType == EAbilityPhaseSyncType.AutonomousClient)
			{
				FillPredictionKeyClient(inputAction);
			}
		}
	}

	private void HandleInput_WaitMoveConfig(EAbilityInputAction inputAction)
	{
		if (inputAction == EAbilityInputAction.ClientPhaseConfirm)
		{
			EndSkill(isSucc: true);
		}
	}

	private void EndSkill(bool isSucc)
	{
		if (SyncType == EAbilityPhaseSyncType.OtherClient_Wait)
		{
			Status = EAbilityPhaseStatus.WaitNotify;
			return;
		}
		TryCancel();
		Status = (isSucc ? EAbilityPhaseStatus.Succ : EAbilityPhaseStatus.Cancel);
	}

	public void OtherClientEndPhaseByNotify()
	{
		TryCancel();
		Status = EAbilityPhaseStatus.DeActive;
	}

	private bool IsChargeFinish(EAbilityInputAction signal)
	{
		return signal == EAbilityInputAction.ExitPrepare;
	}

	private bool IsChargeCancel(EAbilityInputAction signal)
	{
		return signal == EAbilityInputAction.Cancel;
	}

	private uint AllocPredictionKey(EAbilityInputAction inputAction)
	{
		return AbilityUtils.AllocPredictionKey(_ownerWorld, _ownerEntityID, inputAction, (uint)_netId, _abilitySlotType, isTrigger: false);
	}

	private void FillPredictionKeyClient(EAbilityInputAction inputAction)
	{
		if (!_ownerWorld.IsRunningDedicatedServer() && !_ownerWorld.IsStandalone)
		{
			AbilityUtils.FillPredictionKeyClient(_ownerWorld, _ownerEntityID, AllocPredictionKey(inputAction));
		}
	}

	public void OnDeActivePhase()
	{
		DeActiveRemovePassiveGroup();
		StopSkillDominateState();
		Status = EAbilityPhaseStatus.Cancel;
		ActiveTimer = 0f;
		IsEnterMoveState = false;
	}

	private void DeActiveRemovePassiveGroup()
	{
		if (_tbConfig != null && _ownerWorld != null && (_ownerWorld.IsRunningDedicatedServer() || _ownerWorld.IsStandalone))
		{
			List<int> removePassiveGroupWhenDeActive = _tbConfig.RemovePassiveGroupWhenDeActive;
			for (int i = 0; i < removePassiveGroupWhenDeActive.Count; i++)
			{
				PassiveSkillUtils.RemovePassiveSkillGroup(_ownerWorld, _ownerEntityID, _ownerEntityID, removePassiveGroupWhenDeActive[i]);
			}
		}
	}

	public void OnLeavePhase()
	{
		StopSkillDominateState();
	}
}
