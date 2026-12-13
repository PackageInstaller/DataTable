using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ShowEffect)]
public class GuideActionShowEffect : GuideAction
{
	protected override void OnHandle()
	{
		int param = GetParam<int>(0);
		int param2 = GetParam<int>(1);
		float param3 = GetParam<float>(2);
		float param4 = GetParam<float>(3);
		float param5 = GetParam<float>(4);
		float param6 = GetParam<float>(5);
		float param7 = GetParam<float>(6);
		float param8 = GetParam<float>(7);
		float param9 = GetParam<float>(8);
		float param10 = GetParam<float>(9);
		float param11 = GetParam<float>(10);
		Debug.Log($"StartGuide: ShowEffect {param}, {param2}, ({param3}, {param4}, {param5}), ({param6}, {param7}, {param8}), ({param9}, {param10}, {param11})");
		Singleton<GuideManager>.Instance.ShowEffect(param, param2, new Vector3(param3, param4, param5), new Vector3(param6, param7, param8), new Vector3(param9, param10, param11));
		End();
	}
}
