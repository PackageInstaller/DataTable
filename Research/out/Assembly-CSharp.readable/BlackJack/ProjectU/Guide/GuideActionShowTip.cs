using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ShowTip)]
public class GuideActionShowTip : GuideAction
{
	protected override void OnHandle()
	{
		int param = GetParam<int>(0);
		int param2 = GetParam<int>(1);
		int param3 = GetParam<int>(2);
		Debug.Log($"StartGuide: ShowTip {param}, {param2}, {param3}");
		Singleton<EventManager>.Instance._0024COb(EventID.GuideTipShow, param, param2, param3);
		End();
	}
}
