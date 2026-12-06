using System;
using System.Collections.Generic;
using UnityEngine;

public class MapGridRange
{
	public static List<GridVector> CalcRange(string str, int addRange = 0, BaseUnitModel attacker = null)
	{
		List<GridVector> list = new List<GridVector>();
		bool flag = attacker?.isBigUnit ?? false;
		if (string.IsNullOrEmpty(str))
		{
			list.Add(GridVector.zero);
			return list;
		}
		try
		{
			string[] array = str.Split(';');
			string text = ((array.Length <= 1) ? string.Empty : array[1]);
			GridRangeType gridRangeType = (GridRangeType)int.Parse(array[0]);
			if (gridRangeType == GridRangeType.AttackRange || gridRangeType == GridRangeType.WalkRange)
			{
				Debug.LogError("MapGridRange.CalcRange接口中不处理类型6,7");
				return list;
			}
			if (flag && gridRangeType == GridRangeType.Manhattan && attacker.attackRangeCenterIsCore)
			{
				flag = false;
			}
			switch (gridRangeType)
			{
			case GridRangeType.All:
			{
				if (MapGridLayout.inst == null)
				{
					list.Add(GridVector.zero);
					break;
				}
				List<MapGridItemCtrl> gridsByAreaId = MapGridLayout.inst.GetGridsByAreaId(0);
				for (int l = 0; l < gridsByAreaId.Count; l++)
				{
					if (gridsByAreaId.get_Item(l) != null)
					{
						list.Add(gridsByAreaId.get_Item(l).gridPos);
					}
				}
				break;
			}
			case GridRangeType.Centre:
				list.Add(GridVector.zero);
				break;
			case GridRangeType.Front_XxY:
			{
				string[] array3 = text.Split(',');
				int invalid = ((array3.Length >= 3) ? int.Parse(array3[2]) : 0);
				list = GridVectorHelper.GetFrontXxYOffset(int.Parse(array3[0]) + addRange, int.Parse(array3[1]), invalid);
				break;
			}
			case GridRangeType.Front_XYZ:
			{
				string[] count = text.Split(',');
				list = GridVectorHelper.GetFrontXYZOffset(count);
				break;
			}
			case GridRangeType.Special:
				list = GridVectorHelper.SpecialGridsOffset(text);
				break;
			default:
			{
				string[] array2 = text.Split(',');
				int a = int.Parse(array2[0]) + addRange;
				int num = 0;
				if (array2.Length > 1)
				{
					num = int.Parse(array2[1]);
				}
				List<GridVector> list2 = null;
				if (flag)
				{
					list2 = new List<GridVector>();
				}
				a = Mathf.Max(a, 1);
				switch (gridRangeType)
				{
				case GridRangeType.Manhattan:
					list = GridVectorHelper.GetRangeGridsOffset(a, num);
					if (flag)
					{
						list2 = GridVectorHelper.GetRangeGridsOffset(num, 0);
					}
					break;
				case GridRangeType.Cross:
					list = GridVectorHelper.GetCrossGridsOffset(a, num);
					if (flag)
					{
						list2 = GridVectorHelper.GetCrossGridsOffset(num, 0);
					}
					break;
				case GridRangeType.Sudoku:
					list = GridVectorHelper.GetSudokuGridsOffset(a, num);
					if (flag)
					{
						list2 = GridVectorHelper.GetSudokuGridsOffset(num, 0);
					}
					break;
				}
				if (!flag)
				{
					break;
				}
				List<GridVector> list3 = new List<GridVector>();
				List<GridVector> list4 = new List<GridVector>();
				List<GridVector> unitOccupyGridsOffsetOrigin = attacker.unitOccupyGridsOffsetOrigin;
				for (int i = 0; i < unitOccupyGridsOffsetOrigin.Count; i++)
				{
					for (int j = 0; j < list.Count; j++)
					{
						list3.AddUnique(unitOccupyGridsOffsetOrigin.get_Item(i) + list.get_Item(j));
					}
					for (int k = 0; k < list2.Count; k++)
					{
						list4.AddUnique(unitOccupyGridsOffsetOrigin.get_Item(i) + list2.get_Item(k));
					}
				}
				list3.Except(list4);
				list = list3;
				break;
			}
			}
		}
		catch (Exception ex)
		{
			list.Add(GridVector.zero);
			Debug.LogError("范围未配置错误：" + str + "  错误信息：" + ex.ToString());
		}
		return list;
	}

	public static int GetAttackConfigRange(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			str = "1;2";
		}
		try
		{
			string[] array = str.Split(';');
			string text = ((array.Length <= 1) ? string.Empty : array[1]);
			GridRangeType gridRangeType = (GridRangeType)int.Parse(array[0]);
			if (gridRangeType != GridRangeType.Special && gridRangeType != GridRangeType.Front_XxY && gridRangeType != GridRangeType.Centre)
			{
				return int.Parse(text.Split(',')[0]);
			}
			return 0;
		}
		catch (Exception ex)
		{
			Debug.LogError("范围未配置错误：" + str + "  错误信息：" + ex.ToString());
			return 0;
		}
	}
}
