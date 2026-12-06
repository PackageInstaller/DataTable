using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using GameLogic.UI;
using GameLogic.WorldModule;
using HttpProto;
using Unity.Mathematics;

namespace GameLogic.GameModules.PlayerModule;

public class AbyssManager : IDisposable
{
	private ProtoData_Abyss_info _abyssBaseInfo;

	private ProtoData_Abyss_season _abyssSeasonInfo;

	private List<ProtoData_Abyss_groupPlayerInfo> _abyssGroupPlayers;

	private List<ProtoData_Abyss_groupPlayerInfo> _abyssTotalPlayers;

	private List<ProtoData_NewAbyss_StageRecord> _allDungeonInfo = new List<ProtoData_NewAbyss_StageRecord>();

	private Dictionary<int, AbyssTaskData> _abyssTaskDataDict = new Dictionary<int, AbyssTaskData>();

	private GameData_AbyssStage _abyssStageData;

	private GameData_AbyssSeason _abyssSeasonData;

	public GameData_AbyssStage AbyssStageData => _abyssStageData;

	public GameData_AbyssSeason AbyssSeasonData => _abyssSeasonData;

	public List<ProtoData_Item> CurrentRewardItems { get; private set; }

	public int Times { get; private set; }

	private AbyssManager()
	{
		CurrentRewardItems = new List<ProtoData_Item>();
		Times = 0;
	}

	public void Dispose()
	{
	}

