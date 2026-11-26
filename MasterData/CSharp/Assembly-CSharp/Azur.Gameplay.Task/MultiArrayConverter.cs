using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class MultiArrayConverter
{
	public static List<MultiListBoxData> ConvertListsToMultiArray(List<List<int>> listOfLists, out int[] saveLen)
	{
		if (listOfLists == null || listOfLists.Count == 0)
		{
			saveLen = new int[0];
			return new List<MultiListBoxData>();
		}
		int count = listOfLists.Count;
		saveLen = new int[count];
		List<MultiListBoxData> list = new List<MultiListBoxData>();
		for (int i = 0; i < listOfLists.Count; i++)
		{
			List<int> list2 = listOfLists.get_Item(i) ?? new List<int>();
			MultiListBoxData multiListBoxData = new MultiListBoxData();
			multiListBoxData.listStartNumber = i;
			multiListBoxData.saveLen = list2;
			saveLen[i] = list2.Count;
			list.Add(multiListBoxData);
		}
		return list;
	}

	public static List<List<int>> ConvertMultiArrayToLists(int[,] multiDimArray, int[] saveLen)
	{
		int length = multiDimArray.GetLength(0);
		int length2 = multiDimArray.GetLength(1);
		List<List<int>> list = new List<List<int>>(length);
		for (int i = 0; i < length; i++)
		{
			List<int> list2 = new List<int>(length2);
			int num = saveLen[i];
			for (int j = 0; j < num; j++)
			{
				list2.Add(multiDimArray[i, j]);
			}
			list.Add(list2);
		}
		return list;
	}

	public static bool AllNonZero(List<List<int>> listOfLists)
	{
		foreach (List<int> listOfList in listOfLists)
		{
			if (listOfList.Count <= 0)
			{
				return false;
			}
		}
		return true;
	}

	public static int MaxInList(List<List<int>> listOfLists)
	{
		if (listOfLists.Count == 0)
		{
			return int.MinValue;
		}
		int num = int.MinValue;
		foreach (List<int> listOfList in listOfLists)
		{
			num = Mathf.Max(num, listOfList.Count);
		}
		return num;
	}
}
