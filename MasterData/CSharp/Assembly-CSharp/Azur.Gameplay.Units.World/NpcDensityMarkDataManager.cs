using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Gameplay.World.DensityLevelMarker.Runtime;

namespace Azur.Gameplay.Units.World;

public class NpcDensityMarkDataManager
{
	private Dictionary<int, DensityLevelMarkerData.EDensityLevel> m_CurrentMapDatas = new Dictionary<int, DensityLevelMarkerData.EDensityLevel>();

	private DensityLevelMarkerData.EDensitySettingLevel m_SettingLevel = DensityLevelMarkerData.EDensitySettingLevel.XHigh;

	private const string TASK_ONLY_PARAM = "onlyTask";

	public DensityLevelMarkerData.EDensitySettingLevel NpcDensitySettingLevel => m_SettingLevel;

	public void Clear()
	{
		m_CurrentMapDatas.Clear();
	}

	public void ReadConfigs(int mapId)
	{
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<DensityLevelMarkerData>("World/DensityMarker/ast_density_level_marker_data.asset", EAssetOperationModule.None);
		if (!assetOperation.IsValid)
		{
			MJLog.LogError("NpcDensityMarkDataManager", "没有找到World/DensityMarker/ast_density_level_marker_data.asset");
			return;
		}
		m_CurrentMapDatas.Clear();
		foreach (DensityLevelMarkerData.MapDensityLevelMarkerData mapData in assetOperation.GetAsset<DensityLevelMarkerData>().mapDatas)
		{
			if (mapData.mapId != mapId)
			{
				continue;
			}
			foreach (DensityLevelMarkerData.SingleDensityLevelMarkerData unitData in mapData.unitDatas)
			{
				m_CurrentMapDatas.Add(unitData.worldMapId, unitData.NpcDensityLevel);
			}
		}
		assetOperation.Dispose();
	}

	public DensityLevelMarkerData.EDensityLevel GetConfigDensityLevel(int mapId, int worldMapId)
	{
		if (worldMapId == 0)
		{
			return DensityLevelMarkerData.EDensityLevel.XHighPriority;
		}
		if (TDWorldmapTable.IsDynamicObject(worldMapId))
		{
			return DensityLevelMarkerData.EDensityLevel.XHighPriority;
		}
		if (mapId == -1)
		{
			MJLog.LogError("在没有地图Id时无法获取相关数据, worldMapId: {0}", worldMapId, ELogModule.NPCMgr);
			return DensityLevelMarkerData.EDensityLevel.Invalid;
		}
		if (!m_CurrentMapDatas.TryGetValue(worldMapId, out var value))
		{
			return DensityLevelMarkerData.EDensityLevel.XHighPriority;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, mapId);
		if (data != null && data.GetExpandParam("onlyTask") == "1")
		{
			return DensityLevelMarkerData.EDensityLevel.TaskOnly;
		}
		return value;
	}

	public bool SetSettingLevel(DensityLevelMarkerData.EDensitySettingLevel level)
	{
		bool result = m_SettingLevel != level;
		m_SettingLevel = level;
		return result;
	}

	public bool IsDensityLevelPassed(DensityLevelMarkerData.EDensityLevel densityLevel)
	{
		return DensityLevelMarkerDefine.IsVisibleAtSetting(densityLevel, NpcDensitySettingLevel);
	}
}
