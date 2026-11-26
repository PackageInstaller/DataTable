using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public static class TDRewardOptionExtend
{
	public static List<List<int>> conditionList(this TDRewardOption td)
	{
		return Singleton<TableMgr>.Instance.GetListListInt(td.unlockCondition.ToVString());
	}
}
