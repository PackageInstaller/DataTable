using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_IsChasmOpened)]
public class GuideCondtionIsChasmOpened : GuideCondition
{
	protected override bool OnCheck()
	{
		bool param = GetParam<bool>(0);
		return ChasmUIUtil.CanOpen(_1: false) == param;
	}
}
