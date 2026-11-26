using System;

namespace Lens.Gameplay.Modules.Azur.HUD2;

[Serializable]
public struct HUDDispatchSettings
{
	public float timeScale;

	public EHUDLookRotationMode lookRotationMode;

	public bool visible;

	public static readonly HUDDispatchSettings kDefault = new HUDDispatchSettings
	{
		timeScale = 1f,
		lookRotationMode = EHUDLookRotationMode.Full,
		visible = true
	};
}
