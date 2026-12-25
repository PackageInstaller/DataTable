namespace BlackJack.ProjectU.UI;

public class ActivityCampNetTask : NetWorkTaskBase
{
	private int m_cardPoolId;

	public ActivityCampNetTask(int p1)
	{
		m_cardPoolId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendManualUnlockCardPoolReq(m_cardPoolId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnManualUnlockCardPoolAck += OnManualUnlockCardPoolAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnManualUnlockCardPoolAck -= OnManualUnlockCardPoolAck;
		base.UnregisterNetworkEvent();
	}

	private void OnManualUnlockCardPoolAck(int p1, int p2)
	{
		Result = p1;
		if (m_cardPoolId != p2)
		{
			Debug.LogError("m_cardPoolId != selectCardPoolId: " + p2);
			Result = int.MinValue;
		}
		OnTransactionComplete();
	}
}
