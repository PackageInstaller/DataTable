using System.Collections.Generic;
using UnityEngine;

public class GridVectorHelper
{
	private static GridVector _tempGrid = GridVector.zero;

	public static GridVector GetAnchor(List<GridVector> occupyGridsOffset, FaceTo faceTo)
	{
		if (occupyGridsOffset.Count == 0)
		{
			return GridVector.zero;
		}
		if (faceTo == FaceTo.Right)
		{
			GridVector gridVector = new GridVector(int.MinValue, int.MinValue);
			for (int i = 0; i < occupyGridsOffset.Count; i++)
			{
				if (occupyGridsOffset.get_Item(i).x >= gridVector.x && occupyGridsOffset.get_Item(i).y >= gridVector.y)
				{
					gridVector = occupyGridsOffset.get_Item(i);
				}
			}
			return gridVector;
		}
		GridVector gridVector2 = new GridVector(int.MaxValue, int.MinValue);
		for (int j = 0; j < occupyGridsOffset.Count; j++)
		{
			if (occupyGridsOffset.get_Item(j).x <= gridVector2.x && occupyGridsOffset.get_Item(j).y >= gridVector2.y)
			{
				gridVector2 = occupyGridsOffset.get_Item(j);
			}
		}
		return gridVector2;
	}

	public static GridVector RotateByDir(GridVector originPos, GridVector center, IndicatorDir dir)
	{
		GridVector zero = GridVector.zero;
		_tempGrid.Copy(originPos);
		_tempGrid.Minus(center);
		switch (dir)
		{
		case IndicatorDir.Right:
			zero.x = _tempGrid.x;
			zero.y = _tempGrid.y;
			break;
		case IndicatorDir.Top:
			zero.x = -_tempGrid.y;
			zero.y = _tempGrid.x;
			break;
		case IndicatorDir.Left:
			zero.x = -_tempGrid.x;
			zero.y = -_tempGrid.y;
			break;
		default:
			zero.x = _tempGrid.y;
			zero.y = -_tempGrid.x;
			break;
		}
		zero.Addition(center);
		return zero;
	}

	public static List<GridVector> RotateByDir(List<GridVector> originPos, GridVector center, IndicatorDir dir)
	{
		List<GridVector> list = new List<GridVector>();
		for (int i = 0; i < originPos.Count; i++)
		{
			list.Add(RotateByDir(originPos.get_Item(i), center, dir));
		}
		return list;
	}

	public static List<GridVector> GetGridsPosOffset(BoxCollider collider, bool rotate)
	{
		float num = Mathf.Abs(collider.size.x * collider.transform.localScale.x);
		float num2 = Mathf.Abs(collider.size.z * collider.transform.localScale.z);
		float num3 = 0.9f;
		float num4 = 1f;
		int num5 = Mathf.CeilToInt(num * num3 / num4);
		int num6 = Mathf.CeilToInt(num2 * num3 / num4);
		List<GridVector> list = new List<GridVector>();
		int num7 = 0;
		int num8 = 0;
		if (!rotate)
		{
			for (int i = 0; i < num5; i++)
			{
				for (int j = 0; j < num6; j++)
				{
					list.Add(new GridVector(i + num7, -j + num8));
				}
			}
		}
		else
		{
			for (int k = 0; k < num6; k++)
			{
				for (int l = 0; l < num5; l++)
				{
					list.Add(new GridVector(k + num7, -l + num8));
				}
			}
		}
		if (list.Count == 0)
		{
			Debug.LogError("ERROR: 请检查此单位的collider", collider.gameObject);
			list.Add(GridVector.zero);
		}
		return list;
	}

	public static Vector2Int GetSize(BoxCollider collider)
	{
		float num = collider.size.x * collider.transform.localScale.x;
		float num2 = 0f;
		num2 = collider.size.z * collider.transform.localScale.z;
		Vector3 localScale = collider.transform.localScale;
		float num3 = 1f;
		float num4 = num3 / Mathf.Max(num, num2);
		if (num > num3 || num2 > num3)
		{
			localScale *= num4;
		}
		float num5 = 0.9f;
		int x = Mathf.CeilToInt(num * num5 / num3);
		int y = Mathf.CeilToInt(num2 * num5 / num3);
		return new Vector2Int(x, y);
	}

