using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public static class DamageNotAOEEntityUtils
{
	public static void SpawnDamageNotAoE(World world, AOEFromParams aoeFromParams, float3 spawnPosition, quaternion spawnRotation, float3 forwardVector, float delayCreateTime)
	{
		if (world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAoe.DataMap.ContainsKey(aoeFromParams.AOEId) && (world.IsRunningDedicatedServer() || world.IsStandalone))
		{
			SpawnAOEAction(world, aoeFromParams);
		}
	}

	private static void SpawnAOEAction(World world, AOEFromParams aoeFromParams)
	{
	}
}
