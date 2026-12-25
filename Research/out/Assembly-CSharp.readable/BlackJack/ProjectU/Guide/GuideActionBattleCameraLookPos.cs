using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_BattleCameraLookPos)]
public class GuideActionBattleCameraLookPos : GuideAction
{
	protected override void OnHandle()
	{
		int param = GetParam<int>(0);
		int param2 = GetParam<int>(1);
		bool param3 = GetParam<bool>(2);
		Debug.Log($"StartGuide: BattleCameraLookPos ({param}, {param2}), {param3}");
		MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(new Grid2D(param, param2), param3, p3: false, () =>
		{
			StartTimer(0f, End);
		});
	}
}
