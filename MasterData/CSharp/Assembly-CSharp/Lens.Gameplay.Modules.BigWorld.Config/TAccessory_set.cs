using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TAccessory_set
{
	public int id { get; private set; }

	public List<List<int>> skill { get; private set; }
}
