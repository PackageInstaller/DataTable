using Lens.Framework;

namespace Azur.Gameplay.Filter;

public class EnemyGroupFilterCollectionCreateData : BaseFilterCollectionCreateData
{
	protected override BaseFilterCollectionLogic CreateLogicInternal()
	{
		return ClassManager.Get<EnemyGroupFilterCollectionLogic>();
	}
}
