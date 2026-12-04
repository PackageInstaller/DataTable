#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Google.Protobuf;
using Main.Client;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace Model;

public class ModelBattleSettle : ModelBase
{
	private BattleSettleSceneComponent sceneComp;

	private eBattleSettleSource source;

	private bool recvData;

	public readonly List<PLAYER_STATISTIC_TYPE> ShowStatisticTypes = new List<PLAYER_STATISTIC_TYPE>
	{
		PLAYER_STATISTIC_TYPE.Kill,
		PLAYER_STATISTIC_TYPE.Assist,
		PLAYER_STATISTIC_TYPE.Attack
	};

	public readonly List<USER_STATISTIC_TYPE> ShowStatisticTypes_User = new List<USER_STATISTIC_TYPE> { USER_STATISTIC_TYPE.GoldNum };

	public readonly List<PLAYER_STATISTIC_TYPE> AdvancedStatisticTypes = new List<PLAYER_STATISTIC_TYPE>
	{
		PLAYER_STATISTIC_TYPE.Attack,
		PLAYER_STATISTIC_TYPE.BearDamage,
		PLAYER_STATISTIC_TYPE.HealingGiven
	};

	public readonly HashSet<PLAYER_STATISTIC_TYPE> TotalStatisticTypes = new HashSet<PLAYER_STATISTIC_TYPE>
	{
		PLAYER_STATISTIC_TYPE.Kill,
		PLAYER_STATISTIC_TYPE.Dead,
		PLAYER_STATISTIC_TYPE.Assist,
		PLAYER_STATISTIC_TYPE.Attack,
		PLAYER_STATISTIC_TYPE.BearDamage,
		PLAYER_STATISTIC_TYPE.Rescue,
		PLAYER_STATISTIC_TYPE.HealingGiven,
		PLAYER_STATISTIC_TYPE.HitRate,
		PLAYER_STATISTIC_TYPE.TotalLifeSpan
	};

	private BattleSettleData cur_battleData;

	private EGameMode cur_gameMode = EGameMode.GM_None;

	private uint cur_mvpUserId;

	private Queue<ulong> LikeUserQue = new Queue<ulong>();

	public static Color32 Color_Teamate => new Color32(0, 0, 0, 219);

	public static Color32 Color_Self => new Color32(31, 197, 172, 219);

	public static Color32 Color_Enemy => new Color32(0, 0, 0, 219);

	public eBattleSettleSource Source
	{
		get
		{
			return source;
		}
		set
		{
			source = value;
		}
	}

	public bool RecvData
	{
		get
		{
			return recvData;
		}
		private set
		{
			recvData = value;
		}
	}

	public BattleSettleData CurBattleData => cur_battleData;

	public EGameMode CurGameMode => cur_gameMode;

	public uint CurMvpUserId => cur_mvpUserId;

	protected override void Ctor()
	{
		base.Ctor();
		BindServerMessage(typeof(SC_RoomSettlement), OnRecBattleSettlement);
		BindServerMessage(typeof(SC_SpectatorsRoomSettlement), OnRecOBBattleSettlement);
		BindServerMessage(typeof(SC_SettlementLike), OnRecSettlementLike);
	}

	protected override void Dtor()
	{
		base.Dtor();
		UnbindServerMessage(typeof(SC_RoomSettlement), OnRecBattleSettlement);
		UnbindServerMessage(typeof(SC_SpectatorsRoomSettlement), OnRecOBBattleSettlement);
		UnbindServerMessage(typeof(SC_SettlementLike), OnRecSettlementLike);
		RecvData = false;
		cur_battleData = default;
	}

