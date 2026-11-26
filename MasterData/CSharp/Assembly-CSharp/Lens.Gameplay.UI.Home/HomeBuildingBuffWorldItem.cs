using System.Collections.Generic;

namespace Lens.Gameplay.UI.Home;

public struct HomeBuildingBuffWorldItem
{
	public int buffId;

	public List<int> buffParam;

	public List<int> buffCondition;

	public string desc;
}
