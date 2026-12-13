using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SelectWishJewelryDataContainer : SelectWishJewelryDataContainerBase, ISelectWishJewelryDataContainer, ISelectWishJewelryDataContainerBase
{
	private SelectWishJewelryDataSection _0024ieb;

	public override void _0024ZZd(SelectWishJewelryDataSectionBase _1)
	{
		base._0024ZZd(_1);
		_0024ieb = _1 as SelectWishJewelryDataSection;
	}

	public void _0024zZd(WishJewelrySelectResultInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		WishJewelryPoolInfo wishJewelryPoolInfo = _0024iYe(_1.PoolId, _1: true);
		if (_1.IsSingle)
		{
			wishJewelryPoolInfo.SingleSelectedTimes++;
		}
		else
		{
			wishJewelryPoolInfo.FiveSelectedTimes++;
		}
		wishJewelryPoolInfo.CurGuaranteedTimes = _1.CurGuaranteedTimes;
		wishJewelryPoolInfo.DoneGetTrackTimes = _1.DoneGetTrackTimes;
		wishJewelryPoolInfo.CurTrackSSRTimes = _1.CurTrackSSRTimes;
		if (_1.IncSelectedCoreItemIds != null)
		{
			foreach (int incSelectedCoreItemId in _1.IncSelectedCoreItemIds)
			{
				wishJewelryPoolInfo.SelectedCoreItemIds.Add(incSelectedCoreItemId);
			}
		}
		if (_1.IncSelectedTrackItemIds != null)
		{
			foreach (int incSelectedTrackItemId in _1.IncSelectedTrackItemIds)
			{
				wishJewelryPoolInfo.SelectedTrackItemIds.Add(incSelectedTrackItemId);
			}
		}
		if (_1.IncSelectedRecordInfos != null)
		{
			wishJewelryPoolInfo.SelectedRecordInfos.AddRange(_1.IncSelectedRecordInfos);
		}
		wishJewelryPoolInfo.LastSelectedTime = _1.LastSelectedTime;
		wishJewelryPoolInfo.IsClosed = _1.IsClosed;
	}
}
