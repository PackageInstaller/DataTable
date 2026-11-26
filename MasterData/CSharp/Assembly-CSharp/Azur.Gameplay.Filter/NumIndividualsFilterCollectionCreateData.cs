using Lens.Framework;

namespace Azur.Gameplay.Filter;

public class NumIndividualsFilterCollectionCreateData : BaseFilterCollectionCreateData
{
	public int quantity { get; set; }

	protected override BaseFilterCollectionLogic CreateLogicInternal()
	{
		NumIndividualsFilterCollectionLogic numIndividualsFilterCollectionLogic = ClassManager.Get<NumIndividualsFilterCollectionLogic>();
		numIndividualsFilterCollectionLogic.quantity = quantity;
		return numIndividualsFilterCollectionLogic;
	}
}
