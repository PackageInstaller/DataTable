using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("巡逻初始化数据", 0)]
[Description("巡逻初始化数据")]
public class UnitPatrolInitialize : PatrolOneBaseAction
{
	[Name("路径ID", 0)]
	public BBParameter<int> pathId;

	[BlackboardOnly]
	[Name("路径点列表 (Out)", 0)]
	public BBParameter<List<Vector3>> pathPosList;

	[Name("路径点起始索引", 0)]
	public BBParameter<int> pathPosNo;

	[BlackboardOnly]
	[Name("巡逻是否结束", 0)]
	public BBParameter<bool> isPatrolEnd;

	protected override bool OnPlay()
	{
		TDWorldPathNode data = TDBaseTable<TDWorldPathNodeTable, TDWorldPathNode, int>.GetData(pathId.value);
		if (data == null)
		{
			return false;
		}
		IReadOnlyList<Vector3> pathNodeVector = data.GetPathNodeVector();
		if (pathNodeVector.Count == 0)
		{
			return false;
		}
		if (pathPosList.value == null)
		{
			pathPosList.value = new List<Vector3>();
		}
		pathPosList.value.Clear();
		pathPosList.value.AddRange(pathNodeVector);
		if (null != null)
		{
			float num = -1f;
			int num2 = 0;
			for (int i = 0; i < pathNodeVector.Count; i++)
			{
				pathNodeVector.get_Item(i);
				float num3 = 0f;
				if (num < 0f || num3 < num)
				{
					num = num3;
					num2 = i;
				}
			}
			pathPosNo.value = num2 - 1;
		}
		else
		{
			pathPosNo.value = -1;
		}
		isPatrolEnd.value = false;
		return true;
	}
}
