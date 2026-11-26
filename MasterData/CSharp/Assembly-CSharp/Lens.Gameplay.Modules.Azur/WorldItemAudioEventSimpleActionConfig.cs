using System;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemAudioEventSimpleActionConfig : WorldItemSimpleActionConfigBase
{
	public string audioEventName;

	public bool isStart = true;
}
