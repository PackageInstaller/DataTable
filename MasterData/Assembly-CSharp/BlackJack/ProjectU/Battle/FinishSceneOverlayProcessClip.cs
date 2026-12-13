using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class FinishSceneOverlayProcessClip : ProcessClip
{
	public float outTime;

	public SceneOverlayType overlayType;

	public static FinishSceneOverlayProcessClip Create(float _1, SceneOverlayType _1)
	{
		FinishSceneOverlayProcessClip finishSceneOverlayProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<FinishSceneOverlayProcessClip>();
		finishSceneOverlayProcessClip.outTime = _1;
		finishSceneOverlayProcessClip.overlayType = _1;
		return finishSceneOverlayProcessClip;
	}

	protected override void OnStartClip()
	{
		Singleton<BattleSceneManager>.Instance.FinishSceneOverlay(isInstant ? 0f : outTime, overlayType);
		End();
	}
}
