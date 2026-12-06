using System.Collections.Generic;
using UnityEngine;

public class GridPathHelper
{
	private static GridPathHelper _instance;

	private int _curUnitId;

	private List<GridVector> _path = new List<GridVector>();

	public static GridPathHelper inst
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GridPathHelper();
			}
			return _instance;
		}
	}

	private GridPathHelper()
	{
	}

	public void ProcessMoveableGrid(int dynamicId, List<GridVector> gridsPos, List<GridVector> occupyPos, GridVector curPos, int mobility, BaseUnitModel unitModel)
	{
		_curUnitId = dynamicId;
		GridPathHelperNoHot.Clear();
		int count = gridsPos.Count;
		for (int i = 0; i < count; i++)
		{
			GridVector gridVector = gridsPos.get_Item(i);
			int mobilityCost = MapGridLayout.inst.GetMobilityCost(gridVector, unitModel);
			GridPathHelperNoHot.AddNodesDic(gridVector, mobilityCost, unitModel);
		}
		GridPathHelperNoHot.FindAllPath(gridsPos, occupyPos, curPos, mobility);
	}

	public List<GridVector> GetPath(GridVector pos, int dynamicId)
	{
		if (_curUnitId != dynamicId)
		{
			UnitManager.Inst.GetUnitCtrl(dynamicId).model.RefreshWalkablePos();
		}
		_path.Clear();
		if (!GridPathHelperNoHot.nodesDic.ContainsKey(pos.ToInt()))
		{
			Debug.LogWarning(pos.ToString() + " 不在可移动范围内！检查此处地格可能对该单位不支持停留");
			return _path;
		}
		List<GridVector> path = GridPathHelperNoHot.nodesDic.get_Item(pos.ToInt()).path;
		for (int i = 0; i < path.Count; i++)
		{
			_path.Add(new GridVector(path.get_Item(i)));
		}
		return _path;
	}

	public static List<GridVector> FindPath(BaseUnitCtrl curUnit, GridVector from, GridVector to, int areaId)
	{
		return InternalFindPath(curUnit, from, to, areaId, ignoreUnit: false);
	}

	public static List<GridVector> FindPathIgnoreUnit(BaseUnitCtrl curUnit, GridVector from, GridVector to, int areaId)
	{
		return InternalFindPath(curUnit, from, to, areaId, ignoreUnit: true);
	}

	public static List<GridVector> FindPathInWalkableGrids(List<GridVector> walkableGrids, BaseUnitCtrl curUnit, GridVector from, GridVector to)
	{
		Dictionary<int, GridPathNode> dictionary = new Dictionary<int, GridPathNode>();
		for (int i = 0; i < walkableGrids.Count; i++)
		{
			GridVector gridVector = walkableGrids.get_Item(i);
			int mobilityCost = MapGridLayout.inst.GetMobilityCost(gridVector, curUnit.model);
			dictionary.Add(gridVector.ToInt(), new GridPathNode(gridVector, mobilityCost));
		}
		return InternalFindPath(from, to, dictionary);
	}

	public static int GetMobilityCost(BaseUnitCtrl curUnit, GridVector from, GridVector to)
	{
		int num = 0;
		List<GridVector> path = inst.GetPath(to, curUnit.model.dynamicId);
		for (int i = 0; i < path.Count; i++)
		{
			num += MapGridLayout.inst.GetMobilityCost(path.get_Item(i), curUnit.model);
		}
		return num;
	}

	private static List<GridVector> InternalFindPath(BaseUnitCtrl curUnit, GridVector from, GridVector to, int areaId, bool ignoreUnit)
	{
		List<MapGridItemCtrl> gridsByAreaId = MapGridLayout.inst.GetGridsByAreaId(areaId);
		Dictionary<int, GridPathNode> dictionary = new Dictionary<int, GridPathNode>();
		for (int num = gridsByAreaId.Count - 1; num >= 0; num--)
		{
			GridVector gridPos = gridsByAreaId.get_Item(num).gridPos;
			if (!(gridPos != from) || !(gridPos != to) || curUnit.model.isMoveIgnoreWall || (curUnit.model.IsWalkableForArmyType(gridsByAreaId.get_Item(num).data) && (ignoreUnit || !gridsByAreaId.get_Item(num).hasUnit || !curUnit.model.CheckUnitMoveBlock(gridsByAreaId.get_Item(num).curUnit))))
			{
				int mobilityCost = MapGridLayout.inst.GetMobilityCost(gridPos, curUnit.model);
				dictionary.Add(gridPos.ToInt(), new GridPathNode(gridPos, mobilityCost));
			}
		}
		return InternalFindPath(from, to, dictionary);
	}

	private static List<GridVector> InternalFindPath(GridVector from, GridVector to, Dictionary<int, GridPathNode> dicAllGrids)
	{
		List<GridPathNode> list = new List<GridPathNode>();
		List<GridPathNode> list2 = new List<GridPathNode>();
		GridPathNode gridPathNode = dicAllGrids.get_Item(from.ToInt());
		list.Add(gridPathNode);
		int num = 0;
		while (list.Count > 0)
		{
			if (num++ >= 1000)
			{
				Debug.LogError("死循环,跳出!3");
				return new List<GridVector>();
			}
			list.Remove(gridPathNode);
			list2.Add(gridPathNode);
			if (ProcessNeighborhoodV2(gridPathNode, Direction.Left, dicAllGrids, list, list2, from, to) || ProcessNeighborhoodV2(gridPathNode, Direction.Right, dicAllGrids, list, list2, from, to) || ProcessNeighborhoodV2(gridPathNode, Direction.Top, dicAllGrids, list, list2, from, to) || ProcessNeighborhoodV2(gridPathNode, Direction.Bottom, dicAllGrids, list, list2, from, to) || list.Count == 0)
			{
				break;
			}
			gridPathNode = MinInOpenListV2(list);
		}
		return dicAllGrids.get_Item(to.ToInt()).path;
	}

	private static GridPathNode GetNeighborhoodV2(GridPathNode cur, Direction dir, Dictionary<int, GridPathNode> dicAllGrids)
	{
		int key = 0;
		switch (dir)
		{
		case Direction.Top:
			key = GridVector.ToIntForAdd(cur.pos, GridVector.TOP);
			break;
		case Direction.Bottom:
			key = GridVector.ToIntForAdd(cur.pos, GridVector.BOTTOM);
			break;
		case Direction.Left:
			key = GridVector.ToIntForAdd(cur.pos, GridVector.LEFT);
			break;
		case Direction.Right:
			key = GridVector.ToIntForAdd(cur.pos, GridVector.RIGHT);
			break;
		default:
			Debug.LogError("error dir:" + dir);
			break;
		}
		GridPathNode value = null;
		dicAllGrids.TryGetValue(key, out value);
		return value;
	}

	private static bool ProcessNeighborhoodV2(GridPathNode cur, Direction dir, Dictionary<int, GridPathNode> dicAllGrids, List<GridPathNode> openList, List<GridPathNode> closeList, GridVector from, GridVector to)
	{
		GridPathNode neighborhoodV = GetNeighborhoodV2(cur, dir, dicAllGrids);
		if (neighborhoodV == null || closeList.Contains(neighborhoodV))
		{
			return false;
		}
		if (openList.Contains(neighborhoodV))
		{
			return false;
		}
		neighborhoodV.parent = cur;
		int num = neighborhoodV.ManhattanDistanceTo(to);
		if (num == 0)
		{
			BacksteppingPath(neighborhoodV, from);
			return true;
		}
		neighborhoodV.H = num;
		neighborhoodV.G = neighborhoodV.mobilityCost;
		neighborhoodV.F = neighborhoodV.G + neighborhoodV.H;
		neighborhoodV.parent = cur;
		openList.Add(neighborhoodV);
		return false;
	}

	private static GridPathNode MinInOpenListV2(List<GridPathNode> openList)
	{
		int num = int.MaxValue;
		int index = 0;
		for (int i = 0; i < openList.Count; i++)
		{
			if (openList.get_Item(i).F < num)
			{
				num = openList.get_Item(i).F;
				index = i;
			}
		}
		return openList.get_Item(index);
	}

	private static void BacksteppingPath(GridPathNode cur, GridVector from)
	{
		int num = 0;
		GridPathNode gridPathNode = cur;
		List<GridVector> list = new List<GridVector>();
		while (cur.pos != from)
		{
			list.Add(cur.pos);
			cur = cur.parent;
			num++;
			if (num > 1000)
			{
				Debug.LogError("死循环,跳出!4");
				return;
			}
		}
		gridPathNode.path = list;
		gridPathNode.path.Reverse();
	}
}
