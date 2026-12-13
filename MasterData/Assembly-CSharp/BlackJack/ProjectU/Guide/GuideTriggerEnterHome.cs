using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_EnterHome)]
public class GuideTriggerEnterHome : GuideTrigger
{
	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024MNb(EventID.Home_Enter, TryTrigger);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024pNb(EventID.Home_Enter, TryTrigger);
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
