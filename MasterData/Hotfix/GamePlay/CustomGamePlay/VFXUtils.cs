using CSnap.Core;

namespace CustomGamePlay;

public static class VFXUtils
{
	public const int TurretFallOffVFXId = 491404;

	public const int TurretFallOffMsgTip = 1802;

	public static long SpawnVFX(World world, VFXBaseSpawnParam spawnParam)
	{
		return world.GetService<IVFXService>(World.GetServiceType("VFXService")).SpawnVFX(world, spawnParam);
	}

	public static long SpawnAsyncVFX(World world, VFXBaseSpawnParam spawnParam)
	{
		return world.GetService<IVFXService>(World.GetServiceType("VFXService")).SpawnAsyncVFX(world, spawnParam);
	}

	public static void DeSpawnVFX(World world, IVFX vfx)
	{
		world.GetService<IVFXService>(World.GetServiceType("VFXService")).DeSpawnVFX(world, vfx.GetVFXIndex());
	}

	public static void DeSpawnVFX(World world, long vfxIndex)
	{
		world.GetService<IVFXService>(World.GetServiceType("VFXService")).DeSpawnVFX(world, vfxIndex);
	}

	public static IVFX GetVFX(World world, long vfxIndex)
	{
		return world.GetService<IVFXService>(World.GetServiceType("VFXService")).GetVFX(world, vfxIndex);
	}
}
