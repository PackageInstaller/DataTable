using CSnap.Core;

namespace CustomGamePlay;

public class MonsterSpawnParameters : BaseSceneEntitySpawnParameters
{
	public MonsterSpawnInfo SpawnInfo;

	protected override void OnReset()
	{
		base.OnReset();
		SpawnInfo = default;
	}
}
