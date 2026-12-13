namespace BlackJack.ProjectU.UI;

public class ActivityCampNetTask : NetWorkTaskBase
{
	private int m_cardPoolId;

	public ActivityCampNetTask(int _1)
	{
		m_cardPoolId = _1;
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

	private void OnManualUnlockCardPoolAck(int _1, int _1)
	{
		Result = _1;
		if (m_cardPoolId != _1)
		{
			Debug.LogError("m_cardPoolId != selectCardPoolId: " + _1);
			Result = int.MinValue;
		}
		OnTransactionComplete();
	}
}
