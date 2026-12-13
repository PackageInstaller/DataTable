namespace BlackJack.ProjectU.UI;

public class WishJewelrySetTrackItemNetTask : NetWorkTaskBase
{
	private int m_activityId;

	private int m_poolId;

	private int m_trackItemId;

	public WishJewelrySetTrackItemNetTask(int _1, int _1, int _1)
	{
		m_activityId = _1;
		m_poolId = _1;
		m_trackItemId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSelectWishJewelrySetTrackItemReq(m_activityId, m_poolId, m_trackItemId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSelectWishJewelrySetTrackItemAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSelectWishJewelrySetTrackItemAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
