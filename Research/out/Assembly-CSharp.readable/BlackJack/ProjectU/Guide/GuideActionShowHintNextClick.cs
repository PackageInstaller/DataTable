using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ShowHintNextClick)]
public class GuideActionShowHintNextClick : GuideAction
{
	protected override void OnHandle()
	{
		int param = GetParam<int>(0);
		Debug.Log($"StartGuide: ShowHintNextClick {param}");
		Singleton<EventManager>.Instance._0024BOb(EventID.GuideHintShowNextClick, param);
		End();
	}
}
