#define LOG_PUBLISH
#define LOG_WARNING
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg;
using cfg.GamePlay;
using cfg.common;

namespace CSnap.Gameplay;

public class InteractEntityActor4Common : IInteractHandler
{
	public CombatActorInteract mCombatActor;

	private Entity OwnerEntity;

	private World World;

	private TPSBaseEntityActor entityActor;

	private IGameObjectOperate GameObjectOperate;

	protected long mStateVFXIndex;

	protected uint? mDirectionIndex;

	public List<int> hudIdList = new List<int>();

	protected TPSBaseEntityActor EntityActor => entityActor;

	protected CombatActorInteract RealCombatActor => mCombatActor;

	public void InitInteractHandler(World world, CombatActorInteract combatActor, Entity entity, TPSBaseEntityActor actor)
	{
		World = world;
		mCombatActor = combatActor;
		OwnerEntity = entity;
		entityActor = actor;
		GameObjectOperate = actor as IGameObjectOperate;
		if (hudIdList == null)
		{
			hudIdList = new List<int>();
		}
	}

	public void OnShutDown_Handler()
	{
		if (hudIdList.Count > 0 && LevelUtils.ChecKWorldValid(World))
		{
			World.GetService<IMessageSystem>("MessageService").DoBroadCast(31009u, OwnerEntity.ID);
		}
		hudIdList = null;
		World = null;
		mCombatActor = null;
		OwnerEntity = null;
		entityActor = null;
		GameObjectOperate = null;
	}

	public void OnHandleTriggered(Entity _handlingCollector, int _handleStateId, float _startTime)
	{
		if (World.IsRunningClient())
		{
			OnHandleTriggered_Client(_handlingCollector, _handleStateId, _startTime);
		}
		if (World.IsRunningDedicatedServer() || World.IsRunningSimlateDedicatedServer() || World.IsStandalone)
		{
			OnHandleTriggered_Server(_handlingCollector, _handleStateId, _startTime);
		}
	}

	public void OnHandleSucceed(Entity _handlingCollector, int _handleStateId, float _startTime)
	{
		if (World.IsRunningClient())
		{
			OnHandleSucceed_Client(_handlingCollector, _handleStateId, _startTime);
		}
		if (World.IsRunningDedicatedServer() || World.IsRunningSimlateDedicatedServer() || World.IsStandalone)
		{
			OnHandleSucceed_Server(_handlingCollector, _handleStateId, _startTime);
		}
	}

	public void OnHandleInterrupt(Entity _handlingCollector, int _handleStateId, float _startTime, float _handlingStartTime)
	{
		if (World.IsRunningClient())
		{
			OnHandleInterrupt_Client(_handlingCollector, _handleStateId, _startTime, _handlingStartTime);
		}
		if (World.IsRunningDedicatedServer() || World.IsRunningSimlateDedicatedServer() || World.IsStandalone)
		{
			OnHandleInterrupt_Server(_handlingCollector, _handleStateId, _startTime, _handlingStartTime);
		}
	}

	public void OnHandleStateEnter(InteractHandleState _handleStateXls, float _startTime, int oldValue)
	{
		if (World.IsRunningClient())
		{
			OnHandleStateEnter_Client(_handleStateXls, _startTime, oldValue);
		}
		if (World.IsRunningDedicatedServer() || World.IsRunningSimlateDedicatedServer() || World.IsStandalone)
		{
			OnHandleStateEnter_Server(_handleStateXls, _startTime, oldValue);
		}
	}

	public void OnHandleStateExit(InteractHandleState _handleStateXls, float _startTime)
	{
		if (World.IsRunningClient())
		{
			OnHandleStateExit_Client(_handleStateXls, _startTime);
		}
		if (World.IsRunningDedicatedServer() || World.IsRunningSimlateDedicatedServer() || World.IsStandalone)
		{
			OnHandleStateExit_Server(_handleStateXls, _startTime);
		}
	}

	public void OnExcuteDeath(bool _forceDestroy, float _startTime)
	{
		if (World.IsRunningClient())
		{
			OnExcuteDeath_Client(_forceDestroy, _startTime);
		}
		if (World.IsRunningDedicatedServer() || World.IsRunningSimlateDedicatedServer() || World.IsStandalone)
		{
			OnExcuteDeath_Server(_forceDestroy, _startTime);
		}
	}

	public void OnDelayDeathEnd()
	{
		if (World.IsRunningClient())
		{
			OnDelayDeathEnd_Client();
		}
		if (World.IsRunningDedicatedServer() || World.IsRunningSimlateDedicatedServer() || World.IsStandalone)
		{
			OnDelayDeathEnd_Server();
		}
	}

	public void OnSetMultiHandleData(uint _handlingCollectorId, VersionList<InteractMultiHandleData> data)
	{
		if (World.IsRunningClient())
		{
			OnSetMultiHandleData_Client(_handlingCollectorId, data);
		}
		if (!World.IsRunningDedicatedServer() && !World.IsRunningSimlateDedicatedServer())
		{
			_ = World.IsStandalone;
		}
	}

	public void OnSetMultiHandleInterrupt(uint _handlingCollectorId, int TeamId, float CurrentProcess, List<uint> CurrentHandleList, float LastHandleTime)
	{
		if (World.IsRunningClient())
		{
			OnSetMultiHandleInterrupt_Client(_handlingCollectorId, TeamId, CurrentProcess, CurrentHandleList, LastHandleTime);
		}
		if (!World.IsRunningDedicatedServer() && !World.IsRunningSimlateDedicatedServer())
		{
			_ = World.IsStandalone;
		}
	}

	public void OnSetMultiHandleTrigger(uint _handlingCollectorId, int TeamId, float CurrentProcess, List<uint> CurrentHandleList, float LastHandleTime)
	{
		if (World.IsRunningClient())
		{
			OnSetMultiHandleTrigger_Client(_handlingCollectorId, TeamId, CurrentProcess, CurrentHandleList, LastHandleTime);
		}
		if (!World.IsRunningDedicatedServer() && !World.IsRunningSimlateDedicatedServer())
		{
			_ = World.IsStandalone;
		}
	}

