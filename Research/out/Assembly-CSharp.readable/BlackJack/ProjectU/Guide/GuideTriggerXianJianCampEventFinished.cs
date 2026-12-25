using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_XianJianCampEventFinished)]
public class GuideTriggerXianJianCampEventFinished : GuideTrigger
{
	private int m_eventId;

	protected override void RegisterListener()
	{
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.Camp_XianJianEventEnd, OnCampEventEnd);
	}

	protected override void UnregisterListener()
	{
		Singleton<EventManager>.Instance._0024zob<int>(EventID.Camp_XianJianEventEnd, OnCampEventEnd);
	}

	private void OnCampEventEnd(int p1)
	{
		m_eventId = p1;
		TryTrigger();
	}

	protected override bool CheckTrigger()
	{
		return m_eventId == GetParam<int>(0);
	}

	protected override void OnTriggerFailed()
	{
		base.OnTriggerFailed();
		LogCondition();
	}
}
