using System;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public class BattleCameraConfig
{
	public string name;

	public float verticalAxis;

	public float horizontalAxis;

	public float fov;

	public float cameraDistance;

	public float trackedObjectOffsetY;
}