	public void InitAbyssSeasonData()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_AbyssSeason> dataList);
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_AbyssSeason gameData_AbyssSeason = dataList.get_Item(i);
			DateTime value = GLMisc.ParseTimeFormStr(gameData_AbyssSeason.EndTime);
			if (serverTime_dt.CompareTo(value) < 0)
			{
				_abyssSeasonData = gameData_AbyssSeason;
				break;
			}
		}
	}

	public void InitAbyssTaskData(ProtoData_NewAbyss_RewardInfo[] rewardInfos)
	{
		_abyssTaskDataDict.Clear();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (rewardInfos != null)
		{
			foreach (ProtoData_NewAbyss_RewardInfo protoData_NewAbyss_RewardInfo in rewardInfos)
			{
				dictionary.Add(protoData_NewAbyss_RewardInfo.id, protoData_NewAbyss_RewardInfo.status);
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_AbyssReward> dataList);
		int seasonId = Singleton<AbyssManager>.Get().GetSeasonId();
		for (int j = 0; j < dataList.Count; j++)
		{
			GameData_AbyssReward gameData_AbyssReward = dataList.get_Item(j);
			if (gameData_AbyssReward.SeasonId == seasonId)
			{
				int status = (dictionary.ContainsKey(gameData_AbyssReward.ID) ? dictionary.get_Item(gameData_AbyssReward.ID) : 0);
				_abyssTaskDataDict.Add(gameData_AbyssReward.ID, new AbyssTaskData
				{
					taskId = gameData_AbyssReward.ID,
					rewardData = gameData_AbyssReward,
					status = status
				});
			}
		}
		UpdateAbyssTaskProgress();
	}

	public void protoData_Abyss_getInfo(Action<ProtoData_Abyss_info> action)
	{
		string url = Proto_NewAbyss_GetInfo.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_NewAbyss_GetInfo proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				ProtoData_Abyss_info protoData_Abyss_info = ConvertNewAbyssInfoToOld(proto.DATA);
				Times = protoData_Abyss_info.free_attempts;
				_abyssBaseInfo = protoData_Abyss_info;
				_abyssSeasonInfo = protoData_Abyss_info.current;
				_allDungeonInfo = new List<ProtoData_NewAbyss_StageRecord>(proto.DATA.stage_records);
				InitAbyssTaskData(protoData_Abyss_info.rewardList);
				action?.Invoke(protoData_Abyss_info);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void protoData_Abyss_seasonReward(bool isEnter, Action action)
	{
		string url = Proto_NewAbyss_Reward_Season.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_NewAbyss_Reward_Season proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				if (string.IsNullOrEmpty(proto.DATA.error))
				{
					if (proto.DATA.rewards != null && proto.DATA.rewards.Length != 0)
					{
						Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.rewards);
					}
					if (GLMisc.CheckTagNotValid("LastSeasonResult" + GetSeasonId()))
					{
						action?.Invoke();
					}
					else
					{
						GLMisc.SetTagNotValid("LastSeasonResult" + GetSeasonId());
						if (isEnter)
						{
							MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AbyssOpen });
							Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssOpen_RefreshPanel>()?.Invoke(proto.DATA, action);
							MonoSingleton<UIMgr>.Get().ClearWaitAction(Name_UI.UIPop_AbyssOpen);
						}
						else
						{
							MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.Main, Name_UI.UIPop_AbyssOpen, WaitActionSort.Common, ShowAbyssOpen);
						}
					}
				}
				else
				{
					action?.Invoke();
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
			void ShowAbyssOpen()
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AbyssOpen });
				Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssOpen_RefreshPanel>()?.Invoke(proto.DATA, action);
			}
		});
	}

	public void protoData_Abyss_getGroupInfo(Action action)
	{
		action?.Invoke();
	}

	public void protoData_Abyss_getPhaseInfo(Action<ProtoData_Abyss_phaseInfo, ProtoData_Abyss_phaseInfo> action)
	{
		string url = Proto_NewAbyss_GetLeaderboard.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_NewAbyss_GetLeaderboard proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				ProtoData_Abyss_phaseInfo[] array = ConvertNewLeaderboardToPhaseInfo(proto.DATA);
				_abyssGroupPlayers = new List<ProtoData_Abyss_groupPlayerInfo>(array[0].list);
				_abyssTotalPlayers = new List<ProtoData_Abyss_groupPlayerInfo>(array[1].list);
				action?.Invoke(array[0], array[1]);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void protoData_Abyss_getLastPhaseInfo(Action<ProtoData_Abyss_phaseInfo, ProtoData_Abyss_phaseInfo> action)
	{
		string url = Proto_NewAbyss_GetSeasonLeaderboard.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_NewAbyss_GetSeasonLeaderboard proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				ProtoData_Abyss_phaseInfo[] array = ConvertNewLeaderboardToPhaseInfo(proto.DATA);
				action?.Invoke(array[0], array[1]);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void protoData_Abyss_DungeonGroupInfo(int id, Action<ProtoData_Abyss_groupPlayerInfo[]> action)
	{
		action?.Invoke(new ProtoData_Abyss_groupPlayerInfo[0]);
	}

	public void protoData_Abyss_DungeonSeverInfo(int id, Action<ProtoData_Abyss_groupPlayerInfo[]> action)
	{
		action?.Invoke(new ProtoData_Abyss_groupPlayerInfo[0]);
	}

	public void protoData_Abyss_dungeonEnter(int id, int[] charList, Action<ProtoData_NewAbyss_EnterResult> action)
	{
		string url = Proto_NewAbyss_Enter.GetUrl(id);
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_NewAbyss_Enter proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				if (proto.DATA.attemptType == "free")
				{
					int times = Times;
					Times = times - 1;
				}
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto.DATA.useItemList);
				action?.Invoke(proto.DATA);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, charList);
	}

	public void protoData_Abyss_dungeonEnd(int id, int score, List<int> charaList, DungeonContext dungeonContext, Action action)
	{
		CurrentRewardItems.Clear();
		ProtoData_NewAbyss_StageRecord abyssDungeonInfo = GetAbyssDungeonInfo(id);
		if (abyssDungeonInfo.score != 0 && abyssDungeonInfo.score > score)
		{
			Singleton<SignalManager>.Get()?.Find<Signal_Dungeon_DungeonMsgEnd>()?.Invoke();
			return;
		}
		List<int> list = new List<int>();
		foreach (VecInt2 item in dungeonContext.GetDungeonStarNeedReport())
		{
			list.Add(item.x);
		}
		string url = Proto_NewAbyss_End.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_NewAbyss_End proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				Times = proto.DATA.free_attempts;
				_abyssSeasonInfo.rank = proto.DATA.current_rank;
				_abyssSeasonInfo.score = proto.DATA.total_score;
				_abyssBaseInfo.total_score = proto.DATA.total_score;
				_abyssBaseInfo.current_rank = proto.DATA.current_rank;
				_abyssBaseInfo.free_attempts = proto.DATA.free_attempts;
				_allDungeonInfo = new List<ProtoData_NewAbyss_StageRecord>(proto.DATA.stage_records);
				UpdateTotalScore();
				UpdateAbyssTaskProgress();
				Singleton<RedManager>.Get().UpdateAbyssBounsRewardRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Challenge>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_Abyss_RewardRed>()?.Invoke();
				action?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
			Singleton<SignalManager>.Get()?.Find<Signal_Dungeon_DungeonMsgEnd>()?.Invoke();
		}, id, score, charaList, list);
	}

	public void protoData_Abyss_getReward(List<int> list, Action action)
	{
		string url = Proto_NewAbyss_Reward_Claim.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_NewAbyss_Reward_Claim proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				ProtoData_NewAbyss_RewardStatus[] list2 = proto.DATA.list;
				for (int i = 0; i < list2.Length; i++)
				{
					if (list2[i].success)
					{
						UpdateAbyssTaskProgress(list2[i].id, 3);
					}
				}
				if (proto.DATA.rewards != null && proto.DATA.rewards.Length != 0)
				{
					CommonUI.ShowRewardList(proto.DATA.rewards);
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.rewards);
				}
				Singleton<RedManager>.Get().UpdateAbyssBounsRewardRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Challenge>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_Abyss_RewardRed>()?.Invoke();
				action?.Invoke();
			}
			else if (proto != null && proto.RESULT == 10002)
			{
				QuitAbyss();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, list);
	}

	public void protoData_Abyss_chapterReset(List<int> list, Action action)
	{
		action?.Invoke();
	}

	public void protoData_Abyss_BattleArrayInfo(int userId, int rank, Action<List<ProtoData_NewAbyss_StageRecord>> action)
	{
		string url = Proto_NewAbyss_GetRecord.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_NewAbyss_GetRecord proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				List<ProtoData_NewAbyss_StageRecord> list = new List<ProtoData_NewAbyss_StageRecord>();
				if (proto.DATA != null)
				{
					for (int i = 0; i < proto.DATA.Length; i++)
					{
						GameData_AbyssStage data = Singleton<DataHub>.Get().GetData<GameData_AbyssStage>(proto.DATA[i].stageId);
						if (data != null && (rank == 0 || data.Rank == rank))
						{
							list.Add(proto.DATA[i]);
						}
					}
				}
				action?.Invoke(list);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, userId);
	}

	public void proto_Abyss_RewardComplete(List<int> list)
	{
		string url = Proto_NewAbyss_Reward_MarkCompleted.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_NewAbyss_Reward_MarkCompleted proto, string errorOrText) =>
		{
			if (proto == null || proto.RESULT != 1)
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, list);
	}

	public void SetCurrentStageData(GameData_AbyssStage stageData)
	{
		_abyssStageData = stageData;
	}

	public void CreateAbyssTeam(int dungeonId, Buddy[] standings)
	{
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		STeamCondition dungeonCondition = Singleton<TeamManager>.Get().GetDungeonCondition(dungeonId);
		int[] array = new int[TeamSystem.TEAM_COUNT_MAX];
		if (standings != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (i < standings.Length && standings[i] != null)
				{
					array[i] = standings[i].ID;
				}
				else
				{
					array[i] = 0;
				}
			}
		}
		Team teamPool = master.TeamSubSystem.CreateTeam(dungeonId, "", array, dungeonCondition);
		master.TeamSubSystem.SetTeamPool(teamPool);
	}

	public void EnterAbyss()
	{
		InitAbyssSeasonData();
		GameData_AbyssSeason abyssSeasonData = Singleton<AbyssManager>.Get().AbyssSeasonData;
		bool flag = CheckIsFirstSeason();
		if ((CheckIsInSettleTime() || abyssSeasonData == null) | flag)
		{
			if (flag)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_AbyssOpenText2"));
			}
			else
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_AbyssOpenText3"));
			}
			Singleton<RedManager>.Get().ClearAbyssRed();
			Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Challenge>()?.Invoke();
			return;
		}
		if (!GLMisc.CheckTagNotValid("AbyssSeasonOpen" + abyssSeasonData.StartTime + abyssSeasonData.ID))
		{
			GLMisc.SetTagNotValid("AbyssSeasonOpen" + abyssSeasonData.StartTime + abyssSeasonData.ID);
		}
		ShowLastSeasonResult(isEnter: true, () =>
		{
			protoData_Abyss_getInfo((ProtoData_Abyss_info info) =>
			{
				OpenAbyssPanel();
			});
		});
	}

	public void OpenAbyssPanel()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Abyss });
		AutoQuitAbyss();
	}

	public void OpenAbyssSettleRewardPanel()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AbyssSettleReward });
		int rank = ((_abyssSeasonInfo != null) ? _abyssSeasonInfo.rank : 0);
		Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssSettleReward_RefreshPanel>()?.Invoke(rank);
	}

	public bool IsAbyssSeasonPrepare()
	{
		if (AbyssSeasonData != null)
		{
			DateTime serverTime_dt = Misc.GetServerTime_dt();
			GLMisc.ParseTimeFormStr(AbyssSeasonData.EndTime);
			DateTime value = GLMisc.ParseTimeFormStr(AbyssSeasonData.StartTime);
			return serverTime_dt.CompareTo(value) < 0;
		}
		return false;
	}

	public void QuitAbyss()
	{
		CommonUI.ShowConfirmTips(GLMisc.StringText("UI_Abyss_SeaonEnd"), string.Empty, () =>
		{
			if (GLMisc.InCity())
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Main_SetPage>()?.Invoke(UI_Main.PageLabel.Club);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_BackHome>(Array.Empty<object>());
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseOtherPop>(new object[1] { "" });
			}
			else
			{
				MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.None);
				MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel();
			}
		}, clickSpace: false);
	}

	private void AutoQuitAbyss()
	{
		float num = (float)Singleton<AbyssManager>.Get().GetCurrentSeasonEndTime().TotalSeconds;
		if (num <= 0f)
		{
			return;
		}
		GameTimer.ClearOnce("Abyss_AutoQuitAbyss", ignoreAction: true);
		GameTimer.CreateOnce("Abyss_AutoQuitAbyss", math.max(1f, num), null, () =>
		{
			if (MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_Abyss) || MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_AbyssAreaRank) || MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_AbyssBounsReward) || MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_AbyssDungeonResult) || MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_AbyssArea) || MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_AbyssMap) || MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_AbyssTopRank) || MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UIPop_AbyssGroupInfo) || (MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_Team) && MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_AbyssMap, ignoreInvisible: true)))
			{
				QuitAbyss();
			}
		});
	}

	public void OpenAbyssBattleArrayPanel(int userId, int rank)
	{
		protoData_Abyss_BattleArrayInfo(userId, rank, (List<ProtoData_NewAbyss_StageRecord> dungeonInfos) =>
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AbyssBattleArrayInfo });
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssBattleArrayInfo_RefreshPanel>()?.Invoke(dungeonInfos);
		});
	}

	public void ShowLastSeasonResult(bool isEnter, Action action)
	{
		protoData_Abyss_seasonReward(isEnter, () =>
		{
			action?.Invoke();
		});
	}

	public int GetSeasonId()
	{
		if (_abyssSeasonData != null)
		{
			return _abyssSeasonData.ID;
		}
		return 1;
	}

	public ProtoData_Abyss_info GetAbyssBaseInfo()
	{
		return _abyssBaseInfo;
	}

	public ProtoData_Abyss_season GetAbyssSeasonInfo()
	{
		return _abyssSeasonInfo;
	}

	public List<ProtoData_Abyss_groupPlayerInfo> GetMyGroupAllPlayerInfo()
	{
		return _abyssGroupPlayers;
	}

	public List<ProtoData_Abyss_groupPlayerInfo> GetTotalPlayerInfo()
	{
		return _abyssTotalPlayers;
	}

	public List<ProtoData_NewAbyss_StageRecord> GetAbyssDungeonInfos()
	{
		return _allDungeonInfo;
	}

	public int GetMyGroupRank()
	{
		for (int i = 0; i < _abyssGroupPlayers.Count; i++)
		{
			if (_abyssGroupPlayers.get_Item(i).user_id == Singleton<PlayerManager>.Get().Master.UserID)
			{
				return i + 1;
			}
		}
		return 0;
	}

	public int GetAbyssChapterTotalScore(int seasonId, int chapterId, int rank, int level)
	{
		List<GameData_AbyssStage> abyssStages = DataMisc.GetAbyssStages(seasonId, rank);
		int num = 0;
		for (int i = 0; i < abyssStages.Count; i++)
		{
			for (int j = 0; j < _allDungeonInfo.Count; j++)
			{
				if (_allDungeonInfo.get_Item(j).stageId == abyssStages.get_Item(i).ID)
				{
					num += _allDungeonInfo.get_Item(j).score;
				}
			}
		}
		return num;
	}

	public AbyssAreaState GetAbyssChapterState(int seasonId, int chapterId, int rank, int level)
	{
		AbyssAreaState abyssAreaState = ((!CheckAbyssAreaAllPassed(seasonId, chapterId, rank, level)) ? AbyssAreaState.GoOn : AbyssAreaState.Pass);
		if (rank > 1)
		{
			abyssAreaState = (CheckAbyssAreaAllPassed(seasonId, chapterId, rank - 1, level) ? abyssAreaState : AbyssAreaState.Lock);
		}
		return abyssAreaState;
	}

	public bool CheckAbyssAreaAllPassed(int seasonId, int chapterId, int rank, int level)
	{
		bool result = false;
		List<GameData_AbyssStage> abyssStages = DataMisc.GetAbyssStages(seasonId, rank);
		for (int i = 0; i < abyssStages.Count - 1; i++)
		{
			if (!CheckAbyssAreaPass(abyssStages.get_Item(i).ID))
			{
				result = false;
				break;
			}
			result = true;
		}
		return result;
	}

	public bool CheckAbyssAreaPass(int stageId)
	{
		for (int i = 0; i < _allDungeonInfo.Count; i++)
		{
			if (_allDungeonInfo.get_Item(i).stageId == stageId)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckAbyssAreaPassByTaskId(int taskId)
	{
		for (int i = 0; i < _allDungeonInfo.Count; i++)
		{
			GameData_AbyssStage data = Singleton<DataHub>.Get().GetData<GameData_AbyssStage>(_allDungeonInfo.get_Item(i).stageId);
			if (data != null && data.TaskId == taskId)
			{
				return true;
			}
		}
		return false;
	}

	public int GetAbyssStageScore(int stageId)
	{
		for (int i = 0; i < _allDungeonInfo.Count; i++)
		{
			if (_allDungeonInfo.get_Item(i).stageId == stageId)
			{
				return _allDungeonInfo.get_Item(i).score;
			}
		}
		return 0;
	}

	public int GetAbyssRankScore(int rank)
	{
		int num = 0;
		for (int i = 0; i < _allDungeonInfo.Count; i++)
		{
			GameData_AbyssStage data = Singleton<DataHub>.Get().GetData<GameData_AbyssStage>(_allDungeonInfo.get_Item(i).stageId);
			if (data != null && data.Rank == rank)
			{
				num += _allDungeonInfo.get_Item(i).score;
			}
		}
		return num;
	}

	public int[] GetAbyssStageStar(int stageId)
	{
		for (int i = 0; i < _allDungeonInfo.Count; i++)
		{
			if (_allDungeonInfo.get_Item(i).stageId == stageId)
			{
				return _allDungeonInfo.get_Item(i).starList;
			}
		}
		return null;
	}

	public ProtoData_NewAbyss_StageRecord GetAbyssDungeonInfo(int stageId)
	{
		for (int i = 0; i < _allDungeonInfo.Count; i++)
		{
			if (_allDungeonInfo.get_Item(i).stageId == stageId)
			{
				return _allDungeonInfo.get_Item(i);
			}
		}
		return new ProtoData_NewAbyss_StageRecord
		{
			stageId = stageId,
			score = 0,
			charaList = null
		};
	}

	public List<int> GetAllUsedCharacterId(GameData_AbyssStage stageData)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < _allDungeonInfo.Count; i++)
		{
			GameData_AbyssStage data = Singleton<DataHub>.Get().GetData<GameData_AbyssStage>(_allDungeonInfo.get_Item(i).stageId);
			if (data != null && data.SeasonId == stageData.SeasonId && data.Rank == stageData.Rank && data.ID != stageData.ID)
			{
				list.AddRange(_allDungeonInfo.get_Item(i).charaList);
			}
		}
		return list;
	}

	public void UpdateAbyssTaskProgress()
	{
		if (_abyssTaskDataDict == null)
		{
			return;
		}
		List<int> list = new List<int>();
		int seasonId = GetSeasonId();
		foreach (KeyValuePair<int, AbyssTaskData> item in _abyssTaskDataDict)
		{
			AbyssTaskData value = item.Value;
			if (value.status != 0)
			{
				continue;
			}
			GameData_AbyssReward rewardData = value.rewardData;
			int condition = rewardData.Condition;
			switch (rewardData.Type)
			{
			case 1:
				if (CheckAbyssAreaPassByTaskId(condition))
				{
					value.status = 1;
					list.Add(value.taskId);
				}
				break;
			case 2:
				if (CheckAbyssAreaAllPassed(seasonId, condition, _abyssSeasonInfo.rank, _abyssSeasonInfo.level))
				{
					value.status = 1;
					list.Add(value.taskId);
				}
				break;
			case 3:
				if (_abyssSeasonInfo != null && _abyssSeasonInfo.score >= condition)
				{
					value.status = 1;
					list.Add(value.taskId);
				}
				break;
			}
		}
		if (list.Count > 0)
		{
			proto_Abyss_RewardComplete(list);
		}
	}

	public void UpdateAbyssTaskProgress(int id, int status)
	{
		if (_abyssTaskDataDict != null && _abyssTaskDataDict.ContainsKey(id))
		{
			_abyssTaskDataDict.get_Item(id).status = status;
		}
	}

	public RewardState GetAbyssRewardState(int taskId)
	{
		_abyssTaskDataDict.TryGetValue(taskId, out var value);
		if (value != null)
		{
			if (value.status == 3)
			{
				return RewardState.Got;
			}
			if (value.status == 1)
			{
				return RewardState.CanGet;
			}
		}
		return RewardState.NotReach;
	}

	public TimeSpan GetCurrentSeasonEndTime()
	{
		if (AbyssSeasonData != null)
		{
			DateTime dateTime = GLMisc.ParseTimeFormStr(AbyssSeasonData.EndTime);
			DateTime serverTime_dt = Misc.GetServerTime_dt();
			return dateTime - serverTime_dt;
		}
		return TimeSpan.Zero;
	}

	public TimeSpan GetNextSeasonOpenTime()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_AbyssSeason> dataList);
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		for (int i = 0; i < dataList.Count; i++)
		{
			DateTime dateTime = GLMisc.ParseTimeFormStr(dataList.get_Item(i).StartTime);
			if (serverTime_dt.CompareTo(dateTime) < 0)
			{
				return dateTime - serverTime_dt;
			}
		}
		return new TimeSpan(99, 23, 59, 59);
	}

	public VecInt2 GetAbyssLevelRange()
	{
		VecInt2 result = new VecInt2(1, 1);
		if (_abyssSeasonInfo != null)
		{
			List<int> intList = GlobalConfig.GetIntList(GlobalConfigKey.GLOBAL_CONFIG_ABYSS_LEVEL_RANGE);
			for (int i = 0; i < intList.Count; i++)
			{
				if (_abyssSeasonInfo.level < intList.get_Item(i))
				{
					result.y = intList.get_Item(i);
					break;
				}
				result.x = intList.get_Item(i);
			}
		}
		return result;
	}

	public int GetAbyssPlayerUpRankInfo(GameData_AbyssRank rankData, int ranking, int score, int totalPlayerCount)
	{
		if (rankData == null)
		{
			return 0;
		}
		int iD = rankData.ID;
		int downCount = rankData.DownCount;
		int num = rankData.Count - downCount + 1;
		int upCount = rankData.UpCount;
		if (score == 0)
		{
			if (iD > 1)
			{
				return -1;
			}
			return 0;
		}
		if (ranking <= upCount)
		{
			if (iD == 7)
			{
				return 0;
			}
			return 1;
		}
		if (ranking >= num)
		{
			if (iD == 1)
			{
				return 0;
			}
			return -1;
		}
		return 0;
	}

	public bool CheckExistUsedCharacter(Buddy[] current, GameData_AbyssStage stageData)
	{
		List<int> allUsedCharacterId = GetAllUsedCharacterId(stageData);
		if (current != null)
		{
			for (int i = 0; i < current.Length; i++)
			{
				if (current[i] != null && allUsedCharacterId.Contains(current[i].ID))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckIsInSettleTime()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_AbyssSeason> dataList);
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		for (int i = 0; i < dataList.Count; i++)
		{
			DateTime value = GLMisc.ParseTimeFormStr(dataList.get_Item(i).EndTime);
			if (serverTime_dt.CompareTo(value) > 0 && serverTime_dt.CompareTo(value.AddSeconds(300.0)) < 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckIsFirstSeason()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_AbyssSeason> dataList);
		if (dataList.Count > 0)
		{
			DateTime serverTime_dt = Misc.GetServerTime_dt();
			DateTime value = GLMisc.ParseTimeFormStr(dataList.get_Item(0).StartTime);
			return serverTime_dt.CompareTo(value) < 0;
		}
		return false;
	}

	public void UpdateTotalScore()
	{
		int num = 0;
		for (int i = 0; i < _allDungeonInfo.Count; i++)
		{
			num += _allDungeonInfo.get_Item(i).score;
		}
		_abyssSeasonInfo.score = num;
	}

	private ProtoData_Abyss_info ConvertNewAbyssInfoToOld(ProtoData_NewAbyss_Info newData)
	{
		return new ProtoData_Abyss_info
		{
			current_rank = newData.current_rank,
			total_score = newData.total_score,
			free_attempts = newData.free_attempts,
			rewardList = newData.reward_list
		};
	}

	private ProtoData_Abyss_phaseInfo[] ConvertNewLeaderboardToPhaseInfo(ProtoData_NewAbyss_Leaderboard newLeaderboard)
	{
		ProtoData_Abyss_phaseInfo[] array = new ProtoData_Abyss_phaseInfo[2]
		{
			new ProtoData_Abyss_phaseInfo
			{
				top = -1,
				list = new ProtoData_Abyss_groupPlayerInfo[0]
			},
			new ProtoData_Abyss_phaseInfo
			{
				top = -1,
				list = new ProtoData_Abyss_groupPlayerInfo[0]
			}
		};
		if (newLeaderboard?.rank != null)
		{
			array[0].top = newLeaderboard.rank.self_rank;
			if (newLeaderboard.rank.list != null)
			{
				array[0].list = newLeaderboard.rank.list;
			}
		}
		if (newLeaderboard?.total != null)
		{
			array[1].top = newLeaderboard.total.self_rank;
			if (newLeaderboard.total.list != null)
			{
				array[1].list = newLeaderboard.total.list;
			}
		}
		return array;
	}
}
