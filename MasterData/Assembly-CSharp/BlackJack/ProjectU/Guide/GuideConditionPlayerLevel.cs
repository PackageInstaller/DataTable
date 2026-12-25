using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_PlayerLevel)]
public class GuideConditionPlayerLevel : GuideCondition
{
	protected override bool OnCheck()
	{
		return gamePlayer._0024wjD() >= GetParam<int>(0);
	}
}
