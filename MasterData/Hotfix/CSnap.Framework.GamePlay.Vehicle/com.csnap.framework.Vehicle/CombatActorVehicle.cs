using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace com.csnap.framework.Vehicle;

public class CombatActorVehicle : CombatActor
{
	public CombatActorVehicle(World world, Entity entity)
		: base(world, entity)
	{
	}

	public void InitAuthority(World world, Entity entity, in VehicleSpawnInfo spawnInfo)
	{
		InitNetInfo(world, entity, in spawnInfo);
		InitTransInfo(world, entity, in spawnInfo);
		InitBoundaryListenerInfo(world, entity, in spawnInfo);
	}

	private void InitBoundaryListenerInfo(World world, Entity entity, in VehicleSpawnInfo spawnInfo)
	{
		BoundaryListenerComponent component = entity.GetComponent<BoundaryListenerComponent>();
		if (component != null)
		{
			component.BindCombatActor = this;
			component.CollisionTraceLayer = PhysicsLayerDefine.GetInteractCheckAllFlag();
			component.ListenerShape = EBoundaryListenerShape.OBB;
			component.Center = spawnInfo.Center;
			component.Radius = spawnInfo.Radius;
			component.RadiusSqr = spawnInfo.Radius * spawnInfo.Radius;
			component.HalfExtents = new float3(spawnInfo.HalfExtents.x * 0.5f, spawnInfo.HalfExtents.y * 0.5f, spawnInfo.HalfExtents.z * 0.5f);
		}
	}

	private void InitNetInfo(World _world, Entity _entity, in VehicleSpawnInfo _spawnInfo)
	{
		if (_entity == null)
		{
			Debug.LogError("entity is null");
		}
		VehicleNetDataComponent component = _entity.GetComponent<VehicleNetDataComponent, Game>();
		component.InstanceId = _spawnInfo.instanceId;
		component.Scale = _spawnInfo.SpawnScale;
	}

	private void InitTransInfo(World _world, Entity _entity, in VehicleSpawnInfo _spawnInfo)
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

	public override void OnInitialize(params object[] args)
	{
		PreBaseInitialize();
		base.OnInitialize(args);
		AfterBaseInitialize();
	}

	private void PreBaseInitialize()
	{
		InitModelData();
	}

	private void AfterBaseInitialize()
	{
	}

	private void InitModelData()
	{
		VehicleNetDataComponent component = AttachedEntity.GetComponent<VehicleNetDataComponent, Game>();
		AttachedEntity.GetComponent<VehicleModeDataComponent, Game>().Init(AttachedWorld, component.InstanceId);
	}

	public VehicleInstace GetInstanceXls()
	{
		if (AttachedEntity == null)
		{
			return null;
		}
		return AttachedEntity.GetComponent<VehicleModeDataComponent, Game>()?.InstanceXls;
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
		return AttachedEntity.GetComponent<VehicleNetDataComponent, Game>().Scale;
	}
}
