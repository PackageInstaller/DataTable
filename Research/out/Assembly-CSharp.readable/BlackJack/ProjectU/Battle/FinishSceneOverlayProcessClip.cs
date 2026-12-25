using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class FinishSceneOverlayProcessClip : ProcessClip
{
	public float outTime;

	public SceneOverlayType overlayType;

	public static FinishSceneOverlayProcessClip Create(float p1, SceneOverlayType p2)
	{
		FinishSceneOverlayProcessClip finishSceneOverlayProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<FinishSceneOverlayProcessClip>();
		finishSceneOverlayProcessClip.outTime = p1;
		finishSceneOverlayProcessClip.overlayType = p2;
		return finishSceneOverlayProcessClip;
	}

	protected override void OnStartClip()
	{
		Singleton<BattleSceneManager>.Instance.FinishSceneOverlay(isInstant ? 0f : outTime, overlayType);
		End();
	}
}
