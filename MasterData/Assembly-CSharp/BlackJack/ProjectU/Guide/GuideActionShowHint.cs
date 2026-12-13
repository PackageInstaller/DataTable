using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ShowHint)]
public class GuideActionShowHint : GuideAction
{
	protected override void OnHandle()
	{
		int param = GetParam<int>(0);
		float param2 = GetParam<float>(1);
		float param3 = GetParam<float>(2);
		int param4 = GetParam<int>(3);
		Debug.Log($"StartGuide: ShowGuideHint {param}, ({param2}, {param3}), {param4}");
		Singleton<EventManager>.Instance._0024tNb(EventID.GuideHintShow, param, new Vector3(param2, param3, 0f), param4);
		End();
	}
}
