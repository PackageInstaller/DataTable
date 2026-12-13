using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_GuideGroupNotFinished)]
public class GuideConditionGuideGroupNotFinished : GuideCondition
{
	protected override bool OnCheck()
	{
		return !Singleton<GuideManager>.Instance.CheckStepGroupComplete(GetParam<int>(0), _1: false);
	}
}
