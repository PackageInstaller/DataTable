using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GetLevelDanmakuReqNetTask : NetWorkTaskBase
{
	private readonly int m_battleType;

	private readonly int m_battleSceneId;

	public GetLevelDanmakuReqNetTask(int p1, int p2)
	{
		m_battleType = p1;
		m_battleSceneId = p2;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendGetLevelDanmakuReq(m_battleType, m_battleSceneId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGetLevelDanmakuAck += OnMessageAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGetLevelDanmakuAck -= OnMessageAck;
	}

	protected void OnMessageAck(int p1)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
