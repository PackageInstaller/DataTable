using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIPetWarehouse
{
	public static List<int> assetBarItems = new List<int>
	{
		TableCenter.global.PetUnlockAttributeSlotCost.get_Item(0),
		TableCenter.global.PetExpItemCid,
		TableCenter.global.PetPopItemCid,
		TableCenter.global.PetRefineItemCid
	};
}
