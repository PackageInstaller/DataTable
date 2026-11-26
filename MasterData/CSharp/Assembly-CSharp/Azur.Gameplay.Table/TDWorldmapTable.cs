using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Lens.Framework;
using YooAsset;

namespace Azur.Gameplay.Table;

public class TDWorldmapTable : TDBaseTable<TDWorldmapTable, TDWorldmap, int>
{
	private struct MultiTableFileInfo
	{
		public string fileName;

		public string filePath;
	}

	public const string TABLE_NAME = "worldmap";

	private const string MULTI_TABLE_FILE_PREFIX = "worldmap_";

	private int m_LoadedCityId;

	private Dictionary<int, MultiTableFileInfo> m_CityIdTableFileInfoDic = new Dictionary<int, MultiTableFileInfo>();

	private Dictionary<int, SubTDWorldMapTable> m_CityIdSubTableDic = new Dictionary<int, SubTDWorldMapTable>();

	private List<int> m_ReusableIntList = new List<int>();

	private static SubTDWorldMapTable s_NullTable;

	public static bool hasAdditionalWorldMap
	{
		get
		{
			foreach (int key in TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_CityIdSubTableDic.Keys)
			{
				if (key != 0 && key != TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_LoadedCityId)
				{
					return true;
				}
			}
			return false;
		}
	}

	protected override string tableName => "worldmap";

	protected override string fingerprint => "0e5ef2dedaaf45396765105d1d304371";

	public void Clear()
	{
		m_LoadedCityId = 0;
		m_CityIdSubTableDic.Clear();
	}

	public static List<TDWorldmap> GetAllData(int cityId)
	{
		if (!TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_CityIdSubTableDic.TryGetValue(cityId, out var _))
		{
			ChangeLoadedWorldMapTable(cityId, isAddition: true);
		}
		if (TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_CityIdSubTableDic.TryGetValue(cityId, out var value2))
		{
			List<TDWorldmap> list = new List<TDWorldmap>();
			{
				foreach (int worldMapId in value2.WorldMapIds)
				{
					TDWorldmap tDWorldmap = value2.SafeGetData(worldMapId, showErrorTips: false);
					if (tDWorldmap != null && tDWorldmap.expandId != 0)
					{
						list.Add(tDWorldmap);
					}
				}
				return list;
			}
		}
		return new List<TDWorldmap>();
	}

	public Dictionary<string, int> GetFieldHeadIndex2()
	{
		return GetFieldHeadIndex();
	}

	public static SubTDWorldMapTable GetInstance(int key)
	{
		if (!TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_CityIdSubTableDic.TryGetValue(key, out var value))
		{
			if (key != 0)
			{
				ChangeLoadedWorldMapTable(key, isAddition: true);
				if (TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_CityIdSubTableDic.TryGetValue(key, out value))
				{
					value.EnsureDataIsParsed();
				}
			}
			if (value == null)
			{
				if (s_NullTable == null)
				{
					s_NullTable = new SubTDWorldMapTable();
				}
				return s_NullTable;
			}
		}
		return value;
	}

	public static TDWorldmap GetData(int worldMapId, int cityId)
	{
		return TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().GetData_(worldMapId, cityId);
	}

	public static TDWorldmap? GetDataNullable(int worldMapId, int cityId)
	{
		return GetData(worldMapId, cityId);
	}

	public TDWorldmap GetData_(int worldMapId, int cityId)
	{
		if (!m_CityIdSubTableDic.TryGetValue(cityId, out var value))
		{
			ChangeLoadedWorldMapTable(cityId, isAddition: true);
			if (m_CityIdSubTableDic.TryGetValue(cityId, out var value2))
			{
				return value2.SafeGetData(worldMapId, TableConfig.showErrorTips);
			}
			return default;
		}
		return value.SafeGetData(worldMapId, TableConfig.showErrorTips);
	}

	public static List<TDWorldmap> GetAllDataBySpawnerId(int cityId, int spawnerId)
	{
		if (TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_CityIdSubTableDic.TryGetValue(cityId, out var value))
		{
			return value.GetAllDataBySpawnerId(spawnerId);
		}
		return null;
	}

