using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PostBattleReportWallDanmakuReqNetTask : NetWorkTaskBase
{
	private string m_content;

	private ulong m_instanceId;

	private PostDanmakuEntry m_postDanmaku;

	public PostBattleReportWallDanmakuReqNetTask(ulong p1, PostDanmakuEntry p2)
	{
		m_instanceId = p1;
		m_postDanmaku = p2;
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
		return m_playerContext.SendBattleReportWallBattleRecordLevelDanmakuPostReq(m_instanceId, m_postDanmaku);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBattleReportWallBattleRecordLevelDanmakuPostAck += OnMessagePostAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBattleReportWallBattleRecordLevelDanmakuPostAck -= OnMessagePostAck;
	}

	protected void OnMessagePostAck(int p1, string p2)
	{
		Result = p1;
		m_content = p2;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
			Debug.LogErrorFormat("BattleReportInstanceId: {0}", m_instanceId);
		}
		OnTransactionComplete();
	}
}
