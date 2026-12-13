using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeConfirmOneEventNetTask : NetWorkTaskBase
{
	public CliqueChallengeEventInfo m_eventInfo;

	public JianghuPracticeConfirmOneEventNetTask(JianghuEventParamInfo _1)
	{
		m_eventInfo = new CliqueChallengeEventInfo();
		ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(_1.eventId);
		m_eventInfo.CliqueType = configDataCliqueChallengeEventInfo.CliqueType;
		m_eventInfo.CharIds = _1.charIds;
		m_eventInfo.LevelId = _1.eventId;
		m_eventInfo.IsComplete = GameStaticVar.gamePlayer._0024hOD(_1.eventId, _1.charIds, out var _);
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

	private void OnEventCompleteAck(int _1, CliqueChallengeEventInfo _1)
	{
		Result = _1;
		m_eventInfo = _1;
		OnTransactionComplete();
	}
}
