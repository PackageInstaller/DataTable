using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_WayPointEventFinished)]
public class GuideTriggerWayPointEventFinished : GuideTrigger
{
	private int m_eventId;

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.WprldMap_OnTreasureBoxOrEvent, OnEventFinished);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024zob<int>(EventID.WprldMap_OnTreasureBoxOrEvent, OnEventFinished);
	}

	private void OnEventFinished(int p1)
	{
		m_eventId = p1;
		TryTrigger();
	}

	protected override bool CheckTrigger()
	{
		return ContainsParam(m_eventId.ToString());
	}
}
