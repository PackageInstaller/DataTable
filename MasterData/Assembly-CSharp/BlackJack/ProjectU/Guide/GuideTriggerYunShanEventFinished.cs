using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_YunShanEventFinished)]
public class GuideTriggerYunShanEventFinished : GuideTrigger
{
	protected override void RegisterListener()
	{
		Singleton<EventManager>.Instance._0024qNb(EventID.YunShanEventEnd, OnCampEventEnd);
	}

	protected override void UnregisterListener()
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.YunShanEventEnd, OnCampEventEnd);
	}

	private void OnCampEventEnd()
	{
		TryTrigger();
	}

	protected override bool CheckTrigger()
	{
		return true;
	}

	protected override void OnTriggerFailed()
	{
		base.OnTriggerFailed();
		LogCondition();
	}
}
