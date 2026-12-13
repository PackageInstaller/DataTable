using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_MainTaskBlock)]
public class GuideConditionMainTaskBlock : GuideCondition
{
	protected override bool OnCheck()
	{
		if (CampMapTask.Instance != null)
		{
			return CampMapTask.Instance.MainTaskCharID == 0;
		}
		return false;
	}
}
