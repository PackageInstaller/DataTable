using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public static class TDUnitColliderExtend
{
	public static List<List<float>> GetColliderList(this TDUnitCollider td)
	{
		return Singleton<TableMgr>.Instance.GetListListFloat(td.colliderList.ToVString());
	}
}
