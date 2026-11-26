using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("巡逻初始化数据", 0)]
[Description("巡逻初始化数据")]
public class PatrolInitialize : PatrolOneBaseAction
{
	[Name("路径ID", 0)]
	public BBParameter<int> pathId;

	[BlackboardOnly]
	[Name("路径点列表 (Out)", 0)]
	public BBParameter<List<Vector3>> pathPosList;

	[BlackboardOnly]
	[Name("类型化路径点列表 (Out)", 0)]
	public BBParameter<List<WorldPathWaypoint>> worldPathWaypointList;

	[BlackboardOnly]
	[Name("路径点起始索引（Out）", 0)]
	public BBParameter<int> pathPosNo;

	[BlackboardOnly]
	[Name("巡逻是否结束（Out）", 0)]
	public BBParameter<bool> isPatrolEnd;

	[Name("是否开始时反向", 0)]
	public BBParameter<bool> isReverse = false;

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
		if (worldPathWaypointList != null && !worldPathWaypointList.isNone)
		{
			if (worldPathWaypointList?.value == null)
			{
				worldPathWaypointList.value = new List<WorldPathWaypoint>();
			}
			worldPathWaypointList.value.Clear();
			foreach (Vector3 item in pathNodeVector)
			{
				worldPathWaypointList.value.Add(WorldPathWaypoint.NavMesh(item));
			}
			foreach (List<float> item2 in Singleton<TableMgr>.Instance.GetListListFloat(data.pathJumpNodeVStr))
			{
				if (item2.Count == 3)
				{
					int num = (int)item2.get_Item(0);
					if ((float)num == item2.get_Item(0) && num >= 0 && num < pathNodeVector.Count)
					{
						worldPathWaypointList.value.set_Item(num, WorldPathWaypoint.Jump(pathNodeVector.get_Item(num), item2.get_Item(1), item2.get_Item(2)));
					}
				}
			}
		}
		if (entity != null)
		{
			float num2 = -1f;
			int num3 = 0;
			for (int i = 0; i < pathNodeVector.Count; i++)
			{
				float num4 = Vector3.Distance(pathNodeVector.get_Item(i), GetCurrentPosition());
				if (num2 < 0f || num4 < num2)
				{
					num2 = num4;
					num3 = i;
				}
			}
			pathPosNo.value = num3 + (isReverse.GetValue() ? 1 : (-1));
		}
		else
		{
			pathPosNo.value = (isReverse.GetValue() ? pathNodeVector.Count : (-1));
		}
		isPatrolEnd.value = false;
		return true;
	}

	public Vector3 GetCurrentPosition()
	{
		if (unitId != 0)
		{
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
			if (worldUnit != null)
			{
				return worldUnit.GetCurrentPos();
			}
		}
		return entity.GetEntity<AliveEntity>().data.GetPosition();
	}
}
