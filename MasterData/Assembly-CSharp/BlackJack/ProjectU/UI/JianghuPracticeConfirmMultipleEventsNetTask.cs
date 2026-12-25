using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeConfirmMultipleEventsNetTask : NetWorkTaskBase
{
	public List<CliqueChallengeEventInfo> m_eventInfos;

	public JianghuPracticeConfirmMultipleEventsNetTask(List<JianghuEventParamInfo> p1)
	{
		m_eventInfos = new List<CliqueChallengeEventInfo>();
		foreach (JianghuEventParamInfo item in p1)
		{
			CliqueChallengeEventInfo cliqueChallengeEventInfo = new CliqueChallengeEventInfo();
			ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(item.eventId);
			cliqueChallengeEventInfo.CliqueType = configDataCliqueChallengeEventInfo.CliqueType;
			cliqueChallengeEventInfo.CharIds = item.charIds;
			cliqueChallengeEventInfo.LevelId = item.eventId;
			cliqueChallengeEventInfo.IsComplete = GameStaticVar.gamePlayer._0024jPD(item.eventId, item.charIds, out var _);
			m_eventInfos.Add(cliqueChallengeEventInfo);
		}
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCliqueChallengeUpdateEventsAck += OnUpdateEventsAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCliqueChallengeUpdateEventsAck -= OnUpdateEventsAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendCliqueChallengeUpdateEventsReq(m_eventInfos);
	}

	private void OnUpdateEventsAck(int p1, List<CliqueChallengeEventInfo> p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
