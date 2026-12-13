using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class SelectWishJewelryDataSectionBase : DataSection
{
	public Dictionary<int, WishJewelryPoolInfo> PoolInfos = new Dictionary<int, WishJewelryPoolInfo>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_SelectWishJewelry;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		PoolInfos.Clear();
	}
}
