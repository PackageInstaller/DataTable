using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_HideAllHint)]
public class GuideActionHideAllHint : GuideAction
{
	protected override void OnHandle()
	{
		Debug.Log("StartGuide: HideAllHint");
		Singleton<EventManager>.Instance._0024bOb(EventID.GuideHintAllHide);
		End();
	}
}
