#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CustomGamePlay;

public class SpawnPointConfigs : OriginalSceneConfigBase
{
	private List<SingalPlayerConfig> playerSpawnPoints = new List<SingalPlayerConfig>();

	private Dictionary<int, uint> LockSpawnPointDic = new Dictionary<int, uint>();

	private Dictionary<uint, Entity> WaitUnlockEntities = new Dictionary<uint, Entity>();

	private HashSet<int> RemoveLockIndexs = new HashSet<int>();

	private HashSet<int> AreaList = new HashSet<int>();

	private List<int> TeamOpenedPoints = new List<int>();

	private CSnap.Math.Random _random;

	public SpawnPointConfigs(World world)
	{
		uint seed = (uint)world.CommandFrameTime + (uint)(int)DateTime.Now.Ticks;
		_random = new CSnap.Math.Random(seed);
	}

	public void AddSubModuleConfigInfo(ScenePlayerConfig? allPlayerConfig)
	{
		if (allPlayerConfig == null)
		{
			Log.Error("[DataProcess][SpawnPoint][Respawn]SpawnPointConfigs AddSubModuleConfigInfo Error!!! allPlayerConfig Is NULL");
			return;
		}
		playerSpawnPoints.Clear();
		AreaList.Clear();
		LockSpawnPointDic.Clear();
		for (int i = 0; i < allPlayerConfig.m_PlayerConfig.Count; i++)
		{
			SingalPlayerConfig singalPlayerConfig = allPlayerConfig.m_PlayerConfig[i];
			playerSpawnPoints.Add(singalPlayerConfig);
			if (!AreaList.Contains(singalPlayerConfig.AreaId))
			{
				AreaList.Add(singalPlayerConfig.AreaId);
			}
		}
	}

	private void FillDynamicIndex(uint _teamGroupId, int _index)
	{
		while (TeamOpenedPoints.Count < _teamGroupId)
		{
			TeamOpenedPoints.Add(_index);
		}
	}

	public void ResetDynamicSpawnPointIndex(World _world, uint _teamGroupId, int _index)
	{
		int dynamicIndex = GetDynamicIndex(_teamGroupId);
		if (dynamicIndex != _index)
		{
			TeamOpenedPoints[(int)(_teamGroupId - 1)] = _index;
			IMessageSystem service = _world.GetService<IMessageSystem>("MessageService");
			service.DoBroadCast(3012u, _teamGroupId, dynamicIndex, arg3: false);
			service.DoBroadCast(3012u, _teamGroupId, _index, arg3: true);
		}
	}

	private int GetDynamicIndex(uint _teamGroupId)
	{
		FillDynamicIndex(_teamGroupId, 0);
		return TeamOpenedPoints[(int)(_teamGroupId - 1)];
	}

	public int GetAllocationSpawnAreaNum()
	{
		return AreaList.Count;
	}

	public HashSet<int> GetAllocationSpawnArea()
	{
		return AreaList;
	}

	private int AllocationSpawnAreaID()
	{
		int result = 0;
		if (AreaList.Count > 0)
		{
			int num = _random.NextInt(0, AreaList.Count * 100 - 1);
			result = AreaList.ElementAt(num / 100);
		}
		return result;
	}

	public void UnlockingSpawnPoint(World world, Entity[] playerEntiies)
	{
		if (LockSpawnPointDic.Count <= 0)
		{
			return;
		}
		foreach (Entity entity in playerEntiies)
		{
			uint playerId = entity.GetComponent<PlayerIdComponent, Game>().PlayerId;
			WaitUnlockEntities.Add(playerId, entity);
		}
		foreach (KeyValuePair<int, uint> item in LockSpawnPointDic)
		{
			if (WaitUnlockEntities.TryGetValue(item.Value, out Entity value))
			{
				SingalPlayerConfig singalPlayerConfig = playerSpawnPoints[item.Key];
				if (value.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorPlayer combatActorPlayer)
				{
					PlayerCurrentRoleComponent component = value.GetComponent<PlayerCurrentRoleComponent, Game>();
					Entity entity2 = world.GetEntity(component.CurrentRoleEntityId);
					if (!MathExtendUtils.IsPointInCircle(combatActorPlayer.GetPlayerPosition(), singalPlayerConfig.PlayerSpawnPoint.ToFloat3(), singalPlayerConfig.Radius) || (entity2 != null && !combatActorPlayer.IsAlive()))
					{
						RemoveLockIndexs.Add(item.Key);
					}
					continue;
				}
			}
			RemoveLockIndexs.Add(item.Key);
		}
		foreach (int removeLockIndex in RemoveLockIndexs)
		{
			LockSpawnPointDic.Remove(removeLockIndex);
		}
		RemoveLockIndexs.Clear();
		WaitUnlockEntities.Clear();
	}

