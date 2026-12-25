using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeConfirmOneEventNetTask : NetWorkTaskBase
{
	public CliqueChallengeEventInfo m_eventInfo;

	public JianghuPracticeConfirmOneEventNetTask(JianghuEventParamInfo p1)
	{
		m_eventInfo = new CliqueChallengeEventInfo();
		ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(p1.eventId);
		m_eventInfo.CliqueType = configDataCliqueChallengeEventInfo.CliqueType;
		m_eventInfo.CharIds = p1.charIds;
		m_eventInfo.LevelId = p1.eventId;
		m_eventInfo.IsComplete = GameStaticVar.gamePlayer._0024jPD(p1.eventId, p1.charIds, out var _);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCliqueChallengeCompleteEventAck += OnEventCompleteAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCliqueChallengeCompleteEventAck -= OnEventCompleteAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendCliqueChallengeCompleteEventReq(m_eventInfo);
	}

	private void OnEventCompleteAck(int p1, CliqueChallengeEventInfo p2)
	{
		Result = p1;
		m_eventInfo = p2;
		OnTransactionComplete();
	}
}
