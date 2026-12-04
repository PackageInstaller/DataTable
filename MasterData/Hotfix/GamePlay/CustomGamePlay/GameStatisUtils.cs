#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public static class GameStatisUtils
{
	public static void GetGameSettleReport(World world)
	{
		_ = world.GetSingletonComponent<GameStaticsDetailComponent>().RoleStatisDict;
	}

	public static void SettlementAllRoleStatistics(World world)
	{
		GameStaticsDetailComponent singletonComponent = world.GetSingletonComponent<GameStaticsDetailComponent>();
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(Matcher.AnyOfTags(1001));
		foreach (Entity entity in entities)
		{
			RoleStatisDetail roleStatisDetail = singletonComponent.TryGetRoleStatisDetail(entity.ID);
			AliveHurtCountInfo aliveHurtCountInfo = singletonComponent.TryGetAliveHurtCountInfo(roleStatisDetail.EntityId);
			aliveHurtCountInfo.SaveToRoleStatisDetail(world, roleStatisDetail, isGameEnd: true);
			aliveHurtCountInfo.OnReset();
		}
	}

	public static void SettlementAllRoleStatistics_PVP(World world)
	{
		Log.Publish("[GameStatisUtils] SettlementAllRoleStatistics_PVP Start Settlement All Role Statistics");
		GameStaticsDetailComponent singletonComponent = world.GetSingletonComponent<GameStaticsDetailComponent>();
		foreach (var (entityID, aliveHurtCountInfo2) in singletonComponent.RoleHurtCountDict)
		{
			RoleStatisDetail roleStatisDetail = singletonComponent.TryGetRoleStatisDetail(entityID);
			aliveHurtCountInfo2.SaveToRoleStatisDetail(world, roleStatisDetail, isGameEnd: true);
			aliveHurtCountInfo2.OnReset();
		}
	}

	public static (float, float) GetSettleDownScoreCalcParam(World _world, ePVEScoreType _scoreType)
	{
		if (LevelUtils.CheckGameMode(_world, EGameMode.GM_PVE_POI) || LevelUtils.CheckGameMode(_world, EGameMode.GM_PVE_LITE))
		{
			int levelDifficultId = LevelUtils.GetLevelDifficultId(_world);
			PVEPOIStageConfig pVEPOIStageConfig = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPVEPOIStageConfig.Get(levelDifficultId);
			if (pVEPOIStageConfig == null)
			{
				return (1f, 0f);
			}
			if (!pVEPOIStageConfig.InGameScoreParam.TryGetValue((int)_scoreType, out var value))
			{
				return (1f, 0f);
			}
			if (value.Length < 2)
			{
				return (1f, 0f);
			}
			return (value[0], value[1]);
		}
		return (1f, 0f);
	}

	public static (float, float) GetSettleDownStageScoreRange(World _world)
	{
		if (_world == null)
		{
			return (0f, 0f);
		}
		if (LevelUtils.CheckGameMode(_world, EGameMode.GM_PVE_POI) || LevelUtils.CheckGameMode(_world, EGameMode.GM_PVE_LITE))
		{
			int mapGroupId = LevelUtils.GetMapGroupId(_world);
			PVEPOIStageGroupConfig pVEPOIStageGroupConfig = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPVEPOIStageGroupConfig.Get(mapGroupId);
			if (pVEPOIStageGroupConfig == null)
			{
				Log.Publish($"[SettleDownScore]GameStatisUtils GetSettleDownStageScoreRange Fail!!! Not Find PVEPOIStageGroupConfig Xls!!! _pveGroupId : {mapGroupId}");
				return (0f, 0f);
			}
			PVEGameFaceDataComponent singletonComponent = _world.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false);
			if (singletonComponent == null)
			{
				Log.Publish($"[SettleDownScore]GameStatisUtils GetSettleDownStageScoreRange Fail!!! Not Find PVEGameFaceDataComponent!!! _pveGroupId : {mapGroupId}");
				return (0f, 0f);
			}
			int curPoiIndex = singletonComponent.CurPoiIndex;
			int[] array;
			if (curPoiIndex < 0 || curPoiIndex >= pVEPOIStageGroupConfig.StageScoreRange.Length)
			{
				Log.Publish($"[SettleDownScore]GameStatisUtils GetSettleDownStageScoreRange Fail!!! CurPoiIndex Out of _xls.StageScoreRange Range !!! curPoiIndex : {curPoiIndex} cofnigLen : {pVEPOIStageGroupConfig.StageScoreRange.Length} _pveGroupId : {mapGroupId}");
				if (pVEPOIStageGroupConfig.StageScoreRange.Length == 0)
				{
					return (0f, 0f);
				}
				array = pVEPOIStageGroupConfig.StageScoreRange[^1];
				return (array[0], array[1]);
			}
			array = pVEPOIStageGroupConfig.StageScoreRange[curPoiIndex];
			if (array.Length < 2)
			{
				Log.Publish($"[SettleDownScore]GameStatisUtils GetSettleDownStageScoreRange Fail!!! StageScoreRange At CurPoiIndex Length Less Than 2!!! ArrLength : {array.Length} curPoiIndex : {curPoiIndex} _pveGroupId : {mapGroupId}");
				array = pVEPOIStageGroupConfig.StageScoreRange[^1];
				return (array[0], array[1]);
			}
			return (array[0], array[1]);
		}
		Log.Publish($"[SettleDownScore]GameStatisUtils GetSettleDownStageScoreRange Fail!!! Is Not New Poi Mode!!! CurMode : {LevelUtils.GetGameMode(_world)}");
		return (0f, 0f);
	}

	public static float GetSettleDownLevelParam(World _world)
	{
		if (_world == null)
		{
			return 1f;
		}
		if (LevelUtils.CheckGameMode(_world, EGameMode.GM_PVE_POI) || LevelUtils.CheckGameMode(_world, EGameMode.GM_PVE_LITE))
		{
			int mapGroupId = LevelUtils.GetMapGroupId(_world);
			PVEPOIStageGroupConfig pVEPOIStageGroupConfig = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPVEPOIStageGroupConfig.Get(mapGroupId);
			if (pVEPOIStageGroupConfig == null)
			{
				return 1f;
			}
			PVEGameFaceDataComponent singletonComponent = _world.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false);
			if (singletonComponent == null)
			{
				return 1f;
			}
			int curPoiIndex = singletonComponent.CurPoiIndex;
			if (curPoiIndex < 0 || curPoiIndex >= pVEPOIStageGroupConfig.StageScoreParam.Length)
			{
				return 1f;
			}
			return pVEPOIStageGroupConfig.StageScoreParam[curPoiIndex];
		}
		return 0f;
	}
}
