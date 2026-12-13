using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_EnableInput)]
public class GuideActionEnableInput : GuideAction
{
	protected override void OnHandle()
	{
		bool param = GetParam<bool>(0);
		Debug.Log("StartGuide: EnableInput " + param);
		Singleton<GuideManager>.Instance.SetEnableInput(EGuideEnableInputType.UIEvent, param);
		End();
	}
}