	public bool TryGetSpawnPointWithoutRespawnType(World world, uint playerID, uint groupID, int playerIndex, out SingalPlayerConfig point)
	{
		point = null;
		ERespawnType eRespawnType = ERespawnType.None;
		BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(world);
		if (curModeConfigData != null)
		{
			eRespawnType = (ERespawnType)curModeConfigData.RespawnType;
		}
		if (eRespawnType == ERespawnType.None)
		{
			Log.Error("[DataProcess][SpawnPoint][Respawn]SpawnPointConfigsTryGetSpawnPoint ERespawnType.None, not init GameModeConfigs");
			return false;
		}
		return TryGetSpawnPointImpl(world, playerID, eRespawnType, groupID, playerIndex, out point);
	}

	private bool TryGetPoint(World world, Entity playerEntity, ERespawnType respawnType, out SingalPlayerConfig point)
	{
		point = null;
		if (respawnType == ERespawnType.None)
		{
			Log.Error("[DataProcess][SpawnPoint][Respawn]SpawnPointConfigsTryGetSpawnPoint ERespawnType.None, not init GameModeConfigs");
			return false;
		}
		PlayerPropertyAvartarComponent component = playerEntity.GetComponent<PlayerPropertyAvartarComponent>();
		uint groupId = component.GroupId;
		uint playerIndex = component.PlayerIndex;
		uint playerId = playerEntity.GetComponent<PlayerIdComponent, Game>().PlayerId;
		bool flag = false;
		if (world.IsStandalone)
		{
			flag = TryGetSpawnPointStandalone(world, playerId, respawnType, groupId, (int)playerIndex, out point);
		}
		else
		{
			flag = TryGetSpawnPointImpl(world, playerId, respawnType, groupId, (int)playerIndex, out point);
			if (!flag)
			{
				Log.Error($"[DataProcess][SpawnPoint][Respawn]SpawnPointConfigs TryGetSpawnPoint TryGetPoint return false,playerId：{playerId},respawnType:{respawnType},groupID:{groupId},playerIndex:{playerIndex}");
			}
		}
		if (flag && respawnType == ERespawnType.ScoreBased)
		{
			TeamSpawnStateComponent singletonComponent = world.GetSingletonComponent<TeamSpawnStateComponent>();
			if (singletonComponent.DeathPointDictionary.TryGetValue(groupId, out TeamSpawnState value))
			{
				value.LastUsedSpawnPointIndex = point.Index;
			}
			else
			{
				singletonComponent.DeathPointDictionary.Add(groupId, new TeamSpawnState
				{
					LastUsedSpawnPointIndex = point.Index
				});
			}
		}
		return flag;
	}

	public bool TryGetSpawnPointStandalone(World world, uint playerId, ERespawnType respawnType, uint groupID, int playerIndex, out SingalPlayerConfig point)
	{
		int num = AssignSpawnPointIndex(playerId, groupID, playerIndex, 0);
		if (num == -1)
		{
			point = new SingalPlayerConfig();
			point.PlayerSpawnPoint = new Seliz_float3(0f, 0f, 0f);
			Log.Error("[SpawnPoint]: TryGetSpawnPoint  Standalone 单机模式没配置出生点,point:" + point.PlayerSpawnPoint.ToFloat3().ToString() + "," + $"respawnType:{respawnType} groupID：{groupID} spawnIndex:{num},playerIndex:{playerIndex},spawnAreaId: 0");
			return true;
		}
		point = playerSpawnPoints[num];
		return true;
	}

