using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_CanStartArena)]
public class GuideConditionCanStartArena : GuideCondition
{
	protected override bool OnCheck()
	{
		return ArenaHelper._0024GDb(_1: false) == GetParam<bool>(0);
	}
}
