using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_XiYouRogueGameLevel)]
public class GuideConditionXiYouRogueGameLevel : GuideCondition
{
	protected override bool OnCheck()
	{
		int param = GetParam<int>(0);
		XiyouGameInfo xiyouGameInfo = GameStaticVar.gamePlayer._0024lae();
		if (xiyouGameInfo != null && xiyouGameInfo.Level == param)
		{
			return true;
		}
		return false;
	}
}
