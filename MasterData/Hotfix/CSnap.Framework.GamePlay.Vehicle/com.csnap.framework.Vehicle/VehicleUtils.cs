using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;

namespace com.csnap.framework.Vehicle;

public class VehicleUtils
{
	public static Entity SpawnVehicle(World world, float3 spawnPos, float3 spawnRot, float3 spawnScale, bool isDynamic, int instanceId, string _eventName)
	{
		VehicleSpawnInfo vehicleSpawnInfo = new VehicleSpawnInfo
		{
			SpawnPos = spawnPos,
			SpawnRot = spawnRot,
			SpawnScale = spawnScale,
			instanceId = instanceId,
			isDynamic = isDynamic
		};
		world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbVehicleInstance?.Get(instanceId);
		return VehicleSpawnFinalStep(world, vehicleSpawnInfo);
	}

	public static Entity SpawnSingleVehicle(World world, SingleVehicleConfig _singleConfig)
	{
		if (world == null)
		{
			return null;
		}
		VehicleSpawnInfo vehicleSpawnInfo = new VehicleSpawnInfo
		{
			instanceId = _singleConfig.instanceId,
			isDynamic = _singleConfig.isDynamic,
			Center = _singleConfig.Center.ToFloat3(),
			Radius = _singleConfig.radius,
			HalfExtents = _singleConfig.Size.ToFloat3() * _singleConfig.VehicleSpawnScale.ToFloat3(),
			SpawnPos = _singleConfig.VehicleSpawnPoint.ToFloat3(),
			SpawnRot = _singleConfig.VehicleSpawnRotation.ToFloat3(),
			SpawnScale = _singleConfig.VehicleSpawnScale.ToFloat3()
		};
		return VehicleSpawnFinalStep(world, vehicleSpawnInfo);
	}

	public static Entity VehicleSpawnFinalStep(World world, VehicleSpawnInfo vehicleSpawnInfo)
	{
		VehicleSpawnParameters vehicleSpawnParameters = world.AcquireEntitySpawnParameters<VehicleEntityFactory, VehicleSpawnParameters>(0u);
		vehicleSpawnParameters.SpawnInfo = vehicleSpawnInfo;
		return world.CreateEntity<Game>(EEntityUsage.Replicated, vehicleSpawnParameters);
	}

	public static void StaticVehicleSpawnFlowTest(World world)
	{
		SingleVehicleConfig singleConfig = new SingleVehicleConfig
		{
			eventName = "VehicleStandalone",
			instanceId = 1,
			isDynamic = false,
			Center = new Seliz_float3(0f, 0f, 0f),
			radius = 1f,
			Size = new Seliz_float3(1f, 1f, 1f),
			VehicleSpawnPoint = new Seliz_float3(0f, 0f, 0f),
			VehicleSpawnRotation = new Seliz_float3(0f, 0f, 0f),
			VehicleSpawnScale = new Seliz_float3(1f, 1f, 1f)
		};
		SpawnSingleVehicle(world, singleConfig);
	}
}