	public void OnHandleTriggered_Client(Entity _handlingCollector, int _handleStateId, float _startTime)
	{
		if (_handlingCollector == null)
		{
			return;
		}
		IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
		if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.SurvivalTeammate))
		{
			InteractNetDataComponent component = OwnerEntity.GetComponent<InteractNetDataComponent>();
			service.DoBroadCast(31003u, EInteractRescueEvent.Start, _handlingCollector.ID, component.SpawnerId);
		}
		uint localRoleEntityId = World.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		InteractNotifyTeamHandleUI(localRoleEntityId, _handleStateId);
		if (GamePlayStaticUtils.CheckIsLocalRole(World, _handlingCollector.ID))
		{
			if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.SurvivalTeammate) && (World.IsRunningDedicatedServer() || World.IsStandalone))
			{
				MoveStateEnterCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<MoveStateEnterCommandArgs>();
				oneObject.Init(6);
				PassiveSkillUtils.DoCommand(World, _handlingCollector.ID, _handlingCollector.ID, CommandID.EOnMoveStateEnter, oneObject);
			}
			InteractNotifyHandleUI(_handlingCollector, _handleStateId, _startTime, EInteractHanlingEventNotifyType.Triggered);
		}
	}

	public void OnHandleSucceed_Client(Entity _handlingCollector, int _handleStateId, float _startTime)
	{
		if (_handlingCollector == null)
		{
			return;
		}
		IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
		if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.SurvivalTeammate))
		{
			InteractNetDataComponent component = OwnerEntity.GetComponent<InteractNetDataComponent>();
			service.DoBroadCast(31003u, EInteractRescueEvent.Succeed, _handlingCollector.ID, component.SpawnerId);
		}
		uint localRoleEntityId = World.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		InteractNotifyTeamHandleUI(localRoleEntityId, _handleStateId);
		if (!GamePlayStaticUtils.CheckIsLocalRole(World, _handlingCollector.ID))
		{
			return;
		}
		if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.SurvivalTeammate) && (World.IsRunningDedicatedServer() || World.IsStandalone))
		{
			MoveStateExitCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<MoveStateExitCommandArgs>();
			oneObject.Init(6);
			PassiveSkillUtils.DoCommand(World, _handlingCollector.ID, _handlingCollector.ID, CommandID.EOnMoveStateExit, oneObject);
		}
		InteractHandleState handleStateXls = RealCombatActor.GetHandleStateXls();
		if (handleStateXls.HandleSuccessEvent.Count > 0)
		{
			foreach (int item in handleStateXls.HandleSuccessEvent)
			{
				InteractStateAttach interactStateAttach = GameConfigManager.GetTables(World).TbInteractStateAttach.Get(item);
				if (interactStateAttach == null)
				{
					Log.Error($"[交互物Log]HandleSuccessEvent Not Find In AttachXls!!! HandleStateId : {_handleStateId} EventId : {item}");
					continue;
				}
				RealDoStateAttachAction_Client(interactStateAttach);
				if (!string.IsNullOrEmpty(interactStateAttach.TriggerSoundEffect))
				{
					AudioUtil.PostEvent(World, interactStateAttach.TriggerSoundEffect, mCombatActor.GetLogicPos());
				}
			}
		}
		InteractNotifyHandleUI(_handlingCollector, _handleStateId, _startTime, EInteractHanlingEventNotifyType.Succeed);
	}

	public void OnHandleInterrupt_Client(Entity _handlingCollector, int _handleStateId, float _startTime, float _handlingStartTime)
	{
		if (_handlingCollector == null)
		{
			return;
		}
		IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
		if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.SurvivalTeammate))
		{
			InteractNetDataComponent component = OwnerEntity.GetComponent<InteractNetDataComponent>();
			service.DoBroadCast(31003u, EInteractRescueEvent.Interrupt, _handlingCollector.ID, component.SpawnerId);
		}
		uint localRoleEntityId = World.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		InteractNotifyTeamHandleUI(localRoleEntityId, _handleStateId);
		if (GamePlayStaticUtils.CheckIsLocalRole(World, _handlingCollector.ID))
		{
			if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.SurvivalTeammate) && (World.IsRunningDedicatedServer() || World.IsStandalone))
			{
				MoveStateExitCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<MoveStateExitCommandArgs>();
				oneObject.Init(6);
				PassiveSkillUtils.DoCommand(World, _handlingCollector.ID, _handlingCollector.ID, CommandID.EOnMoveStateExit, oneObject);
			}
			InteractNotifyHandleUI(_handlingCollector, _handleStateId, _startTime, EInteractHanlingEventNotifyType.Interrupt);
		}
	}

	public void OnHandleStateEnter_Client(InteractHandleState _handleStateXls, float _startTime, int oldValue)
	{
		if (_handleStateXls == null)
		{
			return;
		}
		if (_handleStateXls.EnterEffect.Count > 0)
		{
			int num = _handleStateXls.EnterEffect.get_Item(0);
			if (_handleStateXls.EnterEffect.Count >= 3)
			{
				uint num2 = 0u;
				InteractOccupyComponent component = OwnerEntity.GetComponent<InteractOccupyComponent, Game>();
				num2 = ((component == null) ? TeamUtils.GetTeamGroupId(World, OwnerEntity) : ((component.OccupiedTeamId > 0) ? ((uint)component.OccupiedTeamId) : 0u));
				if (num2 != 0)
				{
					num = ((!TeamUtils.IsLocalTeamMate(World, num2)) ? _handleStateXls.EnterEffect.get_Item(1) : _handleStateXls.EnterEffect.get_Item(0));
				}
				else
				{
					num = _handleStateXls.EnterEffect.get_Item(2);
				}
			}
			TBVFXBean tBVFXBean = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TBVFXConfig.Get(num);
			if (tBVFXBean != null)
			{
				VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
				oneObject.VFXTypeId = 0u;
				oneObject.VFXIndexId = num;
				List<float> effectShift = _handleStateXls.EffectShift;
				int count = effectShift.Count;
				float3 v = new float3((count == 0) ? 0f : effectShift.get_Item(0), (count < 2) ? 0f : effectShift.get_Item(1), (count < 3) ? 0f : effectShift.get_Item(2));
				v = (EntityActor.transform.rotation * v.ToVector3()).ToFloat3();
				oneObject.Position = EntityActor.transform.position.ToFloat3() + v;
				oneObject.Rotation = (EntityActor.transform.rotation.eulerAngles * (MathF.PI / 180f)).ToQuaternion();
				oneObject.SpawnerEntityId = OwnerEntity.ID;
				InteractNetDataComponent component2 = OwnerEntity.GetComponent<InteractNetDataComponent>();
				oneObject.Scale = component2.Scale * component2.EffectScaleRatio;
				mStateVFXIndex = VFXUtils.SpawnAsyncVFX(World, oneObject);
				if (!tBVFXBean.DespawnType.Contains(EDespawnType.WithSpawnerDead))
				{
					mStateVFXIndex = 0L;
				}
			}
		}
		if (!string.IsNullOrEmpty(_handleStateXls.EnterAudio) && oldValue > 0)
		{
			AudioUtil.PostEvent(World, _handleStateXls.EnterAudio, mCombatActor.GetLogicPos());
		}
		IMessageSystem messageSystem = World?.GetService<IMessageSystem>("MessageService");
		if (_handleStateXls.EnterTips > 0)
		{
			messageSystem.DoBroadCast(31010u, _handleStateXls.EnterTips);
		}
		if (_handleStateXls.EnterGuide > 0 && !mDirectionIndex.HasValue)
		{
			IDirectionGuideService service = World.GetService<IDirectionGuideService>("DirectionGuideService");
			DirectionGuideSpawnData _spawnData = new DirectionGuideSpawnData
			{
				NavigationId = _handleStateXls.EnterGuide,
				LevelType = EDirectionGuideLevelType.Interact,
				TargetEntityId = OwnerEntity.ID
			};
			mDirectionIndex = service.AddDirectionGuide(World, ref _spawnData)?.Index;
		}
		if (!string.IsNullOrEmpty(_handleStateXls.EnterAnim))
		{
			int num3 = ((oldValue <= 0) ? 1 : 0);
			GameObjectOperate.PlayAnim(_handleStateXls.EnterAnim, num3);
		}
		DoStateAttachAction_Client();
		if (RealCombatActor.CheckHandleStateDead())
		{
			InteractUtils.DestroyInteract(World, OwnerEntity.ID, (int)(RealCombatActor.GetInstanceXls().DeadDelayDestroy * 30f));
			if (RealCombatActor.GetInstanceXls().ShowMap > 0)
			{
				messageSystem.DoBroadCast(6512u, OwnerEntity.ID);
			}
			InteractInstance instanceXls = RealCombatActor.GetInstanceXls();
			if (instanceXls.DeadEffectId > 0)
			{
				InteractNetDataComponent component3 = OwnerEntity.GetComponent<InteractNetDataComponent>();
				VFXBaseSpawnParam oneObject2 = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
				oneObject2.VFXTypeId = 0u;
				oneObject2.VFXIndexId = instanceXls.DeadEffectId;
				oneObject2.Position = EntityActor.transform.position.ToFloat3();
				oneObject2.Rotation = EntityActor.transform.rotation.eulerAngles.ToQuaternion();
				oneObject2.Scale = component3.Scale * component3.EffectScaleRatio;
				World.GetSingletonComponent<InteractDestroyComponent>().AddWaitVFX(World.CommandFrame + (uint)RealCombatActor.GetInstanceXls().DeadDelayDestroy * 30, oneObject2);
			}
		}
	}

	public void OnHandleStateExit_Client(InteractHandleState _handleStateXls, float _startTime)
	{
		if (_handleStateXls == null)
		{
			return;
		}
		if (mStateVFXIndex > 0)
		{
			VFXUtils.DeSpawnVFX(World, mStateVFXIndex);
			mStateVFXIndex = 0L;
		}
		if (LevelUtils.ChecKWorldValid(World))
		{
			if (mDirectionIndex.HasValue)
			{
				World.GetService<IDirectionGuideService>("DirectionGuideService").RemoveDirectionGuideByIndex(World, mDirectionIndex.Value);
			}
			if (!string.IsNullOrEmpty(_handleStateXls.ExitAudio))
			{
				AudioUtil.PostEvent(World, _handleStateXls.ExitAudio, mCombatActor.GetLogicPos());
			}
		}
		mDirectionIndex = null;
		InteractHandleStateComponent component = OwnerEntity.GetComponent<InteractHandleStateComponent>();
		if (component != null)
		{
			component.HandlePlayerItemRequiredList.Clear();
			component.HandleTeamItemRequiredList.Clear();
			component.HandleTeamScoreRequired = 0;
			component.HandleTeamScoreTipsId = 0;
			component.HandlePlayerPassiveRequiredList = null;
		}
	}

	public void OnExcuteDeath_Client(bool _forceDestroy, float _startTime)
	{
		if (LevelUtils.ChecKWorldValid(World))
		{
			World.GetService<IMessageSystem>("MessageService").DoBroadCast(31006u, OwnerEntity.ID);
		}
	}

	public void OnDelayDeathEnd_Client()
	{
	}

	protected void DoStateAttachAction_Client()
	{
		if (hudIdList.Count != 0)
		{
			World.GetService<IMessageSystem>("MessageService").DoBroadCast(31009u, OwnerEntity.ID);
			hudIdList.Clear();
		}
		List<InteractStateAttach> curStateAttachActionList = RealCombatActor.GetCurStateAttachActionList();
		if (curStateAttachActionList == null)
		{
			return;
		}
		foreach (InteractStateAttach item in curStateAttachActionList)
		{
			RealDoStateAttachAction_Client(item);
		}
	}

	protected void RealDoStateAttachAction_Client(InteractStateAttach _interactStateAttachXls)
	{
		if (!string.IsNullOrEmpty(_interactStateAttachXls.ChangeClientRes))
		{
			GameObjectOperate.CreateCheckGameObject(_interactStateAttachXls.ChangeClientRes);
		}
		GameObjectOperate.SetPrefabSilence(_interactStateAttachXls.Silence);
		SwitchCommonStateAttachAction_Client(_interactStateAttachXls.CommonEvent, _interactStateAttachXls.CommonEventIntParam, null);
		IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
		if (_interactStateAttachXls.TimeChangeState.Count >= 3)
		{
			int num = _interactStateAttachXls.TimeChangeState.get_Item(2);
			if (num != 0)
			{
				hudIdList.Add(num);
				Interact3DUIDataComponent component = OwnerEntity.GetComponent<Interact3DUIDataComponent, Game>();
				if (component != null)
				{
					InteractHandleStateComponent component2 = OwnerEntity.GetComponent<InteractHandleStateComponent>();
					component.StartTime = component2.EnterStateTime;
					component.TotalTime = (float)_interactStateAttachXls.TimeChangeState.get_Item(0) * 0.001f;
					component.ShowsSceneIcon = _interactStateAttachXls.ShowsSceneIcon;
					service.DoBroadCast(31008u, OwnerEntity.ID, num, EntityActor.transform);
				}
			}
		}
		if (_interactStateAttachXls.ARAMBuffTips > 0)
		{
			Entity entity = World.GetEntity((OwnerEntity.GetComponent<InteractHandleStateComponent>()?.LastHandleSuccessEntityId).Value);
			if (entity != null)
			{
				bool flag = TeamUtils.IsTeamMate(entity, PawnUtil.LocalRoleEntity(World));
				World.GetService<IMessageSystem>("MessageService").DoBroadCast(32002u, _interactStateAttachXls.ARAMBuffTips, flag ? 925 : 926);
			}
		}
		service.DoBroadCast(6511u, OwnerEntity.ID, _interactStateAttachXls.Id, false);
	}

	protected void SwitchCommonStateAttachAction_Client(EInteractCommonAttachActionType _commonEventType, List<int> _paramList, Entity _handleCollector)
	{
		switch (_commonEventType)
		{
		case EInteractCommonAttachActionType.SurvivalTeammate:
		{
			InteractHandleStateComponent component3 = OwnerEntity.GetComponent<InteractHandleStateComponent>();
			if (GamePlayStaticUtils.CheckIsLocalRole(World, component3.LastHandleSuccessEntityId))
			{
				InteractNetDataComponent component4 = OwnerEntity.GetComponent<InteractNetDataComponent>();
				PawnUtil.RespawnOtherEntity(World, component3.LastHandleSuccessEntityId, component4.SpawnerId, FreeRespawn: true);
			}
			break;
		}
		case EInteractCommonAttachActionType.PlayerItemRequired:
		{
			InteractHandleStateComponent component3 = OwnerEntity.GetComponent<InteractHandleStateComponent>();
			List<int> handlePlayerItemRequiredList = component3.HandlePlayerItemRequiredList;
			for (int i = 0; i < _paramList.Count && i + 2 < _paramList.Count; i += 3)
			{
				handlePlayerItemRequiredList.Add(_paramList.get_Item(i));
				handlePlayerItemRequiredList.Add(_paramList.get_Item(i + 1));
				handlePlayerItemRequiredList.Add(_paramList.get_Item(i + 2));
			}
			break;
		}
		case EInteractCommonAttachActionType.TeamItemRequired:
		{
			InteractHandleStateComponent component3 = OwnerEntity.GetComponent<InteractHandleStateComponent>();
			List<int> handleTeamItemRequiredList = component3.HandleTeamItemRequiredList;
			for (int j = 0; j < _paramList.Count && j + 2 < _paramList.Count; j += 3)
			{
				handleTeamItemRequiredList.Add(_paramList.get_Item(j));
				handleTeamItemRequiredList.Add(_paramList.get_Item(j + 1));
				handleTeamItemRequiredList.Add(_paramList.get_Item(j + 2));
			}
			break;
		}
		case EInteractCommonAttachActionType.TeamScoreRequired:
			if (_paramList.Count >= 2)
			{
				InteractHandleStateComponent component3 = OwnerEntity.GetComponent<InteractHandleStateComponent>();
				component3.HandleTeamScoreRequired = _paramList.get_Item(0);
				component3.HandleTeamScoreTipsId = _paramList.get_Item(1);
			}
			break;
		case EInteractCommonAttachActionType.PlayerPassiveRequired:
			if (_paramList.Count >= 2)
			{
				InteractHandleStateComponent component3 = OwnerEntity.GetComponent<InteractHandleStateComponent>();
				component3.HandlePlayerPassiveRequiredList = _paramList;
			}
			break;
		case EInteractCommonAttachActionType.OpenDriftPlatformUI:
			if (_paramList.Count >= 1)
			{
				InteractCommonParam_InteractUI args = new InteractCommonParam_InteractUI
				{
					UIId = _paramList.get_Item(0),
					StartTime = 0f
				};
				World.GetService<IMessageSystem>("MessageService").DoBroadCast(31005u, OwnerEntity.ID, args);
			}
			break;
		case EInteractCommonAttachActionType.MoveConfig:
		{
			if (_handleCollector == null || _paramList.Count == 0)
			{
				break;
			}
			MovementConfigBase moveConfigById = MoveUtil.GetMoveConfigById(World, _paramList.get_Item(0));
			if (null == moveConfigById)
			{
				break;
			}
			if (moveConfigById.isAdditiveMove)
			{
				EAdditiveMoveState eMoveState = (EAdditiveMoveState)moveConfigById.eMoveState;
				if (eMoveState != EAdditiveMoveState.CustomVelocity && eMoveState == EAdditiveMoveState.ProceduralMove)
				{
					InteractJumpPlanComponent component = OwnerEntity.GetComponent<InteractJumpPlanComponent>();
					if (component != null)
					{
						int passiveGroupId = ((_paramList.Count > 1) ? _paramList.get_Item(1) : (-1));
						TryTriggerCustomDisplacementCurveMove(_handleCollector, moveConfigById, component.JumpScale, component.JumpDuration, passiveGroupId);
					}
				}
				break;
			}
			switch ((EMoveState)moveConfigById.eMoveState)
			{
			case EMoveState.DashMove:
			case EMoveState.MonsterProceduralMove:
			case EMoveState.CommonProceduralMove:
			{
				InteractJumpPlanComponent component2 = OwnerEntity.GetComponent<InteractJumpPlanComponent>();
				if (component2 != null)
				{
					int passiveGroupId2 = ((_paramList.Count > 1) ? _paramList.get_Item(1) : (-1));
					TryTriggerCustomDisplacementCurveMove(_handleCollector, moveConfigById, component2.JumpScale, component2.JumpDuration, passiveGroupId2);
				}
				break;
			}
			case EMoveState.AbilityJump:
			case EMoveState.DropMove:
			case EMoveState.Fly:
			case EMoveState.CustomVelocity:
				break;
			}
			break;
		}
		}
	}

	public void OnSetMultiHandleData_Client(uint _handlingCollectorId, VersionList<InteractMultiHandleData> data)
	{
		OwnerEntity.GetComponent<InteractHandleStateComponent>().HandlingTeamList = data;
	}

	public void OnSetMultiHandleInterrupt_Client(uint _handlingCollectorId, int TeamId, float CurrentProcess, List<uint> CurrentHandleList, float LastHandleTime)
	{
		if (TeamId < 0)
		{
			return;
		}
		InteractHandleStateComponent component = OwnerEntity.GetComponent<InteractHandleStateComponent>();
		for (int i = 0; i < component.HandlingTeamList.Count; i++)
		{
			InteractMultiHandleData interactMultiHandleData = component.HandlingTeamList.get_Item(i);
			if (interactMultiHandleData.TeamId == TeamId)
			{
				if (LastHandleTime == 0f && CurrentProcess == 0f && CurrentHandleList.Count == 0)
				{
					component.HandlingTeamList.RemoveAt(i);
					break;
				}
				interactMultiHandleData.CurrentProcess = CurrentProcess;
				interactMultiHandleData.CurrentHandleList = CurrentHandleList;
				interactMultiHandleData.LastHandleTime = LastHandleTime;
				break;
			}
		}
	}

	public void OnSetMultiHandleTrigger_Client(uint _handlingCollectorId, int TeamId, float CurrentProcess, List<uint> CurrentHandleList, float LastHandleTime)
	{
		if (TeamId < 0)
		{
			return;
		}
		InteractHandleStateComponent component = OwnerEntity.GetComponent<InteractHandleStateComponent>();
		for (int i = 0; i < component.HandlingTeamList.Count; i++)
		{
			InteractMultiHandleData value = component.HandlingTeamList.get_Item(i);
			if (value.TeamId == TeamId)
			{
				value.CurrentProcess = CurrentProcess;
				value.CurrentHandleList = CurrentHandleList;
				value.LastHandleTime = LastHandleTime;
				component.HandlingTeamList.set_Item(i, value);
				return;
			}
		}
		component.HandlingTeamList.Add(new InteractMultiHandleData
		{
			TeamId = (uint)TeamId,
			CurrentProcess = CurrentProcess,
			CurrentHandleList = CurrentHandleList,
			LastHandleTime = LastHandleTime
		});
	}

	public void InteractNotifyHandleUI(Entity _handlingCollector, int _handleStateId, float _startTime, EInteractHanlingEventNotifyType notifyType)
	{
		InteractHandleState interactHandleState = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbInteractHandleState.Get(_handleStateId);
		float handleMaxTime = RealCombatActor.GetHandleMaxTime(interactHandleState);
		float speed = 1f;
		float currentProgress = 0f;
		if (interactHandleState.HandleUIType == 4 || interactHandleState.HandleUIType == 5)
		{
			InteractHandleStateComponent component = OwnerEntity.GetComponent<InteractHandleStateComponent>();
			uint teamGroupId = TeamUtils.GetTeamGroupId(World, _handlingCollector);
			foreach (InteractMultiHandleData handlingTeam in component.HandlingTeamList)
			{
				if (handlingTeam.TeamId == teamGroupId)
				{
					speed = RealCombatActor.CalcTeamProgressSpeed((uint)handlingTeam.CurrentHandleList.Count, RealCombatActor.GetHandleStateXls().HandleUITypeParam);
					currentProgress = handlingTeam.CurrentProcess;
					break;
				}
			}
		}
		InteractCommonParam_HandleEvent args = new InteractCommonParam_HandleEvent
		{
			HandleStateXls = interactHandleState,
			StartTime = _startTime,
			CurrentProgress = currentProgress,
			HandleTime = handleMaxTime,
			Speed = speed,
			EventNotifyType = notifyType
		};
		World.GetService<IMessageSystem>("MessageService").DoBroadCast(31004u, OwnerEntity.ID, args);
	}

	public void InteractNotifyTeamHandleUI(uint hostEntityId, int handleStateId)
	{
		InteractHandleState interactHandleState = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbInteractHandleState.Get(handleStateId);
		if (interactHandleState.HandleUIType != 4 && interactHandleState.HandleUIType != 5)
		{
			return;
		}
		IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
		uint teamGroupId = TeamUtils.GetTeamGroupId(World, hostEntityId);
		foreach (InteractMultiHandleData handlingTeam in OwnerEntity.GetComponent<InteractHandleStateComponent>().HandlingTeamList)
		{
			if (handlingTeam.TeamId == teamGroupId)
			{
				float args = RealCombatActor.CalcTeamProgressSpeed((uint)handlingTeam.CurrentHandleList.Count, RealCombatActor.GetHandleStateXls().HandleUITypeParam);
				service.DoBroadCast(31008u, OwnerEntity.ID, args);
			}
		}
	}

	public void OnHandleTriggered_Server(Entity _handlingCollector, int _handleStateId, float _startTime)
	{
		InteractHandleStateComponent component = OwnerEntity.GetComponent<InteractHandleStateComponent, Game>();
		uint iD = _handlingCollector.ID;
		if (!component.AddHandlingCollector(World, iD))
		{
			return;
		}
		int teamId = 0;
		float currentProcess = 0f;
		List<uint> list = new List<uint>();
		float lastHandleTime = 0f;
		InteractHandleState handleStateXls = RealCombatActor.GetHandleStateXls();
		if (handleStateXls.HandleUIType == 4 || handleStateXls.HandleUIType == 5)
		{
			InteractMultiHandleData interactMultiHandleData = default;
			uint teamGroupId = TeamUtils.GetTeamGroupId(World, iD);
			bool flag = false;
			for (int i = 0; i < component.HandlingTeamList.Count; i++)
			{
				InteractMultiHandleData interactMultiHandleData2 = component.HandlingTeamList.get_Item(i);
				if (!flag && interactMultiHandleData2.TeamId == teamGroupId)
				{
					interactMultiHandleData.TeamId = teamGroupId;
					interactMultiHandleData.CurrentProcess = RealCombatActor.CalcTeamProgress(iD);
					interactMultiHandleData.CurrentHandleList = interactMultiHandleData2.CurrentHandleList;
					if (!interactMultiHandleData.CurrentHandleList.Contains(iD))
					{
						interactMultiHandleData.CurrentHandleList.Add(iD);
					}
					interactMultiHandleData.LastHandleTime = World.CommandFrameTime;
					component.HandlingTeamList.set_Item(i, interactMultiHandleData);
					flag = true;
				}
				teamId = (int)interactMultiHandleData.TeamId;
				currentProcess = interactMultiHandleData.CurrentProcess;
				foreach (uint currentHandle in interactMultiHandleData.CurrentHandleList)
				{
					list.Add(currentHandle);
				}
				lastHandleTime = interactMultiHandleData.LastHandleTime;
			}
			if (!flag)
			{
				interactMultiHandleData.TeamId = teamGroupId;
				interactMultiHandleData.CurrentProcess = 0f;
				interactMultiHandleData.CurrentHandleList = new List<uint> { iD };
				interactMultiHandleData.LastHandleTime = World.CommandFrameTime;
				component.HandlingTeamList.Add(interactMultiHandleData);
				teamId = (int)interactMultiHandleData.TeamId;
				currentProcess = interactMultiHandleData.CurrentProcess;
				foreach (uint currentHandle2 in interactMultiHandleData.CurrentHandleList)
				{
					list.Add(currentHandle2);
				}
				lastHandleTime = interactMultiHandleData.LastHandleTime;
			}
		}
		_handlingCollector.GetComponent<HandlingInteractComponent, Game>().AddHandlingRecord(_recordedHandlingTime: component.HandlingTimeRecord.TryGetValue(iD, out var value) ? value : 0f, _targetInteractId: OwnerEntity.ID, _stateId: _handleStateId, _startTime: _startTime);
		if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.GoldRushUpload))
		{
			GoldRushComponent singletonComponent = World.GetSingletonComponent<GoldRushComponent>(createNew: false);
			if (singletonComponent != null)
			{
				singletonComponent.CurrentState = 1;
				singletonComponent.ParticipantEntityId = iD;
			}
		}
		if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.SurvivalTeammate) && (World.IsRunningDedicatedServer() || World.IsStandalone))
		{
			MoveStateEnterCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<MoveStateEnterCommandArgs>();
			oneObject.Init(6);
			PassiveSkillUtils.DoCommand(World, _handlingCollector.ID, _handlingCollector.ID, CommandID.EOnMoveStateEnter, oneObject);
		}
		World.GetService<IMessageSystem>("MessageService").DoBroadCast(31002u, OwnerEntity.ID, iD, EInteractHanlingEventNotifyType.Triggered);
		if (ReliableMsgManager.Alloc(ReliableEventIndex<InteractEventReliable>.Index) is InteractEventReliable interactEventReliable)
		{
			interactEventReliable.InteractEntityId = OwnerEntity.ID;
			interactEventReliable.CollectorEntityId = iD;
			interactEventReliable.HandlingStateId = _handleStateId;
			interactEventReliable.Time = _startTime;
			interactEventReliable.TeamId = teamId;
			interactEventReliable.CurrentProcess = currentProcess;
			interactEventReliable.CurrentHandleList = list;
			interactEventReliable.LastHandleTime = lastHandleTime;
			interactEventReliable.EventType = EInteractHanlingEventNotifyType.Triggered;
			ReliableEventUtil.ServerSendReliableEvent(World, interactEventReliable);
		}
	}

	public void OnHandleSucceed_Server(Entity _handlingCollector, int _handleStateId, float _startTime)
	{
		InteractHandleStateComponent component = OwnerEntity.GetComponent<InteractHandleStateComponent, Game>();
		uint iD = _handlingCollector.ID;
		InteractHandleState handleStateXls = RealCombatActor.GetHandleStateXls();
		if (component.HandlingTimeRecord.ContainsKey(iD))
		{
			component.HandlingTimeRecord.Remove(iD);
		}
		if (!component.RemoveHandlingCollector(World, iD))
		{
			return;
		}
		component.CurHandleOverCount++;
		component.LastHandleSuccessEntityId = iD;
		component.LastHandleOverTime = _startTime;
		component.CurHandleCd = handleStateXls.HandleCD;
		LevelModuleDataImpl_Interact moduleDataImpl = LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Interact>(World, EModuleCfgType.Interact);
		if (moduleDataImpl != null)
		{
			InteractNetDataComponent component2 = OwnerEntity.GetComponent<InteractNetDataComponent, Game>();
			moduleDataImpl.AddPublicCDData(_handlingCollector.ID, component2.EventName);
		}
		if (handleStateXls.HandleUIType == 4 || handleStateXls.HandleUIType == 5)
		{
			foreach (InteractMultiHandleData handlingTeam in component.HandlingTeamList)
			{
				if (TeamUtils.GetTeamGroupId(World, iD) == handlingTeam.TeamId)
				{
					component.FinalHandlingTeam = handlingTeam;
					break;
				}
			}
			component.HandlingTeamList.Clear();
		}
		if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.GoldRushUpload))
		{
			GoldRushComponent singletonComponent = World.GetSingletonComponent<GoldRushComponent>(createNew: false);
			if (singletonComponent != null)
			{
				singletonComponent.CurrentState = 0;
				singletonComponent.ParticipantEntityId = 0u;
			}
		}
		if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.SurvivalTeammate) && (World.IsRunningDedicatedServer() || World.IsStandalone))
		{
			MoveStateExitCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<MoveStateExitCommandArgs>();
			oneObject.Init(6);
			PassiveSkillUtils.DoCommand(World, _handlingCollector.ID, _handlingCollector.ID, CommandID.EOnMoveStateExit, oneObject);
		}
		if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.TreasureBox) && (World.IsRunningDedicatedServer() || World.IsStandalone))
		{
			GameConfigManager.GetBdConfigs(World).GlobalSpecialBDSeq++;
		}
		World.GetService<IMessageSystem>("MessageService").DoBroadCast(31002u, OwnerEntity.ID, iD, EInteractHanlingEventNotifyType.Succeed);
		if (!(ReliableMsgManager.Alloc(ReliableEventIndex<InteractEventReliable>.Index) is InteractEventReliable interactEventReliable))
		{
			return;
		}
		interactEventReliable.InteractEntityId = OwnerEntity.ID;
		interactEventReliable.CollectorEntityId = iD;
		interactEventReliable.HandlingStateId = _handleStateId;
		interactEventReliable.Time = _startTime;
		interactEventReliable.EventType = EInteractHanlingEventNotifyType.Succeed;
		ReliableEventUtil.ServerSendReliableEvent(World, interactEventReliable);
		if (handleStateXls.HandleSuccessEvent.Count > 0)
		{
			foreach (int item in handleStateXls.HandleSuccessEvent)
			{
				InteractStateAttach interactStateAttach = GameConfigManager.GetTables(World).TbInteractStateAttach.Get(item);
				if (interactStateAttach == null)
				{
					Log.Error($"[交互物Log]HandleSuccessEvent Not Find In AttachXls!!! HandleStateId : {_handleStateId} EventId : {item}");
				}
				else
				{
					RealDoStateAttachAction_Server(interactStateAttach);
				}
			}
		}
		InteractInstance instanceXls = RealCombatActor.GetInstanceXls();
		if (instanceXls != null && 1 == instanceXls.Statistic)
		{
			RoleStatisDetail roleStatisDetail = World.GetSingletonComponent<GameStaticsDetailComponent>().TryGetRoleStatisDetail(iD);
			if (roleStatisDetail.InteractSuccessDic.TryGetValue(instanceXls.Id, out var _))
			{
				roleStatisDetail.InteractSuccessDic.get_Item(instanceXls.Id)++;
			}
			else
			{
				roleStatisDetail.InteractSuccessDic.Add(instanceXls.Id, 1);
			}
		}
		if (handleStateXls.MaxHandleSuccess > 0 && component.CurHandleOverCount >= handleStateXls.MaxHandleSuccess)
		{
			RealCombatActor.ChangeHandleState(handleStateXls.SwitchState, _startTime);
		}
	}

	public void OnHandleInterrupt_Server(Entity _handlingCollector, int _handleStateId, float _startTime, float _handlingStartTime)
	{
		InteractHandleStateComponent component = OwnerEntity.GetComponent<InteractHandleStateComponent, Game>();
		uint iD = _handlingCollector.ID;
		if (!component.RemoveHandlingCollector(World, iD))
		{
			return;
		}
		int teamId = 0;
		float currentProcess = 0f;
		List<uint> list = new List<uint>();
		float lastHandleTime = 0f;
		InteractHandleState handleStateXls = RealCombatActor.GetHandleStateXls();
		if (handleStateXls.HandleUIType == 4 || handleStateXls.HandleUIType == 5)
		{
			int num = -1;
			uint teamGroupId = TeamUtils.GetTeamGroupId(World, iD);
			for (int i = 0; i < component.HandlingTeamList.Count; i++)
			{
				InteractMultiHandleData interactMultiHandleData = component.HandlingTeamList.get_Item(i);
				if (interactMultiHandleData.TeamId != teamGroupId)
				{
					continue;
				}
				if (!handleStateXls.RecordHandleTime && interactMultiHandleData.CurrentHandleList.Count == 1)
				{
					num = i;
					teamId = (int)teamGroupId;
					currentProcess = 0f;
					lastHandleTime = 0f;
					continue;
				}
				InteractMultiHandleData value = new InteractMultiHandleData
				{
					TeamId = teamGroupId,
					CurrentProcess = RealCombatActor.CalcTeamProgress(iD)
				};
				interactMultiHandleData.CurrentHandleList.Remove(iD);
				value.CurrentHandleList = interactMultiHandleData.CurrentHandleList;
				value.LastHandleTime = World.CommandFrameTime;
				component.HandlingTeamList.set_Item(i, value);
				teamId = (int)value.TeamId;
				currentProcess = value.CurrentProcess;
				foreach (uint currentHandle in value.CurrentHandleList)
				{
					list.Add(currentHandle);
				}
				lastHandleTime = value.LastHandleTime;
			}
			if (num >= 0)
			{
				component.HandlingTeamList.RemoveAt(num);
			}
		}
		float num2 = _startTime - _handlingStartTime;
		float value2 = 0f;
		if (handleStateXls.RecordHandleTime)
		{
			if (component.HandlingTimeRecord.TryGetValue(iD, out value2))
			{
				component.HandlingTimeRecord.set_Item(iD, value2 + num2);
			}
			else
			{
				component.HandlingTimeRecord.Add(iD, value2 + num2);
			}
		}
		else
		{
			component.HandlingTimeRecord.Remove(iD);
		}
		if (component.WaitInputList.Contains(iD))
		{
			component.WaitInputList.Remove(iD);
			component.WaitInputList.Version++;
		}
		if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.GoldRushUpload))
		{
			GoldRushComponent singletonComponent = World.GetSingletonComponent<GoldRushComponent>(createNew: false);
			if (singletonComponent != null)
			{
				singletonComponent.CurrentState = 0;
				singletonComponent.ParticipantEntityId = 0u;
			}
		}
		if (RealCombatActor.CheckSubLogicType(EInteractTypeEnum.SurvivalTeammate) && (World.IsRunningDedicatedServer() || World.IsStandalone))
		{
			MoveStateExitCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<MoveStateExitCommandArgs>();
			oneObject.Init(6);
			PassiveSkillUtils.DoCommand(World, _handlingCollector.ID, _handlingCollector.ID, CommandID.EOnMoveStateExit, oneObject);
		}
		World.GetService<IMessageSystem>("MessageService").DoBroadCast(31002u, OwnerEntity.ID, iD, EInteractHanlingEventNotifyType.Interrupt);
		if (ReliableMsgManager.Alloc(ReliableEventIndex<InteractEventReliable>.Index) is InteractEventReliable interactEventReliable)
		{
			interactEventReliable.InteractEntityId = OwnerEntity.ID;
			interactEventReliable.CollectorEntityId = iD;
			interactEventReliable.HandlingStateId = _handleStateId;
			interactEventReliable.Time = _startTime;
			interactEventReliable.TeamId = teamId;
			interactEventReliable.CurrentProcess = currentProcess;
			interactEventReliable.CurrentHandleList = list;
			interactEventReliable.LastHandleTime = lastHandleTime;
			interactEventReliable.EventType = EInteractHanlingEventNotifyType.Interrupt;
			ReliableEventUtil.ServerSendReliableEvent(World, interactEventReliable);
			if (handleStateXls.FailureState > 0)
			{
				RealCombatActor.ChangeHandleState(handleStateXls.FailureState, _startTime);
			}
		}
	}

	public void OnHandleStateEnter_Server(InteractHandleState _handleStateXls, float _startTime, int oldValue)
	{
		InteractHandleStateComponent component = OwnerEntity.GetComponent<InteractHandleStateComponent, Game>();
		component.HandleStateId = _handleStateXls.Id;
		component.CurHandleOverCount = 0;
		component.CurHandleCd = 0f;
		component.SendBoundaryTeamMsg = _handleStateXls.BoudaryCountChangeEvent;
		component.EnterStateFrame = World.CommandFrame;
		component.EnterStateTime = (float)World.CommandFrame * World.ConstantCommandFrameInterval;
		component.TimeChangeTotalTime = -1f;
		component.TimeChangeTargetState = -1;
		BoundaryListenerComponent component2 = OwnerEntity.GetComponent<BoundaryListenerComponent, Game>();
		foreach (uint stayEntity in component2.StayEntityList)
		{
			World.GetEntity(stayEntity)?.GetComponent<HandlingInteractComponent, Game>()?.BoundaryInteractSet.Remove(OwnerEntity.ID);
		}
		component2.ResetList();
		if (RealCombatActor.CheckHandleStateDead())
		{
			RealCombatActor.KillActorImmediately();
		}
		else if (_handleStateXls.HandleType == EInteractHandleType.BoundaryEnterAuto || _handleStateXls.HandleType == EInteractHandleType.BoundaryExitAuto || _handleStateXls.HandleType == EInteractHandleType.BoundaryCheckOnly || _handleStateXls.HandleType == EInteractHandleType.StayInBoundary || _handleStateXls.HandleType == EInteractHandleType.BoundaryInput)
		{
			OwnerEntity.AddTag(41);
			OwnerEntity.RemoveTag(42);
			if (_handleStateXls.LegalEntityType.Contains(2))
			{
				component2.AddTraceLayer(1003);
			}
			if (_handleStateXls.LegalEntityType.Contains(1))
			{
				component2.AddTraceLayer(1001);
			}
			if (_handleStateXls.LegalEntityType.Contains(4))
			{
				component2.AddTraceLayer(1013);
			}
		}
		else if (_handleStateXls.HandleType == EInteractHandleType.LastHandlerAuto)
		{
			OwnerEntity.AddTag(41);
			OwnerEntity.RemoveTag(42);
			component2.AddTraceLayer(1001);
			Entity entity = World.GetEntity(component.LastHandleSuccessEntityId);
			if (entity == null)
			{
				return;
			}
			entity.GetComponent<HandlingInteractComponent, Game>().InputHandlingInteract = OwnerEntity;
			entity.ModifyComponent<HandlingInteractComponent>(1);
		}
		else
		{
			OwnerEntity.AddTag(42);
			component.WaitInputList.Clear();
		}
		DoStateAttachAction_Server();
	}

	public void OnHandleStateExit_Server(InteractHandleState _handleStateXls, float _startTime)
	{
		if (_handleStateXls != null)
		{
			InteractHandleStateComponent component = OwnerEntity.GetComponent<InteractHandleStateComponent, Game>();
			if (component != null)
			{
				component.HandlePlayerItemRequiredList.Clear();
				component.HandleTeamItemRequiredList.Clear();
				component.HandleTeamScoreRequired = 0;
				component.HandlePlayerPassiveRequiredList = null;
				component.SpecialPropMask = 0;
			}
		}
	}

	public void OnExcuteDeath_Server(bool _forceDestroy, float _startTime)
	{
		RealCombatActor.ChangeAtkCtrlType(EInteractAtkCtrlType.CannotBeAttacked);
		RealCombatActor.ClearLifeCtrl();
		World.GetService<IMessageSystem>("MessageService").DoBroadCast(31006u, OwnerEntity.ID);
		if (!_forceDestroy)
		{
			InteractUtils.DestroyInteract(World, OwnerEntity.ID, (int)(RealCombatActor.GetInstanceXls().DeadDelayDestroy * 30f + 1f));
		}
	}

	public void OnDelayDeathEnd_Server()
	{
	}

	protected void DoStateAttachAction_Server()
	{
		RealCombatActor.ExecuteStateAttachAction();
		List<InteractStateAttach> curStateAttachActionList = RealCombatActor.GetCurStateAttachActionList();
		if (curStateAttachActionList == null)
		{
			return;
		}
		foreach (InteractStateAttach item in curStateAttachActionList)
		{
			RealDoStateAttachAction_Server(item);
		}
	}

	private void RealDoStateAttachAction_Server(InteractStateAttach _interactStateAttachXls)
	{
		InteractHandleStateComponent component = OwnerEntity.GetComponent<InteractHandleStateComponent, Game>();
		uint lastHandleSuccessEntityId = component.LastHandleSuccessEntityId;
		Entity entity = World.GetEntity(lastHandleSuccessEntityId);
		SwitchCommonStateAttachAction_Server(_interactStateAttachXls.CommonEvent, _interactStateAttachXls.CommonEventIntParam, entity);
		List<int> dropList = null;
		if (entity != null)
		{
			uint teamGroupId = TeamUtils.GetTeamGroupId(World, lastHandleSuccessEntityId);
			if (_interactStateAttachXls.TeamScore > 0)
			{
				LevelUtils.LevelAddTeamScore(World, entity, _interactStateAttachXls.TeamScore, _allTeam: false);
			}
			int entityCurCurrencyNum = PawnUtil.GetEntityCurCurrencyNum(World, lastHandleSuccessEntityId);
			if (_interactStateAttachXls.TeamCoin.Count > 0 && component.FinalHandlingTeam.TeamId != 0 && component.FinalHandlingTeam.CurrentHandleList != null)
			{
				World.GetService<IMessageSystem>("MessageService").DoBroadCast(3201u, lastHandleSuccessEntityId, component.FinalHandlingTeam.CurrentHandleList, _interactStateAttachXls.TeamCoin);
			}
			RoleAvatarInfoComponent component2 = entity.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component2 != null)
			{
				GameOpenThirdBoxEvent oneObject = CommonObjectPool.Instance().GetOneObject<GameOpenThirdBoxEvent>();
				oneObject.IsThirdBox = RealCombatActor.CheckSubLogicType(EInteractTypeEnum.TreasureBox) && _interactStateAttachXls.EventStatisticsParam.Count > 0 && _interactStateAttachXls.EventStatisticsParam.get_Item(0) == 3;
				oneObject.GroupId = teamGroupId;
				oneObject.PlayerEntityId = component2.PlayerEntityId;
				oneObject.BoxId = _interactStateAttachXls.Id;
				oneObject.BeforeEventCurrency = entityCurCurrencyNum;
				GameStatisEventUtil.AddEvent(World, oneObject);
			}
			if (_interactStateAttachXls.BossProgress > 0)
			{
				LevelUtils.LevelAddBossProgress(World, _interactStateAttachXls.BossProgress);
			}
			if (_interactStateAttachXls.DropIdList.Count > 0)
			{
				dropList = LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_DropItem>(World, EModuleCfgType.Drop)?.SpawnDropItemByPlanID(World, RealCombatActor.GetLogicPos() + (RealCombatActor.GetLogicRotation().ToQuaternion() * Vector3.up).ToFloat3() * 1f, RealCombatActor.GetLogicRotation(), OwnerEntity.ID, _interactStateAttachXls.DropIdList, bSnap: true, lastHandleSuccessEntityId);
			}
			foreach (KeyValuePair<int, float> item in _interactStateAttachXls.PropPack)
			{
				GamePlayStaticUtils.ChangeProperty(World, lastHandleSuccessEntityId, (EPropertyEnum)item.Key, item.Value);
			}
			if (_interactStateAttachXls.PassiveSkillGroupId > 0)
			{
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = lastHandleSuccessEntityId;
				passiveGroupFromParams.TargetEntityID = lastHandleSuccessEntityId;
				passiveGroupFromParams.PassiveGroupID = _interactStateAttachXls.PassiveSkillGroupId;
				PassiveGroupFromParams pParams = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(World, pParams, null, isServerPawnSetup: false, EPassiveGroupSource.Interact);
			}
		}
		if (_interactStateAttachXls.AoeID > 0)
		{
			AOEFromParams aoeFromParams = new AOEFromParams
			{
				AOEId = _interactStateAttachXls.AoeID,
				OwnerId = OwnerEntity.ID,
				CasterId = OwnerEntity.ID,
				CreateType = AOECreateType.Normal,
				CreateFromType = AOECreateFromType.FromInteract,
				spawnPosition = RealCombatActor.GetLogicPos(),
				spawnRotation = RealCombatActor.GetLogicRotation(),
				forwardVector = float3.forward
			};
			AoeUtils.SpawnAoe(World, aoeFromParams, 0f);
		}
		if (_interactStateAttachXls.TimeChangeState.Count == 3)
		{
			component.TimeChangeTotalTime = (float)_interactStateAttachXls.TimeChangeState.get_Item(0) * 0.001f;
			component.TimeChangeTargetState = _interactStateAttachXls.TimeChangeState.get_Item(1);
		}
		if (!string.IsNullOrEmpty(_interactStateAttachXls.ChangeServerRes))
		{
			GameObjectOperate.CreateCheckGameObject(_interactStateAttachXls.ChangeServerRes);
		}
		if (_interactStateAttachXls.NavMeshAction > 0 && RealCombatActor.GetInstanceXls().SubType != 7)
		{
			if (_interactStateAttachXls.NavMeshAction == 1)
			{
				NavMeshUtilityCommon.MarkAsDynamicObstacle(World, OwnerEntity.ID);
			}
			else if (_interactStateAttachXls.NavMeshAction == 2)
			{
				NavMeshUtilityCommon.UnMarkDynamicObstacle(World, OwnerEntity.ID);
			}
		}
		if (_interactStateAttachXls.EnterPassiveSkillList.Count > 0)
		{
			component.NextEnterAddPassiveSkillGroupList = _interactStateAttachXls.EnterPassiveSkillList;
		}
		else
		{
			component.NextEnterAddPassiveSkillGroupList = null;
		}
		if (_interactStateAttachXls.ExitPassiveSkillList.Count > 0)
		{
			component.ExitRemovePassiveSkillGroupList = _interactStateAttachXls.ExitPassiveSkillList;
		}
		else
		{
			component.ExitRemovePassiveSkillGroupList = null;
		}
		if (_interactStateAttachXls.EnterPassiveSkillListTeam.Count > 0)
		{
			component.NextEnterAddPassiveSkillGroupList_Team = _interactStateAttachXls.EnterPassiveSkillListTeam;
		}
		else
		{
			component.NextEnterAddPassiveSkillGroupList_Team = null;
		}
		if (_interactStateAttachXls.ExitPassiveSkillListTeam.Count > 0)
		{
			component.ExitRemovePassiveSkillGroupList_Team = _interactStateAttachXls.ExitPassiveSkillListTeam;
		}
		else
		{
			component.ExitRemovePassiveSkillGroupList_Team = null;
		}
		if (_interactStateAttachXls.EnterPassiveSkillListEnemy.Count > 0)
		{
			component.NextEnterAddPassiveSkillGroupList_Enemy = _interactStateAttachXls.EnterPassiveSkillListEnemy;
		}
		else
		{
			component.NextEnterAddPassiveSkillGroupList_Enemy = null;
		}
		if (_interactStateAttachXls.ExitPassiveSkillListEnemy.Count > 0)
		{
			component.ExitRemovePassiveSkillGroupList_Enemy = _interactStateAttachXls.ExitPassiveSkillListEnemy;
		}
		else
		{
			component.ExitRemovePassiveSkillGroupList_Enemy = null;
		}
		if (_interactStateAttachXls.MaskBuffTagList.Count > 0)
		{
			component.SetNextMaskBuffTagContainer(World, _interactStateAttachXls.MaskBuffTagList);
		}
		if (_interactStateAttachXls.TeamScore > 0 || _interactStateAttachXls.InGameScore > 0)
		{
			RealCombatActor.StatisticalStateAttachAction(_interactStateAttachXls.Id, RealCombatActor.GetInstanceXls().Id, dropList);
		}
		bool flag = true;
		if (_interactStateAttachXls.OccupyParams.Count > 0)
		{
			if (_interactStateAttachXls.OccupyParams.Count >= 6)
			{
				if (_interactStateAttachXls.OccupyParams.get_Item(0) != 0)
				{
					if (!OwnerEntity.HasComponent<InteractOccupyComponent, Game>())
					{
						OwnerEntity.AddComponent<InteractOccupyComponent, Game>(1).SetConfig(_interactStateAttachXls.OccupyParams);
					}
					else
					{
						OwnerEntity.GetComponent<InteractOccupyComponent, Game>().SetConfig(_interactStateAttachXls.OccupyParams);
					}
					flag = false;
				}
			}
			else
			{
				Log.Warning($"[Occupy][Interact]OccupyParam Len Error!!! Len : {_interactStateAttachXls.OccupyParams.Count} AttachId : {_interactStateAttachXls.Id}");
			}
		}
		if (flag && OwnerEntity.HasComponent<InteractOccupyComponent, Game>())
		{
			OwnerEntity.RemoveComponent<InteractOccupyComponent, Game>(1);
		}
		component.FinalHandlingTeam = default;
	}

	private void SwitchCommonStateAttachAction_Server(EInteractCommonAttachActionType _commonEventType, List<int> _paramList, Entity _handleCollector)
	{
		switch (_commonEventType)
		{
		case EInteractCommonAttachActionType.PlayerItemRequired:
		{
			InteractHandleStateComponent component4 = OwnerEntity.GetComponent<InteractHandleStateComponent>();
			List<int> handlePlayerItemRequiredList = component4.HandlePlayerItemRequiredList;
			for (int m = 0; m < _paramList.Count && m + 2 < _paramList.Count; m += 3)
			{
				handlePlayerItemRequiredList.Add(_paramList.get_Item(m));
				handlePlayerItemRequiredList.Add(_paramList.get_Item(m + 1));
				handlePlayerItemRequiredList.Add(_paramList.get_Item(m + 2));
			}
			break;
		}
		case EInteractCommonAttachActionType.TeamItemRequired:
		{
			InteractHandleStateComponent component4 = OwnerEntity.GetComponent<InteractHandleStateComponent>();
			List<int> handleTeamItemRequiredList = component4.HandleTeamItemRequiredList;
			for (int l = 0; l < _paramList.Count && l + 2 < _paramList.Count; l += 3)
			{
				handleTeamItemRequiredList.Add(_paramList.get_Item(l));
				handleTeamItemRequiredList.Add(_paramList.get_Item(l + 1));
				handleTeamItemRequiredList.Add(_paramList.get_Item(l + 2));
			}
			break;
		}
		case EInteractCommonAttachActionType.RemovePlayerItem:
			if (_handleCollector != null)
			{
				for (int i = 0; i < _paramList.Count && i + 1 < _paramList.Count; i += 2)
				{
					BackPackUtils.ChangeBackPackItemToEntity(World, _handleCollector.ID, EBackPackItemType.Item, _paramList.get_Item(i), -_paramList.get_Item(i + 1), EEnterBackPackWay.None);
				}
			}
			break;
		case EInteractCommonAttachActionType.RemoveTeamItem:
		{
			if (_handleCollector == null)
			{
				break;
			}
			IMatcher allPawnNotOBMatcher = CommonMatcher.AllPawnNotOBMatcher;
			Entity[] entities = World.GetContexts().GetContext<Game>().GetGroup(allPawnNotOBMatcher)
				.GetEntities();
			List<uint> list = CollectionPool<List<uint>, uint>.Get();
			uint teamGroupId = TeamUtils.GetTeamGroupId(World, _handleCollector.ID);
			Entity[] array = entities;
			foreach (Entity entity in array)
			{
				if (TeamUtils.GetTeamGroupId(World, entity.ID) == teamGroupId)
				{
					list.Add(entity.ID);
				}
			}
			for (int k = 0; k < _paramList.Count; k += 2)
			{
				if (k + 1 >= _paramList.Count)
				{
					return;
				}
				foreach (uint item in list)
				{
					BackPackUtils.ChangeBackPackItemToEntity(World, item, EBackPackItemType.Item, _paramList.get_Item(k), -_paramList.get_Item(k + 1), EEnterBackPackWay.None);
				}
			}
			CollectionPool<List<uint>, uint>.Release(list);
			break;
		}
		case EInteractCommonAttachActionType.TeamScoreRequired:
			if (_paramList.Count >= 2)
			{
				InteractHandleStateComponent component4 = OwnerEntity.GetComponent<InteractHandleStateComponent>();
				component4.HandleTeamScoreRequired = _paramList.get_Item(0);
			}
			break;
		case EInteractCommonAttachActionType.GoldRushUpload:
		{
			GoldRushComponent singletonComponent3 = World.GetSingletonComponent<GoldRushComponent>(createNew: false);
			if (singletonComponent3 != null)
			{
				singletonComponent3.CurrentState = 2;
				singletonComponent3.ParticipantEntityId = _handleCollector.ID;
			}
			break;
		}
		case EInteractCommonAttachActionType.FillItemByDropPlan:
		{
			LevelModuleDataImpl_DropItem moduleDataImpl = LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_DropItem>(World, EModuleCfgType.Drop);
			if (moduleDataImpl != null)
			{
				List<int> list2 = CollectionPool<List<int>, int>.Get();
				InteractHandleStateComponent component4 = OwnerEntity.GetComponent<InteractHandleStateComponent>();
				component4.FillItemList.Clear();
				for (int n = 0; n < _paramList.Count; n++)
				{
					moduleDataImpl.DirectGetDropPlanResult(World, _paramList.get_Item(n), list2);
					component4.FillItemList.AddRange(list2);
					list2.Clear();
				}
				CollectionPool<List<int>, int>.Release(list2);
			}
			break;
		}
		case EInteractCommonAttachActionType.PlayerPassiveRequired:
		{
			InteractHandleStateComponent component4 = OwnerEntity.GetComponent<InteractHandleStateComponent>();
			component4.HandlePlayerPassiveRequiredList = _paramList;
			break;
		}
		case EInteractCommonAttachActionType.SpecialPropMask:
			if (_paramList.Count != 0)
			{
				InteractHandleStateComponent component4 = OwnerEntity.GetComponent<InteractHandleStateComponent>();
				component4.SpecialPropMask = _paramList.get_Item(0);
			}
			break;
		case EInteractCommonAttachActionType.RemovePlayerPassive:
			if (_handleCollector == null)
			{
				break;
			}
			{
				foreach (int _param in _paramList)
				{
					PassiveSkillUtils.RemovePassiveSKill(World, _handleCollector.ID, 0u, _param);
				}
				break;
			}
		case EInteractCommonAttachActionType.RemovePlayerPassiveGroup:
			if (_handleCollector == null)
			{
				break;
			}
			{
				foreach (int _param2 in _paramList)
				{
					PassiveSkillUtils.RemovePassiveSkillGroup(World, _handleCollector.ID, 0u, _param2);
				}
				break;
			}
		case EInteractCommonAttachActionType.SwitchPoi:
		{
			PVEGameFaceDataComponent singletonComponent2 = World.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false);
			if (singletonComponent2 != null)
			{
				singletonComponent2.SetResult = EGameResultPendState.Win;
			}
			break;
		}
		case EInteractCommonAttachActionType.KickPlayerOut:
		{
			Entity playerEntityByRole = GamePlayStaticUtils.GetPlayerEntityByRole(World, _handleCollector);
			if (playerEntityByRole != null)
			{
				LevelKickPlayerOutComponent singletonComponent = World.GetSingletonComponent<LevelKickPlayerOutComponent>(createNew: false);
				if (singletonComponent != null)
				{
					World.GetService<IMessageSystem>("MessageService").DoBroadCast(3010u, playerEntityByRole.ID);
				}
			}
			break;
		}
		case EInteractCommonAttachActionType.PayloadCheckPointHandle:
			World.GetService<IMessageSystem>("MessageService").DoBroadCast(30006u, OwnerEntity.ID, arg2: true);
			break;
		case EInteractCommonAttachActionType.PayloadResetPointHandle:
			World.GetService<IMessageSystem>("MessageService").DoBroadCast(30007u);
			break;
		case EInteractCommonAttachActionType.MoveConfig:
		{
			if (_handleCollector == null || _paramList.Count == 0)
			{
				break;
			}
			MovementConfigBase moveConfigById = MoveUtil.GetMoveConfigById(World, _paramList.get_Item(0));
			if (null == moveConfigById)
			{
				break;
			}
			if (moveConfigById.isAdditiveMove)
			{
				EAdditiveMoveState eMoveState = (EAdditiveMoveState)moveConfigById.eMoveState;
				if (eMoveState != EAdditiveMoveState.CustomVelocity && eMoveState == EAdditiveMoveState.ProceduralMove)
				{
					InteractJumpPlanComponent component2 = OwnerEntity.GetComponent<InteractJumpPlanComponent>();
					if (component2 != null)
					{
						int passiveGroupId = ((_paramList.Count > 1) ? _paramList.get_Item(1) : (-1));
						TryTriggerCustomDisplacementCurveMove(_handleCollector, moveConfigById, component2.JumpScale, component2.JumpDuration, passiveGroupId);
					}
				}
				break;
			}
			switch ((EMoveState)moveConfigById.eMoveState)
			{
			case EMoveState.DashMove:
			case EMoveState.MonsterProceduralMove:
			case EMoveState.CommonProceduralMove:
			{
				InteractJumpPlanComponent component3 = OwnerEntity.GetComponent<InteractJumpPlanComponent>();
				if (component3 != null)
				{
					int passiveGroupId2 = ((_paramList.Count > 1) ? _paramList.get_Item(1) : (-1));
					TryTriggerCustomDisplacementCurveMove(_handleCollector, moveConfigById, component3.JumpScale, component3.JumpDuration, passiveGroupId2);
				}
				break;
			}
			case EMoveState.AbilityJump:
			case EMoveState.DropMove:
			case EMoveState.Fly:
			case EMoveState.CustomVelocity:
				break;
			}
			break;
		}
		case EInteractCommonAttachActionType.NormalPortalTeleport:
			if (_handleCollector != null)
			{
				InteractNetDataComponent component = OwnerEntity.GetComponent<InteractNetDataComponent, Game>();
				float num = RandomUtil.worldRandomFloat(0f, 0.1f);
				float num2 = RandomUtil.worldRandomFloat(0f, 0.1f);
				float3 pos = new float3
				{
					x = component.TargetPos.x + num,
					y = component.TargetPos.y,
					z = component.TargetPos.z + num2
				};
				PawnUtil.TransferToPosition(World, _handleCollector, pos, component.TargetRot, 1u);
				World.GetSingletonComponent<GameStaticsDetailComponent>().RecordPortalUseTime(World, _handleCollector.ID);
			}
			break;
		case EInteractCommonAttachActionType.NormalPortalTeleportNoMask:
			if (_handleCollector != null)
			{
				InteractNetDataComponent component = OwnerEntity.GetComponent<InteractNetDataComponent, Game>();
				float num = RandomUtil.worldRandomFloat(0f, 0.1f);
				float num2 = RandomUtil.worldRandomFloat(0f, 0.1f);
				float3 pos = new float3
				{
					x = component.TargetPos.x + num,
					y = component.TargetPos.y,
					z = component.TargetPos.z + num2
				};
				PawnUtil.TransferToPosition(World, _handleCollector, pos, component.TargetRot, 1u, 1);
				World.GetSingletonComponent<GameStaticsDetailComponent>().RecordPortalUseTime(World, _handleCollector.ID);
			}
			break;
		case EInteractCommonAttachActionType.OpenDriftPlatformUI:
		case EInteractCommonAttachActionType.PayloadTargetHandle:
		case EInteractCommonAttachActionType.OccupyTrigger:
			break;
		}
	}

	private void TryTriggerCustomDisplacementCurveMove(Entity entity, MovementConfigBase _movementConfigBase, float3 movementScale, float duration, int passiveGroupId)
	{
		CustomDisplacementCurveConfig customDisplacementCurveConfig = null;
		customDisplacementCurveConfig = MoveUtil.GetCustomMovementConfigData(World, entity, _movementConfigBase) as CustomDisplacementCurveConfig;
		if (customDisplacementCurveConfig != null)
		{
			customDisplacementCurveConfig.config.movementScale = movementScale;
			customDisplacementCurveConfig.config.Duration = duration;
			customDisplacementCurveConfig.config.PassiveGroupId = passiveGroupId;
		}
		MoveUtil.ChangeMoveState(World, entity, OwnerEntity.ID, _movementConfigBase, customDisplacementCurveConfig);
	}
}
