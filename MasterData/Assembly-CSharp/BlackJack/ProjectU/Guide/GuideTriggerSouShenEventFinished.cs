using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_SouShenEventFinished)]
public class GuideTriggerSouShenEventFinished : GuideTrigger
{
	protected override void RegisterListener()
	{
		Singleton<EventManager>.Instance._0024MNb(EventID.SouShenEventEnd, OnCampEventEnd);
	}

	protected override void UnregisterListener()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.SouShenEventEnd, OnCampEventEnd);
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