	public bool TryGetSpawnPointByMode(World world, Entity playerEntity, out SingalPlayerConfig point)
	{
		point = null;
		ERespawnType respawnType = ERespawnType.None;
		BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(world);
		if (curModeConfigData != null)
		{
			respawnType = (ERespawnType)curModeConfigData.SpawnType;
		}
		return TryGetPoint(world, playerEntity, respawnType, out point);
	}

	public bool TryGetResSpawnPointByMode(World world, Entity playerEntity, out SingalPlayerConfig point)
	{
		point = null;
		ERespawnType respawnType = ERespawnType.None;
		BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(world);
		if (curModeConfigData != null)
		{
			respawnType = (ERespawnType)curModeConfigData.RespawnType;
		}
		return TryGetPoint(world, playerEntity, respawnType, out point);
	}

	public bool TryGetSpawnPointByERespawnType(World world, uint playerID, ERespawnType respawnType, uint groupID, int playerIndex, out SingalPlayerConfig point)
	{
		point = null;
		if (groupID == 0)
		{
			Log.Error($"[SpawnPoint]:groupID {groupID} <=0. playerID = {playerID}，respawnType ={respawnType},playerIndex. ={playerIndex} 复活点分配失败，请检查配置");
			return false;
		}
		return TryGetSpawnPointImpl(world, playerID, respawnType, groupID, playerIndex, out point);
	}

	private bool TryGetSpawnPointImpl(World world, uint playerID, ERespawnType respawnType, uint groupID, int playerIndex, out SingalPlayerConfig point)
	{
		point = null;
		foreach (KeyValuePair<int, uint> item in LockSpawnPointDic)
		{
			if (item.Value == playerID)
			{
				point = playerSpawnPoints[item.Key];
				return true;
			}
		}
		int num = world.GetSingletonComponent<GameStateComponent>().TeamAreaList.get_Item((int)(groupID - 1));
		int pointIndex = -1;
		switch (respawnType)
		{
		case ERespawnType.Random:
			pointIndex = AssignRandomSpawnPointIndex(playerID, 0u, num);
			break;
		case ERespawnType.RandomInCamp:
			pointIndex = AssignRandomSpawnPointIndex(playerID, groupID, num);
			break;
		case ERespawnType.RankInCamp:
			TryGetSpawnPointIndex(playerID, groupID, playerIndex, num, out pointIndex);
			break;
		case ERespawnType.TeamRandomArea:
			pointIndex = AssignRandomSpawnPointIndex(playerID, 0u, num);
			break;
		case ERespawnType.ScoreBased:
		{
			int scoreBasedConfigId = GameConfigManager.GetCurModeConfigData(world).ScoreBasedConfigId;
			ScoreBasedSpawnConfig scoreBasedSpawnConfig = GameConfigManager.GetTables(world).TbScoreBasedSpawnConfig.Get(scoreBasedConfigId);
			if (scoreBasedSpawnConfig != null)
			{
				TryGetScoreBasedPointIndex(world, playerID, groupID, num, scoreBasedSpawnConfig, out pointIndex);
			}
			else
			{
				Log.Error($"[Respawn]获取复活点配置时未找到基于评分的复活点配置{scoreBasedConfigId}");
			}
			break;
		}
		default:
			pointIndex = AssignSpawnPointIndex(playerID, groupID, playerIndex, num);
			break;
		}
		if (pointIndex < 0)
		{
			pointIndex = 0;
			Log.Error($"[SpawnPoint] TryGetSpawnPoint not find playerIndex : {playerIndex},respawnType:{respawnType} groupID：{groupID} spawnIndex {pointIndex}(force set to 0),playerIndex:{playerIndex} spawnAreaId:{num}_{point?.DebugInfo}");
		}
		point = playerSpawnPoints[pointIndex];
		Log.Publish($"[SpawnPoint]: TryGetSpawnPoint  find playerIndex ： {playerIndex},point:{point.PlayerSpawnPoint.ToFloat3().ToString()}_{point.DebugInfo},respawnType:{respawnType} groupID：{groupID} spawnIndex:{pointIndex},DynamicIndex:{point.DynamicIndex},spawnAreaId:{num}");
		return true;
	}

