using System;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemAudioEventPerformance : WorldItemPerformanceBase
{
	public string audioEventName;

	public bool isStart = true;
}
