using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_CampEventFinished)]
public class GuideConditionCampEventFinished : GuideCondition
{
	protected override bool OnCheck()
	{
		return gamePlayer._0024ALD(GetParam<int>(0));
	}
}
