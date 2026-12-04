using CSnap.Core;
using cfg.XGameplay;

namespace CustomGamePlay;

public class PhysicsUtil
{
	public static bool CanPenetrateMaterial(World world, uint materialId)
	{
		return world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TBPhysicMaterialConfig.Get((int)materialId)?.CanPene ?? false;
	}

	public static PhysicMaterialConfig GetPhysicsMaterial(World world, uint materialId)
	{
		return world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TBPhysicMaterialConfig.Get((int)materialId);
	}

	public static int GetMaterialPenetrateLevel(World world, uint materialId)
	{
		return world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TBPhysicMaterialConfig.Get((int)materialId)?.PeneLevel ?? 3;
	}
}
