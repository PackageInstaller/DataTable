using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_ChasmNodeCompleted)]
public class GuideConditionChasmNodeCompleted : GuideCondition
{
	protected override bool OnCheck()
	{
		int param = GetParam<int>(0);
		bool param2 = GetParam<bool>(1);
		return ChasmUIUtil.IsNodeComplete(param) == param2;
	}
}
