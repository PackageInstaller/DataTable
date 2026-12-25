using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_RiftLevelFinished)]
public class GuideConditionRiftLevelFinished : GuideCondition
{
	protected override bool OnCheck()
	{
		return GameStaticVar.gamePlayer._0024TXD(GetParam<int>(0));
	}
}
