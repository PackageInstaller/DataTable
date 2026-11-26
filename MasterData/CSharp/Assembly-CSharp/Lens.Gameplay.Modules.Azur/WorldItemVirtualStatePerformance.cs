using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemVirtualStatePerformance
{
	public WorldItemBehaviourBaseV2 behaviour;

	public string performName;

	private void OnBehaviourChanged()
	{
	}

	private void OnPerformNameChanged()
	{
	}

	private IEnumerable<string> GetPerformNameDropdown()
	{
		yield break;
	}
}
