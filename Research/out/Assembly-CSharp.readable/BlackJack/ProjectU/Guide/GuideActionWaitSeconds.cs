using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_WaitSeconds)]
public class GuideActionWaitSeconds : GuideAction
{
	protected override void OnHandle()
	{
		float param = GetParam<float>(0);
		Debug.Log("StartGuide: WaitSeconds " + param);
		StartTimer(param, End);
	}
}
