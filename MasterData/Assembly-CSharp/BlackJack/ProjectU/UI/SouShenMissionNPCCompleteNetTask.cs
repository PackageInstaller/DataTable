using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SouShenMissionNPCCompleteNetTask : NetWorkTaskBase
{
	public int m_npcId;

	public SouShenMissionNPCCompleteNetTask(int _1)
	{
		m_npcId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenMissionNPCCompleteReq(m_npcId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSouShenMissionNpcAck += OnSouShenCardComposeAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSouShenMissionNpcAck -= OnSouShenCardComposeAck;
	}

	private void OnSouShenCardComposeAck(int _1, int _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
