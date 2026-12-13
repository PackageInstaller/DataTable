using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_AppraiseNotOver)]
public class GuideConditionAppraiseNotOver : GuideCondition
{
	protected override bool OnCheck()
	{
		return true;
	}
}
