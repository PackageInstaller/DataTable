using Lens.Framework;

namespace Azur.Gameplay.Filter;

public class SpawnerIdTargetCreateData : BaseFilterTargetCreateData
{
	public int spawnerId { get; set; }

	protected override BaseFilterTargetLogic CreateLogicInternal()
	{
		SpawnerIdFilterTargetLogic spawnerIdFilterTargetLogic = ClassManager.Get<SpawnerIdFilterTargetLogic>();
		spawnerIdFilterTargetLogic.spawerId = spawnerId;
		return spawnerIdFilterTargetLogic;
	}
}