	protected override void OnReset()
	{
		LikeUserQue.Clear();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 2)
		{
			RecvData = false;
			cur_battleData = default;
		}
	}

	private void ParseRoomSettlement(uint userId, ulong settlementGuid, RoomSettlement roomSettlement)
	{
		cur_battleData = default;
		cur_battleData.guid = settlementGuid;
		if (userId == 0)
		{
			userId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
			cur_battleData.isLocalSettleData = true;
		}
		else
		{
			uint roleId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
			cur_battleData.isLocalSettleData = userId == roleId;
		}
		cur_mvpUserId = 0u;
		cur_battleData.battleId = roomSettlement.BattleId;
		cur_battleData.modeLobbyId = roomSettlement.LobbyModeId;
		cur_battleData.mapId = roomSettlement.MapId;
		cur_battleData.battleType = roomSettlement.BattleType;
		cur_battleData.battleResult = (eBattleResult)roomSettlement.Result;
		cur_battleData.settleTime = roomSettlement.SettleTime;
		cur_battleData.roomType = roomSettlement.RoomType;
		int modeIdByIdMS = LevelUtils.GetModeIdByIdMS(cur_battleData.mapId);
		if (Enum.IsDefined(typeof(EGameMode), modeIdByIdMS))
		{
			cur_gameMode = (EGameMode)modeIdByIdMS;
		}
		else
		{
			cur_gameMode = EGameMode.GM_None;
		}
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(cur_battleData.modeLobbyId);
		if (gameModeLobby != null)
		{
			cur_battleData.comBatType = (E_Battle_Room_Type)gameModeLobby.CombatType;
			if (gameModeLobby.Team.Count > 0)
			{
				cur_battleData.showPlayerNum = gameModeLobby.Team.get_Item(0);
			}
		}
		if (cur_battleData.comBatType == E_Battle_Room_Type.PvP)
		{
			CSnapLogInstance.Publish($"[ModelBattleSettle] pvp统计 mapId:{roomSettlement.MapId} 引导中：{CSnap.Core.MonoSingleton<GuideManager>.Instance.Guiding}");
			if (roomSettlement.MapId != 50034001 && !CSnap.Core.MonoSingleton<GuideManager>.Instance.Guiding)
			{
				CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.DAMicaEvent_PVP_Num();
			}
		}
		Dictionary<int, BattleTeamData> dictionary = new Dictionary<int, BattleTeamData>();
		if (roomSettlement.CampStatistic != null && roomSettlement.CampStatistic.Count > 0)
		{
			foreach (KeyValuePair<int, CampStatistic> item2 in roomSettlement.CampStatistic)
			{
				BattleTeamData battleTeamData = new BattleTeamData();
				battleTeamData.teamStatistic = new Dictionary<int, long>(item2.Value.Statistic);
				battleTeamData.totalUserStatistic = new Dictionary<int, long>();
				dictionary.Add(item2.Key, battleTeamData);
			}
		}
		cur_battleData.teamDatas = dictionary;
		List<BattleUserData> list = new List<BattleUserData>();
		if (roomSettlement.SettleShowUsers != null)
		{
			foreach (UserSettleShowInfo settleShowUser in roomSettlement.SettleShowUsers)
			{
				BattleUserData battleUserData = GenUserData(settleShowUser, userId);
				list.Add(battleUserData);
				battleUserData.userStatistic.TryGetValue(1, out var _);
				battleUserData.userStatistic.TryGetValue(27, out var _);
				if (battleUserData.isOwner && settleShowUser.UserSettlement != null)
				{
					if (battleUserData.userStatistic.TryGetValue(1, out var value3))
					{
						cur_battleData.gameTotalTime = value3;
					}
					cur_battleData.ownerCamp = battleUserData.camp;
					cur_battleData.addExp = settleShowUser.UserSettlement.Exp;
					if (settleShowUser.UserSettlement.Reward != null)
					{
						cur_battleData.rewardList = CollectionPool<List<RewardData>, RewardData>.Get();
						int num = 0;
						foreach (KeyValuePair<int, int> item3 in settleShowUser.UserSettlement.Reward)
						{
							if (item3.Value > 0)
							{
								cur_battleData.rewardList.Add(new RewardData((uint)item3.Key, item3.Value));
								if (item3.Key == 1)
								{
									num = item3.Value;
								}
							}
						}
						cur_battleData.rewardList.Sort(SortByQuality);
						cur_battleData.exRewardList = CollectionPool<List<RewardData>, RewardData>.Get();
						foreach (UserBuff item4 in ModelFacade4All.GetModel<ModelPlayer>().GetUseUserBuffBySource(ERewardSource.IRS_BattleSettle, roomSettlement.BattleId))
						{
							if (item4.buffType != 1 || num <= 0)
							{
								continue;
							}
							cfg.common.UserBuff userBuff = PbConfigManager.GetTables().TbUserBuff.Get(item4.id);
							if (userBuff != null)
							{
								int num2 = num;
								num2 = (int)math.ceil((float)(num2 * userBuff.Rate) / 10000f);
								if (num2 > 0)
								{
									RewardData item = new RewardData(1u, num2);
									item.itemTag = 1;
									cur_battleData.exRewardList.Add(item);
								}
							}
						}
					}
					if (settleShowUser.UserSettlement.StageStatistic != null && settleShowUser.UserSettlement.StageStatistic.Count > 0)
					{
						cur_battleData.stageInfoList = CollectionPool<List<BattleStageData>, BattleStageData>.Get();
						for (int i = 0; i < settleShowUser.UserSettlement.StageStatistic.Count; i++)
						{
							UserStageStatistic userStageStatistic = settleShowUser.UserSettlement.StageStatistic.get_Item(i);
							cur_battleData.stageInfoList.Add(new BattleStageData
							{
								stageId = userStageStatistic.Stage,
								isPass = userStageStatistic.Pass,
								passTime = userStageStatistic.TimeConsume
							});
						}
						cur_battleData.stageInfoList.Sort(SortById);
					}
				}
				Dictionary<int, long> totalUserStatistic = cur_battleData.teamDatas.get_Item(battleUserData.camp).totalUserStatistic;
				for (int j = 0; j < AdvancedStatisticTypes.Count; j++)
				{
					int key = (int)AdvancedStatisticTypes.get_Item(j);
					AddKeyValuePair(totalUserStatistic, key, GetDicValue(battleUserData.battleStatistic, key));
				}
			}
		}
		if (cur_battleData.ownerCamp == 0)
		{
			if (cur_battleData.battleResult == eBattleResult.Victory)
			{
				cur_battleData.ownerCamp = roomSettlement.WinnerCamp;
			}
			else if (roomSettlement.WinnerCamp == 1)
			{
				cur_battleData.ownerCamp = 2;
			}
			else
			{
				cur_battleData.ownerCamp = 1;
			}
		}
		uint num3 = 0u;
		int num4 = 0;
		cur_battleData.userDatas = new List<BattleUserData>();
		foreach (BattleUserData item5 in list)
		{
			if (item5.camp == cur_battleData.ownerCamp)
			{
				cur_battleData.userDatas.Add(item5);
				if (!item5.isMvp || cur_battleData.battleResult == eBattleResult.Defeat)
				{
					continue;
				}
				switch (cur_battleData.battleResult)
				{
				case eBattleResult.Victory:
					num3 = item5.userData.UserId;
					break;
				case eBattleResult.Draw:
					if (item5.score > num4)
					{
						num3 = item5.userData.UserId;
						num4 = item5.score;
					}
					break;
				}
				continue;
			}
			if (cur_battleData.userDatas_enemy == null)
			{
				cur_battleData.userDatas_enemy = new List<BattleUserData>();
			}
			cur_battleData.userDatas_enemy.Add(item5);
			if (!item5.isMvp || cur_battleData.battleResult == eBattleResult.Victory)
			{
				continue;
			}
			switch (cur_battleData.battleResult)
			{
			case eBattleResult.Defeat:
				num3 = item5.userData.UserId;
				break;
			case eBattleResult.Draw:
				if (item5.score > num4)
				{
					num3 = item5.userData.UserId;
					num4 = item5.score;
				}
				break;
			}
		}
		cur_mvpUserId = num3;
	}

	private int SortByQuality(RewardData x, RewardData y)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get((int)x.id);
		ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get((int)y.id);
		if (itemsBase.Quality != itemsBase2.Quality)
		{
			return itemsBase2.Quality - itemsBase.Quality;
		}
		return (int)(x.id - y.id);
	}

	private int SortById(BattleStageData x, BattleStageData y)
	{
		return x.stageId - y.stageId;
	}

	private BattleUserData GenUserData(UserSettleShowInfo netData, ulong playerId)
	{
		BattleUserData battleUserData = new BattleUserData();
		battleUserData.userData = netData.UserBaseSimpleShow;
		battleUserData.camp = netData.Camp;
		battleUserData.isOwner = playerId == netData.UserBaseSimpleShow.UserId;
		battleUserData.isAi = netData.IsAi;
		battleUserData.isMvp = netData.UserSettlement.Mvp;
		battleUserData.score = netData.UserSettlement.GradeScore;
		battleUserData.grade = netData.UserSettlement.Grade;
		int count = netData.Troop.RolesShowInfo.Count;
		battleUserData.roles = new TroopMemberInfo[netData.Troop.RolesShowInfo.Count];
		for (int i = 0; i < count; i++)
		{
			TroopMemberInfo troopMemberInfo = new TroopMemberInfo(netData.Troop.RolesShowInfo.get_Item(i));
			battleUserData.roles[i] = troopMemberInfo;
		}
		if (netData.UserSettlement != null && netData.UserSettlement.Role != null && netData.UserSettlement.Role.Count > 0)
		{
			RoleSettlement roleSettlement = netData.UserSettlement.Role.get_Item(0);
			battleUserData.battleStatistic = CollectionPool<Dictionary<int, long>, KeyValuePair<int, long>>.Get();
			int key = 46;
			int key2 = 45;
			long num = 0L;
			long num2 = 0L;
			foreach (RoleSettlement item in netData.UserSettlement.Role)
			{
				if (item.Out)
				{
					roleSettlement = item;
				}
				num2 += GetDicValue(item.Statistic, key2);
				num += GetDicValue(item.Statistic, key);
				foreach (KeyValuePair<int, long> item2 in item.Statistic)
				{
					AddKeyValuePair(battleUserData.battleStatistic, item2.Key, item2.Value);
				}
			}
			if (num2 > 0)
			{
				float num3 = (float)num / (float)num2;
				battleUserData.battleStatistic.set_Item(7, (long)(num3 * 1000f));
			}
			else
			{
				battleUserData.battleStatistic.set_Item(7, 0L);
			}
			int key3 = ((cur_battleData.comBatType != E_Battle_Room_Type.PvP) ? 1 : 9);
			int key4 = 2;
			int key5 = 3;
			if (battleUserData.battleStatistic.ContainsKey(key3))
			{
				battleUserData.killNum = (int)battleUserData.battleStatistic.get_Item(key3);
				battleUserData.battleStatistic.set_Item(1, (long)battleUserData.killNum);
			}
			if (battleUserData.battleStatistic.ContainsKey(key4))
			{
				battleUserData.deaths = (int)battleUserData.battleStatistic.get_Item(key4);
			}
			if (battleUserData.battleStatistic.ContainsKey(key5))
			{
				battleUserData.assists = (int)battleUserData.battleStatistic.get_Item(key5);
			}
			battleUserData.userStatistic = CollectionPool<Dictionary<int, long>, KeyValuePair<int, long>>.Get();
			foreach (KeyValuePair<int, long> item3 in netData.UserSettlement.UserStatistic)
			{
				battleUserData.userStatistic.Add(item3.Key, item3.Value);
			}
			battleUserData.mainRoleId = roleSettlement.RoleId;
			if (roleSettlement.Bd != null)
			{
				int count2 = roleSettlement.Bd.Count;
				battleUserData.bdIds = new int[count2];
				for (int j = 0; j < count2; j++)
				{
					battleUserData.bdIds[j] = roleSettlement.Bd.get_Item(j);
				}
			}
		}
		battleUserData.likes = netData.LikeCount;
		return battleUserData;
	}

	private static void AddKeyValuePair(IDictionary<int, long> dic, int key, long value)
	{
		if (dic.ContainsKey(key))
		{
			dic.get_Item(key) += value;
		}
		else if (value > 0)
		{
			dic.set_Item(key, value);
		}
	}

	private static long GetDicValue(IDictionary<int, long> dic, int key)
	{
		if (dic.ContainsKey(key))
		{
			return dic.get_Item(key);
		}
		return 0L;
	}

	public bool OpenBattleSettleView()
	{
		RecvData = false;
		switch (Source)
		{
		case eBattleSettleSource.GameOver:
		{
			if (CurBattleData.modeLobbyId <= 0)
			{
				break;
			}
			GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(CurBattleData.modeLobbyId);
			if (gameModeLobby == null)
			{
				break;
			}
			if (gameModeLobby.ModeLabel.Contains(3))
			{
				bool flag = false;
				if (CurBattleData.userDatas != null)
				{
					BattleUserData battleUserData = null;
					foreach (BattleUserData userData in CurBattleData.userDatas)
					{
						if (userData.isOwner)
						{
							battleUserData = userData;
						}
					}
					battleUserData.userStatistic.TryGetValue(11, out var value);
					if (value == 0L)
					{
						CSnapLogInstance.Error($"[BattleSettle] ModeLobbyId:{CurBattleData.modeLobbyId}, 段位信息缺失！");
						CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleResultDisplayWindowController");
					}
					battleUserData.userStatistic.TryGetValue(10, out var value2);
					battleUserData.userStatistic.TryGetValue(19, out var value3);
					LadderTier ladderTier = PbConfigManager.GetTables().TbLadderTier.Get((int)value2);
					LadderTier ladderTier2 = PbConfigManager.GetTables().TbLadderTier.Get((int)value);
					if (ladderTier == null || ladderTier2 == null)
					{
						CSnapLogInstance.Error($"[BattleSettle] ModeLobbyId:{CurBattleData.modeLobbyId}, 段位信息缺失 {value2}-{value}！");
						CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleResultDisplayWindowController");
					}
					else if (ladderTier.GroupID != ladderTier2.GroupID && ladderTier.ScoreRange.get_Item(0) < ladderTier2.ScoreRange.get_Item(0))
					{
						flag = true;
						RankUpgradeData param = new RankUpgradeData
						{
							orgDanId = (int)value2,
							curDanId = (int)value,
							flag = ((value != value3) ? 1 : 0),
							JumpScreenId = "BattleResultRankWindowController"
						};
						CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("SeasonBattleResultUpgradeWindowController", param);
					}
				}
				if (!flag)
				{
					CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleResultRankWindowController");
				}
			}
			else
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleResultDisplayWindowController");
			}
			return true;
		}
		case eBattleSettleSource.History:
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleResultMainWindowController");
			return true;
		case eBattleSettleSource.OB:
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleResultDisplayWindowController");
			return true;
		}
		return false;
	}

	public void SetCameraScenePrefab(BattleSettleSceneComponent component)
	{
		sceneComp = component;
	}

	public BattleSettleSceneComponent GetCameraScenePrefab()
	{
		return sceneComp;
	}

	public string GetStatisticName(PLAYER_STATISTIC_TYPE type)
	{
		string value;
		switch (type)
		{
		case PLAYER_STATISTIC_TYPE.Kill:
			LocalizationManager.Instance.TryGetLanguage(32001uL, out value);
			break;
		case PLAYER_STATISTIC_TYPE.Dead:
			LocalizationManager.Instance.TryGetLanguage(32002uL, out value);
			break;
		case PLAYER_STATISTIC_TYPE.Assist:
			LocalizationManager.Instance.TryGetLanguage(32003uL, out value);
			break;
		case PLAYER_STATISTIC_TYPE.Attack:
			LocalizationManager.Instance.TryGetLanguage(32004uL, out value);
			break;
		case PLAYER_STATISTIC_TYPE.Rescue:
			LocalizationManager.Instance.TryGetLanguage(32005uL, out value);
			break;
		case PLAYER_STATISTIC_TYPE.BearDamage:
			LocalizationManager.Instance.TryGetLanguage(32006uL, out value);
			break;
		case PLAYER_STATISTIC_TYPE.HitRate:
			LocalizationManager.Instance.TryGetLanguage(32007uL, out value);
			break;
		case PLAYER_STATISTIC_TYPE.HealingGiven:
			LocalizationManager.Instance.TryGetLanguage(32008uL, out value);
			break;
		case PLAYER_STATISTIC_TYPE.TotalLifeSpan:
			LocalizationManager.Instance.TryGetLanguage(32009uL, out value);
			break;
		default:
			return "";
		}
		return value;
	}

	public ulong GetStatisticLanId(USER_STATISTIC_TYPE type)
	{
		return type switch
		{
			USER_STATISTIC_TYPE.GoldNum => 32010uL, 
			USER_STATISTIC_TYPE.TierBaseScore => 166744uL, 
			USER_STATISTIC_TYPE.TierPreformanceScore => 166745uL, 
			USER_STATISTIC_TYPE.TierOpponentStrengthScore => 166746uL, 
			USER_STATISTIC_TYPE.AFKPenalty => 166756uL, 
			_ => 0uL, 
		};
	}

	public Color32 GetColorByGrade(int gradeId)
	{
		return gradeId switch
		{
			2 => UIUtils.Color_7298cf, 
			3 => UIUtils.Color_c96ff6, 
			4 => UIUtils.Color_ffb700, 
			_ => UIUtils.Color_7db084, 
		};
	}

	public Color32 GetColorByCamp(bool isLocal, bool isTeamate)
	{
		if (isLocal)
		{
			return Color_Self;
		}
		if (isTeamate)
		{
			return Color_Teamate;
		}
		return Color_Enemy;
	}

	public void ShowPerformanceHisDetail(uint userId, ulong settlementGuid, RoomSettlement roomSet)
	{
		if (roomSet != null)
		{
			Source = eBattleSettleSource.History;
			ParseRoomSettlement(userId, settlementGuid, roomSet);
		}
	}

	public void GenTempData(int modeId, int res, int source)
	{
		int num = 0;
		string json;
		switch (modeId)
		{
		case 2001:
		case 2002:
		case 2003:
		case 2004:
			json = "{ \"settlementGuid\": \"21659502660405\", \"roomSettlement\": { \"mapId\": 60012002, \"battleType\": 2, \"settleShowUsers\": [ { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001001001, \"attr\": { \"14\": \"0\", \"3\": \"1465000\", \"9\": \"0\", \"4\": \"1465000\", \"50\": \"1000\", \"5\": \"375000\", \"13\": \"0\", \"51\": \"1000\", \"53\": \"50000\", \"6\": \"375000\" }, \"roleSkin\": { \"id\": 2001001001 }, \"weaponSkin\": { \"id\": 111000001, \"variantIdx\": -1 }, \"aiBehaviorId\": 10102, \"bdGroups\": [ 1 ] } ] }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001001001, \"statistic\": { \"55\": \"0\", \"38\": \"0\", \"63\": \"0\", \"50\": \"0\", \"40\": \"0\", \"14\": \"0\", \"17\": \"0\", \"2\": \"0\", \"54\": \"0\", \"25\": \"0\", \"16\": \"0\", \"11\": \"0\", \"42\": \"0\", \"6\": \"0\", \"7\": \"0\", \"67\": \"0\", \"20\": \"0\", \"52\": \"0\", \"27\": \"0\", \"24\": \"0\", \"46\": \"0\", \"47\": \"0\", \"69\": \"0\", \"23\": \"0\", \"32\": \"0\", \"26\": \"2\", \"43\": \"0\", \"29\": \"0\", \"72\": \"0\", \"5\": \"0\", \"65\": \"0\", \"3\": \"0\", \"35\": \"0\", \"60\": \"0\", \"10\": \"0\", \"19\": \"0\", \"62\": \"0\", \"39\": \"0\", \"57\": \"0\", \"33\": \"0\", \"28\": \"0\", \"15\": \"0\", \"68\": \"0\", \"64\": \"0\", \"49\": \"0\", \"9\": \"0\", \"48\": \"0\", \"34\": \"0\", \"36\": \"0\", \"41\": \"0\", \"22\": \"0\", \"37\": \"0\", \"31\": \"0\", \"71\": \"0\", \"70\": \"0\", \"21\": \"0\", \"1\": \"0\", \"4\": \"0\", \"45\": \"0\", \"56\": \"0\", \"53\": \"0\", \"58\": \"0\", \"8\": \"0\", \"30\": \"0\", \"59\": \"0\", \"51\": \"0\", \"44\": \"0\", \"18\": \"0\", \"66\": \"0\", \"12\": \"0\", \"61\": \"0\", \"13\": \"0\" }, \"bd\": [ 0 ], \"out\": true } ], \"exp\": 180, \"reward\": { \"1\": 500, \"7\": 100 }, \"gradeScore\": 6500, \"userStatistic\": { \"1\": \"50456\", \"2\": \"0\", \"25\": \"1\", \"14\": \"380\" } }, \"camp\": 1, \"userBaseSimpleShow\": { \"userId\": 2214592527, \"head\": { \"headId\": 10001, \"frameId\": 20001, \"chatBubbleId\": 40001, \"profileCardId\": 30001, \"honorificId\": 50001, \"loadingBorderId\": 60001, \"nameplateId\": 70001 }, \"userName\": \"snow8z6\", \"level\": 1, \"dan\": 10201 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001004001, \"attr\": { \"6\": \"130000\", \"1005\": \"0\", \"1009\": \"0\", \"1017\": \"750\", \"1018\": \"750\", \"4\": \"520000\" }, \"roleSkin\": { \"id\": 2001004001 }, \"weaponSkin\": { \"id\": 114000001 }, \"bdIdList\": [ 50016001, 80291011 ], \"aiBehaviorId\": 10401 } ], \"troopId\": 10401 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001004001, \"statistic\": { \"53\": \"677\", \"46\": \"15\", \"41\": \"0\", \"47\": \"15\", \"23\": \"0\", \"8\": \"0\", \"72\": \"0\", \"2\": \"0\", \"10\": \"0\", \"68\": \"0\", \"57\": \"0\", \"21\": \"0\", \"55\": \"0\", \"32\": \"0\", \"20\": \"677\", \"28\": \"0\", \"7\": \"0\", \"29\": \"0\", \"24\": \"0\", \"64\": \"0\", \"14\": \"93\", \"5\": \"0\", \"69\": \"0\", \"31\": \"0\", \"38\": \"0\", \"11\": \"0\", \"54\": \"0\", \"1\": \"0\", \"44\": \"0\", \"60\": \"0\", \"40\": \"0\", \"16\": \"15\", \"58\": \"0\", \"15\": \"0\", \"65\": \"0\", \"39\": \"0\", \"62\": \"0\", \"3\": \"0\", \"12\": \"0\", \"27\": \"0\", \"49\": \"0\", \"37\": \"93\", \"51\": \"0\", \"26\": \"4\", \"36\": \"0\", \"50\": \"0\", \"19\": \"677\", \"67\": \"0\", \"35\": \"227\", \"71\": \"0\", \"43\": \"0\", \"70\": \"0\", \"56\": \"0\", \"6\": \"93\", \"45\": \"27\", \"52\": \"677\", \"4\": \"677\", \"17\": \"0\", \"48\": \"0\", \"13\": \"0\", \"30\": \"0\", \"18\": \"0\", \"59\": \"0\", \"22\": \"677\", \"66\": \"0\", \"34\": \"0\", \"9\": \"0\", \"61\": \"0\", \"63\": \"0\", \"25\": \"0\", \"33\": \"0\", \"42\": \"0\" }, \"bd\": [ 0 ], \"out\": true } ], \"mvp\": true, \"gradeScore\": 6500, \"userStatistic\": { \"25\": \"1\", \"1\": \"50456\", \"2\": \"0\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20006, \"head\": { }, \"userName\": \"Bench6q6\", \"dan\": 10201 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001009001, \"attr\": { \"1009\": \"1060\", \"1017\": \"750\", \"1018\": \"750\", \"4\": \"806000\", \"6\": \"48000\", \"1005\": \"0\" }, \"roleSkin\": { \"id\": 2001009001 }, \"weaponSkin\": { \"id\": 112001001 }, \"bdIdList\": [ 50016001, 80291011 ], \"aiBehaviorId\": 10901 } ], \"troopId\": 10901 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001009001, \"statistic\": { \"24\": \"0\", \"44\": \"0\", \"12\": \"0\", \"2\": \"0\", \"38\": \"0\", \"49\": \"0\", \"1\": \"0\", \"21\": \"0\", \"31\": \"0\", \"17\": \"0\", \"50\": \"0\", \"34\": \"0\", \"25\": \"0\", \"71\": \"0\", \"26\": \"4\", \"47\": \"10\", \"33\": \"0\", \"9\": \"0\", \"61\": \"0\", \"70\": \"0\", \"23\": \"0\", \"67\": \"0\", \"40\": \"0\", \"60\": \"0\", \"45\": \"37\", \"6\": \"390\", \"22\": \"279\", \"15\": \"0\", \"54\": \"0\", \"10\": \"0\", \"28\": \"0\", \"56\": \"141\", \"16\": \"10\", \"32\": \"0\", \"66\": \"0\", \"7\": \"0\", \"41\": \"0\", \"35\": \"170\", \"18\": \"0\", \"55\": \"0\", \"62\": \"0\", \"59\": \"0\", \"72\": \"0\", \"29\": \"0\", \"5\": \"0\", \"53\": \"138\", \"39\": \"0\", \"69\": \"0\", \"58\": \"0\", \"30\": \"0\", \"37\": \"390\", \"63\": \"0\", \"52\": \"138\", \"48\": \"0\", \"42\": \"0\", \"20\": \"279\", \"51\": \"0\", \"64\": \"0\", \"57\": \"141\", \"14\": \"390\", \"4\": \"279\", \"46\": \"10\", \"11\": \"0\", \"8\": \"0\", \"68\": \"0\", \"43\": \"0\", \"36\": \"0\", \"13\": \"0\", \"65\": \"0\", \"19\": \"279\", \"27\": \"0\", \"3\": \"0\" }, \"bd\": [ 0 ], \"out\": true } ], \"gradeScore\": 6000, \"userStatistic\": { \"1\": \"50456\", \"2\": \"0\", \"25\": \"1\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20005, \"head\": { }, \"userName\": \"rice6Gh\", \"dan\": 10201 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001004001, \"attr\": { \"1009\": \"0\", \"1017\": \"750\", \"1018\": \"750\", \"4\": \"520000\", \"6\": \"130000\", \"1005\": \"0\" }, \"roleSkin\": { \"id\": 2001004001 }, \"weaponSkin\": { \"id\": 114000001 }, \"bdIdList\": [ 50016001, 80291011 ], \"aiBehaviorId\": 10401 } ], \"troopId\": 10401 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001004001, \"statistic\": { \"34\": \"0\", \"1\": \"0\", \"8\": \"0\", \"17\": \"0\", \"22\": \"136\", \"25\": \"0\", \"63\": \"0\", \"42\": \"0\", \"45\": \"13\", \"4\": \"136\", \"12\": \"0\", \"36\": \"0\", \"27\": \"0\", \"14\": \"8\", \"21\": \"0\", \"62\": \"0\", \"19\": \"136\", \"35\": \"72\", \"24\": \"0\", \"33\": \"0\", \"51\": \"0\", \"68\": \"0\", \"20\": \"136\", \"71\": \"0\", \"6\": \"8\", \"55\": \"0\", \"7\": \"0\", \"52\": \"136\", \"3\": \"0\", \"16\": \"3\", \"32\": \"0\", \"60\": \"0\", \"38\": \"0\", \"29\": \"0\", \"44\": \"0\", \"56\": \"0\", \"13\": \"0\", \"69\": \"0\", \"40\": \"0\", \"39\": \"0\", \"43\": \"0\", \"37\": \"8\", \"61\": \"0\", \"9\": \"0\", \"41\": \"0\", \"31\": \"0\", \"26\": \"4\", \"65\": \"0\", \"15\": \"0\", \"18\": \"0\", \"47\": \"3\", \"64\": \"0\", \"57\": \"0\", \"2\": \"0\", \"5\": \"0\", \"58\": \"0\", \"48\": \"0\", \"49\": \"0\", \"46\": \"3\", \"59\": \"0\", \"66\": \"0\", \"11\": \"0\", \"23\": \"0\", \"54\": \"0\", \"10\": \"0\", \"67\": \"0\", \"70\": \"0\", \"30\": \"0\", \"50\": \"0\", \"53\": \"136\", \"28\": \"0\", \"72\": \"0\" }, \"bd\": [ 0 ], \"out\": true } ], \"gradeScore\": 6000, \"userStatistic\": { \"1\": \"50456\", \"2\": \"0\", \"25\": \"1\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20008, \"head\": { }, \"userName\": \"moon9GS\", \"dan\": 10201 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001001001, \"attr\": { \"1009\": \"1060\", \"1017\": \"750\", \"1018\": \"750\", \"4\": \"762000\", \"6\": \"120000\", \"1005\": \"0\" }, \"roleSkin\": { \"id\": 2001001001 }, \"weaponSkin\": { \"id\": 111000001 }, \"bdIdList\": [ 50016001, 80291011 ], \"aiBehaviorId\": 10101 } ], \"troopId\": 10101 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001001001, \"statistic\": { \"7\": \"0\", \"6\": \"0\", \"27\": \"0\", \"39\": \"0\", \"12\": \"0\", \"22\": \"117\", \"33\": \"0\", \"29\": \"0\", \"19\": \"117\", \"32\": \"0\", \"64\": \"0\", \"21\": \"0\", \"47\": \"6\", \"49\": \"0\", \"53\": \"56\", \"52\": \"56\", \"36\": \"0\", \"62\": \"0\", \"72\": \"0\", \"30\": \"0\", \"25\": \"0\", \"66\": \"0\", \"57\": \"62\", \"35\": \"105\", \"69\": \"0\", \"59\": \"0\", \"2\": \"0\", \"42\": \"0\", \"40\": \"0\", \"41\": \"0\", \"58\": \"0\", \"24\": \"0\", \"14\": \"0\", \"17\": \"0\", \"34\": \"0\", \"68\": \"0\", \"45\": \"50\", \"5\": \"0\", \"38\": \"0\", \"37\": \"0\", \"1\": \"0\", \"31\": \"0\", \"28\": \"0\", \"71\": \"0\", \"51\": \"0\", \"63\": \"0\", \"46\": \"6\", \"56\": \"62\", \"44\": \"0\", \"10\": \"0\", \"11\": \"0\", \"54\": \"0\", \"70\": \"0\", \"55\": \"0\", \"13\": \"0\", \"61\": \"0\", \"8\": \"0\", \"18\": \"0\", \"9\": \"0\", \"50\": \"0\", \"3\": \"0\", \"48\": \"0\", \"16\": \"6\", \"65\": \"0\", \"43\": \"0\", \"15\": \"0\", \"20\": \"117\", \"4\": \"117\", \"67\": \"0\", \"23\": \"0\", \"26\": \"3\", \"60\": \"0\" }, \"bd\": [ 0 ], \"out\": true } ], \"gradeScore\": 6000, \"userStatistic\": { \"1\": \"50456\", \"2\": \"0\", \"25\": \"1\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20004, \"head\": { }, \"userName\": \"Leucite5ro\", \"dan\": 10201 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001004001, \"attr\": { \"1005\": \"0\", \"1009\": \"0\", \"1017\": \"750\", \"1018\": \"750\", \"4\": \"520000\", \"6\": \"130000\" }, \"roleSkin\": { \"id\": 2001004001 }, \"weaponSkin\": { \"id\": 114000001 }, \"bdIdList\": [ 50016001, 80291011 ], \"aiBehaviorId\": 10401 } ], \"troopId\": 10401 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001004001, \"statistic\": { \"66\": \"0\", \"65\": \"0\", \"34\": \"0\", \"30\": \"0\", \"63\": \"0\", \"10\": \"0\", \"59\": \"0\", \"25\": \"0\", \"17\": \"0\", \"42\": \"0\", \"16\": \"7\", \"41\": \"0\", \"67\": \"0\", \"27\": \"0\", \"5\": \"0\", \"36\": \"0\", \"60\": \"0\", \"24\": \"0\", \"70\": \"0\", \"62\": \"0\", \"3\": \"0\", \"15\": \"0\", \"57\": \"76\", \"19\": \"179\", \"22\": \"179\", \"12\": \"0\", \"64\": \"0\", \"13\": \"0\", \"37\": \"216\", \"58\": \"0\", \"49\": \"0\", \"40\": \"0\", \"72\": \"0\", \"35\": \"95\", \"56\": \"76\", \"71\": \"0\", \"18\": \"0\", \"52\": \"104\", \"45\": \"44\", \"44\": \"0\", \"4\": \"179\", \"69\": \"0\", \"9\": \"0\", \"6\": \"216\", \"43\": \"0\", \"38\": \"0\", \"2\": \"0\", \"48\": \"0\", \"68\": \"0\", \"33\": \"0\", \"32\": \"0\", \"7\": \"0\", \"54\": \"0\", \"55\": \"0\", \"20\": \"179\", \"51\": \"0\", \"28\": \"0\", \"39\": \"0\", \"26\": \"4\", \"53\": \"104\", \"61\": \"0\", \"8\": \"0\", \"1\": \"0\", \"23\": \"0\", \"47\": \"7\", \"50\": \"0\", \"46\": \"7\", \"11\": \"0\", \"21\": \"0\", \"31\": \"0\", \"29\": \"0\", \"14\": \"216\" }, \"bd\": [ 0 ], \"out\": true } ], \"gradeScore\": 6000, \"userStatistic\": { \"25\": \"1\", \"1\": \"50456\", \"2\": \"0\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20007, \"head\": { }, \"userName\": \"Zenaida7Bl\", \"dan\": 10201 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001013001, \"level\": 3, \"attr\": { \"1005\": \"0\", \"1009\": \"970\", \"1017\": \"900\", \"1018\": \"900\", \"4\": \"915000\", \"6\": \"82000\" }, \"roleSkin\": { \"id\": 2001013001 }, \"weaponSkin\": { \"id\": 116001001 }, \"bdIdList\": [ 50016004, 80291041 ], \"aiBehaviorId\": 11304 } ], \"troopId\": 11304 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001013001, \"statistic\": { \"54\": \"0\", \"62\": \"0\", \"37\": \"45\", \"8\": \"0\", \"48\": \"0\", \"22\": \"168\", \"29\": \"0\", \"10\": \"0\", \"57\": \"168\", \"39\": \"0\", \"5\": \"0\", \"69\": \"0\", \"3\": \"0\", \"15\": \"0\", \"53\": \"0\", \"1\": \"0\", \"40\": \"0\", \"65\": \"275\", \"64\": \"0\", \"63\": \"0\", \"16\": \"2\", \"34\": \"0\", \"61\": \"0\", \"59\": \"0\", \"50\": \"1\", \"17\": \"0\", \"32\": \"0\", \"20\": \"168\", \"60\": \"0\", \"27\": \"0\", \"31\": \"1\", \"25\": \"0\", \"45\": \"10\", \"43\": \"0\", \"46\": \"2\", \"21\": \"0\", \"6\": \"45\", \"18\": \"0\", \"70\": \"0\", \"4\": \"168\", \"9\": \"0\", \"23\": \"0\", \"52\": \"0\", \"44\": \"0\", \"33\": \"0\", \"47\": \"2\", \"49\": \"0\", \"56\": \"168\", \"38\": \"0\", \"28\": \"0\", \"7\": \"0\", \"36\": \"0\", \"55\": \"0\", \"58\": \"0\", \"42\": \"0\", \"24\": \"1\", \"35\": \"19\", \"11\": \"0\", \"68\": \"0\", \"13\": \"0\", \"30\": \"275\", \"67\": \"0\", \"51\": \"0\", \"14\": \"45\", \"2\": \"0\", \"41\": \"0\", \"12\": \"0\", \"71\": \"0\", \"72\": \"0\", \"26\": \"16\", \"66\": \"0\", \"19\": \"168\" }, \"bd\": [ 0 ], \"out\": true } ], \"gradeScore\": 7625, \"userStatistic\": { \"25\": \"1\", \"1\": \"50456\", \"2\": \"0\" } }, \"camp\": 1, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20003, \"head\": { }, \"userName\": \"root4Pi\", \"dan\": 10201 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001003001, \"level\": 1, \"attr\": { \"1017\": \"800\", \"1018\": \"800\", \"4\": \"743000\", \"6\": \"543000\", \"1005\": \"0\", \"1009\": \"1050\" }, \"roleSkin\": { \"id\": 2001003001 }, \"weaponSkin\": { \"id\": 113000001 }, \"bdIdList\": [ 50016002, 80291021 ], \"aiBehaviorId\": 10302 } ], \"troopId\": 10302 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001003001, \"statistic\": { \"45\": \"8\", \"9\": \"0\", \"38\": \"0\", \"46\": \"6\", \"60\": \"0\", \"34\": \"0\", \"72\": \"0\", \"13\": \"0\", \"25\": \"0\", \"64\": \"0\", \"23\": \"0\", \"19\": \"100\", \"58\": \"0\", \"49\": \"0\", \"39\": \"0\", \"15\": \"0\", \"43\": \"0\", \"7\": \"0\", \"66\": \"360\", \"37\": \"767\", \"67\": \"0\", \"55\": \"0\", \"41\": \"0\", \"50\": \"1\", \"10\": \"0\", \"61\": \"0\", \"51\": \"360\", \"20\": \"100\", \"3\": \"0\", \"36\": \"0\", \"53\": \"100\", \"28\": \"360\", \"1\": \"0\", \"48\": \"0\", \"30\": \"360\", \"69\": \"360\", \"32\": \"0\", \"18\": \"0\", \"21\": \"0\", \"14\": \"767\", \"52\": \"100\", \"33\": \"0\", \"24\": \"1\", \"44\": \"0\", \"70\": \"0\", \"57\": \"0\", \"17\": \"0\", \"5\": \"0\", \"31\": \"1\", \"11\": \"0\", \"65\": \"0\", \"4\": \"100\", \"40\": \"0\", \"54\": \"0\", \"6\": \"767\", \"47\": \"6\", \"22\": \"100\", \"56\": \"0\", \"12\": \"0\", \"59\": \"0\", \"26\": \"8\", \"16\": \"24\", \"35\": \"398\", \"68\": \"0\", \"2\": \"0\", \"8\": \"0\", \"27\": \"0\", \"62\": \"0\", \"71\": \"0\", \"42\": \"0\", \"63\": \"0\", \"29\": \"1\" }, \"bd\": [ 0 ], \"out\": true } ], \"gradeScore\": 7125, \"userStatistic\": { \"2\": \"0\", \"25\": \"1\", \"1\": \"50456\" } }, \"camp\": 1, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20001, \"head\": { }, \"userName\": \"rice4Ic\", \"dan\": 10201 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001005001, \"level\": 1, \"attr\": { \"1009\": \"1000\", \"1017\": \"800\", \"1018\": \"800\", \"4\": \"605000\", \"6\": \"140000\", \"1005\": \"0\" }, \"roleSkin\": { \"id\": 2001005001 }, \"weaponSkin\": { \"id\": 115000001 }, \"bdIdList\": [ 50016002, 80291021 ], \"aiBehaviorId\": 10502 } ], \"troopId\": 10502 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001005001, \"statistic\": { \"67\": \"0\", \"69\": \"0\", \"55\": \"0\", \"72\": \"0\", \"60\": \"0\", \"34\": \"0\", \"52\": \"130\", \"51\": \"137\", \"20\": \"216\", \"8\": \"0\", \"61\": \"0\", \"57\": \"86\", \"58\": \"0\", \"17\": \"0\", \"53\": \"130\", \"19\": \"216\", \"71\": \"0\", \"12\": \"0\", \"39\": \"0\", \"24\": \"1\", \"41\": \"0\", \"62\": \"0\", \"38\": \"0\", \"50\": \"1\", \"44\": \"0\", \"46\": \"1\", \"40\": \"0\", \"15\": \"0\", \"31\": \"0\", \"18\": \"0\", \"21\": \"0\", \"30\": \"0\", \"22\": \"216\", \"54\": \"0\", \"56\": \"86\", \"70\": \"0\", \"43\": \"0\", \"6\": \"296\", \"4\": \"216\", \"37\": \"296\", \"3\": \"0\", \"11\": \"0\", \"64\": \"0\", \"5\": \"0\", \"36\": \"0\", \"2\": \"0\", \"29\": \"1\", \"32\": \"0\", \"65\": \"0\", \"42\": \"0\", \"59\": \"0\", \"9\": \"0\", \"13\": \"0\", \"63\": \"0\", \"28\": \"275\", \"10\": \"0\", \"66\": \"0\", \"47\": \"1\", \"1\": \"0\", \"26\": \"7\", \"35\": \"14\", \"68\": \"0\", \"16\": \"1\", \"14\": \"296\", \"23\": \"0\", \"27\": \"0\", \"48\": \"0\", \"7\": \"0\", \"45\": \"2\", \"25\": \"0\", \"33\": \"0\", \"49\": \"0\" }, \"bd\": [ 0 ], \"out\": true } ], \"gradeScore\": 8000, \"userStatistic\": { \"25\": \"1\", \"1\": \"50456\", \"2\": \"0\" } }, \"camp\": 1, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20002, \"head\": { }, \"userName\": \"water4x7\", \"dan\": 10201 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001006001, \"level\": 1, \"attr\": { \"1018\": \"800\", \"4\": \"770000\", \"6\": \"138000\", \"1005\": \"0\", \"1009\": \"1000\", \"1017\": \"800\" }, \"roleSkin\": { \"id\": 2001006001 }, \"weaponSkin\": { \"id\": 116000001 }, \"bdIdList\": [ 50016002, 80291021 ], \"aiBehaviorId\": 10602 } ], \"troopId\": 10602 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001006001, \"statistic\": { \"18\": \"0\", \"48\": \"0\", \"6\": \"279\", \"53\": \"49\", \"32\": \"0\", \"1\": \"0\", \"36\": \"0\", \"21\": \"0\", \"47\": \"2\", \"24\": \"0\", \"23\": \"0\", \"60\": \"0\", \"15\": \"0\", \"66\": \"64\", \"68\": \"0\", \"61\": \"0\", \"31\": \"4\", \"22\": \"223\", \"45\": \"6\", \"51\": \"0\", \"19\": \"223\", \"72\": \"0\", \"26\": \"14\", \"27\": \"0\", \"30\": \"64\", \"55\": \"0\", \"71\": \"0\", \"10\": \"0\", \"59\": \"0\", \"38\": \"0\", \"33\": \"0\", \"2\": \"0\", \"49\": \"0\", \"29\": \"4\", \"56\": \"175\", \"65\": \"0\", \"39\": \"0\", \"4\": \"223\", \"40\": \"0\", \"5\": \"0\", \"58\": \"0\", \"52\": \"49\", \"70\": \"0\", \"28\": \"64\", \"8\": \"0\", \"67\": \"0\", \"11\": \"0\", \"46\": \"2\", \"35\": \"34\", \"20\": \"223\", \"9\": \"0\", \"37\": \"279\", \"3\": \"0\", \"7\": \"0\", \"64\": \"0\", \"50\": \"0\", \"17\": \"0\", \"34\": \"0\", \"63\": \"0\", \"44\": \"0\", \"57\": \"175\", \"41\": \"0\", \"16\": \"2\", \"14\": \"279\", \"62\": \"0\", \"69\": \"0\", \"12\": \"0\", \"13\": \"0\", \"43\": \"0\", \"42\": \"0\", \"54\": \"0\", \"25\": \"0\" }, \"bd\": [ 0 ], \"out\": true } ], \"mvp\": true, \"gradeScore\": 8000, \"userStatistic\": { \"1\": \"50456\", \"2\": \"0\", \"25\": \"1\" } }, \"camp\": 1, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20000, \"head\": { }, \"userName\": \"Nova6L6\", \"dan\": 10201 } } ], \"settleTime\": \"1767607432267\", \"roomType\": 99, \"campStatistic\": { \"2\": { \"statistic\": { \"2\": \"0\", \"8\": \"0\" } }, \"1\": { \"statistic\": { \"8\": \"1\", \"2\": \"0\" } } }, \"duringTime\": 50456, \"settlementGuid\": \"21659502660405\", \"mapGroupId\": -1, \"lobbyModeId\": 50006, \"battleId\": 23, \"winnerCamp\": 1 } }";
			num = 50006;
			break;
		case 6001:
			json = "{ \"settlementGuid\": \"18919982837523\", \"roomSettlement\": { \"mapId\": 80016001, \"battleType\": 2, \"settleShowUsers\": [ { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001006001, \"attr\": { \"1005\": \"0\", \"1009\": \"1000\", \"1017\": \"1000\", \"1018\": \"1000\", \"4\": \"1200000\", \"6\": \"795000\" }, \"roleSkin\": { \"id\": 2001006001 }, \"weaponSkin\": { \"id\": 116000001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 10600 } ], \"troopId\": 10600 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001006001, \"statistic\": { \"33\": \"0\", \"8\": \"0\", \"4\": \"105\", \"34\": \"0\", \"53\": \"0\", \"23\": \"0\", \"46\": \"0\", \"14\": \"0\", \"41\": \"1\", \"37\": \"0\", \"26\": \"30\", \"49\": \"0\", \"16\": \"1\", \"39\": \"0\", \"48\": \"105\", \"45\": \"0\", \"42\": \"1\", \"27\": \"0\", \"25\": \"0\", \"40\": \"1\", \"28\": \"0\", \"18\": \"0\", \"19\": \"105\", \"36\": \"0\", \"11\": \"0\", \"5\": \"0\", \"29\": \"0\", \"3\": \"0\", \"12\": \"0\", \"44\": \"0\", \"32\": \"0\", \"1\": \"0\", \"20\": \"105\", \"43\": \"0\", \"22\": \"105\", \"24\": \"0\", \"21\": \"0\", \"38\": \"0\", \"17\": \"0\", \"50\": \"0\", \"2\": \"0\", \"47\": \"105\", \"13\": \"0\", \"30\": \"0\", \"6\": \"0\", \"52\": \"0\", \"31\": \"0\", \"15\": \"0\", \"54\": \"0\", \"9\": \"0\", \"10\": \"0\", \"7\": \"0\", \"51\": \"0\", \"35\": \"29\" }, \"bd\": [ 20702064 ], \"out\": true } ], \"gradeScore\": 3000, \"userStatistic\": { \"2\": \"0\", \"9\": \"750\", \"1\": \"81158\" } }, \"camp\": 1, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 10001, \"head\": { }, \"userName\": \"Riqui1813\", \"dan\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001001001, \"attr\": { \"1009\": \"1000\", \"1017\": \"1000\", \"1018\": \"1000\", \"4\": \"1515000\", \"6\": \"375000\", \"1005\": \"0\" }, \"roleSkin\": { \"id\": 2001001001 }, \"weaponSkin\": { \"id\": 111000001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 10100 } ], \"troopId\": 10000 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001001001, \"statistic\": { \"38\": \"0\", \"12\": \"0\", \"17\": \"0\", \"7\": \"0\", \"13\": \"0\", \"54\": \"0\", \"36\": \"0\", \"24\": \"0\", \"9\": \"0\", \"28\": \"0\", \"34\": \"0\", \"15\": \"0\", \"4\": \"24\", \"33\": \"0\", \"53\": \"0\", \"41\": \"1\", \"16\": \"1\", \"27\": \"0\", \"48\": \"0\", \"19\": \"24\", \"39\": \"0\", \"6\": \"0\", \"47\": \"0\", \"46\": \"0\", \"18\": \"0\", \"8\": \"0\", \"49\": \"0\", \"44\": \"0\", \"51\": \"24\", \"5\": \"0\", \"10\": \"0\", \"37\": \"0\", \"43\": \"0\", \"1\": \"0\", \"26\": \"104\", \"40\": \"46\", \"30\": \"0\", \"29\": \"0\", \"35\": \"22\", \"25\": \"0\", \"52\": \"24\", \"21\": \"0\", \"2\": \"0\", \"31\": \"0\", \"20\": \"24\", \"3\": \"0\", \"50\": \"0\", \"23\": \"0\", \"14\": \"0\", \"11\": \"0\", \"32\": \"0\", \"22\": \"24\", \"45\": \"0\", \"42\": \"1\" }, \"bd\": [ 20704014 ], \"out\": true } ], \"gradeScore\": 3000, \"userStatistic\": { \"1\": \"81158\", \"2\": \"0\", \"9\": \"750\" } }, \"camp\": 1, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 10002, \"head\": { }, \"userName\": \"Vaneta097\", \"dan\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001003001, \"attr\": { \"4\": \"1350000\", \"6\": \"1200000\", \"1005\": \"0\", \"1009\": \"1000\", \"1017\": \"1000\", \"1018\": \"1000\" }, \"roleSkin\": { \"id\": 2001003001 }, \"weaponSkin\": { \"id\": 113000001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 10300 } ], \"troopId\": 10300 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001003001, \"statistic\": { \"44\": \"0\", \"29\": \"0\", \"33\": \"0\", \"52\": \"0\", \"43\": \"0\", \"28\": \"0\", \"1\": \"0\", \"14\": \"0\", \"15\": \"0\", \"41\": \"0\", \"53\": \"0\", \"9\": \"0\", \"24\": \"0\", \"10\": \"0\", \"40\": \"0\", \"31\": \"0\", \"19\": \"0\", \"20\": \"0\", \"46\": \"0\", \"38\": \"0\", \"13\": \"0\", \"47\": \"0\", \"50\": \"0\", \"21\": \"0\", \"34\": \"0\", \"42\": \"0\", \"48\": \"0\", \"39\": \"0\", \"17\": \"0\", \"49\": \"0\", \"4\": \"0\", \"37\": \"0\", \"23\": \"0\", \"26\": \"18\", \"12\": \"0\", \"51\": \"0\", \"25\": \"0\", \"7\": \"0\", \"30\": \"0\", \"18\": \"0\", \"35\": \"0\", \"27\": \"0\", \"3\": \"0\", \"54\": \"0\", \"2\": \"0\", \"36\": \"0\", \"16\": \"0\", \"32\": \"0\", \"11\": \"0\", \"8\": \"0\", \"5\": \"0\", \"6\": \"0\", \"22\": \"0\", \"45\": \"0\" }, \"bd\": [ 20104034 ], \"out\": true } ], \"gradeScore\": 3000, \"userStatistic\": { \"9\": \"750\", \"1\": \"81158\", \"2\": \"0\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 10007, \"head\": { }, \"userName\": \"Felecity2015\", \"dan\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001002001, \"attr\": { \"1017\": \"1000\", \"1018\": \"1000\", \"4\": \"1410000\", \"6\": \"705000\", \"1005\": \"0\", \"1009\": \"1000\" }, \"roleSkin\": { \"id\": 2001002001 }, \"weaponSkin\": { \"id\": 112000001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 10200 } ], \"troopId\": 10200 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001002001, \"statistic\": { \"37\": \"415\", \"20\": \"232\", \"32\": \"0\", \"1\": \"0\", \"52\": \"0\", \"11\": \"0\", \"15\": \"0\", \"35\": \"320\", \"8\": \"1\", \"40\": \"100\", \"50\": \"0\", \"36\": \"0\", \"27\": \"0\", \"48\": \"232\", \"38\": \"0\", \"47\": \"232\", \"17\": \"0\", \"16\": \"24\", \"4\": \"232\", \"12\": \"0\", \"26\": \"30\", \"14\": \"415\", \"9\": \"0\", \"43\": \"0\", \"2\": \"0\", \"13\": \"0\", \"54\": \"0\", \"6\": \"415\", \"46\": \"0\", \"41\": \"24\", \"31\": \"0\", \"3\": \"0\", \"42\": \"24\", \"5\": \"0\", \"18\": \"0\", \"22\": \"218\", \"51\": \"0\", \"7\": \"0\", \"53\": \"0\", \"10\": \"0\", \"24\": \"5\", \"39\": \"0\", \"34\": \"0\", \"19\": \"232\", \"23\": \"0\", \"30\": \"0\", \"21\": \"0\", \"49\": \"0\", \"33\": \"0\", \"45\": \"0\", \"29\": \"0\", \"28\": \"0\", \"25\": \"14\", \"44\": \"0\" }, \"bd\": [ 0 ], \"out\": true } ], \"mvp\": true, \"gradeScore\": 4900, \"userStatistic\": { \"1\": \"81158\", \"2\": \"0\", \"9\": \"750\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 10009, \"head\": { }, \"userName\": \"Joyclyn1855\", \"dan\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001004001, \"attr\": { \"4\": \"1200000\", \"6\": \"405000\", \"1005\": \"0\", \"1009\": \"0\", \"1017\": \"1000\", \"1018\": \"1000\" }, \"roleSkin\": { \"id\": 2001004001 }, \"weaponSkin\": { \"id\": 114000001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 10400 } ], \"troopId\": 10400 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001004001, \"statistic\": { \"17\": \"0\", \"21\": \"0\", \"48\": \"97\", \"18\": \"0\", \"28\": \"0\", \"51\": \"0\", \"1\": \"0\", \"15\": \"0\", \"44\": \"0\", \"11\": \"0\", \"46\": \"0\", \"29\": \"0\", \"42\": \"2\", \"43\": \"0\", \"4\": \"97\", \"10\": \"0\", \"35\": \"36\", \"27\": \"0\", \"34\": \"0\", \"25\": \"0\", \"52\": \"0\", \"2\": \"0\", \"50\": \"0\", \"19\": \"97\", \"47\": \"97\", \"26\": \"112\", \"45\": \"0\", \"16\": \"2\", \"5\": \"0\", \"14\": \"0\", \"6\": \"0\", \"38\": \"0\", \"3\": \"0\", \"31\": \"0\", \"23\": \"0\", \"30\": \"0\", \"9\": \"0\", \"8\": \"1\", \"22\": \"97\", \"39\": \"0\", \"49\": \"0\", \"54\": \"0\", \"36\": \"0\", \"12\": \"0\", \"7\": \"0\", \"32\": \"0\", \"24\": \"1\", \"53\": \"0\", \"41\": \"2\", \"33\": \"0\", \"40\": \"6\", \"13\": \"0\", \"20\": \"97\", \"37\": \"0\" }, \"bd\": [ 20305044 ], \"out\": true } ], \"gradeScore\": 3000, \"userStatistic\": { \"2\": \"0\", \"9\": \"750\", \"1\": \"81158\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 10008, \"head\": { }, \"userName\": \"Fannye1914\", \"dan\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001001001, \"level\": 5, \"attr\": { \"1005\": \"0\", \"1018\": \"1000\", \"6\": \"367500\", \"4\": \"1484700\", \"1017\": \"1000\", \"3\": \"1515000\", \"1009\": \"1030\", \"50\": \"1000\", \"14\": \"0\", \"51\": \"1000\", \"5\": \"375000\", \"13\": \"0\", \"53\": \"20000\", \"9\": \"1000\" }, \"roleSkin\": { \"id\": 2001001001 }, \"weaponSkin\": { \"id\": 111000001, \"variantIdx\": -1 }, \"bdIdList\": [ 20204011, 20704011, 21201011, 20101011, 20102011, 20104011 ], \"trailingEffectId\": 85003 } ] }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001001001, \"statistic\": { \"15\": \"0\", \"40\": \"45\", \"35\": \"655\", \"31\": \"0\", \"23\": \"0\", \"21\": \"0\", \"44\": \"0\", \"4\": \"693\", \"1\": \"0\", \"18\": \"0\", \"54\": \"0\", \"48\": \"375\", \"11\": \"0\", \"52\": \"318\", \"14\": \"46\", \"46\": \"0\", \"22\": \"693\", \"19\": \"693\", \"8\": \"0\", \"27\": \"0\", \"7\": \"0\", \"13\": \"0\", \"20\": \"693\", \"26\": \"8\", \"5\": \"0\", \"45\": \"0\", \"42\": \"23\", \"32\": \"0\", \"29\": \"0\", \"43\": \"0\", \"33\": \"0\", \"17\": \"0\", \"49\": \"0\", \"10\": \"0\", \"3\": \"0\", \"28\": \"0\", \"34\": \"0\", \"50\": \"0\", \"6\": \"46\", \"53\": \"0\", \"12\": \"0\", \"41\": \"23\", \"36\": \"0\", \"38\": \"0\", \"51\": \"318\", \"2\": \"0\", \"47\": \"375\", \"37\": \"46\", \"9\": \"0\", \"39\": \"0\", \"25\": \"0\", \"30\": \"0\", \"24\": \"3\", \"16\": \"23\" }, \"bd\": [ 0 ], \"out\": true } ], \"mvp\": true, \"gradeScore\": 5200, \"userStatistic\": { \"1\": \"81158\", \"2\": \"0\", \"9\": \"750\", \"20\": \"102\" } }, \"camp\": 1, \"userBaseSimpleShow\": { \"userId\": 2147483844, \"head\": { \"headId\": 10001, \"frameId\": 20001, \"chatBubbleId\": 40001, \"profileCardId\": 30001 }, \"userName\": \"孙五\", \"level\": 5, \"dan\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001001001, \"attr\": { \"4\": \"1515000\", \"6\": \"375000\", \"1005\": \"0\", \"1009\": \"1000\", \"1017\": \"1000\", \"1018\": \"1000\" }, \"roleSkin\": { \"id\": 2001001001 }, \"weaponSkin\": { \"id\": 111000001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 10100 } ], \"troopId\": 10000 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001001001, \"statistic\": { \"41\": \"16\", \"9\": \"0\", \"14\": \"227\", \"17\": \"0\", \"5\": \"0\", \"22\": \"263\", \"37\": \"227\", \"3\": \"0\", \"40\": \"50\", \"10\": \"0\", \"7\": \"0\", \"47\": \"167\", \"29\": \"0\", \"34\": \"0\", \"28\": \"0\", \"39\": \"0\", \"23\": \"0\", \"15\": \"0\", \"45\": \"0\", \"36\": \"0\", \"52\": \"121\", \"42\": \"16\", \"51\": \"121\", \"27\": \"0\", \"12\": \"0\", \"16\": \"16\", \"33\": \"0\", \"32\": \"0\", \"6\": \"227\", \"43\": \"0\", \"26\": \"111\", \"11\": \"0\", \"35\": \"206\", \"31\": \"0\", \"53\": \"0\", \"13\": \"0\", \"18\": \"0\", \"50\": \"0\", \"46\": \"0\", \"19\": \"288\", \"49\": \"0\", \"44\": \"0\", \"54\": \"0\", \"2\": \"0\", \"8\": \"0\", \"38\": \"0\", \"30\": \"0\", \"21\": \"0\", \"25\": \"0\", \"20\": \"288\", \"1\": \"0\", \"48\": \"167\", \"4\": \"288\", \"24\": \"2\" }, \"bd\": [ 20704014 ], \"out\": true } ], \"gradeScore\": 3200, \"userStatistic\": { \"1\": \"81158\", \"2\": \"0\", \"9\": \"750\" } }, \"camp\": 1, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 10003, \"head\": { }, \"userName\": \"Yaneiry1991\", \"dan\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001010001, \"attr\": { \"1018\": \"1000\", \"4\": \"1600000\", \"6\": \"300000\", \"1005\": \"0\", \"1009\": \"1000\", \"1017\": \"1000\" }, \"roleSkin\": { \"id\": 2001010001 }, \"weaponSkin\": { \"id\": 113001001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 11000 } ], \"troopId\": 11000 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001010001, \"statistic\": { \"19\": \"0\", \"21\": \"0\", \"45\": \"0\", \"6\": \"102\", \"17\": \"0\", \"5\": \"0\", \"29\": \"1\", \"47\": \"0\", \"54\": \"0\", \"11\": \"0\", \"39\": \"0\", \"31\": \"1\", \"44\": \"0\", \"12\": \"0\", \"18\": \"0\", \"46\": \"4\", \"14\": \"102\", \"9\": \"0\", \"3\": \"0\", \"49\": \"0\", \"35\": \"0\", \"36\": \"0\", \"15\": \"0\", \"50\": \"0\", \"8\": \"0\", \"24\": \"1\", \"37\": \"102\", \"52\": \"0\", \"42\": \"0\", \"7\": \"0\", \"22\": \"0\", \"1\": \"0\", \"48\": \"0\", \"28\": \"4\", \"26\": \"41\", \"27\": \"0\", \"2\": \"0\", \"33\": \"0\", \"32\": \"0\", \"23\": \"0\", \"40\": \"0\", \"16\": \"0\", \"4\": \"0\", \"13\": \"0\", \"34\": \"0\", \"20\": \"0\", \"51\": \"0\", \"30\": \"4\", \"43\": \"0\", \"53\": \"0\", \"10\": \"0\", \"25\": \"0\", \"41\": \"0\", \"38\": \"0\" }, \"bd\": [ 20802104 ], \"out\": true } ], \"gradeScore\": 5100, \"userStatistic\": { \"1\": \"81158\", \"2\": \"0\", \"9\": \"750\", \"20\": \"9078\" } }, \"camp\": 1, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 10004, \"head\": { }, \"userName\": \"Kanaya067\", \"dan\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001001001, \"attr\": { \"1005\": \"0\", \"1009\": \"1000\", \"1017\": \"1000\", \"1018\": \"1000\", \"4\": \"1515000\", \"6\": \"375000\" }, \"roleSkin\": { \"id\": 2001001001 }, \"weaponSkin\": { \"id\": 111000001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 10100 } ], \"troopId\": 10000 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001001001, \"statistic\": { \"3\": \"0\", \"30\": \"0\", \"49\": \"0\", \"14\": \"0\", \"38\": \"0\", \"21\": \"0\", \"35\": \"0\", \"33\": \"0\", \"27\": \"0\", \"36\": \"0\", \"13\": \"0\", \"5\": \"0\", \"29\": \"0\", \"37\": \"0\", \"4\": \"0\", \"46\": \"0\", \"18\": \"0\", \"54\": \"0\", \"10\": \"0\", \"47\": \"0\", \"44\": \"0\", \"43\": \"0\", \"17\": \"0\", \"20\": \"0\", \"9\": \"0\", \"23\": \"0\", \"52\": \"0\", \"53\": \"0\", \"16\": \"0\", \"31\": \"0\", \"25\": \"0\", \"11\": \"0\", \"8\": \"0\", \"7\": \"0\", \"12\": \"0\", \"34\": \"0\", \"51\": \"0\", \"48\": \"0\", \"42\": \"0\", \"6\": \"0\", \"2\": \"0\", \"32\": \"0\", \"50\": \"0\", \"1\": \"0\", \"19\": \"0\", \"41\": \"0\", \"40\": \"0\", \"28\": \"0\", \"45\": \"0\", \"15\": \"0\", \"26\": \"70\", \"39\": \"0\", \"22\": \"0\", \"24\": \"0\" }, \"bd\": [ 20102014 ], \"out\": true } ], \"gradeScore\": 3000, \"userStatistic\": { \"1\": \"81158\", \"2\": \"0\", \"9\": \"750\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 10005, \"head\": { }, \"userName\": \"Uliana031\", \"dan\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001001001, \"attr\": { \"1017\": \"1000\", \"1018\": \"1000\", \"4\": \"1515000\", \"6\": \"375000\", \"1005\": \"0\", \"1009\": \"1000\" }, \"roleSkin\": { \"id\": 2001001001 }, \"weaponSkin\": { \"id\": 111000001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 10100 } ], \"troopId\": 10100 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001001001, \"statistic\": { \"48\": \"46\", \"20\": \"46\", \"51\": \"0\", \"18\": \"0\", \"32\": \"0\", \"24\": \"1\", \"4\": \"46\", \"19\": \"46\", \"7\": \"0\", \"46\": \"275\", \"45\": \"0\", \"30\": \"592\", \"39\": \"0\", \"29\": \"1\", \"21\": \"0\", \"22\": \"21\", \"52\": \"0\", \"14\": \"693\", \"41\": \"2\", \"49\": \"0\", \"11\": \"0\", \"42\": \"2\", \"38\": \"0\", \"40\": \"8\", \"15\": \"0\", \"3\": \"0\", \"9\": \"0\", \"1\": \"0\", \"2\": \"0\", \"36\": \"0\", \"47\": \"46\", \"27\": \"0\", \"33\": \"0\", \"26\": \"74\", \"53\": \"0\", \"28\": \"592\", \"23\": \"0\", \"35\": \"63\", \"37\": \"693\", \"54\": \"0\", \"44\": \"0\", \"43\": \"0\", \"8\": \"0\", \"5\": \"0\", \"13\": \"0\", \"12\": \"0\", \"31\": \"1\", \"25\": \"0\", \"10\": \"0\", \"34\": \"0\", \"17\": \"0\", \"50\": \"0\", \"6\": \"693\", \"16\": \"2\" }, \"bd\": [ 20704014 ], \"out\": true } ], \"gradeScore\": 4800, \"userStatistic\": { \"1\": \"81158\", \"2\": \"0\", \"9\": \"750\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 10006, \"head\": { }, \"userName\": \"Betony1961\", \"dan\": 1 } } ], \"settleTime\": \"1756906182959\", \"roomType\": 1, \"modeParam\": 1001, \"campStatistic\": { \"1\": { \"statistic\": { \"6\": \"9994\", \"2\": \"0\" } }, \"2\": { \"statistic\": { \"2\": \"0\" } } }, \"duringTime\": 81158, \"settlementGuid\": \"18919982837523\", \"lobbyModeId\": 40006, \"battleId\": 1531, \"winnerCamp\": 1 } } ";
			num = 40006;
			break;
		case 4001:
		case 4002:
		case 5001:
		case 5002:
			json = "{ \"settlementGuid\": \"16609650449481\", \"roomSettlement\": { \"mapId\": 50014001, \"battleType\": 2, \"settleShowUsers\": [ { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001004001, \"level\": 9, \"attr\": { \"1017\": \"1030\", \"1018\": \"1030\", \"4\": \"1380000\", \"6\": \"466000\", \"1005\": \"0\", \"1009\": \"0\" }, \"roleSkin\": { \"id\": 2001004001 }, \"weaponSkin\": { \"id\": 114000001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 10410 } ], \"troopId\": 10410 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001004001, \"statistic\": { \"31\": \"70\", \"20\": \"17746\", \"40\": \"0\", \"4\": \"59865\", \"13\": \"0\", \"26\": \"14137\", \"34\": \"7\", \"16\": \"6268\", \"29\": \"70\", \"19\": \"59865\", \"28\": \"5301\", \"3\": \"5\", \"8\": \"0\", \"22\": \"42554\", \"14\": \"13127\", \"9\": \"4\", \"39\": \"0\", \"24\": \"0\", \"18\": \"0\", \"32\": \"0\", \"2\": \"2\", \"35\": \"222596\", \"33\": \"0\", \"10\": \"8\", \"38\": \"2225\", \"15\": \"0\", \"36\": \"6827\", \"27\": \"0\", \"30\": \"5301\", \"7\": \"0\", \"17\": \"0\", \"21\": \"25362\", \"6\": \"13127\", \"5\": \"0\", \"1\": \"12\", \"11\": \"8\", \"25\": \"17313\", \"12\": \"0\", \"37\": \"2225\", \"23\": \"0\" }, \"bd\": [ 20501044, 43925001, 43924001, 40701001, 40709001, 45006001, 45004001, 50178001, 50192001 ], \"out\": true, \"killMonsterId2Count\": { \"14401\": \"6\", \"12011\": \"2\" } } ], \"gradeScore\": 10900, \"userStatistic\": { \"6\": \"1392\", \"1\": \"904434\", \"2\": \"0\", \"9\": \"7507\", \"3\": \"0\", \"4\": \"0\" } }, \"camp\": 1, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 30000, \"head\": { }, \"userName\": \"Caitlen1882\" } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001005001, \"attr\": { \"6\": \"270000\", \"1005\": \"0\", \"1009\": \"1000\", \"1017\": \"1000\", \"1018\": \"1000\", \"4\": \"1335000\" }, \"roleSkin\": { \"id\": 2001005003 }, \"weaponSkin\": { \"id\": 115000001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 10500 } ], \"troopId\": 10500 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001005001, \"statistic\": { \"5\": \"0\", \"19\": \"48496\", \"36\": \"755\", \"14\": \"9732\", \"40\": \"0\", \"34\": \"6\", \"31\": \"1\", \"25\": \"14283\", \"1\": \"13\", \"39\": \"0\", \"33\": \"0\", \"37\": \"547\", \"16\": \"880\", \"10\": \"9\", \"17\": \"0\", \"2\": \"4\", \"29\": \"1\", \"13\": \"0\", \"6\": \"9732\", \"28\": \"200\", \"23\": \"0\", \"35\": \"32057\", \"26\": \"6053\", \"38\": \"547\", \"21\": \"2453\", \"24\": \"0\", \"15\": \"0\", \"3\": \"7\", \"30\": \"200\", \"11\": \"9\", \"22\": \"34215\", \"12\": \"0\", \"8\": \"0\", \"32\": \"0\", \"27\": \"0\", \"18\": \"0\", \"7\": \"0\", \"9\": \"4\", \"20\": \"22607\", \"4\": \"48496\" }, \"bd\": [ 20102054, 43925001, 43924001, 45006001, 40701001, 40709001, 50178001, 50192001, 43932001 ], \"out\": true, \"killMonsterId2Count\": { \"12011\": \"3\", \"14401\": \"6\" } } ], \"mvp\": true, \"gradeScore\": 11000, \"userStatistic\": { \"6\": \"1416\", \"9\": \"6149\", \"3\": \"0\", \"4\": \"0\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 30004, \"head\": { }, \"userName\": \"Paticia018\" } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001001001, \"level\": 12, \"attr\": { \"1009\": \"940\", \"1017\": \"1060\", \"1018\": \"1060\", \"4\": \"1970000\", \"6\": \"488000\", \"1005\": \"0\" }, \"roleSkin\": { \"id\": 2001001001 }, \"weaponSkin\": { \"id\": 111000001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 10113 } ], \"troopId\": 10013 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001001001, \"statistic\": { \"2\": \"4\", \"13\": \"0\", \"11\": \"5\", \"39\": \"0\", \"1\": \"9\", \"31\": \"69\", \"29\": \"69\", \"7\": \"0\", \"19\": \"15840\", \"15\": \"0\", \"16\": \"1213\", \"3\": \"5\", \"35\": \"43869\", \"26\": \"3780\", \"27\": \"0\", \"4\": \"15840\", \"24\": \"0\", \"12\": \"1\", \"28\": \"1360\", \"36\": \"3000\", \"10\": \"6\", \"22\": \"14452\", \"5\": \"0\", \"40\": \"0\", \"33\": \"0\", \"18\": \"0\", \"25\": \"1391\", \"17\": \"0\", \"20\": \"10070\", \"38\": \"898\", \"34\": \"9\", \"6\": \"26880\", \"30\": \"1360\", \"9\": \"3\", \"37\": \"898\", \"14\": \"26880\", \"32\": \"0\", \"23\": \"0\", \"8\": \"0\", \"21\": \"169\" }, \"bd\": [ 20204014, 45001001, 50124001, 50186001, 50188001, 50157001, 45002001, 43910001, 50194001 ], \"out\": true, \"killMonsterId2Count\": { \"12011\": \"5\", \"13031\": \"1\" } } ], \"gradeScore\": 8100, \"userStatistic\": { \"3\": \"0\", \"4\": \"0\", \"6\": \"1092\", \"9\": \"6070\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 30007, \"head\": { }, \"userName\": \"Loyce2026\" } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001006001, \"attr\": { \"14\": \"0\", \"53\": \"20000\", \"50\": \"1000\", \"4\": \"1200000\", \"13\": \"0\", \"3\": \"1200000\", \"6\": \"795000\", \"9\": \"1000\", \"5\": \"795000\", \"51\": \"1000\" }, \"roleSkin\": { \"id\": 2001006003 }, \"weaponSkin\": { \"id\": 116000001, \"variantIdx\": -1 }, \"bdIdList\": [ 20702061, 21001061, 21202061, 20203061, 20204061, 20402061 ] } ] }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001006001, \"statistic\": { \"14\": \"35547\", \"27\": \"0\", \"38\": \"1314\", \"4\": \"86445\", \"16\": \"1995\", \"31\": \"139\", \"13\": \"0\", \"37\": \"1359\", \"29\": \"139\", \"22\": \"79606\", \"30\": \"7394\", \"17\": \"0\", \"19\": \"86445\", \"10\": \"20\", \"25\": \"2597\", \"23\": \"0\", \"12\": \"1\", \"28\": \"7394\", \"34\": \"28\", \"20\": \"43429\", \"11\": \"19\", \"1\": \"35\", \"3\": \"5\", \"32\": \"0\", \"7\": \"0\", \"5\": \"0\", \"33\": \"0\", \"9\": \"15\", \"24\": \"21\", \"35\": \"49948\", \"18\": \"0\", \"8\": \"5\", \"6\": \"35547\", \"36\": \"593\", \"39\": \"28\", \"15\": \"0\", \"2\": \"4\", \"40\": \"45\", \"26\": \"6076\", \"21\": \"8939\" }, \"bd\": [ 21001061, 43931001, 50193001, 50116001, 50157001, 50104001, 43910001, 50123001, 45002001 ], \"out\": true, \"killMonsterId2Count\": { \"13031\": \"1\", \"14511\": \"1\", \"12011\": \"4\", \"14401\": \"14\" } } ], \"exp\": 150, \"reward\": { \"23\": 100, \"2\": 30, \"5\": 150 }, \"mvp\": true, \"gradeScore\": 13600, \"userStatistic\": { \"4\": \"0\", \"6\": \"5604\", \"1\": \"904434\", \"2\": \"0\", \"9\": \"9086\", \"3\": \"0\" } }, \"camp\": 1, \"userBaseSimpleShow\": { \"userId\": 2147483716, \"head\": { \"headId\": 10001, \"frameId\": 20001, \"chatBubbleId\": 40001, \"profileCardId\": 30001 }, \"userName\": \"云老十\", \"level\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001001001, \"level\": 3, \"attr\": { \"6\": \"319000\", \"1005\": \"0\", \"1009\": \"1030\", \"1017\": \"900\", \"1018\": \"900\", \"4\": \"1288000\" }, \"roleSkin\": { \"id\": 2001001001 }, \"weaponSkin\": { \"id\": 111000001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 10104 } ], \"troopId\": 10104 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001001001, \"statistic\": { \"10\": \"4\", \"23\": \"0\", \"4\": \"24935\", \"27\": \"0\", \"19\": \"24935\", \"30\": \"1726\", \"11\": \"2\", \"31\": \"43\", \"14\": \"5679\", \"8\": \"0\", \"37\": \"829\", \"12\": \"2\", \"39\": \"0\", \"24\": \"0\", \"25\": \"9246\", \"21\": \"1503\", \"5\": \"0\", \"32\": \"0\", \"18\": \"0\", \"33\": \"0\", \"35\": \"35006\", \"36\": \"2465\", \"38\": \"829\", \"3\": \"4\", \"9\": \"5\", \"13\": \"0\", \"34\": \"8\", \"17\": \"0\", \"7\": \"0\", \"29\": \"43\", \"16\": \"1071\", \"40\": \"0\", \"15\": \"0\", \"28\": \"1726\", \"22\": \"15689\", \"20\": \"10339\", \"2\": \"1\", \"6\": \"5679\", \"26\": \"8238\", \"1\": \"9\" }, \"bd\": [ 21201014, 50188001, 43925001, 43924001, 40701001, 40709001, 50192001, 45004001, 45006001 ], \"out\": true, \"killMonsterId2Count\": { \"14401\": \"1\", \"12011\": \"1\", \"13031\": \"2\" } } ], \"gradeScore\": 8900, \"userStatistic\": { \"3\": \"0\", \"4\": \"0\", \"6\": \"1692\", \"1\": \"904434\", \"2\": \"0\", \"9\": \"7426\" } }, \"camp\": 1, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 30002, \"head\": { }, \"userName\": \"Furiosa1880\" } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001001001, \"level\": 2, \"attr\": { \"1018\": \"850\", \"4\": \"1212000\", \"6\": \"300000\", \"1005\": \"0\", \"1009\": \"1040\", \"1017\": \"850\" }, \"roleSkin\": { \"id\": 2001001001 }, \"weaponSkin\": { \"id\": 111000001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 10103 } ], \"troopId\": 10103 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001001001, \"statistic\": { \"39\": \"0\", \"10\": \"3\", \"12\": \"0\", \"7\": \"0\", \"21\": \"0\", \"22\": \"0\", \"8\": \"0\", \"2\": \"0\", \"32\": \"0\", \"13\": \"0\", \"30\": \"1930\", \"19\": \"0\", \"27\": \"0\", \"15\": \"0\", \"3\": \"0\", \"11\": \"3\", \"38\": \"940\", \"18\": \"0\", \"34\": \"3\", \"28\": \"1930\", \"24\": \"0\", \"40\": \"0\", \"26\": \"2905\", \"6\": \"0\", \"1\": \"3\", \"9\": \"0\", \"37\": \"940\", \"29\": \"145\", \"16\": \"1008\", \"17\": \"0\", \"23\": \"0\", \"20\": \"0\", \"14\": \"0\", \"36\": \"2330\", \"25\": \"0\", \"4\": \"0\", \"33\": \"0\", \"31\": \"145\", \"35\": \"38287\", \"5\": \"0\" }, \"bd\": [ 20102014, 50157001, 50188001, 45002001, 50124001, 45001001, 50186001, 43910001, 50176001 ], \"out\": true, \"killMonsterId2Count\": { \"14401\": \"1\", \"12011\": \"2\" } } ], \"gradeScore\": 8200, \"userStatistic\": { \"6\": \"72\", \"1\": \"904434\", \"2\": \"0\", \"9\": \"6666\", \"3\": \"0\", \"4\": \"0\" } }, \"camp\": 1, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 30003, \"head\": { }, \"userName\": \"Hallel2004\" } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001004001, \"level\": 6, \"attr\": { \"4\": \"1200000\", \"6\": \"405000\", \"1005\": \"0\", \"1009\": \"0\", \"1017\": \"1000\", \"1018\": \"1000\" }, \"roleSkin\": { \"id\": 2001004001 }, \"weaponSkin\": { \"id\": 114000001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 10407 } ], \"troopId\": 10407 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001004001, \"statistic\": { \"15\": \"0\", \"6\": \"8634\", \"23\": \"0\", \"3\": \"4\", \"26\": \"10914\", \"39\": \"0\", \"16\": \"5320\", \"9\": \"1\", \"24\": \"0\", \"4\": \"23203\", \"29\": \"0\", \"37\": \"1900\", \"30\": \"0\", \"21\": \"227\", \"11\": \"10\", \"18\": \"0\", \"20\": \"11990\", \"14\": \"8634\", \"38\": \"1900\", \"34\": \"11\", \"36\": \"6017\", \"27\": \"0\", \"28\": \"0\", \"40\": \"0\", \"32\": \"0\", \"12\": \"2\", \"1\": \"13\", \"31\": \"0\", \"33\": \"0\", \"10\": \"12\", \"22\": \"13098\", \"5\": \"0\", \"35\": \"135423\", \"25\": \"10108\", \"7\": \"0\", \"13\": \"0\", \"2\": \"4\", \"8\": \"0\", \"19\": \"23203\", \"17\": \"0\" }, \"bd\": [ 20305044, 43925001, 40701001, 45006001, 43924001, 45004001, 40709001, 50192001, 40710001 ], \"out\": true, \"killMonsterId2Count\": { \"12011\": \"4\", \"14401\": \"6\", \"13031\": \"2\" } } ], \"gradeScore\": 9000, \"userStatistic\": { \"3\": \"0\", \"4\": \"0\", \"6\": \"684\", \"9\": \"6132\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 30005, \"head\": { }, \"userName\": \"Thana03\" } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001002001, \"attr\": { \"1005\": \"0\", \"1009\": \"1000\", \"1017\": \"1000\", \"1018\": \"1000\", \"4\": \"1410000\", \"6\": \"705000\" }, \"roleSkin\": { \"id\": 2001002001 }, \"weaponSkin\": { \"id\": 112000001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 10200 } ], \"troopId\": 10200 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001002001, \"statistic\": { \"5\": \"0\", \"16\": \"827\", \"33\": \"0\", \"25\": \"0\", \"24\": \"0\", \"17\": \"0\", \"6\": \"38137\", \"21\": \"597\", \"34\": \"6\", \"27\": \"0\", \"2\": \"11\", \"8\": \"0\", \"23\": \"0\", \"15\": \"0\", \"31\": \"0\", \"39\": \"0\", \"32\": \"0\", \"10\": \"5\", \"4\": \"14600\", \"14\": \"38137\", \"18\": \"0\", \"40\": \"0\", \"35\": \"15920\", \"28\": \"0\", \"7\": \"0\", \"12\": \"0\", \"1\": \"6\", \"9\": \"1\", \"11\": \"5\", \"26\": \"5151\", \"36\": \"3232\", \"30\": \"0\", \"22\": \"14600\", \"38\": \"827\", \"13\": \"0\", \"19\": \"14600\", \"37\": \"827\", \"29\": \"0\", \"20\": \"8808\", \"3\": \"5\" }, \"bd\": [ 20701024, 44004001, 44206001, 44103001, 44002001, 44003001, 44104001, 44204001, 44101001 ], \"out\": true, \"killMonsterId2Count\": { \"12011\": \"5\" } } ], \"gradeScore\": 6100, \"userStatistic\": { \"4\": \"0\", \"6\": \"420\", \"9\": \"5326\", \"3\": \"0\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 30006, \"head\": { }, \"userName\": \"Trinka1921\" } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001001001, \"level\": 8, \"attr\": { \"4\": \"1667000\", \"6\": \"413000\", \"1005\": \"0\", \"1009\": \"980\", \"1017\": \"1020\", \"1018\": \"1020\" }, \"roleSkin\": { \"id\": 2001001001 }, \"weaponSkin\": { \"id\": 111000001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 10109 } ], \"troopId\": 10109 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001001001, \"statistic\": { \"22\": \"15594\", \"15\": \"0\", \"23\": \"0\", \"27\": \"0\", \"4\": \"43744\", \"1\": \"15\", \"21\": \"310\", \"33\": \"0\", \"16\": \"1473\", \"35\": \"49009\", \"25\": \"28151\", \"36\": \"3094\", \"9\": \"7\", \"20\": \"22198\", \"14\": \"11447\", \"29\": \"3\", \"11\": \"6\", \"30\": \"150\", \"3\": \"3\", \"31\": \"3\", \"10\": \"8\", \"24\": \"0\", \"34\": \"8\", \"8\": \"0\", \"7\": \"0\", \"18\": \"0\", \"12\": \"2\", \"26\": \"10284\", \"2\": \"2\", \"6\": \"11447\", \"37\": \"1067\", \"17\": \"0\", \"40\": \"0\", \"5\": \"0\", \"19\": \"43744\", \"38\": \"1067\", \"39\": \"0\", \"32\": \"0\", \"28\": \"150\", \"13\": \"0\" }, \"bd\": [ 20102014, 45006001, 43924001, 40701001, 50178001, 40709001, 40708001, 43925001, 43932001 ], \"out\": true, \"killMonsterId2Count\": { \"13031\": \"2\", \"12011\": \"6\" } } ], \"gradeScore\": 9900, \"userStatistic\": { \"9\": \"7010\", \"3\": \"0\", \"4\": \"0\", \"6\": \"2388\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 30008, \"head\": { }, \"userName\": \"Jyniah075\" } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001010001, \"level\": 11, \"attr\": { \"1017\": \"1050\", \"1018\": \"1050\", \"4\": \"2000000\", \"6\": \"375000\", \"1005\": \"0\", \"1009\": \"900\" }, \"roleSkin\": { \"id\": 2001010001 }, \"weaponSkin\": { \"id\": 113001001 }, \"bdIdList\": [ 50016001 ], \"aiBehaviorId\": 11012 } ], \"troopId\": 11012 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001010001, \"statistic\": { \"18\": \"0\", \"6\": \"31730\", \"20\": \"2064\", \"38\": \"175\", \"10\": \"2\", \"19\": \"8755\", \"17\": \"0\", \"29\": \"68\", \"5\": \"0\", \"8\": \"0\", \"27\": \"0\", \"30\": \"5239\", \"15\": \"0\", \"35\": \"12205\", \"32\": \"0\", \"13\": \"0\", \"14\": \"31730\", \"25\": \"0\", \"34\": \"2\", \"3\": \"0\", \"37\": \"175\", \"23\": \"0\", \"39\": \"0\", \"40\": \"0\", \"21\": \"713\", \"26\": \"5261\", \"22\": \"8755\", \"28\": \"5239\", \"4\": \"8755\", \"36\": \"304\", \"12\": \"0\", \"7\": \"0\", \"1\": \"2\", \"31\": \"68\", \"11\": \"2\", \"9\": \"0\", \"33\": \"0\", \"16\": \"950\", \"2\": \"14\", \"24\": \"0\" }, \"bd\": [ 20301104, 44004001, 44206001, 44002001, 44103001, 44101001, 44204001, 44003001, 44104001 ], \"out\": true, \"killMonsterId2Count\": { \"12011\": \"2\" } } ], \"gradeScore\": 3600, \"userStatistic\": { \"1\": \"904434\", \"2\": \"0\", \"9\": \"6083\", \"3\": \"0\", \"4\": \"0\", \"6\": \"48\" } }, \"camp\": 1, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 30001, \"head\": { }, \"userName\": \"Amarylis004\" } } ], \"settleTime\": \"1747881447068\", \"roomType\": 1, \"campStatistic\": { \"1\": { \"statistic\": { \"3\": \"1\", \"5\": \"2\", \"2\": \"9512\" } }, \"2\": { \"statistic\": { \"2\": \"6900\" } } }, \"duringTime\": 904434, \"settlementGuid\": \"16609650449481\" } } ";
			num = 40004;
			break;
		case 4101:
			json = "{ \"settlementGuid\": \"21248553989388\", \"roomSettlement\": { \"mapId\": 50024001, \"battleType\": 2, \"settleShowUsers\": [ { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001001001, \"level\": 1, \"attr\": { \"1018\": \"1000\", \"1005\": \"0\", \"9\": \"1000\", \"14\": \"0\", \"13\": \"0\", \"3\": \"1465000\", \"6\": \"379000\", \"53\": \"50000\", \"4\": \"1465000\", \"5\": \"375000\", \"1009\": \"950\", \"51\": \"1000\", \"50\": \"1000\", \"1017\": \"1000\" }, \"roleSkin\": { \"id\": 2001001001 }, \"weaponSkin\": { \"id\": 111000001, \"variantIdx\": -1 }, \"bdIdList\": [ 43983001, 20405104, 21502102, 20701134, 20104034, 21301092, 50192001, 43966001, 43976001, 20701133, 21202133, 21202042, 20601091, 40706001, 21502104, 20501043, 43952001, 20302021, 21202041, 43954001, 20705124, 20706024, 20702031, 21503032, 43910001, 43950001, 50178001, 20203124, 20402064, 20401111, 20402054, 20102014, 20702034, 21301102, 21502101, 20602081, 21602114, 20101013, 50197001, 21401084, 20401113, 20801113, 20501044, 20203033, 41013001, 43940001, 20802033, 43953001, 20706021, 20102011, 20204012, 43974001, 43986001, 43987001, 20301083, 20702064, 20101042, 20305093, 20701101, 20203123, 20704011, 21402091, 50193001, 20601092, 43997001, 43961001, 50198001, 43984001, 21502103, 20302124, 20705123, 20102053, 45017001, 43964001, 20701021, 21503031, 43934001, 43960001, 43951001, 21001132, 43993001, 45009001, 43956001, 45013001, 43947001, 40710001, 20704042, 20502094, 20707051, 21202043, 20305094, 20501053, 40709001, 20203064, 20402061, 20704014, 20502133, 43924001, 43906001, 43968001, 20802034, 20601093, 20702091, 41008001, 20401082, 20101023, 20501042, 20802032, 43995001, 20104031, 43970001, 20301081, 20401081, 20902122, 20706023, 20101021, 20202022, 20202023, 50116001, 20602082, 21601082, 20302121, 21501113, 20101043, 21202044, 20801051, 43926001, 43201001, 20301101, 20102012, 20204014, 50176001, 43975001, 43980001, 21301094, 20101011, 20204013, 21001134, 43979001, 43945001, 20405103, 21401081, 20702062, 20501054, 50196001, 43909001, 21301034, 21402092, 43994001, 20701103, 20602083, 20501122, 21001064, 20104011, 41007001, 20402062, 20203034, 20707054, 43965001, 20701102, 21301104, 21401131, 20801042, 21503033, 41010001, 20701131, 20104033, 20802031, 45015001, 45011001, 21601084, 21202064, 21602111, 43967001, 21501111, 20502131, 21401132, 50186001, 50194001, 20301082, 20404082, 21202061, 20401114, 20101044, 20305042, 50195001, 40707001, 20405102, 21401083, 20204062, 43996001, 43962001, 20101041, 20502091, 43992001, 43973001, 20405101, 21501112, 20104013, 21001133, 20101014, 20702033, 50104001, 41009001, 43989001, 20404084, 20101012, 21501114, 20202021, 20701132, 20704043, 45010001, 21201013, 20502134, 20302054, 43985001, 20501121, 20501123, 20202024, 20701023, 21301093, 43991001, 21601083, 21001063, 20704013, 21202134, 20305044, 21402094, 20203122, 20902124, 20101024, 20305041, 20704044, 20501052, 43933001, 43971001, 20401084, 20801112, 20706022, 20702093, 20104114, 21503034, 20305091, 45008001, 43982001, 40712001, 40714001, 20301102, 21301033, 43942001, 21001024, 20707052, 43912001, 43932001, 43978001, 20203121, 20204064, 20302023, 43990001, 20302022, 20501041, 21301091, 43946001, 20501124, 20902121, 20902123, 20204063, 43998001, 43925001, 20502093, 20501051, 43955001, 20702063, 20302024, 21201011, 21201012, 20801044, 20104111, 20102013, 20202134, 41001001, 43941001, 40701001, 21301101, 21001061, 20102051, 21001062, 20101022, 20204011, 20707053, 43981001, 20705121, 43963001, 20702092, 20401083, 20102122, 20104113, 20701024, 20502132, 20801052, 20801053, 20801054, 20102124, 20203063, 20204061, 20104014, 20402052, 45012001, 43935001, 20104012, 20305043, 45004001, 43988001, 40713001, 20701104, 20702061, 21602113, 45016001, 43931001, 50123001, 20301103, 21401082, 20402063, 20202132, 20301104, 21402112, 21201014, 21001131, 21602112, 20302051, 43922001, 41012001, 20203062, 21402113, 20202133, 20102054, 21401133, 20702032, 21301031, 50157001, 43944001, 21601081, 20801111, 20704012, 20702094, 20102052, 20402051, 43957001, 41011001, 20602084, 20705122, 20104032, 50124001, 20301084, 20102121, 21202132, 21401134, 21402093, 50166001, 40708001, 20302122, 20302123, 21301032, 20502092, 41002001, 20802104, 20203061, 21402114, 20701022, 20801041, 20801043, 20302053, 20802102, 20802103, 21202062, 21202063, 21001021, 40711001, 45014001, 50188001, 20203031, 20404081, 20404083, 20104112, 20202131, 21202131, 21301103, 20102123, 21001023, 50173001, 20801114, 21001022, 20305092, 20601094, 20402053, 43972001, 21402111, 20302052, 50199001, 43943001, 20802101, 20401112, 20704041, 20203032 ], \"aiBehaviorId\": 10102 } ] }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001001001, \"statistic\": { \"4\": \"0\", \"7\": \"0\", \"5\": \"0\", \"48\": \"0\", \"18\": \"0\", \"26\": \"1\", \"40\": \"0\", \"25\": \"0\", \"51\": \"0\", \"2\": \"0\", \"35\": \"0\", \"27\": \"0\", \"42\": \"0\", \"11\": \"0\", \"6\": \"0\", \"28\": \"0\", \"31\": \"0\", \"30\": \"0\", \"52\": \"0\", \"10\": \"0\", \"3\": \"0\", \"54\": \"0\", \"1\": \"0\", \"47\": \"0\", \"24\": \"0\", \"22\": \"0\", \"45\": \"0\", \"36\": \"0\", \"37\": \"0\", \"53\": \"0\", \"41\": \"0\", \"17\": \"0\", \"43\": \"0\", \"8\": \"0\", \"15\": \"0\", \"14\": \"0\", \"46\": \"0\", \"20\": \"0\", \"38\": \"0\", \"9\": \"0\", \"34\": \"0\", \"19\": \"0\", \"39\": \"0\", \"21\": \"0\", \"44\": \"0\", \"12\": \"0\", \"16\": \"0\", \"49\": \"0\", \"33\": \"0\", \"13\": \"0\", \"32\": \"0\", \"23\": \"0\", \"50\": \"0\", \"29\": \"0\" }, \"bd\": [ 0 ], \"out\": true } ], \"reward\": { \"1\": 0, \"7\": 0 }, \"gradeScore\": 7500, \"userStatistic\": { \"12\": \"1220\", \"10\": \"10201\", \"18\": \"1240\", \"1\": \"3025\", \"14\": \"380\", \"25\": \"1\", \"2\": \"0\", \"16\": \"0\", \"17\": \"0\", \"13\": \"1240\", \"11\": \"10201\", \"19\": \"10201\", \"9\": \"500\", \"15\": \"20\" } }, \"camp\": 1, \"userBaseSimpleShow\": { \"userId\": 2080375081, \"head\": { \"headId\": 10001, \"frameId\": 20001, \"chatBubbleId\": 40001, \"profileCardId\": 30001, \"honorificId\": 50001, \"loadingBorderId\": 60001, \"nameplateId\": 70001 }, \"userName\": \"Diamond12s\", \"level\": 1, \"dan\": 10201 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001003001, \"attr\": { \"4\": \"1350000\", \"6\": \"1800000\", \"1005\": \"0\", \"1009\": \"1000\", \"1017\": \"1000\", \"1018\": \"1000\" }, \"roleSkin\": { \"id\": 2001003001 }, \"weaponSkin\": { \"id\": 113000001 }, \"bdIdList\": [ 50016007, 80291071 ], \"aiBehaviorId\": 10300 } ], \"troopId\": 10300 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001003001, \"statistic\": { \"45\": \"0\", \"23\": \"0\", \"10\": \"0\", \"21\": \"0\", \"30\": \"0\", \"6\": \"0\", \"39\": \"0\", \"37\": \"0\", \"28\": \"0\", \"5\": \"0\", \"31\": \"0\", \"3\": \"0\", \"41\": \"0\", \"25\": \"0\", \"36\": \"0\", \"29\": \"0\", \"46\": \"0\", \"20\": \"0\", \"18\": \"0\", \"7\": \"0\", \"13\": \"0\", \"15\": \"0\", \"44\": \"0\", \"11\": \"0\", \"34\": \"0\", \"52\": \"0\", \"43\": \"0\", \"50\": \"0\", \"48\": \"0\", \"12\": \"0\", \"47\": \"0\", \"54\": \"0\", \"35\": \"0\", \"22\": \"0\", \"14\": \"0\", \"32\": \"0\", \"49\": \"0\", \"40\": \"0\", \"51\": \"0\", \"1\": \"0\", \"2\": \"0\", \"8\": \"0\", \"17\": \"0\", \"42\": \"0\", \"24\": \"0\", \"26\": \"3\", \"53\": \"0\", \"33\": \"0\", \"16\": \"0\", \"4\": \"0\", \"9\": \"0\", \"38\": \"0\", \"19\": \"0\", \"27\": \"0\" }, \"bd\": [ 0, 43950001 ], \"out\": true } ], \"gradeScore\": 7500, \"userStatistic\": { \"1\": \"3025\", \"2\": \"0\", \"9\": \"500\", \"25\": \"1\" } }, \"camp\": 1, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20003, \"head\": { }, \"userName\": \"hill5xc\", \"dan\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001011001, \"attr\": { \"1017\": \"1000\", \"1018\": \"1000\", \"4\": \"1200000\", \"6\": \"205000\", \"1005\": \"0\", \"1009\": \"0\" }, \"roleSkin\": { \"id\": 2001011001 }, \"weaponSkin\": { \"id\": 114001001 }, \"bdIdList\": [ 50016007, 80291071 ], \"aiBehaviorId\": 11100 } ], \"troopId\": 11100 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001011001, \"statistic\": { \"47\": \"0\", \"38\": \"0\", \"8\": \"0\", \"37\": \"0\", \"39\": \"0\", \"19\": \"0\", \"36\": \"0\", \"5\": \"0\", \"18\": \"0\", \"54\": \"0\", \"26\": \"55\", \"40\": \"0\", \"9\": \"0\", \"6\": \"0\", \"25\": \"0\", \"10\": \"0\", \"32\": \"0\", \"22\": \"0\", \"13\": \"0\", \"46\": \"0\", \"48\": \"0\", \"29\": \"0\", \"16\": \"0\", \"2\": \"0\", \"51\": \"0\", \"27\": \"0\", \"7\": \"0\", \"49\": \"0\", \"20\": \"0\", \"23\": \"0\", \"11\": \"0\", \"41\": \"0\", \"33\": \"0\", \"34\": \"0\", \"30\": \"0\", \"53\": \"0\", \"14\": \"0\", \"44\": \"0\", \"42\": \"0\", \"21\": \"0\", \"45\": \"0\", \"31\": \"0\", \"43\": \"0\", \"35\": \"0\", \"28\": \"0\", \"3\": \"0\", \"15\": \"0\", \"1\": \"0\", \"50\": \"0\", \"24\": \"0\", \"17\": \"0\", \"12\": \"0\", \"52\": \"0\", \"4\": \"0\" }, \"bd\": [ 20104114 ], \"out\": true } ], \"mvp\": true, \"gradeScore\": 6000, \"userStatistic\": { \"1\": \"3025\", \"2\": \"0\", \"9\": \"500\", \"25\": \"2\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20004, \"head\": { }, \"userName\": \"root5hP\", \"dan\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001002001, \"attr\": { \"6\": \"200000\", \"1005\": \"0\", \"1009\": \"1000\", \"1017\": \"1000\", \"1018\": \"1000\", \"4\": \"1500000\" }, \"roleSkin\": { \"id\": 2001002001 }, \"weaponSkin\": { \"id\": 112000001 }, \"bdIdList\": [ 50016007, 80291071 ], \"aiBehaviorId\": 10200 } ], \"troopId\": 10200 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001002001, \"statistic\": { \"48\": \"0\", \"52\": \"0\", \"32\": \"0\", \"24\": \"0\", \"21\": \"0\", \"2\": \"0\", \"36\": \"0\", \"38\": \"0\", \"22\": \"0\", \"51\": \"0\", \"7\": \"0\", \"5\": \"0\", \"25\": \"0\", \"49\": \"0\", \"45\": \"0\", \"29\": \"0\", \"12\": \"0\", \"6\": \"0\", \"3\": \"0\", \"9\": \"0\", \"4\": \"0\", \"27\": \"0\", \"16\": \"0\", \"15\": \"0\", \"33\": \"0\", \"10\": \"0\", \"11\": \"0\", \"19\": \"0\", \"41\": \"0\", \"14\": \"0\", \"35\": \"0\", \"37\": \"0\", \"54\": \"0\", \"26\": \"4\", \"30\": \"0\", \"18\": \"0\", \"53\": \"0\", \"20\": \"0\", \"43\": \"0\", \"31\": \"0\", \"13\": \"0\", \"44\": \"0\", \"1\": \"0\", \"50\": \"0\", \"42\": \"0\", \"23\": \"0\", \"47\": \"0\", \"17\": \"0\", \"40\": \"0\", \"46\": \"0\", \"28\": \"0\", \"8\": \"0\", \"39\": \"0\", \"34\": \"0\" }, \"bd\": [ 0, 50186001 ], \"out\": true } ], \"gradeScore\": 6000, \"userStatistic\": { \"2\": \"0\", \"9\": \"500\", \"25\": \"1\", \"1\": \"3025\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20005, \"head\": { }, \"userName\": \"AirKosong9xs\", \"dan\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001008001, \"attr\": { \"1005\": \"0\", \"1009\": \"1000\", \"1017\": \"1000\", \"1018\": \"1000\", \"4\": \"1450000\", \"6\": \"450000\" }, \"roleSkin\": { \"id\": 2001008001 }, \"weaponSkin\": { \"id\": 111002001 }, \"bdIdList\": [ 50016007, 80291071 ], \"aiBehaviorId\": 10800 } ], \"troopId\": 10800 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001008001, \"statistic\": { \"3\": \"0\", \"34\": \"0\", \"2\": \"0\", \"5\": \"0\", \"15\": \"0\", \"49\": \"0\", \"46\": \"0\", \"27\": \"0\", \"18\": \"0\", \"10\": \"0\", \"41\": \"0\", \"6\": \"0\", \"11\": \"0\", \"47\": \"0\", \"39\": \"0\", \"45\": \"0\", \"8\": \"0\", \"21\": \"0\", \"24\": \"0\", \"40\": \"0\", \"53\": \"0\", \"16\": \"0\", \"38\": \"0\", \"31\": \"0\", \"52\": \"0\", \"33\": \"0\", \"23\": \"0\", \"32\": \"0\", \"26\": \"36\", \"42\": \"0\", \"22\": \"0\", \"17\": \"0\", \"37\": \"0\", \"43\": \"0\", \"51\": \"0\", \"29\": \"0\", \"48\": \"0\", \"54\": \"0\", \"9\": \"0\", \"20\": \"0\", \"1\": \"0\", \"19\": \"0\", \"50\": \"0\", \"36\": \"0\", \"25\": \"0\", \"30\": \"0\", \"7\": \"0\", \"12\": \"0\", \"14\": \"0\", \"4\": \"0\", \"44\": \"0\", \"13\": \"0\", \"35\": \"0\", \"28\": \"0\" }, \"bd\": [ 20401084 ], \"out\": true } ], \"gradeScore\": 6000, \"userStatistic\": { \"25\": \"2\", \"1\": \"3025\", \"2\": \"0\", \"9\": \"500\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20006, \"head\": { }, \"userName\": \"Biotite5Bz\", \"dan\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001009001, \"attr\": { \"6\": \"150000\", \"1005\": \"0\", \"1009\": \"1000\", \"1017\": \"1000\", \"1018\": \"1000\", \"4\": \"1550000\" }, \"roleSkin\": { \"id\": 2001009001 }, \"weaponSkin\": { \"id\": 112001001 }, \"bdIdList\": [ 50016007, 80291071 ], \"aiBehaviorId\": 10900 } ], \"troopId\": 10900 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001009001, \"statistic\": { \"30\": \"0\", \"29\": \"0\", \"25\": \"0\", \"17\": \"0\", \"4\": \"0\", \"51\": \"0\", \"24\": \"0\", \"23\": \"0\", \"31\": \"0\", \"18\": \"0\", \"16\": \"0\", \"53\": \"0\", \"35\": \"0\", \"3\": \"0\", \"11\": \"0\", \"1\": \"0\", \"37\": \"0\", \"13\": \"0\", \"50\": \"0\", \"44\": \"0\", \"41\": \"0\", \"47\": \"0\", \"48\": \"0\", \"42\": \"0\", \"26\": \"93\", \"54\": \"0\", \"10\": \"0\", \"21\": \"0\", \"45\": \"0\", \"7\": \"0\", \"19\": \"0\", \"28\": \"0\", \"40\": \"0\", \"5\": \"0\", \"15\": \"0\", \"9\": \"0\", \"22\": \"0\", \"20\": \"0\", \"43\": \"0\", \"8\": \"0\", \"12\": \"0\", \"2\": \"0\", \"49\": \"0\", \"33\": \"0\", \"46\": \"0\", \"52\": \"0\", \"14\": \"0\", \"6\": \"0\", \"34\": \"0\", \"38\": \"0\", \"32\": \"0\", \"36\": \"0\", \"27\": \"0\", \"39\": \"0\" }, \"bd\": [ 20702094 ], \"out\": true } ], \"gradeScore\": 6000, \"userStatistic\": { \"2\": \"0\", \"9\": \"500\", \"25\": \"2\", \"1\": \"3025\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20008, \"head\": { }, \"userName\": \"rutile5jr\", \"dan\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001004001, \"attr\": { \"1009\": \"0\", \"1017\": \"1000\", \"1018\": \"1000\", \"4\": \"1000000\", \"6\": \"405000\", \"1005\": \"0\" }, \"roleSkin\": { \"id\": 2001004001 }, \"weaponSkin\": { \"id\": 114000001 }, \"bdIdList\": [ 50016007, 80291071 ], \"aiBehaviorId\": 10400 } ], \"troopId\": 10400 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001004001, \"statistic\": { \"23\": \"0\", \"42\": \"0\", \"7\": \"0\", \"26\": \"3\", \"44\": \"0\", \"28\": \"0\", \"5\": \"0\", \"52\": \"0\", \"46\": \"0\", \"39\": \"0\", \"19\": \"0\", \"3\": \"0\", \"25\": \"0\", \"13\": \"0\", \"21\": \"0\", \"49\": \"0\", \"27\": \"0\", \"12\": \"0\", \"50\": \"0\", \"22\": \"0\", \"24\": \"0\", \"35\": \"0\", \"6\": \"0\", \"40\": \"0\", \"53\": \"0\", \"51\": \"0\", \"34\": \"0\", \"8\": \"0\", \"9\": \"0\", \"29\": \"0\", \"15\": \"0\", \"36\": \"0\", \"1\": \"0\", \"31\": \"0\", \"14\": \"0\", \"38\": \"0\", \"10\": \"0\", \"18\": \"0\", \"45\": \"0\", \"47\": \"0\", \"54\": \"0\", \"33\": \"0\", \"37\": \"0\", \"2\": \"0\", \"16\": \"0\", \"11\": \"0\", \"43\": \"0\", \"41\": \"0\", \"30\": \"0\", \"17\": \"0\", \"48\": \"0\", \"32\": \"0\", \"20\": \"0\", \"4\": \"0\" }, \"bd\": [ 0, 43950001 ], \"out\": true } ], \"gradeScore\": 7500, \"userStatistic\": { \"9\": \"500\", \"25\": \"1\", \"1\": \"3025\", \"2\": \"0\" } }, \"camp\": 1, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20001, \"head\": { }, \"userName\": \"Banker70Q\", \"dan\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001002001, \"attr\": { \"1017\": \"1000\", \"1018\": \"1000\", \"4\": \"1500000\", \"6\": \"200000\", \"1005\": \"0\", \"1009\": \"1000\" }, \"roleSkin\": { \"id\": 2001002001 }, \"weaponSkin\": { \"id\": 112000001 }, \"bdIdList\": [ 50016007, 80291071 ], \"aiBehaviorId\": 10200 } ], \"troopId\": 10200 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001002001, \"statistic\": { \"4\": \"0\", \"47\": \"0\", \"39\": \"0\", \"8\": \"0\", \"43\": \"0\", \"50\": \"0\", \"21\": \"0\", \"11\": \"0\", \"23\": \"0\", \"12\": \"0\", \"13\": \"0\", \"17\": \"0\", \"26\": \"100\", \"51\": \"0\", \"2\": \"0\", \"7\": \"0\", \"44\": \"0\", \"9\": \"0\", \"46\": \"0\", \"10\": \"0\", \"35\": \"0\", \"45\": \"0\", \"49\": \"0\", \"28\": \"0\", \"6\": \"0\", \"25\": \"0\", \"36\": \"0\", \"18\": \"0\", \"54\": \"0\", \"48\": \"0\", \"38\": \"0\", \"34\": \"0\", \"42\": \"0\", \"52\": \"0\", \"22\": \"0\", \"3\": \"0\", \"33\": \"0\", \"29\": \"0\", \"20\": \"0\", \"27\": \"0\", \"16\": \"0\", \"41\": \"0\", \"30\": \"0\", \"40\": \"0\", \"5\": \"0\", \"19\": \"0\", \"37\": \"0\", \"31\": \"0\", \"32\": \"0\", \"53\": \"0\", \"14\": \"0\", \"15\": \"0\", \"24\": \"0\", \"1\": \"0\" }, \"bd\": [ 20701024 ], \"out\": true } ], \"gradeScore\": 7500, \"userStatistic\": { \"25\": \"2\", \"1\": \"3025\", \"2\": \"0\", \"9\": \"500\" } }, \"camp\": 1, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20002, \"head\": { }, \"userName\": \"Cinnabar3em\", \"dan\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001011001, \"attr\": { \"6\": \"205000\", \"1005\": \"0\", \"1009\": \"0\", \"1017\": \"1000\", \"1018\": \"1000\", \"4\": \"1200000\" }, \"roleSkin\": { \"id\": 2001011001 }, \"weaponSkin\": { \"id\": 114001001 }, \"bdIdList\": [ 50016007, 80291071 ], \"aiBehaviorId\": 11100 } ], \"troopId\": 11100 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001011001, \"statistic\": { \"36\": \"0\", \"22\": \"0\", \"11\": \"0\", \"46\": \"0\", \"17\": \"0\", \"54\": \"0\", \"10\": \"0\", \"3\": \"0\", \"40\": \"0\", \"4\": \"0\", \"39\": \"0\", \"48\": \"0\", \"18\": \"0\", \"32\": \"0\", \"14\": \"0\", \"37\": \"0\", \"42\": \"0\", \"5\": \"0\", \"44\": \"0\", \"25\": \"0\", \"43\": \"0\", \"38\": \"0\", \"23\": \"0\", \"24\": \"0\", \"28\": \"0\", \"31\": \"0\", \"16\": \"0\", \"51\": \"0\", \"12\": \"0\", \"6\": \"0\", \"30\": \"0\", \"41\": \"0\", \"33\": \"0\", \"20\": \"0\", \"26\": \"56\", \"9\": \"0\", \"8\": \"0\", \"7\": \"0\", \"1\": \"0\", \"15\": \"0\", \"52\": \"0\", \"53\": \"0\", \"2\": \"0\", \"47\": \"0\", \"29\": \"0\", \"49\": \"0\", \"27\": \"0\", \"45\": \"0\", \"21\": \"0\", \"34\": \"0\", \"19\": \"0\", \"50\": \"0\", \"13\": \"0\", \"35\": \"0\" }, \"bd\": [ 21602114 ], \"out\": true } ], \"gradeScore\": 6000, \"userStatistic\": { \"9\": \"500\", \"25\": \"2\", \"1\": \"3025\", \"2\": \"0\" } }, \"camp\": 2, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20007, \"head\": { }, \"userName\": \"Olivine6sK\", \"dan\": 1 } }, { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001001001, \"attr\": { \"6\": \"375000\", \"1005\": \"0\", \"1009\": \"1000\", \"1017\": \"1000\", \"1018\": \"1000\", \"4\": \"1465000\" }, \"roleSkin\": { \"id\": 2001001001 }, \"weaponSkin\": { \"id\": 111000001 }, \"bdIdList\": [ 50016007, 80291071 ], \"aiBehaviorId\": 10100 } ], \"troopId\": 10100 }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001001001, \"statistic\": { \"2\": \"0\", \"33\": \"0\", \"34\": \"0\", \"24\": \"0\", \"17\": \"0\", \"16\": \"0\", \"31\": \"0\", \"47\": \"0\", \"30\": \"0\", \"40\": \"0\", \"54\": \"0\", \"44\": \"0\", \"7\": \"0\", \"35\": \"0\", \"10\": \"0\", \"53\": \"0\", \"29\": \"0\", \"22\": \"0\", \"26\": \"81\", \"15\": \"0\", \"18\": \"0\", \"1\": \"0\", \"42\": \"0\", \"14\": \"0\", \"51\": \"0\", \"50\": \"0\", \"52\": \"0\", \"28\": \"0\", \"41\": \"0\", \"21\": \"0\", \"9\": \"0\", \"39\": \"0\", \"12\": \"0\", \"4\": \"0\", \"19\": \"0\", \"49\": \"0\", \"20\": \"0\", \"37\": \"0\", \"13\": \"0\", \"38\": \"0\", \"6\": \"0\", \"45\": \"0\", \"43\": \"0\", \"25\": \"0\", \"46\": \"0\", \"8\": \"0\", \"32\": \"0\", \"36\": \"0\", \"48\": \"0\", \"23\": \"0\", \"3\": \"0\", \"5\": \"0\", \"27\": \"0\", \"11\": \"0\" }, \"bd\": [ 20102014 ], \"out\": true } ], \"mvp\": true, \"gradeScore\": 7500, \"userStatistic\": { \"25\": \"2\", \"1\": \"3025\", \"2\": \"0\", \"9\": \"500\" } }, \"camp\": 1, \"isAi\": true, \"userBaseSimpleShow\": { \"userId\": 20000, \"head\": { }, \"userName\": \"Bed9eV\", \"dan\": 1 } } ], \"settleTime\": \"1766002164021\", \"roomType\": 99, \"campStatistic\": { \"1\": { \"statistic\": { \"2\": \"0\", \"8\": \"0\" } }, \"2\": { \"statistic\": { \"8\": \"0\", \"2\": \"0\" } } }, \"duringTime\": 3025, \"settlementGuid\": \"21248553989388\", \"mapGroupId\": -1, \"lobbyModeId\": 20004, \"battleId\": 418, \"winnerCamp\": 1 } }";
			num = 20004;
			break;
		default:
			json = "{ \"settlementGuid\": \"16594099132960\", \"roomSettlement\": { \"mapId\": 20211101, \"battleType\": 1, \"settleShowUsers\": [ { \"troop\": { \"rolesShowInfo\": [ { \"cfgId\": 2001001001, \"attr\": { \"3\": \"1515000\", \"9\": \"1000\", \"6\": \"375000\", \"51\": \"1000\", \"14\": \"0\", \"5\": \"375000\", \"13\": \"0\", \"53\": \"20000\", \"4\": \"1515000\", \"50\": \"1000\" }, \"roleSkin\": { \"id\": 2001001001 }, \"weaponSkin\": { \"id\": 111000001, \"variantIdx\": -1 }, \"bdIdList\": [ 21201011, 20101011, 20102011, 20104011, 20204011, 20704011 ] } ] }, \"userSettlement\": { \"role\": [ { \"roleId\": 2001001001, \"statistic\": { \"29\": \"14\", \"8\": \"0\", \"7\": \"0\", \"35\": \"0\", \"12\": \"0\", \"30\": \"218\", \"26\": \"104\", \"22\": \"0\", \"33\": \"0\", \"15\": \"0\", \"40\": \"0\", \"38\": \"0\", \"6\": \"1469\", \"9\": \"0\", \"16\": \"0\", \"1\": \"0\", \"24\": \"1\", \"28\": \"218\", \"37\": \"0\", \"17\": \"0\", \"25\": \"0\", \"14\": \"1469\", \"36\": \"0\", \"20\": \"0\", \"27\": \"0\", \"18\": \"0\", \"11\": \"0\", \"3\": \"0\", \"39\": \"0\", \"13\": \"0\", \"34\": \"0\", \"4\": \"0\", \"19\": \"0\", \"10\": \"0\", \"21\": \"0\", \"2\": \"0\", \"5\": \"0\", \"31\": \"14\", \"23\": \"0\", \"32\": \"0\" }, \"bd\": [ 20204011, 50106001, 50124001, 50188001, 43910001, 43925001, 50166001, 43907001, 50157001 ], \"out\": true } ], \"grade\": 4, \"gradeScore\": 100, \"userStatistic\": { \"3\": \"0\", \"4\": \"0\", \"6\": \"100\", \"9\": \"110\", \"14\": \"110\" }, \"stageStatistic\": [ { \"stage\": 1, \"gradeScore\": 100 } ] }, \"camp\": 1, \"userBaseSimpleShow\": { \"userId\": 2147483716, \"head\": { \"headId\": 10001, \"frameId\": 20001, \"chatBubbleId\": 40001, \"profileCardId\": 30001 }, \"userName\": \"云老十\", \"level\": 1 } } ], \"result\": 1, \"settleTime\": \"1747820699738\", \"campStatistic\": { \"1\": { \"statistic\": { \"2\": \"0\" } } }, \"duringTime\": 71706, \"settlementGuid\": \"16594099132960\" } } ";
			num = 30001;
			break;
		}
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		ModelTroop model2 = ModelFacade4All.GetModel<ModelTroop>();
		ModelRole model3 = ModelFacade4All.GetModel<ModelRole>();
		SC_RoomSettlement sC_RoomSettlement = SC_RoomSettlement.Parser.ParseJson(json);
		sC_RoomSettlement.RoomSettlement.SettleShowUsers.get_Item(0).UserBaseSimpleShow.UserId = model.UserData.userId;
		sC_RoomSettlement.RoomSettlement.SettleShowUsers.get_Item(0).UserBaseSimpleShow.UserName = model.UserData.UserName;
		sC_RoomSettlement.RoomSettlement.LobbyModeId = num;
		OnRecBattleSettlement(sC_RoomSettlement);
		cur_gameMode = (EGameMode)modeId;
		if (Enum.IsDefined(typeof(eBattleResult), res))
		{
			cur_battleData.battleResult = (eBattleResult)res;
		}
		cur_battleData.addExp = 100;
		TroopMemberInfo[] aryTroopInfo = model2.GetCurTroop().aryTroopInfo;
		model3.TryGetRole(aryTroopInfo[0].id, out var role);
		aryTroopInfo[0].skinId = role.usingSkin;
		aryTroopInfo[0].weaponSkinId_1 = role.usingWeaponSkin;
		aryTroopInfo[0].weaponSkinId_2 = role.usingWeaponSkin_2;
		cur_battleData.userDatas.get_Item(0).mainRoleId = aryTroopInfo[0].id;
		cur_battleData.userDatas.get_Item(0).roles = aryTroopInfo;
		for (int i = 1; i < cur_battleData.userDatas.Count; i++)
		{
			cur_battleData.userDatas.get_Item(i).isOwner = false;
		}
		foreach (BattleUserData userData in cur_battleData.userDatas)
		{
			if (userData.isMvp)
			{
				userData.mainRoleId = aryTroopInfo[0].id;
				userData.roles = aryTroopInfo;
				break;
			}
		}
		if (cur_battleData.userDatas_enemy != null && cur_battleData.userDatas_enemy.Count > 0)
		{
			foreach (BattleUserData item in cur_battleData.userDatas_enemy)
			{
				if (item.isMvp)
				{
					item.mainRoleId = aryTroopInfo[0].id;
					item.roles = aryTroopInfo;
					break;
				}
			}
		}
		Source = (eBattleSettleSource)source;
	}

	public void Req_SettlementLike(ulong userId, bool isAi, bool isEnemy = false)
	{
		BattleUserData battleUserData = null;
		List<BattleUserData> list = (isEnemy ? cur_battleData.userDatas_enemy : cur_battleData.userDatas);
		for (int i = 0; i < list.Count; i++)
		{
			battleUserData = list.get_Item(i);
			if (userId == battleUserData.userData.UserId)
			{
				break;
			}
		}
		if (battleUserData != null)
		{
			battleUserData.isLike = true;
			battleUserData.likes++;
			Signals.Get<BattleSettleLikesNotifySignal>().Dispatch(userId, UIUtils.ClientDisplayUserName(battleUserData.userData.UserName), battleUserData.likes);
		}
		LikeUserQue.Enqueue(userId);
		CS_SettlementLike cS_SettlementLike = GenericPool<CS_SettlementLike>.Get();
		cS_SettlementLike.SettlementGuid = CurBattleData.guid;
		cS_SettlementLike.TargetUserId = userId;
		NetManager.Instance.Send(cS_SettlementLike);
		GenericPool<CS_SettlementLike>.Release(cS_SettlementLike, collectionCheck: false);
	}

	private void OnRecBattleSettlement(IMessage iMsg)
	{
		SC_RoomSettlement sC_RoomSettlement = (SC_RoomSettlement)iMsg;
		if (sC_RoomSettlement.RoomSettlement != null)
		{
			ParseRoomSettlement(0u, sC_RoomSettlement.SettlementGuid, sC_RoomSettlement.RoomSettlement);
			Source = eBattleSettleSource.GameOver;
			RecvData = true;
		}
	}

	private void OnRecOBBattleSettlement(IMessage iMsg)
	{
		SC_SpectatorsRoomSettlement sC_SpectatorsRoomSettlement = (SC_SpectatorsRoomSettlement)iMsg;
		if (sC_SpectatorsRoomSettlement.RoomSettlement != null)
		{
			ParseRoomSettlement(0u, 0uL, sC_SpectatorsRoomSettlement.RoomSettlement);
			Source = eBattleSettleSource.OB;
			RecvData = true;
		}
	}

	private void OnRecSettlementLike(IMessage iMsg)
	{
		SC_SettlementLike sC_SettlementLike = (SC_SettlementLike)iMsg;
		if (sC_SettlementLike.ErrorCode != 0)
		{
			if (sC_SettlementLike.ErrorCode == 216)
			{
				LikeUserQue.Dequeue();
				return;
			}
			CSnapLogInstance.Error("SC_SettlementLike Error:{0}", sC_SettlementLike.ErrorCode.ToString());
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_SettlementLike.ErrorCode);
		}
		else
		{
			if (CurBattleData.userDatas.Count == 0)
			{
				return;
			}
			bool flag = false;
			while (LikeUserQue.Count > 0)
			{
				if (LikeUserQue.Dequeue() == sC_SettlementLike.TargetUserId)
				{
					flag = true;
					break;
				}
			}
			bool flag2 = false;
			for (int i = 0; i < CurBattleData.userDatas.Count; i++)
			{
				BattleUserData battleUserData = CurBattleData.userDatas.get_Item(i);
				if (battleUserData.userData.UserId == sC_SettlementLike.TargetUserId)
				{
					flag2 = true;
					if (!flag)
					{
						battleUserData.likes++;
					}
					else if (!battleUserData.isLike)
					{
						battleUserData.isLike = true;
						battleUserData.likes++;
					}
					Signals.Get<BattleSettleLikesNotifySignal>().Dispatch(sC_SettlementLike.TargetUserId, UIUtils.ClientDisplayUserName(sC_SettlementLike.UserName), battleUserData.likes);
				}
			}
			if (flag2)
			{
				return;
			}
			for (int j = 0; j < CurBattleData.userDatas_enemy.Count; j++)
			{
				BattleUserData battleUserData2 = CurBattleData.userDatas_enemy.get_Item(j);
				if (battleUserData2.userData.UserId == sC_SettlementLike.TargetUserId)
				{
					if (!battleUserData2.isLike)
					{
						battleUserData2.isLike = true;
						battleUserData2.likes++;
					}
					Signals.Get<BattleSettleLikesNotifySignal>().Dispatch(sC_SettlementLike.TargetUserId, UIUtils.ClientDisplayUserName(sC_SettlementLike.UserName), battleUserData2.likes);
				}
			}
		}
	}
}
