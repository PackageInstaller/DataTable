using CSnap.Core;

namespace CustomGamePlay;

public class InteractSpawnParameters : BaseSceneEntitySpawnParameters
{
	public InteractSpawnInfo SpawnInfo;

	protected override void OnReset()
	{
		base.OnReset();
		SpawnInfo = default;
	}
}
