using System;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemCameraPerformance : WorldItemPerformanceBase
{
	public int configId;

	public float blendTime = 0.5f;

	public float duration = 1f;

	public float exitBlendTime = 0.5f;
}
