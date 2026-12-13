using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class CameraStartSceneOverlayProcessClip : ProcessClip
{
	public float intensity;

	public float inTime;

	public SceneOverlayType overlayType;

	public static CameraStartSceneOverlayProcessClip Create(float _1, float _1, SceneOverlayType _1)
	{
		CameraStartSceneOverlayProcessClip cameraStartSceneOverlayProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CameraStartSceneOverlayProcessClip>();
		cameraStartSceneOverlayProcessClip.intensity = _1;
		cameraStartSceneOverlayProcessClip.inTime = _1;
		cameraStartSceneOverlayProcessClip.overlayType = _1;
		return cameraStartSceneOverlayProcessClip;
	}

	protected override void OnStartClip()
	{
		Singleton<BattleSceneManager>.Instance.StartSceneOverlay(intensity, isInstant ? 0f : inTime, overlayType);
		End();
	}
}
