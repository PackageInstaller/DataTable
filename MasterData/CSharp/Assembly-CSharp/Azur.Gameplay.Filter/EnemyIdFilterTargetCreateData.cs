using Lens.Framework;

namespace Azur.Gameplay.Filter;

public class EnemyIdFilterTargetCreateData : BaseFilterTargetCreateData
{
	public int enemyId { get; set; }

	protected override BaseFilterTargetLogic CreateLogicInternal()
	{
		EnemyIdFilterTargetLogic enemyIdFilterTargetLogic = ClassManager.Get<EnemyIdFilterTargetLogic>();
		enemyIdFilterTargetLogic.enemyId = enemyId;
		return enemyIdFilterTargetLogic;
	}
}
