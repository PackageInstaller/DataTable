using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_CanShowDianCangBox)]
public class GuideConditionCanShowDianCangBox : GuideCondition
{
	protected override bool OnCheck()
	{
		if (ULRCollectUtils.m_showBoxId != 0 && ULRCollectUtils.CanShowTip() && WorldMapUtil.CurrentStateIsCamp)
		{
			return WorldMapUtil.IsCurMapWorldMap();
		}
		return false;
	}
}
