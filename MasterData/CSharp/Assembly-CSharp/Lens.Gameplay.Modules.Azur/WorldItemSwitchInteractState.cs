using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemSwitchInteractState : WorldItemPerformanceBase
{
	public bool InteractShow;

	public List<int> ToActiveInteract;

	public List<int> ToDeactiveInteract;
}