	public static Vector3 GetPosOffsetBySize(GameObject go)
	{
		Vector3 result = default;
		Vector2Int size = GetSize(go.GetComponentInChildren<BoxCollider>());
		if (size.x % 2 == 0)
		{
			result.x += 0.5f;
		}
		if (size.y % 2 == 0)
		{
			result.z -= 0.5f;
		}
		return result;
	}

	public static RectInt GetRectBoundary(List<GridVector> grids)
	{
		int num = int.MinValue;
		int num2 = int.MinValue;
		int num3 = int.MaxValue;
		int num4 = int.MaxValue;
		for (int i = 0; i < grids.Count; i++)
		{
			if (grids.get_Item(i).x > num)
			{
				num = grids.get_Item(i).x;
			}
			if (grids.get_Item(i).x < num3)
			{
				num3 = grids.get_Item(i).x;
			}
			if (grids.get_Item(i).y > num2)
			{
				num2 = grids.get_Item(i).y;
			}
			if (grids.get_Item(i).y < num4)
			{
				num4 = grids.get_Item(i).y;
			}
		}
		int height = num2 - num4 + 1;
		int width = num - num3 + 1;
		return new RectInt(num3, num4, width, height);
	}

	public static List<GridVector> GetRangeGrids(int range, GridVector centerPos, int invalidRange = 0)
	{
		List<GridVector> rangeGridsOffset = GetRangeGridsOffset(range, invalidRange);
		rangeGridsOffset.OffsetPositive(centerPos);
		return rangeGridsOffset;
	}

	public static List<GridVector> GetRangeGridsOffset(int range, int invalidRange)
	{
		List<GridVector> list = new List<GridVector>();
		for (int i = -range; i <= range; i++)
		{
			for (int j = -range; j <= range; j++)
			{
				int num = Mathf.Abs(i) + Mathf.Abs(j);
				if (num <= range && num > invalidRange)
				{
					list.Add(new GridVector(i, j));
				}
			}
		}
		return list;
	}

	public static List<GridVector> GetSudokuGrids(int range, GridVector curPos, int invalidRange = 0)
	{
		List<GridVector> sudokuGridsOffset = GetSudokuGridsOffset(range, invalidRange);
		sudokuGridsOffset.OffsetPositive(curPos);
		return sudokuGridsOffset;
	}

	public static List<GridVector> GetSudokuGridsOffset(int range, int invalidRange)
	{
		invalidRange = Mathf.Max(0, invalidRange);
		List<GridVector> list = new List<GridVector>();
		for (int i = -range; i <= range; i++)
		{
			for (int j = -range; j <= range; j++)
			{
				if (Mathf.Abs(i) > invalidRange || Mathf.Abs(j) > invalidRange)
				{
					list.Add(new GridVector(i, j));
				}
			}
		}
		list.Add(GridVector.zero);
		return list;
	}

	public static List<GridVector> GetCrossGrids(int range, GridVector curPos, int invalidRange = 0)
	{
		List<GridVector> list = new List<GridVector>();
		return GetCrossGridsOffset(range, invalidRange);
	}

	public static List<GridVector> GetCrossGridsOffset(int range, int invalidRange)
	{
		List<GridVector> list = new List<GridVector>();
		list.Add(GridVector.zero);
		for (int i = 1 + invalidRange; i < range + 1; i++)
		{
			list.Add(new GridVector(i, 0));
			list.Add(new GridVector(0, i));
			list.Add(new GridVector(-i, 0));
			list.Add(new GridVector(0, -i));
		}
		return list;
	}

