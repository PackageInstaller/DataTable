using CSnap.Core;

namespace CustomGamePlay;

public class DriftPlatformSpawnParameters : BaseSceneEntitySpawnParameters
{
	public DriftPlatformSpawnInfo SpawnInfo;

	protected override void OnReset()
	{
		base.OnReset();
		SpawnInfo = default;
	}
}
