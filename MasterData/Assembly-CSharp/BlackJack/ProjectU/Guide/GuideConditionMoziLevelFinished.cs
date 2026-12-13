using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_MoziLevelFinished)]
public class GuideConditionMoziLevelFinished : GuideCondition
{
	protected override bool OnCheck()
	{
		int param = GetParam<int>(0);
		bool param2 = GetParam<bool>(1);
		return GameStaticVar.gamePlayer._0024GZD(param) == param2;
	}
}
