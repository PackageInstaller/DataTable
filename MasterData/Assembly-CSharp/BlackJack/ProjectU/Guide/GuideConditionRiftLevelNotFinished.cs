using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_RiftLevelNotFinished)]
public class GuideConditionRiftLevelNotFinished : GuideCondition
{
	protected override bool OnCheck()
	{
		return !GameStaticVar.gamePlayer._0024RWD(GetParam<int>(0));
	}
}
