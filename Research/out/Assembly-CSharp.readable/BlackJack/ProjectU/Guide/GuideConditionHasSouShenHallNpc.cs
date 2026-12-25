using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_HasSouShenHallNpc)]
public class GuideConditionHasSouShenHallNpc : GuideCondition
{
	protected override bool OnCheck()
	{
		int param = GetParam<int>(0);
		if (!(UIManager.Instance.FindUITaskWithName(typeof(HallUITask).Name) is HallUITask hallUITask))
		{
			return false;
		}
		return hallUITask.GetHallSlot(E_HallCharPosType.FengYaoLu, param) != null;
	}
}
