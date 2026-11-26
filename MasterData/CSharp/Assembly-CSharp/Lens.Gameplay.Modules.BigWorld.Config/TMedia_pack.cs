using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TMedia_pack
{
	public int id { get; private set; }

	public string mediaPackName { get; private set; }

	public string vfxPrefab { get; private set; }

	public string sfxName { get; private set; }

	public bool vfxHide { get; private set; }

	public int vfxTime { get; private set; }

	public bool vfxMissle { get; private set; }

	public Dictionary<int, int> sfxConfig { get; private set; }
}