	public static List<TDWorldmap> GetAllDataByTagId(int cityId, int tagId)
	{
		if (TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_CityIdSubTableDic.TryGetValue(cityId, out var value))
		{
			return value.GetDataListByTag(tagId);
		}
		return null;
	}

	private static bool GetSubTable(int cityId, out SubTDWorldMapTable subTable)
	{
		TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_CityIdSubTableDic.TryGetValue(cityId, out subTable);
		bool flag = subTable != null;
		if (!flag)
		{
			MJLog.LogError("[TDWorldMapTable]:GetSubTable [{0}] is null", cityId);
		}
		return flag;
	}

	public static IReadOnlyList<int> GetWorldMapsByCityId(int cityId)
	{
		if (TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_CityIdSubTableDic.TryGetValue(cityId, out var value))
		{
			return value.WorldMapIds;
		}
		return null;
	}

	public static void ChangeLoadedWorldMapTable(int cityId, bool isAddition = false)
	{
		if (TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_CityIdSubTableDic.ContainsKey(cityId))
		{
			if (!isAddition && TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_LoadedCityId != cityId)
			{
				TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_LoadedCityId = cityId;
			}
		}
		else
		{
			if (TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(cityId) == null)
			{
				return;
			}
			string fileName = StringTool.Concat("worldmap_", cityId);
			try
			{
				if (!TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_CityIdSubTableDic.TryGetValue(cityId, out var value))
				{
					value = PoolManager.Instance.FastGet<SubTDWorldMapTable>();
					if (value == null)
					{
						value = new SubTDWorldMapTable();
					}
					value.cityId = cityId;
				}
				value.SetFileName(fileName);
				TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_CityIdSubTableDic.set_Item(cityId, value);
			}
			catch (Exception ex)
			{
				MJLog.LogError("加载cityId为{0}的 sub worldmap 时出错！错误信息:{1}", cityId, ex.Message);
				return;
			}
			if (!isAddition)
			{
				TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_LoadedCityId = cityId;
			}
		}
	}

	private static byte[] GetFileDataToAsset(string filePath)
	{
		RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(filePath);
		byte[] result = null;
		if (rawFileHandle.Status == EOperationStatus.Succeed)
		{
			result = rawFileHandle.GetRawFileData();
		}
		rawFileHandle.Release();
		return result;
	}

	private static byte[] GetFileDataToEditor(string filePath)
	{
		return null;
	}

	public static void ClearSubTablesExceptLoadedCity()
	{
		TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_ReusableIntList.Clear();
		foreach (KeyValuePair<int, SubTDWorldMapTable> item in TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_CityIdSubTableDic)
		{
			if (item.Key != TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_LoadedCityId)
			{
				TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_ReusableIntList.Add(item.Key);
			}
		}
		foreach (int reusableInt in TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_ReusableIntList)
		{
			SubTDWorldMapTable subTDWorldMapTable = TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_CityIdSubTableDic.get_Item(reusableInt);
			subTDWorldMapTable.OnReset();
			PoolManager.Instance.FastRecycle(subTDWorldMapTable);
			TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().m_CityIdSubTableDic.Remove(reusableInt);
		}
	}

	public static bool IsDynamicObject(int objId)
	{
		if (objId >= 10000000)
		{
			return objId <= 99999999;
		}
		return false;
	}

	protected override void ClearExtend()
	{
	}

	protected override TDWorldmap OnGenData(TDWorldmap data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(25)
		{
			{ "id", 0 },
			{ "cityId", 1 },
			{ "position", 2 },
			{ "rotation", 3 },
			{ "scale", 4 },
			{ "spawnerId", 5 },
			{ "expandId", 6 },
			{ "expandParams", 7 },
			{ "aiTree", 8 },
			{ "blueprint", 9 },
			{ "fsm", 10 },
			{ "statusReward", 11 },
			{ "appearCond", 12 },
			{ "disappearCond", 13 },
			{ "commonTag", 14 },
			{ "allBlockShow", 15 },
			{ "keepOnComplete", 16 },
			{ "interactOptions", 17 },
			{ "interactOverrideParams", 18 },
			{ "filterMark", 19 },
			{ "randomEvtId", 20 },
			{ "initStatus", 21 },
			{ "initialCompleteState", 22 },
			{ "worldAreaIds", 23 },
			{ "isstory", 24 }
		};
	}
}