	private bool TryGetSpawnPointIndex(uint playerID, uint groupID, int playerIndex, int areaID, out int pointIndex)
	{
		pointIndex = -1;
		int num = -1;
		int count = playerSpawnPoints.Count;
		for (int i = 0; i < count; i++)
		{
			SingalPlayerConfig singalPlayerConfig = playerSpawnPoints[i];
			if (singalPlayerConfig.GroupId == groupID && singalPlayerConfig.Index == playerIndex && singalPlayerConfig.AreaId == areaID && singalPlayerConfig.DynamicIndex == GetDynamicIndex(groupID))
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			Log.Error($"[SpawnPoint] TryGetSpawnPoint not find playerIndex : 【{playerIndex}】, groupID：【{groupID}】 areaID:{areaID}");
			return false;
		}
		if (IsPointLocked(num, groupID, areaID))
		{
			Log.Error($"[SpawnPoint] TryGetSpawnPoint playerIndex : 【{playerIndex}】 locked, groupID：【{groupID}】 fitIndex:{num} playerIndex:{playerIndex} areaID:{areaID}");
			return false;
		}
		pointIndex = num;
		LockSpawnPointDic.Add(num, playerID);
		return true;
	}

	private bool TryGetScoreBasedPointIndex(World world, uint playerID, uint groupID, int areaID, ScoreBasedSpawnConfig scoreBasedSpawnConfig, out int pointIndex)
	{
		pointIndex = -1;
		int num = -1;
		float num2 = 0f;
		int num3 = 0;
		int num4 = 0;
		int count = playerSpawnPoints.Count;
		if (!world.GetSingletonComponent<TeamSpawnStateComponent>().DeathPointDictionary.TryGetValue(groupID, out TeamSpawnState value) || value == null)
		{
			Log.Error($"[RespawnPoint] TryGetScoreBasedPointIndex not find teamSpawnState : 【{playerID}】, groupID：【{groupID}】 areaID:{areaID}");
			return false;
		}
		bool distinguishCamp = scoreBasedSpawnConfig.DistinguishCamp;
		float defaultScore = scoreBasedSpawnConfig.DefaultScore;
		float spawnPointRaidus = scoreBasedSpawnConfig.SpawnPointRaidus;
		float maxSafeDistance = scoreBasedSpawnConfig.MaxSafeDistance;
		float nearbyTeammateBonus = scoreBasedSpawnConfig.NearbyTeammateBonus;
		float lastUsedSpawnPointPenalty = scoreBasedSpawnConfig.LastUsedSpawnPointPenalty;
		float nearbyDeathPointPenalty = scoreBasedSpawnConfig.NearbyDeathPointPenalty;
		float enemyDistanceMaxBonus = scoreBasedSpawnConfig.EnemyDistanceMaxBonus;
		List<int> list = CollectionPool<List<int>, int>.Get();
		TeamUtils.GetAllAliveRolePlayers(world, groupID, out List<Entity> teammates, out List<Entity> enemies);
		for (int i = 0; i < count; i++)
		{
			if (LockSpawnPointDic.ContainsKey(i))
			{
				num4++;
				continue;
			}
			SingalPlayerConfig singalPlayerConfig = playerSpawnPoints[i];
			if (distinguishCamp && (singalPlayerConfig.GroupId != groupID || (singalPlayerConfig.AreaId != areaID && singalPlayerConfig.DynamicIndex != GetDynamicIndex(groupID))))
			{
				continue;
			}
			num3++;
			float3 float5 = singalPlayerConfig.PlayerSpawnPoint.ToFloat3();
			int num5 = 0;
			float num6 = 0f;
			for (int j = 0; j < teammates.Count; j++)
			{
				if (MathExtendUtils.IsPointInCircle(teammates[j].GetComponent<TransformPositionComponent, Game>().LogicPosition, float5, spawnPointRaidus))
				{
					num5++;
				}
			}
			for (int k = 0; k < enemies.Count; k++)
			{
				float num7 = math.length(enemies[k].GetComponent<TransformPositionComponent, Game>().LogicPosition - float5);
				if (k == 0 || num7 < num6)
				{
					num6 = num7;
				}
			}
			float num8 = defaultScore;
			num8 += math.min(enemyDistanceMaxBonus * (num6 / maxSafeDistance), enemyDistanceMaxBonus);
			num8 += (float)num5 * nearbyTeammateBonus;
			bool flag = false;
			if (value.LastUsedSpawnPointIndex.HasValue)
			{
				flag = value.LastUsedSpawnPointIndex.Value == singalPlayerConfig.Index;
			}
			if (flag)
			{
				num8 -= lastUsedSpawnPointPenalty;
			}
			float3 point = float3.zero;
			if (value.LastDeathPosition.HasValue)
			{
				point = value.LastDeathPosition.Value;
			}
			if (MathExtendUtils.IsPointInCircle(point, float5, spawnPointRaidus))
			{
				num8 -= nearbyDeathPointPenalty;
			}
			if (i == 0 || num8 > num2)
			{
				num = i;
				num2 = num8;
				if (list.Count != 0)
				{
					list.Clear();
				}
				list.Add(i);
			}
			else if (Mathf.Approximately(num8, num2))
			{
				list.Add(i);
			}
		}
		if (list.Count > 1)
		{
			int index = _random.NextInt(0, list.Count - 1);
			num = list[index];
		}
		CollectionPool<List<Entity>, Entity>.Release(teammates);
		CollectionPool<List<Entity>, Entity>.Release(enemies);
		CollectionPool<List<int>, int>.Release(list);
		if (num < 0)
		{
			Log.Error($"[RespawnPoint] TryGetScoreBasedPointIndex not find playerID : 【{playerID}】, groupID：【{groupID}】 areaID:{areaID}");
			return false;
		}
		pointIndex = num;
		LockSpawnPointDic.Add(num, playerID);
		return true;
	}

