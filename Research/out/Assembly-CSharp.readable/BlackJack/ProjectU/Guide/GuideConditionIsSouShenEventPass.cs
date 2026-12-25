using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_IsSouShenEventPass)]
public class GuideConditionIsSouShenEventPass : GuideCondition
{
	protected override bool OnCheck()
	{
		int param = GetParam<int>(0);
		return gamePlayer._0024vFe(param);
	}
}
