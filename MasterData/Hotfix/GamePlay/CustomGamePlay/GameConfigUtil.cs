#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using cfg;
using cfg.common;

namespace CustomGamePlay;

public static class GameConfigUtil
{
	public static EGameMode GetIdSceneByGameID(uint battleMapID)
	{
		EGameMode eGameMode = (EGameMode)(battleMapID / 10000);
		if (eGameMode > EGameMode.GM_None && eGameMode < EGameMode.GM_Max)
		{
			return eGameMode;
		}
		Log.Error($"GetIdSceneByGameID Error:GetCurBattleMapID:{battleMapID}");
		return EGameMode.GM_None;
	}

	public static EGameMode GetGameModeByGameID(uint battleMapID)
	{
		EGameMode eGameMode = (EGameMode)(battleMapID % 10000);
		if (eGameMode > EGameMode.GM_None && eGameMode < EGameMode.GM_Max)
		{
			return eGameMode;
		}
		if (eGameMode == EGameMode.GM_None)
		{
			Log.Error($"不符合预期的游戏模式:{battleMapID} GM_None");
			return EGameMode.GM_None;
		}
		Log.Error($"GetGameModeByGameID Error:GetCurGameID:{battleMapID}");
		return EGameMode.GM_None;
	}

	public static string GetSceneName(IPbConfigService PBService, int mapID)
	{
		Tables tables = PBService.GetTables();
		if (tables.TbBaseSceneConfig == null)
		{
			Log.Error("[Scene]:Error sceneData.TbBaseSceneConfig== null");
			return string.Empty;
		}
		TbBaseSceneConfig tbBaseSceneConfig = tables.TbBaseSceneConfig;
		if (tbBaseSceneConfig != null && !tbBaseSceneConfig.DataMap.ContainsKey(mapID))
		{
			Log.Error($"[Scene]:Error sceneData.TbBaseSceneConfig DataMap== null or Not Key:{mapID}");
			return string.Empty;
		}
		return tables.TbBaseSceneConfig?.DataMap[mapID].SceneName;
	}

	public static bool GetLoadNavMeshCfg(IPbConfigService PBService, int mapID, out List<int> navMeshDatas)
	{
		navMeshDatas = null;
		Tables tables = PBService.GetTables();
		if (tables.TbBaseSceneConfig == null)
		{
			Log.Error("[Scene]:Error sceneData.GetLoadNavMeshCfg== null");
			return false;
		}
		if (!tables.TbBaseSceneConfig.DataMap.ContainsKey(mapID))
		{
			Log.Error($"[Scene]:Error sceneData.GetLoadNavMeshCfg DataMap== null or Not Key:{mapID}");
			return false;
		}
		BaseSceneConfig baseSceneConfig = tables.TbBaseSceneConfig.DataMap[mapID];
		if (baseSceneConfig != null && baseSceneConfig.IsOpenClientNavmesh == 1)
		{
			if (baseSceneConfig.NavMeshs != null)
			{
				navMeshDatas = new List<int> { baseSceneConfig.NavMeshs.Count };
				navMeshDatas.AddRange(baseSceneConfig.NavMeshs);
				return true;
			}
			Log.Error($"[Scene]:Client sceneData.GetLoadNavMeshCfg :{mapID} Cfg Can LoadNavMesh NavMeshs null or notdata");
		}
		return false;
	}
}
