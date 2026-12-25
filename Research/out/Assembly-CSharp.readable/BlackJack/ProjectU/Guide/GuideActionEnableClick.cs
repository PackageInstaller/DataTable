using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_EnableClick)]
public class GuideActionEnableClick : GuideAction
{
	protected override void OnHandle()
	{
		bool param = GetParam<bool>(0);
		Debug.Log($"StartGuide: EnableClick {param}");
		Singleton<GuideManager>.Instance.SetEnableInput(EGuideEnableInputType.ClickModel, param);
		End();
	}
}
