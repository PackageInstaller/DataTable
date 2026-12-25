using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_HideTip)]
public class GuideActionHideTip : GuideAction
{
	protected override void OnHandle()
	{
		Debug.Log("StartGuide: HideTip");
		Singleton<EventManager>.Instance._0024bOb(EventID.GuideTipHide);
		End();
	}
}
