using CSnap.Core;

namespace CustomGamePlay;

public class SummonedSpawnParameters : BaseSceneEntitySpawnParameters
{
	public SummonedSpawnInfo SpawnInfo;

	protected override void OnReset()
	{
		base.OnReset();
		SpawnInfo = default;
	}
}
