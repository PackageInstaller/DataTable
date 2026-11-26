using System;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemTranslateConfig : WorldItemPerformanceBase
{
	public int targetPointIndex;

	public bool enableEarlyDeceleration;
}