	private int AssignSpawnPointIndex(uint playerID, uint groupID, int spawnIndex, int areaID)
	{
		int num = 0;
		if (playerSpawnPoints.Count == 0)
		{
			Log.Error($"[SpawnPoint] RandomSpawnPoint().m_SpawnPointList.Count zero, camp:{groupID} areaID:{areaID}");
			return -1;
		}
		num = TraverseListFromRandomIndex(spawnIndex, groupID, areaID);
		if (num != -1)
		{
			LockSpawnPointDic.Add(num, playerID);
		}
		return num;
	}

	private int AssignRandomSpawnPointIndex(uint playerID, uint groupID, int areaID)
	{
		int num = 0;
		if (playerSpawnPoints.Count == 0)
		{
			Log.Error($"[SpawnPoint] RandomSpawnPoint().m_SpawnPointList.Count zero, camp:{groupID} areaID:{areaID}");
			return -1;
		}
		int startIndex = _random.NextInt(0, playerSpawnPoints.Count - 1);
		num = TraverseListFromRandomIndex(startIndex, groupID, areaID);
		if (num != -1)
		{
			LockSpawnPointDic.Add(num, playerID);
		}
		return num;
	}

	private bool IsPointLocked(int index, uint groupID, int areaID)
	{
		if (LockSpawnPointDic.ContainsKey(index))
		{
			return true;
		}
		if (areaID >= 0 && playerSpawnPoints[index].AreaId != areaID)
		{
			return true;
		}
		if (areaID < 0 && groupID != 0 && groupID != playerSpawnPoints[index].GroupId)
		{
			return true;
		}
		return false;
	}

	private int TraverseListFromRandomIndex(int startIndex, uint groupID, int areaID)
	{
		int count = playerSpawnPoints.Count;
		for (int i = 0; i < count; i++)
		{
			int num = (startIndex + i) % count;
			if (!IsPointLocked(num, groupID, areaID))
			{
				return num;
			}
		}
		return -1;
	}

	public int GetLockSpawnPointCount()
	{
		return LockSpawnPointDic.Count;
	}

	private void Clear()
	{
		LockSpawnPointDic.Clear();
		playerSpawnPoints.Clear();
		TeamOpenedPoints.Clear();
	}
}
