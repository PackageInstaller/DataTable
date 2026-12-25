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
	public static RiftSectionBehavieInfo GetRiftSectionInfo(int p1, RiftChapterBehavieInfo p2)
	{
		if (p1 == 0 || p2 == null || p2.m_sectionInfos == null)
		{
			return null;
		}
		foreach (RiftSectionBehavieInfo sectionInfo in p2.m_sectionInfos)
		{
			if (sectionInfo.m_sectionId == p1)
			{
				return sectionInfo;
			}
		}
		return null;
	}

	public static ConfigDataRiftChapterInfo GetRiftChapterInfo(RiftChapterDifficult p1, ConfigDataRiftChapterInfo p2)
	{
		if (p2 == null || p2.RiftBookInfo == null)
		{
			return null;
		}
		ConfigDataRiftBookInfo riftBookInfo = p2.RiftBookInfo;
		RiftChapterDifficult hard = p2.Hard;
		RepeatedField<int> repeatedField = p1 switch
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
		}).IndexOf(p2.ID);
		if (num < 0 || num >= repeatedField.Count)
		{
			return null;
		}
		int p3 = repeatedField.get_Item(num);
		return ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p3);
	}

	public static int GetRiftLevelAchNum(int p1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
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

	public static int GetBattleShowAchNum(List<int> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in p1)
		{
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(item);
			if (configDataBattleAchievementInfo != null && !configDataBattleAchievementInfo.IsHide)
			{
				num++;
			}
		}
		return num;
	}

	public static int GetCompleteBattleShowAchNum(List<int> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in p1)
		{
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(item);
			if (configDataBattleAchievementInfo != null && !configDataBattleAchievementInfo.IsHide && GameStaticVar.gamePlayer._0024yKd(item))
			{
				num++;
			}
		}
		return num;
	}

	public static int GetCompleteBattleShowBoxNum(List<int> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in p1)
		{
			if (GameStaticVar.gamePlayer._0024Ald(item))
			{
				num++;
			}
		}
		return num;
	}

	public static bool IsNeedShowLevelDesc(int p1, out int p2)
	{
		p2 = 0;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || configDataRiftSectionInfo == null)
		{
			return true;
		}
		bool result = projectUPlayerContext.GamePlayer._0024pXD(p1, out p2);
		if (configDataRiftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Dialog)
		{
			return result;
		}
		if (p2 != 0 && p2 != 2005)
		{
			return p2 == 3303;
		}
		return true;
	}

	public static bool IsLevelCanFight(int p1, out int p2)
	{
		p2 = 0;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || configDataRiftSectionInfo == null)
		{
			return true;
		}
		bool result = projectUPlayerContext.GamePlayer._0024pXD(p1, out p2);
		if (configDataRiftSectionInfo.SectionContentType == RiftSectionContentType.RiftSectionContentType_Dialog)
		{
			return result;
		}
		if (p2 != 0)
		{
			return p2 == 2005;
		}
		return true;
	}

	public static void StartRiftBattleSectionRaidNetTask(int p1, int p2 = 1, Action p3 = null, ItemGetApproachData p4 = null)
	{
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		RiftBattleSectionRaidNetTask riftBattleSectionRaidNetTask = new RiftBattleSectionRaidNetTask(p1, p2);
		riftBattleSectionRaidNetTask.EventOnStop += (Task task) =>
		{
			RiftBattleSectionRaidNetTask riftBattleSectionRaidNetTask2 = task as RiftBattleSectionRaidNetTask;
			if (riftBattleSectionRaidNetTask2.Result == 0)
			{
				collection.CollectFromTaskAfterReceive(task);
				SweepResultUITask.StartTaskRift(p1, collection, p4, (bool flag) =>
				{
					Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
					if (p3 != null)
					{
						p3();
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

	public static string GetDifficultStr(RiftChapterDifficult p1)
	{
		return p1 switch
		{
			RiftChapterDifficult.RiftChapterDifficult_Normal => ConfigDataUtils._0024thb(StringTableId.StringTableId_RiftTip1), 
			RiftChapterDifficult.RiftChapterDifficult_Hard => ConfigDataUtils._0024thb(StringTableId.StringTableId_RiftTip2), 
			_ => ConfigDataUtils._0024thb(StringTableId.StringTableId_RiftTip3), 
		};
	}

	public static void SetRiftBattleSectionId(int p1)
	{
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = null;
		foreach (KeyValuePair<int, ConfigDataRiftChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftChapterInfo())
		{
			if (item.Value.RiftSectionIds.Contains(p1))
			{
				configDataRiftChapterInfo = item.Value;
				break;
			}
		}
		if (configDataRiftChapterInfo != null && configDataRiftChapterInfo.RiftBookInfo != null && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_Rift, -1);
			projectUPlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_Rift, -1, p1);
		}
	}

	public static ConfigDataRiftChapterInfo GetLastSelectChapter()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		if (projectUPlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_Rift, -1, out var p))
		{
			foreach (KeyValuePair<int, ConfigDataRiftChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftChapterInfo())
			{
				if (item.Value.RiftSectionIds.Contains(p))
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

	public static ConfigDataRiftChapterInfo GetLatestChapterInfo(int p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataRiftBookInfo configDataRiftBookInfo = ConfigDataLoader.Instance.GetConfigDataRiftBookInfo(p1);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || configDataRiftBookInfo == null)
		{
			return null;
		}
		int p2 = 0;
		int p3 = 0;
		bool flag = projectUPlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_Rift, -1, out p3);
		ConfigDataRiftChapterInfo configDataRiftChapterInfo = null;
		if (flag)
		{
			foreach (int chapter in configDataRiftBookInfo.Chapters)
			{
				ConfigDataRiftChapterInfo configDataRiftChapterInfo2 = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(chapter);
				if (configDataRiftChapterInfo2 != null && configDataRiftChapterInfo2.RiftSectionIds.Contains(p3))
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
					if (configDataRiftChapterInfo3 != null && configDataRiftChapterInfo3.RiftSectionIds.Contains(p3))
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
					if (configDataRiftChapterInfo4 != null && configDataRiftChapterInfo4.RiftSectionIds.Contains(p3))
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
				bool flag2 = projectUPlayerContext.GamePlayer._0024RXD(configDataRiftBookInfo.Chapters.get_Item(num), out p2);
				bool flag3 = projectUPlayerContext.GamePlayer._0024sXD(configDataRiftBookInfo.Chapters.get_Item(num));
				if (flag2 && !flag3)
				{
					return ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(configDataRiftBookInfo.Chapters.get_Item(num));
				}
			}
			for (int num2 = configDataRiftBookInfo.HardChapters.Count - 1; num2 >= 0; num2--)
			{
				bool flag4 = projectUPlayerContext.GamePlayer._0024RXD(configDataRiftBookInfo.HardChapters.get_Item(num2), out p2);
				bool flag5 = projectUPlayerContext.GamePlayer._0024sXD(configDataRiftBookInfo.HardChapters.get_Item(num2));
				if (flag4 && !flag5)
				{
					return ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(configDataRiftBookInfo.HardChapters.get_Item(num2));
				}
			}
		}
		return configDataRiftChapterInfo;
	}

	public static void SetPVRedPoint(int p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_Rift, p1);
		}
	}

	public static bool NeedPlayPV(int p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataRiftBookInfo configDataRiftBookInfo = ConfigDataLoader.Instance.GetConfigDataRiftBookInfo(p1);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || configDataRiftBookInfo == null)
		{
			return false;
		}
		if (projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_Rift, p1))
		{
			return false;
		}
		int p2 = 0;
		if (configDataRiftBookInfo.Chapters.Count < 1 || !projectUPlayerContext.GamePlayer._0024RXD(configDataRiftBookInfo.Chapters.get_Item(0), out p2))
		{
			return false;
		}
		return true;
	}
}
