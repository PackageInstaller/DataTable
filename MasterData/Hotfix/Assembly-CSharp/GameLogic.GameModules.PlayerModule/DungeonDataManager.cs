using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;
using Unity.Mathematics;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonDataManager : IDisposable
{
	private Dictionary<int, DungeonHistory> _dungeonHistory = new Dictionary<int, DungeonHistory>();

	private int _eclipsePassedDungeonId;

	private GameData_Dungeon _eclipseFirstDungeon;

	private GameData_Dungeon _eclipseLastDungeon;

	private Dictionary<int, List<int>> _chapterReward = new Dictionary<int, List<int>>();

	private int _daily_boss_limit;

	public BattleTarget Target = new BattleTarget();

	public Dictionary<int, DungeonHistory> DungeonHistory => _dungeonHistory;

	public int EclipsePassedDungeonId => _eclipsePassedDungeonId;

	public Dictionary<int, List<int>> ChapterReward => _chapterReward;

	public int DailyBossLimit => _daily_boss_limit;

	private DungeonDataManager()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_BattleTips_InitDesc>(CallBack_RefreshBattleTarget);
		Singleton<SignalManager>.Get().Subscribe<Signal_DungeonDesignGraph__addCounter>(CallBack_AddCounter);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActivityCrossDay_RefreskData>(CallBack_CrossDay);
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_BattleTips_InitDesc>(CallBack_RefreshBattleTarget);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DungeonDesignGraph__addCounter>(CallBack_AddCounter);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActivityCrossDay_RefreskData>(CallBack_CrossDay);
		foreach (KeyValuePair<int, List<int>> item in _chapterReward)
		{
			item.Value.Clear();
		}
		_chapterReward.Clear();
		Target.Reset();
		_eclipseFirstDungeon = null;
		_eclipseLastDungeon = null;
	}

	private void CallBack_RefreshBattleTarget(int id)
	{
		if (Target == null)
		{
			Target = new BattleTarget();
		}
		else
		{
			Target.Reset();
		}
		GameData_BattleTarget data = Singleton<DataHub>.Get().GetData<GameData_BattleTarget>(id);
		if (data != null)
		{
			Target.data = data;
			Target.type = (ExtraTarget)data.ExtraType;
		}
	}

	private void CallBack_AddCounter()
	{
		if (Target != null && Target.type == ExtraTarget.CommonCounter)
		{
			Target.counter++;
		}
	}

	private void CallBack_CrossDay()
	{
		string url = Proto_Dungeon_StageRewardInfo.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Dungeon_StageRewardInfo proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<DungeonDataManager>.Get().ProtoPhrase_DailyBossLimit(proto.DATA.daily_limit_i);
			}
		});
	}

	public DungeonHistory GetDungeonHistory(int dungeonId)
	{
		DungeonHistory dungeonHistory = null;
		if (!_dungeonHistory.ContainsKey(dungeonId))
		{
			GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(dungeonId);
			if (data != null)
			{
				dungeonHistory = new DungeonHistory(dungeonId);
				foreach (DungeonHistory value in _dungeonHistory.Values)
				{
					GameData_DungeonGeneral data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(value.Id);
					if (data2 != null && data2.type == data.type)
					{
						dungeonHistory.ExtraCount = value.ExtraCount;
						dungeonHistory.ExtraRewardCount = value.ExtraRewardCount;
						break;
					}
				}
			}
		}
		else
		{
			dungeonHistory = _dungeonHistory.get_Item(dungeonId);
		}
		return dungeonHistory;
	}

	public int GetLastPassedNormalDramaId()
	{
		int num = 0;
		foreach (KeyValuePair<int, DungeonHistory> item in _dungeonHistory)
		{
			if (item.Value.Status != 2)
			{
				continue;
			}
			GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(item.Key, checkLegal: false);
			if (data != null && data.mainJudge == 0)
			{
				GameData_DungeonChapter data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonChapter>(data.chapterId, checkLegal: false);
				if (data2 != null && data2.diff == 0)
				{
					num = Mathf.Max(num, data.ID);
				}
			}
		}
		return num;
	}

	public void UpdateDungeonHistory(int in_dungeonId, int in_status, int in_rank, int in_sweepCount, int[] in_newDungeonStar)
	{
		List<int> list = new List<int>();
		if (_dungeonHistory.ContainsKey(in_dungeonId))
		{
			for (int i = 0; i < _dungeonHistory.get_Item(in_dungeonId).ListChallengeStar.Count; i++)
			{
				list.Add(_dungeonHistory.get_Item(in_dungeonId).ListChallengeStar.get_Item(i));
			}
		}
		if (!_dungeonHistory.ContainsKey(in_dungeonId))
		{
			_dungeonHistory.Add(in_dungeonId, new DungeonHistory(in_dungeonId));
		}
		DungeonHistory dungeonHistory = _dungeonHistory.get_Item(in_dungeonId);
		dungeonHistory.Status = in_status;
		dungeonHistory.Rank = in_rank;
		dungeonHistory.Count++;
		dungeonHistory.SweepCount = in_sweepCount;
		dungeonHistory.ExtraCount++;
		if (in_newDungeonStar != null && in_newDungeonStar.Length != 0)
		{
			for (int j = 0; j < in_newDungeonStar.Length; j++)
			{
				if (!dungeonHistory.ListChallengeStar.Contains(in_newDungeonStar[j]))
				{
					dungeonHistory.ListChallengeStar.Add(in_newDungeonStar[j]);
				}
			}
		}
		int num = 0;
		for (int k = 0; k < dungeonHistory.ListChallengeStar.Count; k++)
		{
			if (!list.Contains(dungeonHistory.ListChallengeStar.get_Item(k)))
			{
				num++;
			}
		}
		if (num > 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Dungeon__getNewDungeonChallengeStar>()?.Invoke(num);
		}
		TryAdvanceEclipsePassedDungeonId(in_dungeonId, in_status);
		Singleton<SignalManager>.Get().Find<Signal_Dungeon__CompleteDungeon>()?.Invoke();
		Singleton<SystemOpenManager>.Get().CheckSystemUnlock();
	}

	public void UpdateDungeonHistory()
	{
		string url = Proto_Dungeon_getDungeonHistory.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Dungeon_getDungeonHistory proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				Singleton<DungeonDataManager>.Get().ProtoPhrase_dungeonHistory(proto.DATA.list, proto.DATA.eclipse_level);
			}
		});
	}

	public void UpdateDungeonHistory(int in_dungeonId, int in_count, int in_sweepCount)
	{
		if (_dungeonHistory.ContainsKey(in_dungeonId))
		{
			_dungeonHistory.get_Item(in_dungeonId).SweepCount = in_sweepCount;
			_dungeonHistory.get_Item(in_dungeonId).Count = in_count;
		}
	}

	public bool IsDungeonPassed(int in_dungeonId)
	{
		if (in_dungeonId == 0)
		{
			return true;
		}
		if (_dungeonHistory.ContainsKey(in_dungeonId) && _dungeonHistory.get_Item(in_dungeonId).Status == 2)
		{
			return true;
		}
		return false;
	}

	public int GetDungeonPassCount(int in_dungeonId)
	{
		if (_dungeonHistory.ContainsKey(in_dungeonId))
		{
			return _dungeonHistory.get_Item(in_dungeonId).Count;
		}
		return 0;
	}

	public int GetDungeonSweepCount(int in_dungeonId)
	{
		if (_dungeonHistory.ContainsKey(in_dungeonId))
		{
			return _dungeonHistory.get_Item(in_dungeonId).SweepCount;
		}
		return 0;
	}

	public string GetDungeonName(int in_dungeonId)
	{
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(in_dungeonId);
		if (data != null)
		{
			return data.name;
		}
		return in_dungeonId.ToString();
	}

	public List<int> GetDungeonChallengeStar(int in_dungeonId)
	{
		if (_dungeonHistory.ContainsKey(in_dungeonId))
		{
			return _dungeonHistory.get_Item(in_dungeonId).ListChallengeStar;
		}
		return new List<int>();
	}

	public bool GetDungeonFirstPass(int in_dungeonId)
	{
		if (_dungeonHistory.ContainsKey(in_dungeonId))
		{
			return _dungeonHistory.get_Item(in_dungeonId).Count == 0;
		}
		return true;
	}

	public CompChapter GetMainLineCurrChapter()
	{
		return Singleton<DataModelManager>.Get().GetModel<ChapterModel>().Latest;
	}

	public CompChapter GetMainLineNewestChapter()
	{
		List<GameData_DungeonChapter> mainChapterList = DataMisc.GetMainChapterList();
		if (mainChapterList == null)
		{
			return CompChapter.Default;
		}
		mainChapterList.Sort((GameData_DungeonChapter x, GameData_DungeonChapter y) => x.sort - y.sort);
		GameData_DungeonChapter data = null;
		if (mainChapterList != null && mainChapterList.Count > 0)
		{
			for (int num = 0; num < mainChapterList.Count; num++)
			{
				bool flag = true;
				List<GameData_DungeonDrama> dramaByChapter = DataMisc.GetDramaByChapter(mainChapterList.get_Item(num).ID);
				if (dramaByChapter != null)
				{
					for (int num2 = 0; num2 < dramaByChapter.Count; num2++)
					{
						if (dramaByChapter.get_Item(num2).mainJudge != 1 && !IsDungeonPassed(dramaByChapter.get_Item(num2).ID))
						{
							flag = false;
							break;
						}
					}
				}
				if (!flag)
				{
					data = mainChapterList.get_Item(num);
					break;
				}
			}
		}
		return new CompChapter(data);
	}

	public CompChapter GetMainLineNewestNormalChapter()
	{
		List<GameData_DungeonChapter> mainChapterList = DataMisc.GetMainChapterList();
		if (mainChapterList == null)
		{
			return CompChapter.Default;
		}
		List<GameData_DungeonChapter> list = new List<GameData_DungeonChapter>();
		for (int i = 0; i < mainChapterList.Count; i++)
		{
			if (mainChapterList.get_Item(i).diff == 0)
			{
				list.Add(mainChapterList.get_Item(i));
			}
		}
		list.Sort((GameData_DungeonChapter x, GameData_DungeonChapter y) => x.sort - y.sort);
		GameData_DungeonChapter data = null;
		if (list != null && list.Count > 0)
		{
			for (int num = 0; num < list.Count; num++)
			{
				bool flag = true;
				List<GameData_DungeonDrama> dramaByChapter = DataMisc.GetDramaByChapter(list.get_Item(num).ID);
				if (dramaByChapter != null)
				{
					for (int num2 = 0; num2 < dramaByChapter.Count; num2++)
					{
						if (dramaByChapter.get_Item(num2).mainJudge != 1 && !IsDungeonPassed(dramaByChapter.get_Item(num2).ID))
						{
							flag = false;
							break;
						}
					}
				}
				if (!flag)
				{
					data = list.get_Item(num);
					break;
				}
			}
		}
		return new CompChapter(data);
	}

	public GameData_DungeonDrama GetMainLineCurrDungeon()
	{
		CompChapter compChapter = Singleton<DungeonDataManager>.Get().GetMainLineNewestNormalChapter();
		if (!compChapter.Valid())
		{
			compChapter = GetMainLineCurrChapter();
		}
		if (compChapter.DramaList != null)
		{
			for (int num = compChapter.DramaList.Count - 1; num >= 0; num--)
			{
				GameData_DungeonDrama gameData_DungeonDrama = compChapter.DramaList.get_Item(num);
				if (num == 0)
				{
					return gameData_DungeonDrama;
				}
				if (gameData_DungeonDrama.mainJudge != 1 && Singleton<PlayerManager>.Get().Master.Level >= gameData_DungeonDrama.playerLevel)
				{
					string[] array = gameData_DungeonDrama.completeCond.Split(';');
					if (array.Length < 3 || DataMisc.Param_get(array[1]) == array[2].ToInt())
					{
						if (gameData_DungeonDrama.preLevel == "")
						{
							return gameData_DungeonDrama;
						}
						bool flag = true;
						string[] array2 = gameData_DungeonDrama.preLevel.Split('|');
						for (int i = 0; i < array2.Length; i++)
						{
							flag &= IsDungeonPassed(Convert.ToInt32(array2[i]));
						}
						if (flag)
						{
							return gameData_DungeonDrama;
						}
					}
				}
			}
		}
		return null;
	}

	public void ShowEnterCostNotEnoughNotify(int itemId, int itemNum)
	{
		if (itemId == 3)
		{
			EasyBuy.ShowExchangeStaminaConfirm();
		}
		else
		{
			EasyBuy.ShowItemNotEnoughNotify(itemId, itemNum);
		}
	}

	public void ProtoPhrase_dungeonHistory(ProtoData_Dungeon_getDungeonHistoryElement[] in_history, int eclipseLevel)
	{
		_eclipsePassedDungeonId = math.max(0, eclipseLevel);
		_dungeonHistory.Clear();
		if (in_history == null)
		{
			return;
		}
		foreach (ProtoData_Dungeon_getDungeonHistoryElement protoData_Dungeon_getDungeonHistoryElement in in_history)
		{
			if (protoData_Dungeon_getDungeonHistoryElement == null)
			{
				continue;
			}
			DungeonHistory dungeonHistory = new DungeonHistory(protoData_Dungeon_getDungeonHistoryElement.id);
			dungeonHistory.Status = ((protoData_Dungeon_getDungeonHistoryElement.count > 0) ? 2 : 0);
			dungeonHistory.Rank = protoData_Dungeon_getDungeonHistoryElement.score;
			dungeonHistory.Count = protoData_Dungeon_getDungeonHistoryElement.count;
			dungeonHistory.SweepCount = protoData_Dungeon_getDungeonHistoryElement.sweep_count;
			dungeonHistory.ExtraRewardCount = protoData_Dungeon_getDungeonHistoryElement.extra_reward_count;
			if (protoData_Dungeon_getDungeonHistoryElement._star_list != null)
			{
				for (int j = 0; j < protoData_Dungeon_getDungeonHistoryElement._star_list.Length; j++)
				{
					if (!dungeonHistory.ListChallengeStar.Contains(protoData_Dungeon_getDungeonHistoryElement._star_list[j]))
					{
						dungeonHistory.ListChallengeStar.Add(protoData_Dungeon_getDungeonHistoryElement._star_list[j]);
					}
				}
			}
			if (!_dungeonHistory.ContainsKey(dungeonHistory.Id))
			{
				_dungeonHistory.Add(dungeonHistory.Id, dungeonHistory);
			}
			else
			{
				_dungeonHistory.set_Item(dungeonHistory.Id, dungeonHistory);
			}
		}
	}

	private void TryAdvanceEclipsePassedDungeonId(int dungeonId, int dungeonStatus)
	{
		if (dungeonStatus != 2)
		{
			return;
		}
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonId, checkLegal: false);
		if (data == null || !data.IsEclipseDungeon)
		{
			return;
		}
		EnsureEclipseDungeonRange();
		if (_eclipseFirstDungeon != null && _eclipseLastDungeon != null)
		{
			int num = Mathf.Clamp(dungeonId, _eclipseFirstDungeon.ID, _eclipseLastDungeon.ID);
			if (num > _eclipsePassedDungeonId)
			{
				SetLocalEclipsePassedDungeonId(num);
			}
		}
	}

	public int GetCurrentEclipseLevel()
	{
		EnsureEclipseDungeonRange();
		GameData_Dungeon currentEclipseDungeon = GetCurrentEclipseDungeon();
		if (currentEclipseDungeon == null)
		{
			return -1;
		}
		if (_eclipseFirstDungeon == null)
		{
			return -1;
		}
		return math.max(0, currentEclipseDungeon.ID - _eclipseFirstDungeon.ID);
	}

	public int GetEclipseDungeonDepthIndex(int eclipseDungeonId)
	{
		EnsureEclipseDungeonRange();
		if (_eclipseFirstDungeon == null)
		{
			return 0;
		}
		return math.max(1, eclipseDungeonId - _eclipseFirstDungeon.ID + 1);
	}

	public GameData_Dungeon GetCurrentEclipseDungeon()
	{
		EnsureEclipseDungeonRange();
		if (_eclipseFirstDungeon == null)
		{
			return null;
		}
		if (_eclipsePassedDungeonId <= 0)
		{
			return _eclipseFirstDungeon;
		}
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(_eclipsePassedDungeonId + 1, checkLegal: false);
		if (data != null && data.IsEclipseDungeon)
		{
			return data;
		}
		return _eclipseLastDungeon;
	}

	public int GetCurrentEclipseDungeonId()
	{
		return GetCurrentEclipseDungeon()?.ID ?? 0;
	}

	private void EnsureEclipseDungeonRange()
	{
		if (_eclipseFirstDungeon != null && _eclipseLastDungeon != null)
		{
			return;
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Dungeon> dataList);
		if (dataList == null || dataList.Count == 0)
		{
			_eclipseFirstDungeon = null;
			_eclipseLastDungeon = null;
			return;
		}
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_Dungeon gameData_Dungeon = dataList.get_Item(i);
			if (gameData_Dungeon != null && gameData_Dungeon.IsEclipseDungeon)
			{
				if (_eclipseFirstDungeon == null || gameData_Dungeon.ID < _eclipseFirstDungeon.ID)
				{
					_eclipseFirstDungeon = gameData_Dungeon;
				}
				if (_eclipseLastDungeon == null || gameData_Dungeon.ID > _eclipseLastDungeon.ID)
				{
					_eclipseLastDungeon = gameData_Dungeon;
				}
			}
		}
	}

	private int GetLocalEclipsePassedDungeonId()
	{
		return _eclipsePassedDungeonId;
	}

	private void SetLocalEclipsePassedDungeonId(int dungeonId)
	{
		int num = math.max(0, dungeonId);
		if (num > _eclipsePassedDungeonId)
		{
			_eclipsePassedDungeonId = num;
		}
	}

	public int GetAllDungeonStarNumber()
	{
		int num = 0;
		foreach (KeyValuePair<int, DungeonHistory> item in _dungeonHistory)
		{
			num += item.Value.ListChallengeStar.Count;
		}
		return num;
	}

	public bool IsDungeonPassed(string dungeonDataPREDungeon)
	{
		if (dungeonDataPREDungeon == "")
		{
			return true;
		}
		string value = dungeonDataPREDungeon.Split('|')[0];
		if (_dungeonHistory.ContainsKey(Convert.ToInt32(value)) && _dungeonHistory.get_Item(Convert.ToInt32(value)).Status == 2)
		{
			return true;
		}
		return false;
	}

	public bool IsLimitedDungeon(GameData_Dungeon dungeonData)
	{
		if (dungeonData == null)
		{
			return true;
		}
		if (dungeonData.lockNumber <= 0 && string.IsNullOrEmpty(dungeonData.lockUserCharId) && string.IsNullOrEmpty(dungeonData.lockVirtualCharId) && string.IsNullOrEmpty(dungeonData.forbidCharId))
		{
			return !string.IsNullOrEmpty(dungeonData.optionalVirtualCharId);
		}
		return true;
	}

	public void ProtoPhrase_ChapterReward(ProtoData_Dungeon_ChapterReward[] rewards)
	{
		if (rewards == null)
		{
			return;
		}
		foreach (ProtoData_Dungeon_ChapterReward protoData_Dungeon_ChapterReward in rewards)
		{
			if (_chapterReward.ContainsKey(protoData_Dungeon_ChapterReward.id))
			{
				_chapterReward.get_Item(protoData_Dungeon_ChapterReward.id).Clear();
			}
			else
			{
				_chapterReward.Add(protoData_Dungeon_ChapterReward.id, new List<int>());
			}
			if (protoData_Dungeon_ChapterReward.list != null)
			{
				for (int j = 0; j < protoData_Dungeon_ChapterReward.list.Length; j++)
				{
					_chapterReward.get_Item(protoData_Dungeon_ChapterReward.id).Add(protoData_Dungeon_ChapterReward.list[j]);
				}
			}
		}
	}

	public void ProtoPhrase_DailyBossLimit(int limit)
	{
		_daily_boss_limit = limit;
	}

	public void UpdateChapterReward(int chapterId, int[] arrIndex)
	{
		if (arrIndex != null)
		{
			for (int i = 0; i < arrIndex.Length; i++)
			{
				UpdateChapterReward(chapterId, arrIndex[i]);
			}
		}
	}

	public void UpdateChapterReward(int chapterId, int index)
	{
		if (!_chapterReward.ContainsKey(chapterId))
		{
			_chapterReward.Add(chapterId, new List<int>());
		}
		bool flag = false;
		for (int i = 0; i < _chapterReward.get_Item(chapterId).Count; i++)
		{
			if (_chapterReward.get_Item(chapterId).get_Item(i) == index)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			_chapterReward.get_Item(chapterId).Add(index);
		}
	}

	public List<int> GetChapterRewards(int chapterId)
	{
		if (!_chapterReward.TryGetValue(chapterId, out var value))
		{
			value = new List<int>();
			_chapterReward.Add(chapterId, value);
		}
		return value;
	}

	public int GetChapterPassedCount(int chapterId, bool includeExtra = false)
	{
		int num = 0;
		foreach (KeyValuePair<int, DungeonHistory> item in Singleton<DungeonDataManager>.Get().DungeonHistory)
		{
			int id = item.Value.Id;
			GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(id, checkLegal: false);
			if (data != null && data.chapterId == chapterId && (includeExtra || data.mainJudge != 1))
			{
				num++;
			}
		}
		return num;
	}

	public int GetActChapterPassedCount(int chapterId, bool includeExtra = false)
	{
		int num = 0;
		foreach (KeyValuePair<int, DungeonHistory> item in Singleton<DungeonDataManager>.Get().DungeonHistory)
		{
			int id = item.Value.Id;
			GameData_DungeonDramaActivity data = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(id, checkLegal: false);
			if (data != null && data.chapterId == chapterId && (includeExtra || data.mainJudge != 1))
			{
				num++;
			}
		}
		return num;
	}

	public bool IsChapterAllMainCompleted(int chapterId)
	{
		bool result = false;
		List<GameData_DungeonDrama> list = new List<GameData_DungeonDrama>();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DungeonDrama> dataList);
		if (dataList != null)
		{
			for (int i = 0; i < dataList.Count; i++)
			{
				if (dataList.get_Item(i).chapterId == chapterId && dataList.get_Item(i).mainJudge != 1)
				{
					list.Add(dataList.get_Item(i));
				}
			}
		}
		if (list.Count > 0)
		{
			result = true;
			for (int j = 0; j < list.Count; j++)
			{
				if (!IsDungeonPassed(list.get_Item(j).ID))
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	public bool IsActChapterAllMainCompleted(int chapterId)
	{
		bool result = false;
		List<GameData_DungeonDramaActivity> list = new List<GameData_DungeonDramaActivity>();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DungeonDramaActivity> dataList);
		if (dataList != null)
		{
			for (int i = 0; i < dataList.Count; i++)
			{
				if (dataList.get_Item(i).chapterId == chapterId && dataList.get_Item(i).mainJudge != 1)
				{
					list.Add(dataList.get_Item(i));
				}
			}
		}
		if (list.Count > 0)
		{
			result = true;
			for (int j = 0; j < list.Count; j++)
			{
				if (!IsDungeonPassed(list.get_Item(j).ID))
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}
}
