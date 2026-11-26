using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Gameplay.Modules.Integrate.FriendManager;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class MultiTeamHubStore : BaseStore
{
	public bool bFake;

	private double nestCoopLastRefreshServerTime;

	private double nestCoopLastManuallyRefreshServerTime;

	private List<TempNestCoopTeamInfo> nestCoopCacheTeamInfos = new List<TempNestCoopTeamInfo>();

	private List<TempNestCoopTeamInfo> nestCoopJoinableCacheTeamInfos = new List<TempNestCoopTeamInfo>();

	private Dictionary<int, int> nestCoopLevelId2BossId = new Dictionary<int, int>();

	private Dictionary<int, int> nestCoopBossId2TeamNums = new Dictionary<int, int>();

	private Dictionary<string, List<List<int>>> nestCoop_CacheCondition = new Dictionary<string, List<List<int>>>();

	private bool nestCoopFilter_OnlyJoinable = true;

	private HashSet<int> nestCoopFilter_TempDiffIds = new HashSet<int>();

	private HashSet<int> nestCoopFilter_TempBossIds = new HashSet<int>();

	private HashSet<int> nestCoopFilter_ActualDiffIds = new HashSet<int>();

	private HashSet<int> nestCoopFilter_ActualBossIds = new HashSet<int>();

	private bool nestCoopFilterMappingInited;

	private Dictionary<int, List<KeyValuePair<int, int>>> nestCoopFilter_BossId2LevelDiffInfo = new Dictionary<int, List<KeyValuePair<int, int>>>();

	private Dictionary<int, List<uint>> nestCoop_CacheDiffToLevels = new Dictionary<int, List<uint>>();

	public static void ShuffleList<T>(List<T> list)
	{
		if (list != null && list.Count > 1)
		{
			System.Random random = new System.Random();
			for (int num = list.Count - 1; num > 0; num--)
			{
				int num2 = random.Next(num + 1);
				int index = num;
				int index2 = num2;
				T val = list.get_Item(num2);
				T val2 = list.get_Item(num);
				T val3;
				list.set_Item(index, val3 = val);
				list.set_Item(index2, val3 = val2);
			}
		}
	}

	private void Temp_GetFriendInfos(out List<uint> friendIdList, out List<uint> blackAndBeBlackIdList)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		HashSet<uint> hashSet2 = new HashSet<uint>();
		FriendStore store = StoreManager.GetStore<FriendStore>();
		foreach (FriendId value in store.GetFriendInfoDict().Values)
		{
			hashSet.Add(value.id);
			if (value.tarShield)
			{
				hashSet2.Add(value.id);
			}
			if (value.isShield)
			{
				hashSet2.Add(value.id);
			}
		}
		foreach (OtherId value2 in store.GetBlackInfoDict().Values)
		{
			hashSet2.Add(value2.id);
		}
		friendIdList = hashSet.ToList();
		blackAndBeBlackIdList = hashSet2.ToList();
	}

	public void ReqRefresh(uint sceneType, List<uint> filterList, List<uint> friendIdList, List<uint> blockIdList)
	{
		if (bFake)
		{
			NestCoop_UpdateTeamInfos();
			VarList varList = VarList.Get();
			varList.AddInt((int)sceneType);
			EventAdapter<EMultiTeamHubStoreEvent>.instance.Dispatch(EMultiTeamHubStoreEvent.TeamInfoUpdate, varList);
		}
	}

	public void UpdateTeamInfos(S2CPlatformTeamList rsp)
	{
		WorldMapSceneType sceneType = (WorldMapSceneType)rsp.sceneType;
		if (sceneType == WorldMapSceneType.WmstNestCoop)
		{
			NestCoop_UpdateTeamInfos(rsp.teams);
		}
		VarList varList = VarList.Get();
		varList.AddInt((int)sceneType);
		EventAdapter<EMultiTeamHubStoreEvent>.instance.Dispatch(EMultiTeamHubStoreEvent.TeamInfoUpdate, varList);
	}

	public void ReqTeamCount(uint sceneType)
	{
	}

	public void UpdateTeamCountInfo(S2CPlatformTeamCountSync rsp)
	{
		WorldMapSceneType sceneType = (WorldMapSceneType)rsp.sceneType;
		if (sceneType == WorldMapSceneType.WmstNestCoop)
		{
			NestCoop_UpdateTeamNums(rsp.teams);
		}
		VarList varList = VarList.Get();
		varList.AddInt((int)sceneType);
		EventAdapter<EMultiTeamHubStoreEvent>.instance.Dispatch(EMultiTeamHubStoreEvent.TeamNumsUpdate, varList);
	}

	public void RecJoinTeamFailed(S2CPlatformApplyHubNtf rsp)
	{
		WorldMapSceneType sceneType = (WorldMapSceneType)rsp.sceneType;
		if (sceneType == WorldMapSceneType.WmstNestCoop)
		{
			NestCoop_OnJoinTeamFailed((uint)rsp.failTeamId);
		}
		VarList varList = VarList.Get();
		varList.AddInt((int)sceneType);
		varList.AddInt((int)rsp.failTeamId);
		EventAdapter<EMultiTeamHubStoreEvent>.instance.Dispatch(EMultiTeamHubStoreEvent.JoinTeamFailed, varList);
	}

	public void NestCoop_UpdateManuallyRefreshTime()
	{
		double nowServer = TimeUtility.NowServer;
		nestCoopLastManuallyRefreshServerTime = nowServer;
	}

	public void NestCoop_OnJoinTeamFailed(uint teamId)
	{
		int num = -1;
		for (int i = 0; i < nestCoopCacheTeamInfos.Count; i++)
		{
			if (nestCoopCacheTeamInfos.get_Item(i).teamId == teamId)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			nestCoopCacheTeamInfos.RemoveAt(num);
		}
		num = -1;
		for (int j = 0; j < nestCoopJoinableCacheTeamInfos.Count; j++)
		{
			if (nestCoopJoinableCacheTeamInfos.get_Item(j).teamId == teamId)
			{
				num = j;
				break;
			}
		}
		if (num >= 0)
		{
			nestCoopJoinableCacheTeamInfos.RemoveAt(num);
		}
		if (bFake)
		{
			WorldAdapter.ShowFlyMsg("测试：加入队伍失败");
			VarList varList = VarList.Get();
			varList.AddInt(22);
			varList.AddInt((int)teamId);
			EventAdapter<EMultiTeamHubStoreEvent>.instance.Dispatch(EMultiTeamHubStoreEvent.JoinTeamFailed, varList);
		}
	}

	public bool NestCoop_ReqRefresh(bool enableCacheInfoShuffle)
	{
		double nowServer = TimeUtility.NowServer;
		double num = TDGameTable.GetData("MULTITEAMHUB_NESTCOOP_SERVER_REFRESHCD").intVal;
		uint sceneType = 22u;
		if (nowServer - nestCoopLastRefreshServerTime > num)
		{
			nestCoopLastRefreshServerTime = nowServer;
			List<uint> filterList = NestCoop_GetFilterLevelList();
			Temp_GetFriendInfos(out var friendIdList, out var blackAndBeBlackIdList);
			ReqRefresh(sceneType, filterList, friendIdList, blackAndBeBlackIdList);
			return true;
		}
		if (enableCacheInfoShuffle)
		{
			return NestCoop_ShuffleCacheTeamInfo();
		}
		return false;
	}

	public void NestCoop_ReqTeamNumStatus()
	{
		uint sceneType = 22u;
		ReqTeamCount(sceneType);
	}

	public void NestCoop_UpdateTeamInfos(List<MatchTeamData> teamDataList = null)
	{
		nestCoopCacheTeamInfos.Clear();
		nestCoopJoinableCacheTeamInfos.Clear();
		List<uint> list = new List<uint>();
		if (teamDataList != null)
		{
			foreach (MatchTeamData teamData in teamDataList)
			{
				if (teamData.teamId == 0 || teamData.dungeonId == 0 || teamData.members == null || teamData.members.Count == 0)
				{
					MJLog.LogError("[跳过构建队伍信息]后端传来的队伍信息错误。队伍ID: {0} 副本ID:{1}", teamData.teamId, teamData.dungeonId, ELogModule.MultiTeamHub);
					continue;
				}
				TempNestCoopTeamInfo info = new TempNestCoopTeamInfo();
				info.teamId = (int)teamData.teamId;
				info.levelId = (int)teamData.dungeonId;
				info.leaderPlayerId = (int)teamData.captain;
				info.playerIdList = new List<int>();
				foreach (MatchTeamMemberData member in teamData.members)
				{
					info.playerIdList.Add((int)member.pid);
					list.Add(member.pid);
				}
				info.playerIdList.Sort((int x, int y) =>
				{
					if (x == y)
					{
						return 0;
					}
					if (x == info.leaderPlayerId)
					{
						return -1;
					}
					return (y == info.leaderPlayerId) ? 1 : x.CompareTo(y);
				});
				nestCoopCacheTeamInfos.Add(info);
				bool flag = NestCoop_IsFulfillTierCondition(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(info.levelId).starTier);
				bool flag2 = info.playerIdList.Count >= 3;
				if (flag && !flag2)
				{
					nestCoopJoinableCacheTeamInfos.Add(info);
				}
			}
		}
		if (bFake)
		{
			for (int num = 0; num < 25; num++)
			{
				TempNestCoopTeamInfo info2 = new TempNestCoopTeamInfo();
				int levelId = UnityEngine.Random.Range(1, 32);
				info2.teamId = num;
				info2.levelId = levelId;
				int num2 = UnityEngine.Random.Range(1, 4);
				info2.playerIdList = new List<int>();
				for (int num3 = 0; num3 < num2; num3++)
				{
					int num4 = num3 + 1;
					int num5 = UnityEngine.Random.Range(1, 11);
					if (num5 > 0)
					{
						num4 = 10022928;
						if (num5 > 1)
						{
							num4 = 10024376;
						}
						if (num5 > 2)
						{
							num4 = 10027800;
						}
						if (num5 > 3)
						{
							num4 = 10022860;
						}
						if (num5 > 4)
						{
							num4 = 10026248;
						}
						if (num5 > 5)
						{
							num4 = 10000120;
						}
						if (num5 > 6)
						{
							num4 = 10024440;
						}
						if (num5 > 7)
						{
							num4 = 10022040;
						}
						if (num5 > 8)
						{
							num4 = 10027681;
						}
						if (num2 == 10)
						{
							num4 = (int)LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId");
						}
					}
					info2.playerIdList.Add(num4);
					list.Add((uint)num4);
					info2.leaderPlayerId = num4;
				}
				info2.playerIdList.Sort((int x, int y) =>
				{
					if (x == y)
					{
						return 0;
					}
					if (x == info2.leaderPlayerId)
					{
						return -1;
					}
					return (y == info2.leaderPlayerId) ? 1 : 0;
				});
				nestCoopCacheTeamInfos.Add(info2);
				bool flag3 = NestCoop_IsFulfillTierCondition(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(info2.levelId).starTier);
				bool flag4 = info2.playerIdList.Count >= 3;
				if (flag3 && !flag4)
				{
					nestCoopJoinableCacheTeamInfos.Add(info2);
				}
			}
		}
		if (list.Count > 0)
		{
			AzurWorld.IntegrateMgr.FriendModule.ReqPlayersInfoByType(list, EReqPlayerBaseInfoSource.MultiTeamHubPlayerHead);
		}
	}

	public bool NestCoop_ShuffleCacheTeamInfo()
	{
		if (nestCoopCacheTeamInfos != null && nestCoopCacheTeamInfos.Count > 0)
		{
			ShuffleList(nestCoopCacheTeamInfos);
			nestCoopJoinableCacheTeamInfos.Clear();
			for (int i = 0; i < nestCoopCacheTeamInfos.Count; i++)
			{
				TempNestCoopTeamInfo tempNestCoopTeamInfo = nestCoopCacheTeamInfos.get_Item(i);
				bool flag = NestCoop_IsFulfillTierCondition(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(tempNestCoopTeamInfo.levelId).starTier);
				bool flag2 = tempNestCoopTeamInfo.playerIdList.Count >= 3;
				if (flag && !flag2)
				{
					nestCoopJoinableCacheTeamInfos.Add(tempNestCoopTeamInfo);
				}
			}
			EventAdapter<EMultiTeamHubStoreEvent>.instance.Dispatch(EMultiTeamHubStoreEvent.TeamInfoUpdate);
			return true;
		}
		return false;
	}

	public void NestCoop_UpdateTeamNums(List<PlatformTeamCount> teamCountList = null)
	{
		nestCoopBossId2TeamNums.Clear();
		if (teamCountList != null)
		{
			foreach (PlatformTeamCount teamCount in teamCountList)
			{
				int dungeonId = (int)teamCount.dungeonId;
				int teamNum = (int)teamCount.teamNum;
				int key = NestCoop_GetBossIdByLevelId(dungeonId);
				if (nestCoopBossId2TeamNums.TryGetValue(key, out var value))
				{
					nestCoopBossId2TeamNums.set_Item(key, value + teamNum);
				}
				else
				{
					nestCoopBossId2TeamNums.set_Item(key, teamNum);
				}
			}
		}
		if (!bFake)
		{
			return;
		}
		for (int i = 0; i < 32; i++)
		{
			int nestCoopLevelId = i + 1;
			int num = UnityEngine.Random.Range(0, 8);
			int key2 = NestCoop_GetBossIdByLevelId(nestCoopLevelId);
			if (nestCoopBossId2TeamNums.TryGetValue(key2, out var value2))
			{
				nestCoopBossId2TeamNums.set_Item(key2, value2 + num);
			}
			else
			{
				nestCoopBossId2TeamNums.set_Item(key2, num);
			}
		}
	}

	public void NestCoop_SetOnlyJoinableFilter(bool value)
	{
		nestCoopFilter_OnlyJoinable = value;
	}

	public void NestCoop_InitMappingInfo()
	{
		if (nestCoopFilterMappingInited)
		{
			return;
		}
		foreach (KeyValuePair<int, TDNestcoopLevel> item2 in TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance())
		{
			TDNestcoopLevel value = item2.Value;
			nestCoopFilter_BossId2LevelDiffInfo.TryGetValue(value.enemyID, out var value2);
			if (value2 == null)
			{
				value2 = new List<KeyValuePair<int, int>>();
				nestCoopFilter_BossId2LevelDiffInfo.set_Item(value.enemyID, value2);
			}
			KeyValuePair<int, int> item = new KeyValuePair<int, int>(value.id, value.difficulty);
			value2.Add(item);
			int difficulty = value.difficulty;
			nestCoop_CacheDiffToLevels.TryGetValue(difficulty, out var value3);
			if (value3 == null)
			{
				value3 = new List<uint>();
				nestCoop_CacheDiffToLevels.set_Item(difficulty, value3);
			}
			value3.Add((uint)value.id);
		}
		nestCoopFilterMappingInited = true;
	}

	public void NestCoop_ApplyTempFilterToActual()
	{
		nestCoopFilter_ActualDiffIds.Clear();
		nestCoopFilter_ActualBossIds.Clear();
		foreach (int nestCoopFilter_TempDiffId in nestCoopFilter_TempDiffIds)
		{
			nestCoopFilter_ActualDiffIds.Add(nestCoopFilter_TempDiffId);
		}
		foreach (int nestCoopFilter_TempBossId in nestCoopFilter_TempBossIds)
		{
			nestCoopFilter_ActualBossIds.Add(nestCoopFilter_TempBossId);
		}
		EventAdapter<EMultiTeamHubStoreEvent>.instance.Dispatch(EMultiTeamHubStoreEvent.NestCoop_FilterConditionUpdate);
	}

	public void NestCoop_CopyActualFilterToTemp()
	{
		nestCoopFilter_TempDiffIds.Clear();
		nestCoopFilter_TempBossIds.Clear();
		foreach (int nestCoopFilter_ActualDiffId in nestCoopFilter_ActualDiffIds)
		{
			nestCoopFilter_TempDiffIds.Add(nestCoopFilter_ActualDiffId);
		}
		foreach (int nestCoopFilter_ActualBossId in nestCoopFilter_ActualBossIds)
		{
			nestCoopFilter_TempBossIds.Add(nestCoopFilter_ActualBossId);
		}
	}

	public void NestCoop_TempFilterAddDiffId(int diffid)
	{
		nestCoopFilter_TempDiffIds.Add(diffid);
	}

	public void NestCoop_TempFilterRemoveDiffId(int diffid)
	{
		nestCoopFilter_TempDiffIds.Remove(diffid);
	}

	public void NestCoop_TempFilterAddBossId(int bossid)
	{
		nestCoopFilter_TempBossIds.Add(bossid);
	}

	public void NestCoop_TempFilterRemoveBossId(int bossid)
	{
		nestCoopFilter_TempBossIds.Remove(bossid);
	}

	public void ResetFilters()
	{
		nestCoopFilter_OnlyJoinable = true;
		nestCoopFilter_ActualDiffIds.Clear();
		nestCoopFilter_ActualBossIds.Clear();
		nestCoopFilter_TempDiffIds.Clear();
		nestCoopFilter_TempBossIds.Clear();
	}

	public void ResetTempFilters()
	{
		nestCoopFilter_TempDiffIds.Clear();
		nestCoopFilter_TempBossIds.Clear();
	}

	public double NestCoop_GetLastManuallyRefreshServerTime()
	{
		return nestCoopLastManuallyRefreshServerTime;
	}

	public double NestCoop_GetLastRefreshServerTime()
	{
		return nestCoopLastRefreshServerTime;
	}

	public int NestCoop_GetBossIdByLevelId(int nestCoopLevelId)
	{
		if (!nestCoopLevelId2BossId.TryGetValue(nestCoopLevelId, out var value))
		{
			TDNestcoopLevel data = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(nestCoopLevelId);
			if (data != null)
			{
				value = data.enemyID;
				nestCoopLevelId2BossId.set_Item(nestCoopLevelId, value);
			}
			else
			{
				MJLog.LogError("NestCoopLevel没有配置 ID: {0}", nestCoopLevelId);
			}
		}
		return value;
	}

	public int NestCoop_GetTeamNumsByBossId(int bossId)
	{
		if (nestCoopBossId2TeamNums.TryGetValue(bossId, out var value))
		{
			return value;
		}
		return 0;
	}

	public bool NestCoop_CheckHasFilterCondition()
	{
		if (nestCoopFilter_ActualBossIds.Count <= 0)
		{
			return nestCoopFilter_ActualDiffIds.Count > 0;
		}
		return true;
	}

	public List<uint> NestCoop_GetFilterLevelList()
	{
		List<uint> list = new List<uint>();
		if (nestCoopFilter_ActualBossIds.Count != 0 || nestCoopFilter_ActualDiffIds.Count != 0)
		{
			if (nestCoopFilter_ActualBossIds.Count == 0)
			{
				NestCoop_InitMappingInfo();
				foreach (int nestCoopFilter_ActualDiffId in nestCoopFilter_ActualDiffIds)
				{
					if (nestCoop_CacheDiffToLevels.TryGetValue(nestCoopFilter_ActualDiffId, out var value))
					{
						list.AddRange(value);
					}
				}
			}
			else
			{
				bool flag = nestCoopFilter_ActualDiffIds.Count == 0;
				foreach (int nestCoopFilter_ActualBossId in nestCoopFilter_ActualBossIds)
				{
					List<KeyValuePair<int, int>> list2 = NestCoop_GetLevelDiffInfoListByBossId(nestCoopFilter_ActualBossId);
					if (list2 == null)
					{
						continue;
					}
					foreach (KeyValuePair<int, int> item in list2)
					{
						int key = item.Key;
						int value2 = item.Value;
						if (flag || nestCoopFilter_ActualDiffIds.Contains(value2))
						{
							list.Add((uint)key);
						}
					}
				}
			}
		}
		return list;
	}

	public List<TempNestCoopTeamInfo> NestCoop_GetShowTeamInfo(bool isOnlyJoinable)
	{
		List<TempNestCoopTeamInfo> list = new List<TempNestCoopTeamInfo>();
		List<TempNestCoopTeamInfo> list2 = null;
		list2 = ((!isOnlyJoinable) ? nestCoopCacheTeamInfos : nestCoopJoinableCacheTeamInfos);
		int intVal = TDGameTable.GetData("MULTITEAMHUB_NESTCOOP_CLIENT_SHOWNUM").intVal;
		bool flag = MultiTeamManager.IsInMultiTeam();
		int num = (flag ? AzurWorld.MultiTeamMgr.GetCurrentTeamId() : 0);
		for (int i = 0; i < list2.Count; i++)
		{
			if (list.Count >= intVal)
			{
				break;
			}
			if (!flag || list2.get_Item(i).teamId != num)
			{
				list.Add(list2.get_Item(i));
			}
		}
		return list;
	}

	public List<TempNestCoopTeamInfo> NestCoop_GetCurCacheTeamInfos()
	{
		return nestCoopCacheTeamInfos;
	}

	public List<TempNestCoopTeamInfo> NestCoop_GetCurCacheJoinableTeamInfos()
	{
		return nestCoopJoinableCacheTeamInfos;
	}

	public bool NestCoop_IsFulfillTierCondition(int tierNum)
	{
		bool result = true;
		if ((uint)(tierNum - 2) <= 1u)
		{
			string key = $"NESTCOOP_TIER{tierNum}_CONDITION";
			if (!nestCoop_CacheCondition.TryGetValue(key, out var value))
			{
				TDGame data = TDGameTable.GetData($"NESTCOOP_TIER{tierNum}_CONDITION");
				value = new List<List<int>>();
				if (data != null)
				{
					string value2 = data.value;
					if (value2 != null)
					{
						string[] array = value2.Split("|");
						foreach (string obj in array)
						{
							List<int> list = new List<int>();
							string[] array2 = obj.Split("#");
							foreach (string s in array2)
							{
								list.Add(int.Parse(s));
							}
							value.Add(list);
						}
					}
				}
				nestCoop_CacheCondition.set_Item(key, value);
			}
			for (int k = 0; k < value.Count; k++)
			{
				LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
				for (int l = 0; l < value.get_Item(k).Count; l++)
				{
					luaTable[l + 1] = value.get_Item(k).get_Item(l);
				}
				if (!LuaShitManager.ConditionManager.DoFunc<LuaTable, bool>("singleIsComplete", luaTable))
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	public List<KeyValuePair<int, int>> NestCoop_GetLevelDiffInfoListByBossId(int bossId)
	{
		NestCoop_InitMappingInfo();
		if (nestCoopFilter_BossId2LevelDiffInfo.TryGetValue(bossId, out var value))
		{
			return value;
		}
		return null;
	}

	public List<int> NestCoop_GetCurDiffTempFilterIds()
	{
		return nestCoopFilter_TempDiffIds.ToList();
	}

	public List<int> NestCoop_GetCurBossTempFilterIds()
	{
		return nestCoopFilter_TempBossIds.ToList();
	}

	public HashSet<int> NestCoop_GetSelectableBossIdsByDiffIds(List<int> diffIds)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (diffIds.Count == 0)
		{
			foreach (int item in TDGameTable.GetData("MULTITEAMHUB_FILTER_NESTCOOP").listVal)
			{
				foreach (int item2 in TDBaseTable<TDNestcoopDifficultShowTable, TDNestcoopDifficultShow, int>.GetData(item).bossfilter)
				{
					hashSet.Add(item2);
				}
			}
		}
		else
		{
			foreach (int diffId in diffIds)
			{
				foreach (int item3 in TDBaseTable<TDNestcoopDifficultShowTable, TDNestcoopDifficultShow, int>.GetData(diffId).bossfilter)
				{
					hashSet.Add(item3);
				}
			}
		}
		return hashSet;
	}

	public bool NestCoop_GetOnlyJoinable()
	{
		return nestCoopFilter_OnlyJoinable;
	}

	public bool NestCoop_GetIsBossTempFilterSelected(int bossId)
	{
		return nestCoopFilter_TempBossIds.Contains(bossId);
	}

	public bool NestCoop_GetIsDiffTempFilterSelected(int diffId)
	{
		return nestCoopFilter_TempDiffIds.Contains(diffId);
	}

	public static bool CheckAbleToOpenHubPage()
	{
		if (AzurWorld.HomeMgr.isInHome)
		{
			return false;
		}
		if (AzurWorld.HomeDormMgr.IsInDorm)
		{
			return false;
		}
		PlayableUnitManager playableUnitMgr = AzurWorld.PlayableUnitMgr;
		if (playableUnitMgr != null && playableUnitMgr.IsAnyPlayableRunning())
		{
			return false;
		}
		List<int> cond = new List<int> { 70001 };
		int condId = AzurWorld.ConditionMgr.CreateCond(cond, null);
		if (!AzurWorld.ConditionMgr.CheckCond(condId))
		{
			return false;
		}
		return true;
	}

	public override void Initialize()
	{
	}

	public override void Clear()
	{
		ClearNestCoop();
	}

	private void ClearNestCoop()
	{
		nestCoopLastManuallyRefreshServerTime = 0.0;
		nestCoopCacheTeamInfos.Clear();
		nestCoopJoinableCacheTeamInfos.Clear();
		nestCoopLastRefreshServerTime = 0.0;
		nestCoopFilter_OnlyJoinable = true;
		nestCoopFilter_ActualDiffIds.Clear();
		nestCoopFilter_ActualBossIds.Clear();
	}
}
