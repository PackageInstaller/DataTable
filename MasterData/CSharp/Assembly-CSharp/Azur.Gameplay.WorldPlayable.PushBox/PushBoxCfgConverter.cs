using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.PushBox;

public class PushBoxCfgConverter
{
	public static PushBoxCfgData ConvertToPushBoxCfgData(Dictionary<string, string> stringParams, Dictionary<string, float> floatParams, List<PushBoxObjectConfig> objectConfigs)
	{
		PushBoxCfgData pushBoxCfgData = new PushBoxCfgData
		{
			chessboardGrid = new List<List<bool>>(),
			boxDataList = new List<PushBoxCfgData.BoxData>(),
			destinationDataList = new List<PushBoxCfgData.DestinationData>(),
			obstacleDataList = new List<PushBoxCfgData.ObstacleData>(),
			chestDataList = new List<int>()
		};
		ParseChessboardConfig(stringParams, pushBoxCfgData);
		ParseChessboardSize(floatParams, pushBoxCfgData);
		ParseBoxBehaviorConfig(floatParams, pushBoxCfgData);
		ParseObjectConfigs(objectConfigs, pushBoxCfgData);
		return pushBoxCfgData;
	}

	private static void ParseChessboardConfig(Dictionary<string, string> stringParams, PushBoxCfgData cfgData)
	{
		if (stringParams == null || !stringParams.TryGetValue("ChessboardConfig", out var value) || string.IsNullOrEmpty(value))
		{
			return;
		}
		string[] array = value.Split(';');
		int num = 0;
		string[] array2 = array;
		foreach (string obj in array2)
		{
			List<bool> list = new List<bool>();
			List<int> list2 = new List<int>();
			string[] array3 = obj.Split(',');
			for (int j = 0; j < array3.Length; j++)
			{
				if (int.TryParse(array3[j], out var result))
				{
					list2.Add(result);
					if (result > num)
					{
						num = result;
					}
				}
			}
			if (list2.Count <= 1)
			{
				for (int k = 0; k <= num; k++)
				{
					list.Add(item: false);
				}
			}
			else
			{
				for (int l = 0; l <= num; l++)
				{
					bool item = false;
					for (int m = 0; m < list2.Count; m += 2)
					{
						if (m + 1 < list2.Count && l >= list2.get_Item(m) && l <= list2.get_Item(m + 1))
						{
							item = true;
							break;
						}
					}
					list.Add(item);
				}
			}
			cfgData.chessboardGrid.Add(list);
		}
		cfgData.maxRowCount = cfgData.chessboardGrid.Count;
		cfgData.maxColumnCount = num + 1;
	}

	private static void ParseChessboardSize(Dictionary<string, float> floatParams, PushBoxCfgData cfgData)
	{
		if (floatParams != null)
		{
			if (floatParams.TryGetValue("ChessboardRowSize", out var value))
			{
				cfgData.rowSize = value;
			}
			if (floatParams.TryGetValue("ChessboardColumnSize", out var value2))
			{
				cfgData.columnSize = value2;
			}
		}
	}

	private static void ParseBoxBehaviorConfig(Dictionary<string, float> floatParams, PushBoxCfgData cfgData)
	{
		if (floatParams != null)
		{
			if (floatParams.TryGetValue("BoxMoveSpeed", out var value))
			{
				cfgData.boxMoveSpeed = value;
			}
			if (floatParams.TryGetValue("BoxVerticalOffset", out var value2))
			{
				cfgData.boxVerticalOffset = value2;
			}
		}
	}

	private static void ParseObjectConfigs(List<PushBoxObjectConfig> objectConfigs, PushBoxCfgData cfgData)
	{
		if (objectConfigs == null)
		{
			return;
		}
		for (int i = 0; i < objectConfigs.Count; i++)
		{
			PushBoxObjectConfig pushBoxObjectConfig = objectConfigs.get_Item(i);
			if (pushBoxObjectConfig != null && !string.IsNullOrEmpty(pushBoxObjectConfig.tag))
			{
				if (pushBoxObjectConfig.tag.Equals("box", StringComparison.OrdinalIgnoreCase))
				{
					ParseBoxConfig(objectConfigs, pushBoxObjectConfig.id, pushBoxObjectConfig.stringParams, cfgData);
				}
				else if (pushBoxObjectConfig.tag.Equals("des", StringComparison.OrdinalIgnoreCase))
				{
					ParseDestinationConfig(pushBoxObjectConfig.id, pushBoxObjectConfig.stringParams, cfgData);
				}
				else if (pushBoxObjectConfig.tag.Equals("za", StringComparison.OrdinalIgnoreCase))
				{
					ParseObstacleConfig(pushBoxObjectConfig.id, pushBoxObjectConfig.stringParams, pushBoxObjectConfig.boolParams, cfgData);
				}
				else if (pushBoxObjectConfig.tag.Equals("chest", StringComparison.OrdinalIgnoreCase))
				{
					ParseChestConfig(pushBoxObjectConfig.id, cfgData);
				}
			}
		}
	}

