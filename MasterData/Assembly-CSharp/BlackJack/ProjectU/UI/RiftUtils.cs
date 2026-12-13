using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.UI;

public class RiftUtils
{
	public static RiftSectionBehavieInfo GetRiftSectionInfo(int _1, RiftChapterBehavieInfo _1)
	{
		if (_1 == 0 || _1 == null || _1.m_sectionInfos == null)
		{
			return null;
		}
		foreach (RiftSectionBehavieInfo sectionInfo in _1.m_sectionInfos)
		{
			if (sectionInfo.m_sectionId == _1)
			{
				return sectionInfo;
			}
		}
		return null;
	}

	public static ConfigDataRiftChapterInfo GetRiftChapterInfo(RiftChapterDifficult _1, ConfigDataRiftChapterInfo _1)
	{
		if (_1 == null || _1.RiftBookInfo == null)
		{
			return null;
		}
		ConfigDataRiftBookInfo riftBookInfo = _1.RiftBookInfo;
		RiftChapterDifficult hard = _1.Hard;
		RepeatedField<int> repeatedField = _1 switch
		{
			RiftChapterDifficult.RiftChapterDifficult_Difficult => riftBookInfo.RealChapters, 
			RiftChapterDifficult.RiftChapterDifficult_Hard => riftBookInfo.HardChapters, 
			RiftChapterDifficult.RiftChapterDifficult_Normal => riftBookInfo.Chapters, 
			_ => null, 
		};
		int num = (hard switch
		{
			RiftChapterDifficult.RiftChapterDifficult_Difficult => riftBookInfo.RealChapters, 
			RiftChapterDifficult.RiftChapterDifficult_Hard => riftBookInfo.HardChapters, 
			RiftChapterDifficult.RiftChapterDifficult_Normal => riftBookInfo.Chapters, 
			_ => null, 
		}).IndexOf(_1.ID);
		if (num < 0 || num >= repeatedField.Count)
		{
			return null;
		}
		int num2 = repeatedField.get_Item(num);
		return ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(num2);
	}

	public static int GetRiftLevelAchNum(int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (ConfigDataBattleAchievementInfo battleAchievementInfo in configDataBattleSceneInfo.BattleAchievementInfos)
		{
			if (!battleAchievementInfo.IsHide)
			{
				num++;
			}
		}
		return num;
	}

