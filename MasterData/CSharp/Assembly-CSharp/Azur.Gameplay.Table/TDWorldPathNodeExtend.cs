using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.Table;

public static class TDWorldPathNodeExtend
{
	public static IReadOnlyList<Vector3> GetPathNodeVector(this TDWorldPathNode td)
	{
		return Singleton<TableMgr>.Instance.GetWorldPathNodeListVector3(td.pathNode.ToVString());
	}
}
