using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_EnableAll)]
public class GuideActionEnableAll : GuideAction
{
	protected override void OnHandle()
	{
		bool param = GetParam<bool>(0);
		Debug.Log("StartGuide: EnableAll " + param);
		Singleton<GuideManager>.Instance.SetEnableInput(EGuideEnableInputType.All, param);
		End();
	}
}
