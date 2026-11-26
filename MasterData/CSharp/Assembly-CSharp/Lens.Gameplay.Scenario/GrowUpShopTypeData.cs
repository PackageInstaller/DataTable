using System.Collections.Generic;

namespace Lens.Gameplay.Scenario;

public class GrowUpShopTypeData
{
	public int type;

	public int maxGoodNum;

	public readonly List<GrowUpGoodInfo> goods = new List<GrowUpGoodInfo>();
}
