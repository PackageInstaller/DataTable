using CSnap.Core;

namespace CustomGamePlay;

public class CompositeOrganSpawnParameters : BaseSceneEntitySpawnParameters
{
	public CompositeOrganSpawnInfo SpawnInfo;

	protected override void OnReset()
	{
		base.OnReset();
		SpawnInfo = default;
	}
}
