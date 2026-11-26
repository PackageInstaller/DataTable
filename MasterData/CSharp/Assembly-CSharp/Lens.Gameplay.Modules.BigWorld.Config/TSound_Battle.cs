using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TSound_Battle
{
	public int id { get; private set; }

	public int battleEvent { get; private set; }

	public string sfxName { get; private set; }

	public Dictionary<int, int> sfxConfig { get; private set; }
}
