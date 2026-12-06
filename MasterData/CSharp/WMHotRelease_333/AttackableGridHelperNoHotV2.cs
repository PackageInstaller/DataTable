using System.Collections.Generic;
using UnityEngine;

public class AttackableGridHelperNoHotV2
{
	private static GridVectorCache _gridsCache = new GridVectorCache();

	private static Dictionary<int, GridVector> touchedDic = new Dictionary<int, GridVector>();

	private static List<GridVector> touchedList = new List<GridVector>();

	private static Dictionary<int, int> gridIntRecord = new Dictionary<int, int>();

	public static Dictionary<int, GridVector> GetTouchedGrids(GridVector targetPos)
	{
		_gridsCache.ResetGridsCache();
		touchedDic.Clear();
		bool flag = targetPos.y * targetPos.y > targetPos.x * targetPos.x;
		int num = ((!flag) ? targetPos.x : targetPos.y);
		int num2 = ((!flag) ? targetPos.y : targetPos.x);
		float num3 = (float)num2 / (float)num;
		float num4 = ((num <= 0) ? (-0.5f) : 0.5f);
		int num5 = 2 * Mathf.Abs(num);
		for (int i = 1; i < num5; i++)
		{
			float num6 = (float)i * num4;
			float num7 = num3 * num6;
			int num8 = Mathf.FloorToInt(num7);
			float num9 = num7 - (float)num8;
			bool flag2 = num9 * num9 == 0.25f;
			if ((i & 1) == 0)
			{
				if (flag2)
				{
					int x = Mathf.RoundToInt(num6);
					GridVector gridVector = _gridsCache.GetGridVector(x, Mathf.CeilToInt(num7));
					touchedDic.set_Item(gridVector.ToInt(), gridVector);
					GridVector gridVector2 = _gridsCache.GetGridVector(x, num8);
					touchedDic.set_Item(gridVector2.ToInt(), gridVector2);
				}
				else
				{
					GridVector gridVector3 = _gridsCache.GetGridVector(Mathf.RoundToInt(num6), Mathf.RoundToInt(num7));
					touchedDic.set_Item(gridVector3.ToInt(), gridVector3);
				}
			}
			else if (!flag2)
			{
				GridVector gridVector4 = _gridsCache.GetGridVector(Mathf.CeilToInt(num6), Mathf.RoundToInt(num7));
				touchedDic.set_Item(gridVector4.ToInt(), gridVector4);
				GridVector gridVector5 = _gridsCache.GetGridVector(Mathf.FloorToInt(num6), Mathf.RoundToInt(num7));
				touchedDic.set_Item(gridVector5.ToInt(), gridVector5);
			}
		}
		if (flag)
		{
			foreach (KeyValuePair<int, GridVector> item in touchedDic)
			{
				GridVector value = item.Value;
				value.x ^= value.y;
				value.y = value.x ^ value.y;
				value.x ^= value.y;
			}
		}
		touchedDic.Remove(GridVector.ZERO.ToInt());
		touchedDic.Remove(targetPos.ToInt());
		return touchedDic;
	}

	public static List<GridVector> GetPairTouchedGrids(GridVector targetPos)
	{
		_gridsCache.ResetGridsCache();
		touchedList.Clear();
		gridIntRecord.Clear();
		bool flag = targetPos.y * targetPos.y > targetPos.x * targetPos.x;
		int num = ((!flag) ? targetPos.x : targetPos.y);
		int num2 = ((!flag) ? targetPos.y : targetPos.x);
		float num3 = (float)num2 / (float)num;
		float num4 = ((num <= 0) ? (-0.5f) : 0.5f);
		int num5 = 2 * Mathf.Abs(num);
		for (int i = 1; i < num5; i++)
		{
			float num6 = (float)i * num4;
			float num7 = num3 * num6;
			int num8 = Mathf.FloorToInt(num7);
			float num9 = num7 - (float)num8;
			bool flag2 = num9 * num9 == 0.25f;
			if ((i & 1) == 1 && flag2)
			{
				if (num * num2 > 0)
				{
					AddUnique(_gridsCache.GetGridVector(Mathf.CeilToInt(num6), num8));
					AddUnique(_gridsCache.GetGridVector(Mathf.FloorToInt(num6), Mathf.CeilToInt(num7)));
				}
				else
				{
					AddUnique(_gridsCache.GetGridVector(Mathf.CeilToInt(num6), Mathf.CeilToInt(num7)));
					AddUnique(_gridsCache.GetGridVector(Mathf.FloorToInt(num6), num8));
				}
			}
		}
		if (flag)
		{
			int count = touchedList.Count;
			for (int j = 0; j < count; j++)
			{
				GridVector gridVector = touchedList.get_Item(j);
				gridVector.x ^= gridVector.y;
				gridVector.y = gridVector.x ^ gridVector.y;
				gridVector.x ^= gridVector.y;
			}
		}
		touchedList.TryRemove(GridVector.ZERO);
		touchedList.TryRemove(targetPos);
		return touchedList;
	}

	private static void AddUnique(GridVector grid)
	{
		int num = grid.ToInt();
		if (!gridIntRecord.ContainsKey(num))
		{
			gridIntRecord.Add(num, num);
			touchedList.Add(grid);
		}
	}
}
