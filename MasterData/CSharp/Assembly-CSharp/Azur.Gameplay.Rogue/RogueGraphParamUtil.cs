using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldGraph;

namespace Azur.Gameplay.Rogue;

public static class RogueGraphParamUtil
{
	public static bool InitGraphData(RoomEntityData data, ref GraphOwnerSetParamData paramData, int blueId)
	{
		TDWorldBlueprint data2 = TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetData(blueId);
		if (data2 == null)
		{
			return false;
		}
		paramData = default;
		paramData.boolParamDict = new Dictionary<string, bool>();
		paramData.floatParamDict = new Dictionary<string, float>();
		paramData.intParamDict = new Dictionary<string, int>();
		paramData.stringParamDict = new Dictionary<string, string>();
		SetGraphBoolParam(data2, GetGraphBoolParam(data), ref paramData.boolParamDict);
		SetGraphFloatParam(data2, GetGraphFloatParam(data), ref paramData.floatParamDict);
		SetGraphIntParam(data2, GetGraphIntParam(data), ref paramData.intParamDict);
		SetGraphStringParam(data2, GetGraphStringParam(data), ref paramData.stringParamDict);
		return true;
	}

	public static IReadOnlyDictionary<string, string> GetGraphStringParam(RoomEntityData data)
	{
		if (data.dungeonSceneCfg == null)
		{
			return null;
		}
		return data.dungeonSceneCfg.stringParam;
	}

	public static IReadOnlyDictionary<string, int> GetGraphIntParam(RoomEntityData data)
	{
		if (data.dungeonSceneCfg == null)
		{
			return null;
		}
		return data.dungeonSceneCfg.intParam;
	}

	public static IReadOnlyDictionary<string, float> GetGraphFloatParam(RoomEntityData data)
	{
		if (data.dungeonSceneCfg == null)
		{
			return null;
		}
		return data.dungeonSceneCfg.param;
	}

	public static IReadOnlyDictionary<string, bool> GetGraphBoolParam(RoomEntityData data)
	{
		if (data.dungeonSceneCfg == null)
		{
			return null;
		}
		return data.dungeonSceneCfg.boolParam;
	}

	public static bool SetGraphBoolParam(TDWorldBlueprint tdData, IReadOnlyDictionary<string, bool> boolParam, ref Dictionary<string, bool> saveBoolParam)
	{
		if (boolParam == null)
		{
			if (tdData.GetBoolParamCount() > 0)
			{
				for (int i = 0; i < tdData.GetBoolParamCount(); i++)
				{
					KeyValuePair<string, bool> boolParamListData = tdData.GetBoolParamListData(i);
					if (saveBoolParam.ContainsKey(boolParamListData.Key))
					{
						MJLog.LogError("具有相同的key在覆盖boolParam参数里key：{0}", boolParamListData.Key, ELogModule.Rogue);
					}
					else
					{
						saveBoolParam.Add(boolParamListData.Key, boolParamListData.Value);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<string, bool> item in boolParam)
			{
				if (saveBoolParam.ContainsKey(item.Key))
				{
					MJLog.LogError("具有相同的key在覆盖boolParam参数里key：{0}", item.Key, ELogModule.Rogue);
				}
				else
				{
					saveBoolParam.set_Item(item.Key, item.Value);
				}
			}
		}
		return true;
	}

	public static bool SetGraphFloatParam(TDWorldBlueprint tdData, IReadOnlyDictionary<string, float> floatParam, ref Dictionary<string, float> saveFloatParam)
	{
		if (floatParam == null)
		{
			if (tdData.GetFloatParamCount() > 0)
			{
				for (int i = 0; i < tdData.GetFloatParamCount(); i++)
				{
					KeyValuePair<string, float> floatParamListData = tdData.GetFloatParamListData(i);
					if (saveFloatParam.ContainsKey(floatParamListData.Key))
					{
						MJLog.LogError("具有相同的key在覆盖FloatParam参数里key：{0}", floatParamListData.Key, ELogModule.Rogue);
					}
					else
					{
						saveFloatParam.Add(floatParamListData.Key, floatParamListData.Value);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<string, float> item in floatParam)
			{
				if (saveFloatParam.ContainsKey(item.Key))
				{
					MJLog.LogError("具有相同的key在覆盖FloatParam参数里key：{0}", item.Key, ELogModule.Rogue);
				}
				else
				{
					saveFloatParam.set_Item(item.Key, item.Value);
				}
			}
		}
		return true;
	}

	public static bool SetGraphIntParam(TDWorldBlueprint tdData, IReadOnlyDictionary<string, int> intParam, ref Dictionary<string, int> saveIntParam)
	{
		if (intParam == null)
		{
			if (tdData.GetIntParamCount() > 0)
			{
				for (int i = 0; i < tdData.GetIntParamCount(); i++)
				{
					KeyValuePair<string, int> intParamListData = tdData.GetIntParamListData(i);
					if (saveIntParam.ContainsKey(intParamListData.Key))
					{
						MJLog.LogError("具有相同的key在覆盖IntParam参数里key：{0}", intParamListData.Key, ELogModule.Rogue);
					}
					else
					{
						saveIntParam.Add(intParamListData.Key, intParamListData.Value);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<string, int> item in intParam)
			{
				if (saveIntParam.ContainsKey(item.Key))
				{
					MJLog.LogError("具有相同的key在覆盖IntParam参数里key：{0}", item.Key, ELogModule.Rogue);
				}
				else
				{
					saveIntParam.set_Item(item.Key, item.Value);
				}
			}
		}
		return true;
	}

	public static bool SetGraphStringParam(TDWorldBlueprint tdData, IReadOnlyDictionary<string, string> stringParam, ref Dictionary<string, string> saveStringParam)
	{
		if (stringParam == null)
		{
			if (tdData.GetStringParamCount() > 0)
			{
				for (int i = 0; i < tdData.GetStringParamCount(); i++)
				{
					KeyValuePair<string, string> stringParamListData = tdData.GetStringParamListData(i);
					if (saveStringParam.ContainsKey(stringParamListData.Key))
					{
						MJLog.LogError("具有相同的key在覆盖StringParam参数里key：{0}", stringParamListData.Key, ELogModule.Rogue);
					}
					else
					{
						saveStringParam.Add(stringParamListData.Key, stringParamListData.Value);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<string, string> item in stringParam)
			{
				if (saveStringParam.ContainsKey(item.Key))
				{
					MJLog.LogError("具有相同的key在覆盖StringParam参数里key：{0}", item.Key, ELogModule.Rogue);
				}
				else
				{
					saveStringParam.set_Item(item.Key, item.Value);
				}
			}
		}
		return true;
	}
}
