using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_HasEntrustMission)]
public class GuideConditionHasEntrustMission : GuideCondition
{
	protected override bool OnCheck()
	{
		bool param = GetParam<bool>(0);
		return UnchartedUIUtility.NeedShowEntrustRedMark() == param;
	}
}
