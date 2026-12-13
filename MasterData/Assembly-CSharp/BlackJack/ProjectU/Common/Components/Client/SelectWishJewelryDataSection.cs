using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SelectWishJewelryDataSection : SelectWishJewelryDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		SelectWishJewelryDataSectionNtf selectWishJewelryDataSectionNtf = _1 as SelectWishJewelryDataSectionNtf;
		_0024jcb((ushort)selectWishJewelryDataSectionNtf.Version, (ushort)selectWishJewelryDataSectionNtf.Version);
		foreach (ProWishJewelryPoolInfo poolInfo in selectWishJewelryDataSectionNtf.PoolInfos)
		{
			WishJewelryPoolInfo wishJewelryPoolInfo = PBTransformer._0024IDB(poolInfo);
			if (wishJewelryPoolInfo != null)
			{
				PoolInfos.set_Item(wishJewelryPoolInfo.Id, wishJewelryPoolInfo);
			}
		}
	}
}
