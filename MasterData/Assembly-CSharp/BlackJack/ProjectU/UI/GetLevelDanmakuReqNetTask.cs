using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GetLevelDanmakuReqNetTask : NetWorkTaskBase
{
	private readonly int m_battleType;

	private readonly int m_battleSceneId;

	public GetLevelDanmakuReqNetTask(int _1, int _1)
	{
		m_battleType = _1;
		m_battleSceneId = _1;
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

	protected void OnMessageAck(int _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
