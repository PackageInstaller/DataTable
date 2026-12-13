using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_ArenaFirstRobotCompleted)]
public class GuideConditionArenaFirstRobotCompleted : GuideCondition
{
	protected override bool OnCheck()
	{
		bool param = GetParam<bool>(0);
		return GameStaticVar.gamePlayer._0024sBD() == param;
	}
}
