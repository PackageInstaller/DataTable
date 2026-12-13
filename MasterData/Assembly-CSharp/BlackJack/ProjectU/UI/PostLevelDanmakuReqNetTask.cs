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

	public PostLevelDanmakuReqNetTask(int _1, int _1, PostDanmakuEntry _1)
	{
		m_battleType = _1;
		m_battleSceneId = _1;
		m_postDanmaku = _1;
	}

	public DanmakuEntry GetDanmakuEntry()
	{
		return new DanmakuEntry
		{
			Content = m_content,
			UserId = m_playerContext.GamePlayer._0024ojD()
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

	protected void OnMessagePostAck(int _1, string _1)
	{
		Result = _1;
		m_content = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
			Debug.LogErrorFormat("BattleType: {0}, BattleSceneId: {1}", (BattleType)m_battleType, m_battleSceneId);
		}
		OnTransactionComplete();
	}
}
