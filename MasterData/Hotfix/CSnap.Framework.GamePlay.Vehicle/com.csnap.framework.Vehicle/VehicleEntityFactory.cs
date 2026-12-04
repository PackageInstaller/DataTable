using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace com.csnap.framework.Vehicle;

public class VehicleEntityFactory : EntityFactory
{
	private VehicleSpawnParameters m_spawnInfo;

	protected virtual VehicleSpawnParameters RealSpawnInfo => m_spawnInfo;

	public VehicleEntityFactory()
	{
		SpawnParametersType = typeof(VehicleSpawnParameters);
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EntityTypeNameToArchetype("Vehicle");
	}

	protected override void OnInitComponent_Common(World world, Entity entity)
	{
		base.OnInitComponent_Common(world, entity);
		entity.AddComponent<VehicleInputComponent>(1);
		entity.AddComponent<BoundaryListenerComponent>(1);
		entity.AddComponent<TransformPositionComponent>(1);
		entity.AddComponent<TransformRotationComponent>(1);
		entity.AddComponent<VehicleNetDataComponent>(1);
		entity.AddComponent<VehicleModeDataComponent>(1);
		entity.AddTag(1022);
		entity.AddTag(41);
		CreatCombatActor(world, entity);
	}

	protected override void OnInitComponent_Authority(World world, Entity entity)
	{
		base.OnInitComponent_Authority(world, entity);
		CombatActorVehicle obj = entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor as CombatActorVehicle;
		if ((VehicleSpawnParameters)m_SpawnParameter == null)
		{
			Debug.LogError("VehicleSpawnParameters is null");
		}
		obj.InitAuthority(world, entity, in ((VehicleSpawnParameters)m_SpawnParameter).SpawnInfo);
	}

	private void CreatCombatActor(World world, Entity entity)
	{
		BaseCombatActorComponent baseCombatActorComponent = entity.GetComponent<BaseCombatActorComponent>() ?? entity.AddComponent<BaseCombatActorComponent>(1);
		if (baseCombatActorComponent.BaseCombatActor == null)
		{
			baseCombatActorComponent.BaseCombatActor = new CombatActorVehicle(world, entity);
		}
	}
}
