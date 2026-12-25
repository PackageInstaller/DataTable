using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_HideHint)]
public class GuideActionHideHint : GuideAction
{
	protected override void OnHandle()
	{
		int param = GetParam<int>(0);
		Debug.Log($"StartGuide: HideGuideHint {param}");
		Singleton<EventManager>.Instance._0024BOb(EventID.GuideHintHide, param);
		End();
	}
}
