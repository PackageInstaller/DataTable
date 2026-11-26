using Lens.Framework;

namespace Azur.Gameplay.Filter;

public class AllFilterCollectionCreateData : BaseFilterCollectionCreateData
{
	protected override BaseFilterCollectionLogic CreateLogicInternal()
	{
		return ClassManager.Get<AllGroupFilterCollectionLogic>();
	}
}
