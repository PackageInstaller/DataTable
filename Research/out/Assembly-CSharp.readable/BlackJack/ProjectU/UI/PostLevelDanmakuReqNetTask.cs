using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PostLevelDanmakuReqNetTask : NetWorkTaskBase
{
	private string m_content;

	private readonly int m_battleType;

	private readonly int m_battleSceneId;

	private readonly PostDanmakuEntry m_postDanmaku;

	public PostDanmakuEntry PostDanmaku => m_postDanmaku;

	public PostLevelDanmakuReqNetTask(int p1, int p2, PostDanmakuEntry p3)
	{
		m_battleType = p1;
		m_battleSceneId = p2;
		m_postDanmaku = p3;
	}

	public DanmakuEntry GetDanmakuEntry()
	{
		return new DanmakuEntry
		{
			Content = m_content,
			UserId = m_playerContext.GamePlayer._0024qkD()
		};
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendPostLevelDanmakuReq(m_battleType, m_battleSceneId, m_postDanmaku);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnLevelDanmakuPostAck += OnMessagePostAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnLevelDanmakuPostAck -= OnMessagePostAck;
	}

	protected void OnMessagePostAck(int p1, string p2)
	{
		Result = p1;
		m_content = p2;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
			Debug.LogErrorFormat("BattleType: {0}, BattleSceneId: {1}", (BattleType)m_battleType, m_battleSceneId);
		}
		OnTransactionComplete();
	}
}
