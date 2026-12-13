using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_NoviceOpen)]
public class GuideConditionNoviceOpen : GuideCondition
{
	protected override bool OnCheck()
	{
		return !gamePlayer._0024qXD();
	}
}
