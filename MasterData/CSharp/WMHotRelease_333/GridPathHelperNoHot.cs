using System.Collections.Generic;
using UnityEngine;

public class GridPathHelperNoHot
{
	public static Dictionary<int, GridPathNode> nodesDic = new Dictionary<int, GridPathNode>();

	private static List<GridPathNode> _openList = new List<GridPathNode>();

	private static List<GridPathNode> _closeList = new List<GridPathNode>();

	private static GridPathNodeCache _pathNodeCache = new GridPathNodeCache();

	private static GridPathNode _minTemp;

	public static void Clear()
	{
		_openList.Clear();
		_closeList.Clear();
		nodesDic.Clear();
		_pathNodeCache.ResetCache();
	}

	public static void AddNodesDic(GridVector tempGrid, int mobilityCost, BaseUnitModel unit)
	{
		nodesDic.Add(tempGrid.ToInt(), _pathNodeCache.GetNode(tempGrid, mobilityCost, unit));
	}

	public static void FindAllPath(List<GridVector> gridsPos, List<GridVector> occupyPos, GridVector startPos, int mobility)
	{
		int count = gridsPos.Count;
		for (int num = count - 1; num >= 0; num--)
		{
			GridVector gridVector = gridsPos.get_Item(num);
			if (!occupyPos.ContainsGridVector(gridVector) && !FindOnePath(startPos, gridVector, mobility))
			{
				gridsPos.TryRemove(gridVector);
			}
		}
	}

	private static bool FindOnePath(GridVector start, GridVector end, int mobility)
	{
		_openList.Clear();
		_closeList.Clear();
		GridPathNode item;
		try
		{
			item = nodesDic.get_Item(start.ToInt());
		}
		catch
		{
			item = new GridPathNode(GridVector.zero);
		}
		_openList.Add(item);
		int num = 0;
		int num2 = 0;
		while (_openList.Count > 0)
		{
			num2 = MinInOpenList(_openList);
			item = _openList.get_Item(num2);
			if (num++ >= 1000)
			{
				Debug.LogError("死循环,跳出!1");
				return false;
			}
			_openList.RemoveAt(num2);
			_closeList.Add(item);
			if (ProcessNeighborhood(item, Direction.Left, start, end, mobility) || ProcessNeighborhood(item, Direction.Right, start, end, mobility) || ProcessNeighborhood(item, Direction.Top, start, end, mobility) || ProcessNeighborhood(item, Direction.Bottom, start, end, mobility))
			{
				break;
			}
		}
		return nodesDic.get_Item(end.ToInt()).path.Count > 0;
	}

	private static int MinInOpenList(List<GridPathNode> openList)
	{
		int num = int.MaxValue;
		int result = 0;
		int count = openList.Count;
		for (int i = 0; i < count; i++)
		{
			_minTemp = openList.get_Item(i);
			if (_minTemp.F < num)
			{
				num = _minTemp.F;
				result = i;
			}
		}
		return result;
	}

	private static bool ProcessNeighborhood(GridPathNode cur, Direction dir, GridVector start, GridVector end, int mobility)
	{
		GridPathNode neighborhood = GetNeighborhood(cur, dir, nodesDic);
		if (neighborhood == null || _closeList.Contains(neighborhood))
		{
			return false;
		}
		if (_openList.Contains(neighborhood))
		{
			return false;
		}
		neighborhood.parent = cur;
		int num = neighborhood.ManhattanDistanceTo(end);
		if (num == 0)
		{
			path(neighborhood, start, mobility);
			return true;
		}
		neighborhood.H = num;
		neighborhood.G = neighborhood.mobilityCost;
		neighborhood.F = neighborhood.G + neighborhood.H;
		neighborhood.parent = cur;
		_openList.Add(neighborhood);
		return false;
	}

	private static void path(GridPathNode cur, GridVector start, int mobility)
	{
		int num = 0;
		GridPathNode gridPathNode = cur;
		List<GridVector> list = new List<GridVector>();
		MapGridLayout.inst.ClearBuffRecord();
		while (cur.pos != start)
		{
			int buffMobilityCost = MapGridLayout.inst.GetBuffMobilityCost(cur.pos, cur.unit);
			buffMobilityCost = Mathf.Min(buffMobilityCost, cur.mobilityCost);
			num += buffMobilityCost;
			if (num <= mobility)
			{
				list.Add(cur.pos);
				cur = cur.parent;
				if (cur == null)
				{
					return;
				}
				if (num > 1000)
				{
					Debug.LogError("死循环,跳出!2");
					return;
				}
				continue;
			}
			return;
		}
		gridPathNode.path = list;
		gridPathNode.path.Reverse();
	}

	private static GridPathNode GetNeighborhood(GridPathNode cur, Direction dir, Dictionary<int, GridPathNode> nodesDic)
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
		nodesDic.TryGetValue(key, out value);
		return value;
	}
}