	public static List<GridVector> GetFrontXxYOffset(int x, int y, int invalid = 0)
	{
		List<GridVector> list = new List<GridVector>();
		int num = y / 2 * -1;
		for (int i = 1; i <= x; i++)
		{
			for (int j = num; j < num + y; j++)
			{
				if (invalid == 0 || Mathf.Abs(j) >= invalid)
				{
					list.Add(new GridVector(i, j));
				}
			}
		}
		return list;
	}

	public static List<GridVector> GetFrontXYZOffset(string[] count)
	{
		List<GridVector> list = new List<GridVector>();
		for (int i = 0; i < count.Length; i++)
		{
			int num = int.Parse(count[i]);
			for (int j = -num / 2; j <= num / 2; j++)
			{
				list.Add(new GridVector(i + 1, j));
			}
		}
		return list;
	}

	public static List<GridVector> SpecialGridsOffset(string gridsConfig)
	{
		List<GridVector> list = new List<GridVector>();
		string[] array = gridsConfig.Split('/');
		for (int i = 0; i < array.Length; i++)
		{
			GridVector item = GridVector.FromString(array[i]);
			list.Add(item);
		}
		return list;
	}

	public static List<GridVector> GetLinePath(GridVector start, GridVector end, bool exceptStart, bool exceptEnd)
	{
		List<GridVector> list = new List<GridVector>();
		if (start.x != end.x && start.y != end.y)
		{
			Debug.LogError(string.Concat(new object[4] { "start和end没有在同一行或同一列,没有直线路径! start:", start, " end:", end }));
			return list;
		}
		GridVector gridVector = start;
		if (end.x > start.x)
		{
			gridVector += GridVector.RIGHT;
			for (; gridVector.x < end.x; gridVector += GridVector.RIGHT)
			{
				list.Add(new GridVector(gridVector));
			}
		}
		else if (end.y > start.y)
		{
			gridVector += GridVector.TOP;
			for (; gridVector.y < end.y; gridVector += GridVector.TOP)
			{
				list.Add(new GridVector(gridVector));
			}
		}
		else if (end.x < start.x)
		{
			gridVector += GridVector.LEFT;
			for (; gridVector.x > end.x; gridVector += GridVector.LEFT)
			{
				list.Add(new GridVector(gridVector));
			}
		}
		else
		{
			gridVector += GridVector.BOTTOM;
			for (; gridVector.y > end.y; gridVector += GridVector.BOTTOM)
			{
				list.Add(new GridVector(gridVector));
			}
		}
		if (!exceptStart)
		{
			list.Insert(0, start);
		}
		if (!exceptEnd)
		{
			list.Add(end);
		}
		return list;
	}

	public static List<GridVector> GetRectRange(GridVector pos, string range, FaceTo faceTo)
	{
		List<GridVector> list = new List<GridVector>();
		string[] array = range.Split('_');
		int num = int.Parse(array[0]);
		int num2 = int.Parse(array[1]);
		int num3 = (num2 - 1) / 2;
		int num4 = pos.y + num3;
		int num5 = pos.y - num3;
		for (int i = num5; i <= num4; i++)
		{
			for (int j = 1; j <= num; j++)
			{
				GridVector zero = GridVector.zero;
				zero.x = pos.x + j;
				zero.y = i;
				list.Add(zero);
			}
		}
		return list;
	}

	public static List<GridVector> GetRangeAddByMoveRange(List<GridVector> movePos, List<GridVector> range, GridVector centerPos)
	{
		Dictionary<int, GridVector> dictionary = new Dictionary<int, GridVector>();
		List<int> list = new List<int>();
		for (int i = 0; i < movePos.Count; i++)
		{
			for (int j = 0; j < range.Count; j++)
			{
				GridVector gridVector = movePos.get_Item(i) - centerPos + range.get_Item(j);
				int num = gridVector.ToInt();
				if (!list.Contains(num))
				{
					dictionary.set_Item(num, gridVector);
					list.Add(num);
				}
			}
		}
		List<GridVector> list2 = new List<GridVector>();
		foreach (KeyValuePair<int, GridVector> item in dictionary)
		{
			list2.Add(item.Value);
		}
		return list2;
	}
}
