namespace BlackJack.ProjectU.UI;

public class WishJewelrySetTrackItemNetTask : NetWorkTaskBase
{
	private int m_activityId;

	private int m_poolId;

	private int m_trackItemId;

	public WishJewelrySetTrackItemNetTask(int p1, int p2, int p3)
	{
		m_activityId = p1;
		m_poolId = p2;
		m_trackItemId = p3;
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

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
