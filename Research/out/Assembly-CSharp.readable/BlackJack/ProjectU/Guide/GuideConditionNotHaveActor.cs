using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_NotHaveActor)]
public class GuideConditionNotHaveActor : GuideCondition
{
	protected override bool OnCheck()
	{
		int param = GetParam<int>(0);
		return gamePlayer._0024snD(param) == null;
	}
}
