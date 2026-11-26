using System;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class TriangleInfo
{
	public int triangleCount;

	public SerializableMatrix4x4 cameraWorldMatrix4x4;
}
