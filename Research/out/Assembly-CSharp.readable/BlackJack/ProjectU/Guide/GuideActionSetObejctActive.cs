using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_SetObejctActive)]
public class GuideActionSetObejctActive : GuideAction
{
	protected override void OnHandle()
	{
		string param = GetParam<string>(0);
		bool param2 = GetParam<bool>(1);
		Debug.Log($"StartGuide: SetObejctActive {param}, {param2}");
		Singleton<GuideManager>.Instance.SetGuideObjectActive(param, param2);
		End();
	}
}