	private static void ParseBoxConfig(List<PushBoxObjectConfig> objectConfigs, int objIndex, Dictionary<string, string> objParams, PushBoxCfgData cfgData)
	{
		PushBoxCfgData.BoxData boxData = new PushBoxCfgData.BoxData
		{
			destinationId = new List<int>()
		};
		if (!objParams.TryGetValue("SquareConfig", out var value))
		{
			return;
		}
		string[] array = value.Split(',');
		if (array.Length != 2 || !int.TryParse(array[0], out var result) || !int.TryParse(array[1], out var result2))
		{
			return;
		}
		boxData.startPosition = new Vector2Int(result, result2);
		if (objParams.TryGetValue("Destination", out var value2))
		{
			string[] array2 = value2.Split(',');
			for (int i = 0; i < array2.Length; i++)
			{
				if (int.TryParse(array2[i].Trim(), out var result3) && result3 >= 0 && result3 < objectConfigs.Count)
				{
					PushBoxObjectConfig pushBoxObjectConfig = objectConfigs.get_Item(result3);
					boxData.destinationId.Add(pushBoxObjectConfig.id);
				}
			}
		}
		cfgData.boxDataList.Add(boxData);
	}

	private static void ParseDestinationConfig(int objIndex, Dictionary<string, string> objParams, PushBoxCfgData cfgData)
	{
		PushBoxCfgData.DestinationData item = new PushBoxCfgData.DestinationData
		{
			objId = objIndex
		};
		if (objParams.TryGetValue("SquareConfig", out var value))
		{
			string[] array = value.Split(',');
			if (array.Length == 2 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2))
			{
				item.position = new Vector2Int(result, result2);
				cfgData.destinationDataList.Add(item);
			}
		}
	}

	private static void ParseObstacleConfig(int objIndex, Dictionary<string, string> objParams, Dictionary<string, bool> objectBoolParams, PushBoxCfgData cfgData)
	{
		PushBoxCfgData.ObstacleData item = new PushBoxCfgData.ObstacleData
		{
			objId = objIndex,
			initOpen = false
		};
		if (!objParams.TryGetValue("SquareConfig", out var value))
		{
			return;
		}
		string[] array = value.Split(',');
		if (array.Length == 2 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2))
		{
			item.position = new Vector2Int(result, result2);
			if (objectBoolParams != null && objIndex < objectBoolParams.Count && objectBoolParams.TryGetValue("InitOpen", out var value2))
			{
				item.initOpen = value2;
			}
			cfgData.obstacleDataList.Add(item);
		}
	}

	private static void ParseChestConfig(int objIndex, PushBoxCfgData cfgData)
	{
		cfgData.chestDataList.Add(objIndex);
	}

	public static string MergeObjectConfigsToMainConfig(string mainBlueprintStrParam, List<ObjectConfigData> objectConfigs)
	{
		if (string.IsNullOrEmpty(mainBlueprintStrParam))
		{
			mainBlueprintStrParam = string.Empty;
		}
		Dictionary<string, string> dictionary = ParseParamString(mainBlueprintStrParam);
		List<string> list = new List<string>();
		for (int i = 0; i < objectConfigs.Count; i++)
		{
			ObjectConfigData objectConfigData = objectConfigs.get_Item(i);
			if (!string.IsNullOrEmpty(objectConfigData.overrideBlueprintStringParam) && ParseParamString(objectConfigData.overrideBlueprintStringParam).TryGetValue("SquareConfig", out var value))
			{
				list.Add($"{i}:{value}");
			}
		}
		if (list.Count > 0)
		{
			dictionary.set_Item("AllSquareConfigs", string.Join(";", list));
		}
		return BuildParamString(dictionary);
	}

	private static Dictionary<string, string> ParseParamString(string paramString)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (string.IsNullOrEmpty(paramString))
		{
			return dictionary;
		}
		string[] array = paramString.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('#');
			if (array2.Length >= 2)
			{
				dictionary.set_Item(array2[0], array2[1]);
			}
		}
		return dictionary;
	}

	private static string BuildParamString(Dictionary<string, string> paramDict)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, string> item in paramDict)
		{
			list.Add(item.Key + "#" + item.Value);
		}
		return string.Join("|", list);
	}
}
