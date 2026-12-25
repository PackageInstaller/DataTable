using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_EnableDrag)]
public class GuideActionEnableDrag : GuideAction
{
	protected override void OnHandle()
	{
		bool param = GetParam<bool>(0);
		Debug.Log($"StartGuide: EnableDrag {param}");
		Singleton<GuideManager>.Instance.SetEnableInput(EGuideEnableInputType.DragCamera, param);
		End();
	}
}
