using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class RangeFilterDataConvertStr
{
	public static bool ConvertFilterEnemyTypeDataToStr(string str, IReadOnlyDictionary<int, int> filterType, ref Dictionary<int, FilterTypeBase> enemyTypeData)
	{
		if (string.IsNullOrEmpty(str) || filterType == null || filterType.Count == 0)
		{
			return false;
		}
		Dictionary<int, string> dict = AzurCollectionPool<Dictionary<int, string>, KeyValuePair<int, string>>.Get();
		str.ToDict(ref dict, '|', ':');
		if (dict.Count == 0)
		{
			dict.Clear();
			AzurCollectionPool<Dictionary<int, string>, KeyValuePair<int, string>>.Release(dict);
			return false;
		}
		foreach (KeyValuePair<int, string> item in dict)
		{
			List<int> list = AzurCollectionPool<List<int>, int>.Get();
			item.Value.ToListInt(list);
			if (list.Count == 0)
			{
				list.Clear();
				AzurCollectionPool<List<int>, int>.Release(list);
				continue;
			}
			if (!filterType.TryGetValue(item.Key, out var value))
			{
				list.Clear();
				AzurCollectionPool<List<int>, int>.Release(list);
				continue;
			}
			switch ((ERangeFilterType)value)
			{
			case ERangeFilterType.EGroup:
			{
				RangeFilterTypeToEnemyGroup rangeFilterTypeToEnemyGroup = new RangeFilterTypeToEnemyGroup();
				rangeFilterTypeToEnemyGroup.worldMapIdList.AddRange(list);
				enemyTypeData.Add(item.Key, rangeFilterTypeToEnemyGroup);
				break;
			}
			case ERangeFilterType.EObjType:
			{
				RangeFilterTypeToEnemy rangeFilterTypeToEnemy = new RangeFilterTypeToEnemy();
				rangeFilterTypeToEnemy.enemyTypeList.AddRange(list);
				enemyTypeData.Add(item.Key, rangeFilterTypeToEnemy);
				break;
			}
			case ERangeFilterType.ESpawnerId:
			{
				RangeFilterTypeToSpawnerId rangeFilterTypeToSpawnerId = new RangeFilterTypeToSpawnerId();
				rangeFilterTypeToSpawnerId.spawnerIdList.AddRange(list);
				enemyTypeData.Add(item.Key, rangeFilterTypeToSpawnerId);
				break;
			}
			case ERangeFilterType.EWorldMapId:
			{
				RangeFilterTypeToWorldMapId rangeFilterTypeToWorldMapId = new RangeFilterTypeToWorldMapId();
				rangeFilterTypeToWorldMapId.worldMapIdList.AddRange(list);
				enemyTypeData.Add(item.Key, rangeFilterTypeToWorldMapId);
				break;
			}
			}
		}
		return true;
	}

	public static bool ConvertFilterTypeDictToStr(string str, ref Dictionary<int, int> filterTypeDict)
	{
		if (string.IsNullOrEmpty(str))
		{
			return false;
		}
		str.ToDict(ref filterTypeDict, ',', ':');
		return true;
	}

	public static bool ConvertCenterPointToString(string str, ref Dictionary<int, Vector3> centerPointDict)
	{
		if (string.IsNullOrEmpty(str))
		{
			return false;
		}
		Dictionary<int, string> dict = AzurCollectionPool<Dictionary<int, string>, KeyValuePair<int, string>>.Get();
		str.ToDict(ref dict, '|', ':');
		foreach (KeyValuePair<int, string> item in dict)
		{
			centerPointDict.Add(item.Key, item.Value.ToVec3());
		}
		return true;
	}

	public static bool ConvertRangesToString(string str, ref Dictionary<int, float> ranges)
	{
		if (string.IsNullOrEmpty(str))
		{
			return false;
		}
		str.ToDict(ref ranges, ',', ':');
		return true;
	}

	public static bool ConvertMovePointDataToString(string str, ref Dictionary<int, List<RangeFilterPointData>> movePointDict)
	{
		if (string.IsNullOrEmpty(str))
		{
			return false;
		}
		Dictionary<int, string> dict = AzurCollectionPool<Dictionary<int, string>, KeyValuePair<int, string>>.Get();
		str.ToDict(ref dict, '|', ':');
		if (dict.Count == 0)
		{
			dict.Clear();
			AzurCollectionPool<Dictionary<int, string>, KeyValuePair<int, string>>.Release(dict);
			return false;
		}
		foreach (KeyValuePair<int, string> item in dict)
		{
			List<List<float>> retList = AzurCollectionPool<List<List<float>>, List<float>>.Get();
			item.Value.ToListList(ref retList, '#', ',');
			if (retList.Count == 0)
			{
				retList.Clear();
				AzurCollectionPool<List<List<float>>, List<float>>.Release(retList);
				continue;
			}
			foreach (List<float> item2 in retList)
			{
				if (item2.Count > 6)
				{
					Vector3 pos = new Vector3(item2.get_Item(0), item2.get_Item(1), item2.get_Item(2));
					Vector3 rot = new Vector3(item2.get_Item(3), item2.get_Item(4), item2.get_Item(5));
					if (!movePointDict.TryGetValue(item.Key, out var value))
					{
						value = new List<RangeFilterPointData>();
						movePointDict.Add(item.Key, value);
					}
					RangeFilterPointData rangeFilterPointData = new RangeFilterPointData();
					rangeFilterPointData.pos = pos;
					rangeFilterPointData.rot = rot;
					value.Add(rangeFilterPointData);
				}
			}
			retList.Clear();
			AzurCollectionPool<List<List<float>>, List<float>>.Release(retList);
		}
		dict.Clear();
		AzurCollectionPool<Dictionary<int, string>, KeyValuePair<int, string>>.Release(dict);
		return true;
	}

	public static string ConvertStringToMovePoint(Dictionary<int, List<List<Vector3>>> movePointDict)
	{
		if (movePointDict.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<int, List<List<Vector3>>> item in movePointDict)
		{
			stringBuilder.Append(item.Key);
			stringBuilder.Append(":");
			StringBuilder stringBuilder2 = new StringBuilder();
			foreach (List<Vector3> item2 in item.Value)
			{
				StringBuilder stringBuilder3 = new StringBuilder();
				foreach (Vector3 item3 in item2)
				{
					stringBuilder3.Append(item3.x);
					stringBuilder3.Append(",");
					stringBuilder3.Append(item3.y);
					stringBuilder3.Append(",");
					stringBuilder3.Append(item3.z);
					stringBuilder3.Append(",");
				}
				stringBuilder2.Append(stringBuilder3.ToString());
				stringBuilder2.Append("#");
			}
			stringBuilder.Append(stringBuilder2.ToString());
			stringBuilder.Append("|");
		}
		return stringBuilder.ToString();
	}

	public static bool ConvertRangesDescToString(string str, ref Dictionary<int, string> rangesDesc)
	{
		if (string.IsNullOrEmpty(str))
		{
			return false;
		}
		str.ToDict(ref rangesDesc, ',', ':');
		return true;
	}
}
