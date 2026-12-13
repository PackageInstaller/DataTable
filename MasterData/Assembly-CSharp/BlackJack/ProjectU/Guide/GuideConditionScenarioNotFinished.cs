using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_ScenarioNotFinished)]
public class GuideConditionScenarioNotFinished : GuideCondition
{
	protected override bool OnCheck()
	{
		int param = GetParam<int>(0);
		return !gamePlayer._0024dWD(param);
	}
}
