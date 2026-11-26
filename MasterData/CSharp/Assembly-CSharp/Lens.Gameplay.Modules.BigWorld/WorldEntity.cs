using System;
using System.Threading;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldAbility;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.World.PerformAction;
using Pathfinding;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldEntity : AliveEntity, IWorldInstance
{
	public WorldEntityData worldData;

	public override string className => "WorldEntity";

	public HudSystem hudSystem { get; private set; }

	public EWorldBasicType BasicType => worldData.basicType;

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		worldData = data as WorldEntityData;
		base.Ctor(data, handler);
	}

	protected async UniTask SetWorldBaseSystem(CancellationToken? _token)
	{
		await AddSystem(ClassManager.Get<AliveCollisionSystem>(), _token);
		await AddHudSystem(_token);
		await AddSystem(ClassManager.Get<LookAtSystem>(), _token);
		await AddSystem(ClassManager.Get<WorldAISystem>(), _token);
		await AddSystem(ClassManager.Get<EntityTagAbilitySystem>(), _token);
		await AddSystem(ClassManager.Get<WorldFSMSystem>(), _token);
		await AddSystem(ClassManager.Get<WorldAnimationSystem>(), _token);
		await AddSystem(ClassManager.Get<EntityTipSystem>(), _token);
	}

	protected async UniTask SetWorldBaseSystemForNpcEntity(CancellationToken? _token)
	{
		await AddSystem(ClassManager.Get<AliveCollisionSystem>(), _token);
		await AddHudSystem(_token);
		await AddSystem(ClassManager.Get<LookAtSystem>(), _token);
		await AddSystem(ClassManager.Get<WorldAnimationSystem>(), _token);
		await AddSystem(ClassManager.Get<EntityTipSystem>(), _token);
	}

	protected async UniTask AddHudSystem(CancellationToken? _token = null, bool execute = true)
	{
		hudSystem = ClassManager.Get<HudSystem>();
		await AddSystem(hudSystem, _token, execute);
	}

	public override void OnReset()
	{
		hudSystem = null;
		base.OnReset();
	}

	public int GetWorldGuid()
	{
		if (worldData == null)
		{
			return 0;
		}
		return worldData.worldMapId;
	}

	public Transform GetTransform()
	{
		return transform.gameObject.transform;
	}

	public int GetUnitId()
	{
		if (data != null && data.unitConfig != null)
		{
			return data.unitConfig.id;
		}
		return 0;
	}

	public void Prepare2World(bool onceObject = false, int aoiId = 0)
	{
		_gameobjectRecycle = !onceObject;
		string arg = StringTool.Concat(worldData.worldMapId, "-", data.entityId, "-", aoiId);
		arg = ((!worldData.dynamic) ? StringTool.Concat("[world] ", arg) : StringTool.Concat("[dynamic] ", arg));
		model.gameObject.name = arg;
		model.transform.SetParent(AzurWorld.Instance.GetWorldNode("[Node-Preparing]"));
	}

	public void SetMovementHighLevel(bool isHighLevel, WorldConst.EWorldEntityMovementHighLODSourceType sourceType)
	{
		if (!DebugCmdManager.blockBattleMovementLod || !isHighLevel || sourceType != WorldConst.EWorldEntityMovementHighLODSourceType.Battle)
		{
			if (isHighLevel)
			{
				worldData.MovementHighLODSource |= 1 << (int)sourceType;
			}
			else
			{
				worldData.MovementHighLODSource &= ~(1 << (int)sourceType);
			}
			RefreshMovementLOD();
		}
	}

	public void RefreshMovementLOD()
	{
		if ((bool)characterMovement)
		{
			characterMovement.SetCMovementLod((worldData.MovementHighLODSource > 0) ? EcMovementLod.BattleMonster : EcMovementLod.NPC);
		}
	}

	protected void UsingSimpleMove()
	{
		if (worldData.navMeshAgent != null)
		{
			worldData.navMeshAgent.enabled = true;
		}
		else
		{
			worldData.navMeshAgent = data.transform.gameObject.AddComponent<NewNavMeshAgent>();
		}
		AddSystem(ClassManager.Get<AgentCharacterControlSystem>());
	}

	protected void RemoveSimpleMove()
	{
		if (worldData.navMeshAgent != null)
		{
			worldData.navMeshAgent.enabled = false;
		}
		RemoveSystem<AgentCharacterControlSystem>();
	}

	public void MoveToDestination(Vector3 pos, string animState, Action onArrive, float speedRatio, float defaultSpeed)
	{
		if (!string.IsNullOrEmpty(animState))
		{
			Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator playableAnimator = model.Get<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator>();
			float num = GetStateRootMotionSpeed(animState, playableAnimator.transform.lossyScale.x);
			if (num == 0f)
			{
				num = defaultSpeed;
			}
			worldData.customNavMoveAnim = animState;
			worldData.onNavArrive = onArrive;
			worldData.navMeshAgent.speed = speedRatio * num;
			worldData.navSpeedRatio = speedRatio;
			worldData.navMeshAgent.SetDestinationWithNavMesh(pos, OnStartNavMove, OnNavArrive, OnNavArrive);
		}
	}

	public void MoveToDestination(Vector3 pos, string animState, float defaultSpeed, Action onStart, Action onArrive, Action onStop = null)
	{
		model.Get<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator>();
		worldData.customNavMoveAnim = animState;
		worldData.onNavStart = onStart;
		worldData.onNavArrive = onArrive;
		worldData.navMeshAgent.speed = defaultSpeed;
		worldData.navSpeedRatio = 1f;
		worldData.navMeshAgent.SetDestinationWithNavMesh(pos, OnStartNavMove, OnNavArrive, onStop);
	}

	public void StopMove()
	{
		if (worldData.navMeshAgent != null)
		{
			worldData.navMeshAgent.ResetPath();
		}
	}

	protected void OnStartNavMove()
	{
		worldData.onNavStart?.Invoke();
		if (!string.IsNullOrEmpty(worldData.customNavMoveAnim))
		{
			data.animator.CrossFadeInFixedTime(worldData.customNavMoveAnim, 0.25f);
			data.animator.SetFloat(AnimParamHash.RunSpeedRate, worldData.navSpeedRatio);
		}
	}

	protected void OnNavArrive()
	{
		if (!string.IsNullOrEmpty(worldData.customNavMoveAnim))
		{
			worldData.animator.CrossFadeInFixedTime("Idle", 0.25f);
			worldData.animator.SetFloat(AnimParamHash.RunSpeedRate, 1f);
		}
		worldData.onNavArrive?.Invoke();
	}

	protected void InitNavmeshCut()
	{
		NavmeshCut orAddComponent = model.gameObject.GetOrAddComponent<NavmeshCut>();
		CapsuleCollider component = transform.gameObject.GetComponent<CapsuleCollider>();
		if ((bool)component)
		{
			Vector3 center = component.center;
			orAddComponent.height = component.height;
			orAddComponent.center = center;
			orAddComponent.circleRadius = component.radius;
		}
		else
		{
			orAddComponent.type = NavmeshCut.MeshType.Capsule;
			orAddComponent.center = Vector3.up;
			orAddComponent.height = 2f;
			orAddComponent.circleRadius = 0.6f;
		}
	}

	public void PlayWorldAnimation(string animName, float maxTime, Action<bool> endCall = null, Action<int> createCall = null, int weaponID = 0, Action<bool> preloadFinishCall = null)
	{
		WorldPlayAnimationArgs worldPlayAnimationArgs = ClassManager.Get<WorldPlayAnimationArgs>();
		worldPlayAnimationArgs.operateType = EWorldPlayAnimationOperateType.Start;
		worldPlayAnimationArgs.animName = animName;
		worldPlayAnimationArgs.maxTime = maxTime;
		worldPlayAnimationArgs.endCall = endCall;
		worldPlayAnimationArgs.createCall = createCall;
		worldPlayAnimationArgs.weaponId = weaponID;
		worldPlayAnimationArgs.preloadFinishCall = preloadFinishCall;
		Transmit(ETransmitType.WorldPlayAnimation, worldPlayAnimationArgs);
		worldPlayAnimationArgs.Free();
	}

	public void StopWorldAnimation(int rid)
	{
		WorldPlayAnimationArgs worldPlayAnimationArgs = ClassManager.Get<WorldPlayAnimationArgs>();
		worldPlayAnimationArgs.operateType = EWorldPlayAnimationOperateType.Stop;
		worldPlayAnimationArgs.handlerID = rid;
		Transmit(ETransmitType.WorldPlayAnimation, worldPlayAnimationArgs);
		worldPlayAnimationArgs.Free();
	}

	public int PlayPerformAnim(string animName, float waitTime = 0f, bool hideHud = false, bool needAutoStop = false, Action<int, bool> endCb = null)
	{
		PlayAnimBySetIntAction playAnimBySetIntAction = ClassManager.Get<PlayAnimBySetIntAction>();
		playAnimBySetIntAction.SetEndCall(endCb);
		playAnimBySetIntAction.SetParam(animName, waitTime, hideHud, needAutoStop);
		int result = worldData.PerformProperty.SetPerformAction(playAnimBySetIntAction);
		state.SetTrigger(state.globalData.Perform);
		return result;
	}

	public override void DispatchEventL2C(EL2CType type, BaseEventArgs args)
	{
		switch (type)
		{
		case EL2CType.EnterStory:
			if (args is StoryEventArgs && !worldData.IsSTPSitting)
			{
				ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange2 = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
				moduleToEntityTagAbilityChange2.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Story;
				moduleToEntityTagAbilityChange2.abilityPath = "conversation";
				Transmit(ETransmitType.ModuleToEntityAddTagAbility, moduleToEntityTagAbilityChange2);
				moduleToEntityTagAbilityChange2.OnReset();
				PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange2);
				PauseAI();
				Transmit(ETransmitType.ResetVelocity, null);
				GetSystem<DoMoveSystem>()?.SetDialogBlocked(blocked: true);
			}
			break;
		case EL2CType.ExitStory:
			if (args is StoryEventArgs)
			{
				ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange3 = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
				moduleToEntityTagAbilityChange3.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Story;
				moduleToEntityTagAbilityChange3.abilityPath = "conversation";
				Transmit(ETransmitType.ModuleToEntityRemoveTagAbility, moduleToEntityTagAbilityChange3);
				moduleToEntityTagAbilityChange3.OnReset();
				PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange3);
				GetSystem<DoMoveSystem>()?.SetDialogBlocked(blocked: false);
				ResumeAI();
			}
			break;
		case EL2CType.RefreshShopShowState:
			if (args is ShopEventArgs e)
			{
				ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
				moduleToEntityTagAbilityChange.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Shop;
				if (e.bShow)
				{
					Transmit(ETransmitType.ModuleToEntityAddTagAbility, moduleToEntityTagAbilityChange);
				}
				else
				{
					Transmit(ETransmitType.ModuleToEntityRemoveTagAbility, moduleToEntityTagAbilityChange);
				}
				moduleToEntityTagAbilityChange.OnReset();
				PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
			}
			break;
		}
	}

	public virtual void RefreshAOILevel(EAOILevel aoiLevel)
	{
		if (worldData.aoiLevel != aoiLevel)
		{
			worldData.SetAOILevel(aoiLevel);
			Transmit(ETransmitType.AOILevelChange, null);
		}
	}
}
