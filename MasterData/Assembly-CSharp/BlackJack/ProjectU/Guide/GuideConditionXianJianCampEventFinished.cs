using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_XianJianCampEventFinished)]
public class GuideConditionXianJianCampEventFinished : GuideCondition
{
	protected override bool OnCheck()
	{
		return gamePlayer._0024OgD(GetParam<int>(0));
	}
}
