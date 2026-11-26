using Lens.Framework;

namespace Azur.Gameplay.Filter;

public class AnyEnemyFilterTargetCreateData : BaseFilterTargetCreateData
{
	protected override BaseFilterTargetLogic CreateLogicInternal()
	{
		return ClassManager.Get<AnyEnemyFilterTargetLogic>();
	}
}
