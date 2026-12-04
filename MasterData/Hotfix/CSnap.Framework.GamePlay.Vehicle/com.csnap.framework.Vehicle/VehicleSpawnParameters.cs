using CSnap.Core;

namespace com.csnap.framework.Vehicle;

public class VehicleSpawnParameters : BaseSceneEntitySpawnParameters
{
	public VehicleSpawnInfo SpawnInfo;

	protected override void OnReset()
	{
		base.OnReset();
		SpawnInfo = default;
	}
}
