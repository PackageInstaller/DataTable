using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_MainBattleStarted)]
public class GuideTriggerMainBattleStarted : GuideTrigger
{
	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024MNb(EventID.BattleMessage_MainBattleStart, OnMainBattleStart);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024pNb(EventID.BattleMessage_MainBattleStart, OnMainBattleStart);
	}

	protected override bool CheckTrigger()
	{
		return true;
	}

	private void OnMainBattleStart()
	{
		TryTrigger();
	}
}
