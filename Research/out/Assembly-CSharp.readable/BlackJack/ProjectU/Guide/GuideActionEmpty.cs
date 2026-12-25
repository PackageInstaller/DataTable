using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_Empty)]
public class GuideActionEmpty : GuideAction
{
	protected override void OnHandle()
	{
		Debug.Log("StartGuide: Empty");
		End();
	}
}
