using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideTriggerAttibute(UserGuideTriggerType.UserGuideTriggerType_BattleStarted)]
public class GuideTriggerBattleStarted : GuideTrigger
{
	protected override bool CheckTrigger()
	{
		return true;
	}
}
