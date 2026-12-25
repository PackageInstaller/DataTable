using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class CameraStartSceneOverlayProcessClip : ProcessClip
{
	public float intensity;

	public float inTime;

	public SceneOverlayType overlayType;

	public static CameraStartSceneOverlayProcessClip Create(float p1, float p2, SceneOverlayType p3)
	{
		CameraStartSceneOverlayProcessClip cameraStartSceneOverlayProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CameraStartSceneOverlayProcessClip>();
		cameraStartSceneOverlayProcessClip.intensity = p1;
		cameraStartSceneOverlayProcessClip.inTime = p2;
		cameraStartSceneOverlayProcessClip.overlayType = p3;
		return cameraStartSceneOverlayProcessClip;
	}

	protected override void OnStartClip()
	{
		Singleton<BattleSceneManager>.Instance.StartSceneOverlay(intensity, isInstant ? 0f : inTime, overlayType);
		End();
	}
}
