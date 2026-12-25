using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SelectWishJewelryDataSection : SelectWishJewelryDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		SelectWishJewelryDataSectionNtf selectWishJewelryDataSectionNtf = p1 as SelectWishJewelryDataSectionNtf;
		_0024PCb((ushort)selectWishJewelryDataSectionNtf.Version, (ushort)selectWishJewelryDataSectionNtf.Version);
		foreach (ProWishJewelryPoolInfo poolInfo in selectWishJewelryDataSectionNtf.PoolInfos)
		{
			WishJewelryPoolInfo wishJewelryPoolInfo = PBTransformer._0024DEB(poolInfo);
			if (wishJewelryPoolInfo != null)
			{
				PoolInfos.set_Item(wishJewelryPoolInfo.Id, wishJewelryPoolInfo);
			}
		}
	}
}
