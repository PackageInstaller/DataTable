using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TTemplate_value
{
	public int id { get; private set; }

	public Dictionary<int, MyFloat> baseAttribute { get; private set; }
}
