using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class WayPointEventInfo
{
	public ConfigDataWayPointEventInfo m_eventConfInfo;

	public ConfigDataDialogueInfo m_dialogInfoBefore;

	public ConfigDataDialogueInfo m_dialogInfoAfter;

	public int m_videoAfter;

	public WayPointInfo m_wayPointInfo;

	public int m_battleSceneId;

	public WayPointEventInfo(int p1, WayPointInfo p2)
	{
		m_eventConfInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1);
		if (m_eventConfInfo.DialogBeforeId != 0)
		{
			m_dialogInfoBefore = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(m_eventConfInfo.DialogBeforeId);
		}
		if (m_eventConfInfo.DialogAfterId != 0)
		{
			m_dialogInfoAfter = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(m_eventConfInfo.DialogAfterId);
		}
		m_videoAfter = m_eventConfInfo.CutInVideoId;
		m_battleSceneId = 0;
		if (m_eventConfInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Dialog)
		{
			m_dialogInfoBefore = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(m_eventConfInfo.FuncTypeParam);
		}
		else
		{
			m_battleSceneId = m_eventConfInfo.FuncTypeParam;
		}
		m_wayPointInfo = p2;
	}
}
