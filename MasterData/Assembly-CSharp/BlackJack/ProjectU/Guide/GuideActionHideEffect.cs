using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_HideEffect)]
public class GuideActionHideEffect : GuideAction
{
	protected override void OnHandle()
	{
		int param = GetParam<int>(0);
		Debug.Log($"StartGuide: HideEffect {param}");
		Singleton<GuideManager>.Instance.HideEffect(param);
		End();
	}
}
