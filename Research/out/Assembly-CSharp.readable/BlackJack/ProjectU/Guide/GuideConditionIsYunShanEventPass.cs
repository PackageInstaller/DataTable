using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_IsYunShanEventPass)]
public class GuideConditionIsYunShanEventPass : GuideCondition
{
	protected override bool OnCheck()
	{
		int param = GetParam<int>(0);
		int param2 = GetParam<int>(1);
		if (YunShanBigMapUIUtil.GetCurActivityEntryId() != param)
		{
			return false;
		}
		return gamePlayer._0024FGD(param, param2);
	}
}
