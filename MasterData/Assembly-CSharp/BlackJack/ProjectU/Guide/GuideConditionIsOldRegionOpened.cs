using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_IsOldRegionOpened)]
public class GuideConditionIsOldRegionOpened : GuideCondition
{
	protected override bool OnCheck()
	{
		bool param = GetParam<bool>(0);
		return OldRegionUtils.IsShowRegion() == param;
	}
}
