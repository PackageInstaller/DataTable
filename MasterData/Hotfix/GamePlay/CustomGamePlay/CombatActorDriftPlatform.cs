using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class CombatActorDriftPlatform : CombatActor
{
	public CombatActorDriftPlatform(World pWorld, Entity attachedEntity)
		: base(pWorld, attachedEntity)
	{
	}

	public void InitAuthority(World _world, Entity _entity, in DriftPlatformSpawnInfo _spawnInfo)
	{
		InitNetInfo(_world, _entity, in _spawnInfo);
		InitTransInfo(_world, _entity, in _spawnInfo);
		InitBoundaryListenerInfo(_world, _entity, in _spawnInfo);
		InitTargetRoadCom(_world, _entity, in _spawnInfo);
	}

	private void InitNetInfo(World _world, Entity _entity, in DriftPlatformSpawnInfo _spawnInfo)
	{
		DriftPlatformNetDataComponent component = _entity.GetComponent<DriftPlatformNetDataComponent, Game>();
		component.InstanceId = _spawnInfo.InstanceId;
		component.EventName = _spawnInfo.EventName;
		component.Scale = _spawnInfo.SpawnScale;
		component.DoorStateOfStart = _spawnInfo.DoorStateOfStart;
		component.DoorStateOfStop = _spawnInfo.DoorStateOfStop;
	}

	private void InitTransInfo(World _world, Entity _entity, in DriftPlatformSpawnInfo _spawnInfo)
	{
		TransformPositionComponent component = _entity.GetComponent<TransformPositionComponent>();
		if (component != null)
		{
			component.LogicPosition = _spawnInfo.SpawnPos;
			component.EnableInterpolate = true;
		}
		TransformRotationComponent component2 = _entity.GetComponent<TransformRotationComponent>();
		if (component2 != null)
		{
			component2.LogicRotation = _spawnInfo.SpawnRot;
			component2.EnableInterpolate = true;
		}
	}

	private void InitBoundaryListenerInfo(World _world, Entity _entity, in DriftPlatformSpawnInfo _spawnInfo)
	{
		BoundaryListenerComponent component = _entity.GetComponent<BoundaryListenerComponent, Game>();
		if (component != null)
		{
			component.BindCombatActor = this;
			component.CollisionTraceLayer = PhysicsLayerDefine.GetInteractCheckAllFlag();
			component.ListenerShape = EBoundaryListenerShape.OBB;
			component.Center = new float3(_spawnInfo.Center.x, _spawnInfo.Center.y, _spawnInfo.Center.z);
			component.Radius = _spawnInfo.Radius;
			component.RadiusSqr = _spawnInfo.Radius * _spawnInfo.Radius;
			component.HalfExtents = new float3(_spawnInfo.HalfExtents.x, _spawnInfo.HalfExtents.y, _spawnInfo.HalfExtents.z);
		}
	}

	private void InitTargetRoadCom(World _world, Entity _entity, in DriftPlatformSpawnInfo _spawnInfo)
	{
		_entity.GetComponent<MoveRoadTargetComponent>().Init(this, in _spawnInfo);
		_entity.ModifyComponent<MoveRoadTargetComponent>(1);
	}

	public override void OnInitialize(params object[] args)
	{
		PreBaseInitialize();
		base.OnInitialize(args);
		AfterBaseInitialize();
	}

	private void PreBaseInitialize()
	{
		InitModelData();
		InitCarrierCom();
	}

	private void AfterBaseInitialize()
	{
	}

	public override void OnShutDown()
	{
		LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_DriftPlatform>(AttachedWorld, EModuleCfgType.DriftPlatform)?.UnRegisterEntity(AttachedEntity);
		base.OnShutDown();
	}

	private void InitModelData()
	{
		DriftPlatformNetDataComponent component = AttachedEntity.GetComponent<DriftPlatformNetDataComponent, Game>();
		AttachedEntity.GetComponent<DriftPlatformModeDataComponent, Game>().Init(AttachedWorld, component.InstanceId);
	}

	private void InitCarrierCom()
	{
		AttachedEntity.GetComponent<DriftCarrierComponent>().Init(GetInstanceXls());
	}

	public DriftPlatformInstance GetInstanceXls()
	{
		if (AttachedEntity == null)
		{
			return null;
		}
		return AttachedEntity.GetComponent<DriftPlatformModeDataComponent, Game>()?.InsranceXls;
	}

	public override float3 GetLogicPos()
	{
		Entity attachedEntity = AttachedEntity;
		return ((attachedEntity != null) ? attachedEntity.GetComponent<TransformPositionComponent>() : null)?.LogicPosition ?? base.GetLogicPos();
	}

	public override quaternion GetLogicRotation()
	{
		return AttachedEntity.GetComponent<TransformRotationComponent>()?.LogicRotation.ToQuaternion().ToQuaternion() ?? quaternion.identity;
	}

	public float3 GetLogicScale()
	{
		return AttachedEntity.GetComponent<DriftPlatformNetDataComponent, Game>().Scale;
	}

	public void OpenDoor()
	{
		SceneChildManageComponent component = AttachedEntity.GetComponent<SceneChildManageComponent, Game>();
		if (component == null)
		{
			return;
		}
		Entity entityByChildIndex = component.GetEntityByChildIndex(AttachedWorld, -1);
		if (entityByChildIndex == null)
		{
			return;
		}
		CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entityByChildIndex);
		if (combatActor != null)
		{
			DriftPlatformNetDataComponent component2 = AttachedEntity.GetComponent<DriftPlatformNetDataComponent, Game>();
			if (component2 != null)
			{
				combatActor.ChangeHandleState(component2.DoorStateOfStart, AttachedWorld.CommandFrameTime);
			}
		}
	}

	public void CloseDoor()
	{
		SceneChildManageComponent component = AttachedEntity.GetComponent<SceneChildManageComponent, Game>();
		if (component == null)
		{
			return;
		}
		Entity entityByChildIndex = component.GetEntityByChildIndex(AttachedWorld, -1);
		if (entityByChildIndex == null)
		{
			return;
		}
		CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entityByChildIndex);
		if (combatActor != null)
		{
			DriftPlatformNetDataComponent component2 = AttachedEntity.GetComponent<DriftPlatformNetDataComponent, Game>();
			if (component2 != null)
			{
				combatActor.ChangeHandleState(component2.DoorStateOfStop, AttachedWorld.CommandFrameTime);
			}
		}
	}
}
