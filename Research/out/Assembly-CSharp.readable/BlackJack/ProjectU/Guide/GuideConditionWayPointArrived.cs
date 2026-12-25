using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_WayPointArrived)]
public class GuideConditionWayPointArrived : GuideCondition
{
	protected override bool OnCheck()
	{
		return gamePlayer._0024lED().m_id == GetParam<int>(0);
	}
}