	public static int GetBattleShowAchNum(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in _1)
		{
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(item);
			if (configDataBattleAchievementInfo != null && !configDataBattleAchievementInfo.IsHide)
			{
				num++;
			}
		}
		return num;
	}

	public static int GetCompleteBattleShowAchNum(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in _1)
		{
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(item);
			if (configDataBattleAchievementInfo != null && !configDataBattleAchievementInfo.IsHide && GameStaticVar.gamePlayer._0024wJd(item))
			{
				num++;
			}
		}
		return num;
	}

	public static int GetCompleteBattleShowBoxNum(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in _1)
		{
			if (GameStaticVar.gamePlayer._0024YJd(item))
			{
				num++;
			}
		}
		return num;
	}

	public static bool IsNeedShowLevelDesc(int _1, out int _1)
	{
		_1 = 0;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || configDataRiftSectionInfo == null)
		{
			return true;
		}
		bool result = projectUPlayerContext.GamePlayer._0024nWD(_1, out _1);
		if (configDataRiftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Dialog)
		{
			return result;
		}
		if (_1 != 0 && _1 != 2005)
		{
			return _1 == 3303;
		}
		return true;
	}

	public static bool IsLevelCanFight(int _1, out int _1)
	{
		_1 = 0;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || configDataRiftSectionInfo == null)
		{
			return true;
		}
		bool result = projectUPlayerContext.GamePlayer._0024nWD(_1, out _1);
		if (configDataRiftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Dialog)
		{
			return result;
		}
		if (_1 != 0)
		{
			return _1 == 2005;
		}
		return true;
	}

	public static void StartRiftBattleSectionRaidNetTask(int _1, int _1 = 1, Action _1 = null, ItemGetApproachData _1 = null)
	{
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		RiftBattleSectionRaidNetTask riftBattleSectionRaidNetTask = new RiftBattleSectionRaidNetTask(_1, _1);
		riftBattleSectionRaidNetTask.EventOnStop += (Task task) =>
		{
			RiftBattleSectionRaidNetTask riftBattleSectionRaidNetTask2 = task as RiftBattleSectionRaidNetTask;
			if (riftBattleSectionRaidNetTask2.Result == 0)
			{
				collection.CollectFromTaskAfterReceive(task);
				SweepResultUITask.StartTaskRift(_1, collection, _1, delegate
				{
					Singleton<EventManager>.Instance._0024vNb(EventID.Bag_ItemChange);
					if (_1 != null)
					{
						_1();
					}
				});
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(riftBattleSectionRaidNetTask2.Result);
			}
		};
		riftBattleSectionRaidNetTask.Start();
	}

	public static string GetDifficultStr(RiftChapterDifficult _1)
	{
		return _1 switch
		{
			RiftChapterDifficult.RiftChapterDifficult_Normal => ConfigDataUtils._0024nGb(StringTableId.StringTableId_RiftTip1), 
			RiftChapterDifficult.RiftChapterDifficult_Hard => ConfigDataUtils._0024nGb(StringTableId.StringTableId_RiftTip2), 
			_ => ConfigDataUtils._0024nGb(StringTableId.StringTableId_RiftTip3), 
		};
	}

	public static void SetRiftBattleSectionId(int _1)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = null;
		foreach (KeyValuePair<int, ConfigDataRiftChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftChapterInfo())
		{
			if (item.Value.RiftSectionIds.Contains(_1))
			{
				configDataRiftChapterInfo = item.Value;
				break;
			}
		}
		if (configDataRiftChapterInfo != null && configDataRiftChapterInfo.RiftBookInfo != null && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_Rift, -1);
			projectUPlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_Rift, -1, _1);
		}
	}

	public static ConfigDataRiftChapterInfo GetLastSelectChapter()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		if (projectUPlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_Rift, -1, out var ))
		{
			foreach (KeyValuePair<int, ConfigDataRiftChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftChapterInfo())
			{
				if (item.Value.RiftSectionIds.Contains())
				{
					return item.Value;
				}
			}
		}
		Dictionary<int, ConfigDataRiftBookInfo> allConfigDataRiftBookInfo = ConfigDataLoader.Instance.GetAllConfigDataRiftBookInfo();
		List<ConfigDataRiftBookInfo> list = new List<ConfigDataRiftBookInfo>();
		list.AddRange(allConfigDataRiftBookInfo.Values);
		list.Sort((ConfigDataRiftBookInfo configDataRiftBookInfo, ConfigDataRiftBookInfo configDataRiftBookInfo2) => configDataRiftBookInfo.ID - configDataRiftBookInfo2.ID);
		for (int num = 0; num < list.Count; num++)
		{
			ConfigDataRiftChapterInfo latestChapterInfo = GetLatestChapterInfo(list.get_Item(num).ID);
			if (latestChapterInfo != null)
			{
				return latestChapterInfo;
			}
		}
		return null;
	}

	public static ConfigDataRiftChapterInfo GetLatestChapterInfo(int _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataRiftBookInfo configDataRiftBookInfo = ConfigDataLoader.Instance.GetConfigDataRiftBookInfo(_1);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || configDataRiftBookInfo == null)
		{
			return null;
		}
		int _2 = 0;
		int _3 = 0;
		bool flag = projectUPlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_Rift, -1, out _3);
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = null;
		if (flag)
		{
			foreach (int chapter in configDataRiftBookInfo.Chapters)
			{
				ConfigDataRiftChapterInfo configDataRiftChapterInfo2 = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(chapter);
				if (configDataRiftChapterInfo2 != null && configDataRiftChapterInfo2.RiftSectionIds.Contains(_3))
				{
					configDataRiftChapterInfo = configDataRiftChapterInfo2;
					break;
				}
			}
			if (configDataRiftChapterInfo == null)
			{
				foreach (int hardChapter in configDataRiftBookInfo.HardChapters)
				{
					ConfigDataRiftChapterInfo configDataRiftChapterInfo3 = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(hardChapter);
					if (configDataRiftChapterInfo3 != null && configDataRiftChapterInfo3.RiftSectionIds.Contains(_3))
					{
						configDataRiftChapterInfo = configDataRiftChapterInfo3;
						break;
					}
				}
			}
			if (configDataRiftChapterInfo == null)
			{
				foreach (int realChapter in configDataRiftBookInfo.RealChapters)
				{
					ConfigDataRiftChapterInfo configDataRiftChapterInfo4 = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(realChapter);
					if (configDataRiftChapterInfo4 != null && configDataRiftChapterInfo4.RiftSectionIds.Contains(_3))
					{
						configDataRiftChapterInfo = configDataRiftChapterInfo4;
						break;
					}
				}
			}
		}
		if (configDataRiftChapterInfo == null)
		{
			for (int num = configDataRiftBookInfo.Chapters.Count - 1; num >= 0; num--)
			{
				bool flag2 = projectUPlayerContext.GamePlayer._0024PWD(configDataRiftBookInfo.Chapters.get_Item(num), out _2);
				bool flag3 = projectUPlayerContext.GamePlayer._0024qWD(configDataRiftBookInfo.Chapters.get_Item(num));
				if (flag2 && !flag3)
				{
					return ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(configDataRiftBookInfo.Chapters.get_Item(num));
				}
			}
			for (int num2 = configDataRiftBookInfo.HardChapters.Count - 1; num2 >= 0; num2--)
			{
				bool flag4 = projectUPlayerContext.GamePlayer._0024PWD(configDataRiftBookInfo.HardChapters.get_Item(num2), out _2);
				bool flag5 = projectUPlayerContext.GamePlayer._0024qWD(configDataRiftBookInfo.HardChapters.get_Item(num2));
				if (flag4 && !flag5)
				{
					return ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(configDataRiftBookInfo.HardChapters.get_Item(num2));
				}
			}
		}
		return configDataRiftChapterInfo;
	}

	public static void SetPVRedPoint(int _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_Rift, _1);
		}
	}

	public static bool NeedPlayPV(int _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataRiftBookInfo configDataRiftBookInfo = ConfigDataLoader.Instance.GetConfigDataRiftBookInfo(_1);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || configDataRiftBookInfo == null)
		{
			return false;
		}
		if (projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_Rift, _1))
		{
			return false;
		}
		int _2 = 0;
		if (configDataRiftBookInfo.Chapters.Count < 1 || !projectUPlayerContext.GamePlayer._0024PWD(configDataRiftBookInfo.Chapters.get_Item(0), out _2))
		{
			return false;
		}
		return true;
	}
}
