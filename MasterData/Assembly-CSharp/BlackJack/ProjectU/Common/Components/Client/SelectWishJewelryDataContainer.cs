using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SelectWishJewelryDataContainer : SelectWishJewelryDataContainerBase, ISelectWishJewelryDataContainer, ISelectWishJewelryDataContainerBase
{
	private SelectWishJewelryDataSection _0024DGb;

	public override void _0024zFD(SelectWishJewelryDataSectionBase p1)
	{
		base._0024zFD(p1);
		_0024DGb = p1 as SelectWishJewelryDataSection;
	}

	public void _0024YFD(WishJewelrySelectResultInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		WishJewelryPoolInfo wishJewelryPoolInfo = _0024hGE(p1.PoolId, p2: true);
		if (p1.IsSingle)
		{
			wishJewelryPoolInfo.SingleSelectedTimes++;
		}
		else
		{
			wishJewelryPoolInfo.FiveSelectedTimes++;
		}
		wishJewelryPoolInfo.CurGuaranteedTimes = p1.CurGuaranteedTimes;
		wishJewelryPoolInfo.DoneGetTrackTimes = p1.DoneGetTrackTimes;
		wishJewelryPoolInfo.CurTrackSSRTimes = p1.CurTrackSSRTimes;
		if (p1.IncSelectedCoreItemIds != null)
		{
			foreach (int incSelectedCoreItemId in p1.IncSelectedCoreItemIds)
			{
				wishJewelryPoolInfo.SelectedCoreItemIds.Add(incSelectedCoreItemId);
			}
		}
		if (p1.IncSelectedTrackItemIds != null)
		{
			foreach (int incSelectedTrackItemId in p1.IncSelectedTrackItemIds)
			{
				wishJewelryPoolInfo.SelectedTrackItemIds.Add(incSelectedTrackItemId);
			}
		}
		if (p1.IncSelectedRecordInfos != null)
		{
			wishJewelryPoolInfo.SelectedRecordInfos.AddRange(p1.IncSelectedRecordInfos);
		}
		wishJewelryPoolInfo.LastSelectedTime = p1.LastSelectedTime;
		wishJewelryPoolInfo.IsClosed = p1.IsClosed;
	}
}
