using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_IsChasmOpened)]
public class GuideCondtionIsChasmOpened : GuideCondition
{
	protected override bool OnCheck()
	{
		bool param = GetParam<bool>(0);
		return ChasmUIUtil.CanOpen(p1: false) == param;
	}
}
