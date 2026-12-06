using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_ActivityCharacterSup : UIController<ActivityCharacterSupModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainLine_GotoDungeon>(CallBack_GotoDungeon);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainLine_GetStageReward>(CallBack_GetStageReward);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActivityCharacterSup_ActivityEnd>(CallBack_ActivityEnd);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainLine_GotoDungeon>(CallBack_GotoDungeon);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainLine_GetStageReward>(CallBack_GetStageReward);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActivityCharacterSup_ActivityEnd>(CallBack_ActivityEnd);
	}

	public void RP_RequestData()
	{
		FlushData_Main_RefreshDeadline();
		FlushData_BossFight_RefreshDeadline();
		FlushData_DungeonHard_RefreshDeadline();
		FlushData_Explore_RefreshDeadline();
		Singleton<SignalManager>.Get().Find<RedUpdate_ActivityCharacterSup_DungeonNormalRed>()?.Invoke();
		Singleton<SignalManager>.Get().Find<RedUpdate_ActivityCharacterSup_DungeonHardRed>()?.Invoke();
	}

	public void RP_BossFight()
	{
		CommonActivityData bossFightActivity = Model.GetBossFightActivity();
		if (bossFightActivity != null)
		{
			if (Singleton<ActivityCharacterManager>.Get().IsActivityProcessing(bossFightActivity.csvData.ID))
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ActivityBossSup });
			}
			else if (bossFightActivity.IsExpired)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Activity_End"));
			}
			else
			{
				CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Activity_OpenAt"), Misc.Timestamp2FormattedString(bossFightActivity.StartTimestamp, "yyyy/MM/dd HH:mm")));
			}
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Activity_NoExist"));
		}
	}

	public void RP_Shop()
	{
		CommonActivityData shopActivity = Model.GetShopActivity();
		if (shopActivity != null)
		{
			if (Singleton<ActivityCharacterManager>.Get().IsActivityProcessing(shopActivity.csvData.ID))
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ActivityCharacterShopSup });
			}
			else if (shopActivity.IsExpired)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Activity_End"));
			}
			else
			{
				CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Activity_OpenAt"), Misc.Timestamp2FormattedString(shopActivity.StartTimestamp, "yyyy/MM/dd HH:mm")));
			}
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Activity_NoExist"));
		}
	}

	public void RP_Coin()
	{
		CommonUI.ShowCommonItemTips(Singleton<ActivityCharacterManager>.Get().GetActCoin(Model.ActivityId));
	}

	public void RP_Task()
	{
		CommonActivityData taskActivity = Model.GetTaskActivity();
		if (taskActivity != null)
		{
			if (Singleton<ActivityCharacterManager>.Get().IsActivityProcessing(taskActivity.csvData.ID))
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ActivityCharacterTaskSup });
			}
			else if (taskActivity.IsExpired)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Activity_End"));
			}
			else
			{
				CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Activity_OpenAt"), Misc.Timestamp2FormattedString(taskActivity.StartTimestamp, "yyyy/MM/dd HH:mm")));
			}
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Activity_NoExist"));
		}
	}

	public void RP_Record()
	{
		Singleton<CatalogMgr>.Get().SelectActChapter = Model.CompActChapter;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogActStorySupList });
	}

	public void RP_StoryNormal()
	{
		Model.SwitchDiff(0);
		CommonActivityData dungeonActivity = Model.GetDungeonActivity();
		if (dungeonActivity != null)
		{
			if (Singleton<ActivityCharacterManager>.Get().IsActivityProcessing(dungeonActivity.csvData.ID))
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ActivityDungeonEntranceSup });
			}
			else if (dungeonActivity.IsExpired)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Activity_End"));
			}
			else
			{
				CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Activity_OpenAt"), Misc.Timestamp2FormattedString(dungeonActivity.StartTimestamp, "yyyy/MM/dd HH:mm")));
			}
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Activity_NoExist"));
		}
	}

	public void RP_StoryHard()
	{
		Model.SwitchDiff(1);
		CommonActivityData dungeonActivity = Model.GetDungeonActivity();
		if (dungeonActivity != null)
		{
			if (Singleton<ActivityCharacterManager>.Get().IsActivityProcessing(dungeonActivity.csvData.ID))
			{
				if (Model.Current != null)
				{
					GameData_DungeonChapterActivityEx data = Singleton<DataHub>.Get().GetData<GameData_DungeonChapterActivityEx>(Model.Current.chapterId);
					if (data != null)
					{
						long num = (long)(Misc.TimeStringDataTime(data.startDate) - Misc.LocalDateTime197011()).TotalSeconds;
						if (num > Misc.GetServerTime_tsSec())
						{
							CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Activity_OpenAt"), Misc.Timestamp2FormattedString(num + 1, "yyyy/MM/dd HH:mm")));
							return;
						}
						GameData_Dungeon gameData_Dungeon = null;
						string[] array = Model.Current.preLevel.Split('|');
						for (int i = 0; i < array.Length; i++)
						{
							if (int.TryParse(array[i], out var result))
							{
								GameData_Dungeon data2 = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(result);
								if (data2 != null && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(result))
								{
									gameData_Dungeon = data2;
									break;
								}
							}
						}
						if (gameData_Dungeon != null)
						{
							CommonUI.ShowFloatText(string.Format(Localization.Get("Common_DungeonLock_Tip3"), gameData_Dungeon.name));
							return;
						}
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ActivityDungeonEntranceSup });
					}
					else
					{
						CommonUI.ShowFloatText(Localization.Get("UI_Activity_NoExist"));
					}
				}
				else
				{
					CommonUI.ShowFloatText(Localization.Get("UI_Activity_NoExist"));
				}
			}
			else if (dungeonActivity.IsExpired)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Activity_End"));
			}
			else
			{
				CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Activity_OpenAt"), Misc.Timestamp2FormattedString(dungeonActivity.StartTimestamp, "yyyy/MM/dd HH:mm")));
			}
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Activity_NoExist"));
		}
	}

	public void RP_Explore()
	{
		CommonActivityData exploreActivity = Model.GetExploreActivity();
		if (exploreActivity != null)
		{
			if (Singleton<ActivityCharacterManager>.Get().IsActivityProcessing(exploreActivity.csvData.ID))
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ActivityExploreSup });
			}
			else if (exploreActivity.IsExpired)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Activity_End"));
			}
			else
			{
				CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Activity_OpenAt"), Misc.Timestamp2FormattedString(exploreActivity.StartTimestamp, "yyyy/MM/dd HH:mm")));
			}
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Activity_NoExist"));
		}
	}

	public void RP_RequestStoryData()
	{
		RefreshFinishRewardState();
		FlushData_Dungeon_RefreshStoryList();
		FlushData_Dungeon_RefreshCurrent();
		FlushData_Dungeon_RefreshReward();
		FlushData_Dungeon_RefreshPreOrNext();
		Singleton<SignalManager>.Get().Find<RedUpdate_ActivityCharacterSup_DungeonNormalOtherRed>()?.Invoke();
	}

	public void RP_ShowReward()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ActivityDungeonStageRewardSup });
	}

	public void RP_RequestRewardData()
	{
		RefreshFinishRewardState();
		FlushData_Dungeon_RefreshRewardInfo();
		FlushData_Dungeon_RefreshFinishRewardState();
		FlushData_Dungeon_RefreshStageRewardState();
		FlushData_Dungeon_RefreshQuickBtnState();
	}

	public void RP_ShowFinishReward()
	{
		if (Model.Chapter == null)
		{
			return;
		}
		if (Singleton<DungeonDataManager>.Get().IsActChapterAllMainCompleted(Model.Chapter.ID))
		{
			if (Model.FinishRewardGot)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Reward_Got"));
				return;
			}
			int iD = Model.Chapter.ID;
			GetFinishReward(iD, (List<ProtoData_Item> rewards) =>
			{
				FlushData_Dungeon_RefreshFinishRewardState();
				FlushData_Dungeon_RefreshReward();
				FlushData_Dungeon_RefreshQuickBtnState();
				Singleton<SignalManager>.Get().Find<RedUpdate_Dungeon_RewardRed>()?.Invoke();
				CommonUI.ShowRewardList(rewards);
			});
			return;
		}
		List<VecInt2> list = new List<VecInt2>();
		string[] array = Model.Chapter.finishRewardShow.Split('|');
		for (int num = 0; num < array.Length; num++)
		{
			string[] array2 = array[num].Split(';');
			if (array2.Length >= 2)
			{
				int.TryParse(array2[0], out var result);
				int.TryParse(array2[1], out var result2);
				if (result > 0 && result2 > 0)
				{
					list.Add(new VecInt2(result, result2));
				}
			}
		}
		if (list.Count > 0)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(list.get_Item(0).x);
			if (data != null)
			{
				CommonUI.ShowCommonItemTips(data);
			}
		}
	}

	public void RP_GetAllReward()
	{
		if (Model.Chapter == null || string.IsNullOrEmpty(Model.Chapter.stageReward))
		{
			return;
		}
		int current = Singleton<DungeonDataManager>.Get().GetActChapterPassedCount(Model.Chapter.ID);
		int max = Model.GetAllMainCount();
		List<int> rewards = Singleton<DungeonDataManager>.Get().GetChapterRewards(Model.Chapter.ID);
		List<int> list = new List<int>();
		string[] array = Model.Chapter.stageReward.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(';');
			if (array2.Length >= 2)
			{
				int.TryParse(array2[0], out var result);
				if (!rewards.Contains(i) && current >= result)
				{
					list.Add(i);
				}
			}
		}
		int chapterId = Model.Chapter.ID;
		if (list.Count > 0)
		{
			int[] stage = list.ToArray();
			List<ProtoData_Item> rewardList = new List<ProtoData_Item>();
			GetStageReward(chapterId, stage, (List<ProtoData_Item> show) =>
			{
				rewardList.AddRange(show);
				if (!rewards.Contains(-1) && current >= max)
				{
					GetFinishReward(chapterId, (List<ProtoData_Item> collection) =>
					{
						rewardList.AddRange(collection);
						FlushData_Dungeon_RefreshStageRewardState();
						FlushData_Dungeon_RefreshFinishRewardState();
						FlushData_Dungeon_RefreshQuickBtnState();
						FlushData_Dungeon_RefreshReward();
						Singleton<SignalManager>.Get().Find<RedUpdate_Dungeon_RewardRed>()?.Invoke();
						CommonUI.ShowRewardList(rewardList);
					});
				}
				else
				{
					FlushData_Dungeon_RefreshStageRewardState();
					FlushData_Dungeon_RefreshQuickBtnState();
					FlushData_Dungeon_RefreshReward();
					Singleton<SignalManager>.Get().Find<RedUpdate_Dungeon_RewardRed>()?.Invoke();
					CommonUI.ShowRewardList(rewardList);
				}
			});
		}
		else if (!rewards.Contains(-1) && current >= max)
		{
			GetFinishReward(chapterId, (List<ProtoData_Item> show) =>
			{
				FlushData_Dungeon_RefreshFinishRewardState();
				FlushData_Dungeon_RefreshQuickBtnState();
				FlushData_Dungeon_RefreshReward();
				Singleton<SignalManager>.Get().Find<RedUpdate_Dungeon_RewardRed>()?.Invoke();
				CommonUI.ShowRewardList(show);
			});
		}
		else
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_Task_Tip1"));
		}
	}

	public void RP_SwitchDiff(int diff, Action finish)
	{
		if (Model.Chapter == null || Model.Chapter.diff == diff)
		{
			return;
		}
		int chapterId = Model.Chapter.chapterId;
		GameData_DungeonChapterActivity chapter = Model.GetChapter(chapterId, diff);
		if (chapter == null)
		{
			return;
		}
		var (flag, id) = CheckChapterUnlock(chapter);
		if (flag)
		{
			finish?.Invoke();
			Model.SwitchDiff(diff);
			RP_RequestStoryData();
			return;
		}
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(id);
		if (data != null)
		{
			CommonUI.ShowFloatText(string.Format(Localization.Get("Common_DungeonLock_Tip3"), data.name));
		}
	}

	public void RP_SwitchPreOrNext()
	{
		if (Model.Chapter == null)
		{
			return;
		}
		int num = Model.Chapter.chapterId + 1;
		GameData_DungeonChapterActivity chapter = Model.GetChapter(num, Model.Chapter.diff);
		if (chapter == null)
		{
			num = 1;
			chapter = Model.GetChapter(num, Model.Chapter.diff);
		}
		if (chapter == null)
		{
			return;
		}
		GameData_DungeonChapterActivityEx data = Singleton<DataHub>.Get().GetData<GameData_DungeonChapterActivityEx>(chapter.ID);
		if (data == null)
		{
			return;
		}
		double totalSeconds = Misc.TimeStringDataTime(data.startDate).Subtract(Misc.GetServerTime_dt()).TotalSeconds;
		if (totalSeconds > 0.0)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(totalSeconds);
			CommonUI.ShowFloatText(string.Format(Localization.Get("UI_DaiBi_DungeonOpenD"), Mathf.CeilToInt((float)timeSpan.TotalDays)));
			return;
		}
		var (flag, id) = CheckChapterUnlock(chapter);
		if (flag)
		{
			Model.SwitchPreOrNext(num);
			RP_RequestStoryData();
			Singleton<SignalManager>.Get().Find<RedUpdate_ActivityCharacterSup_DungeonNormalOtherRed>()?.Invoke();
			return;
		}
		GameData_DungeonDramaActivity data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(id);
		if (data2 != null)
		{
			GameData_DungeonChapterActivity data3 = Singleton<DataHub>.Get().GetData<GameData_DungeonChapterActivity>(data2.chapterId);
			if (data3 != null)
			{
				CommonUI.ShowFloatText(string.Format(Localization.Get("UI_DaiBi_PassChapter"), data3.name));
			}
			else
			{
				CommonUI.ShowFloatText(Localization.Get("UI_DaiBi_PassPreChapterTip"));
			}
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_DaiBi_PassPreChapterTip"));
		}
	}

	private void CallBack_GotoDungeon(int chapterId)
	{
		if (Model.Chapter != null && chapterId == Model.Chapter.ID)
		{
			HelperGotoUI.Go($"{42};{Model.ActivityId};2");
		}
	}

	private void CallBack_GetStageReward(int stage, int chapterId)
	{
		if (Model.Chapter != null && chapterId == Model.Chapter.ID)
		{
			int[] stage2 = new int[1] { stage };
			GetStageReward(chapterId, stage2, (List<ProtoData_Item> rewards) =>
			{
				FlushData_Dungeon_RefreshStageRewardState();
				FlushData_Dungeon_RefreshReward();
				FlushData_Dungeon_RefreshQuickBtnState();
				Singleton<SignalManager>.Get().Find<RedUpdate_Dungeon_RewardRed>()?.Invoke();
				CommonUI.ShowRewardList(rewards);
			});
		}
	}

	private void CallBack_ActivityEnd(CommonActivityData activity)
	{
		if (activity == null || activity.csvData == null || !activity.IsExpired || activity.csvData.ID != Model.ActivityId)
		{
			return;
		}
		Model.Reset();
		if (!MonoSingleton<UIMgr>.Valid() || !MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_ActivityCharacter, ignoreInvisible: true))
		{
			return;
		}
		CommonUI.ShowConfirmTips(Localization.Get("UI_Activity_End"), Localization.Get("FloatText__serverCommonError"), () =>
		{
			if (GLMisc.InCity())
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_BackHome>(Array.Empty<object>());
			}
		});
	}

	private void FlushData_Main_RefreshDeadline()
	{
		CommonActivityData commonActivityData = Singleton<ActivityCharacterManager>.Get().GetCommonActivityData(Model.ActivityId);
		if (commonActivityData != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Main_RefreshDeadline>()?.Invoke(commonActivityData.EndTimestamp);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Main_RefreshDeadline>()?.Invoke(0L);
		}
	}

	private void FlushData_BossFight_RefreshDeadline()
	{
		CommonActivityData bossFightActivity = Model.GetBossFightActivity();
		if (bossFightActivity != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Main_RefreshBossFightTime>()?.Invoke(bossFightActivity.StartTimestamp, bossFightActivity.EndTimestamp);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Main_RefreshBossFightTime>()?.Invoke(0L, 0L);
		}
	}

	private void FlushData_DungeonHard_RefreshDeadline()
	{
		GameData_DungeonDramaActivity firstDungeonByDiff = Model.GetFirstDungeonByDiff(1);
		if (firstDungeonByDiff != null)
		{
			CommonActivityData commonActivityData = Singleton<ActivityCharacterManager>.Get().GetCommonActivityData(firstDungeonByDiff.activityId);
			if (commonActivityData != null)
			{
				List<GameData_Dungeon> list = new List<GameData_Dungeon>();
				string[] array = firstDungeonByDiff.preLevel.Split('|');
				for (int i = 0; i < array.Length; i++)
				{
					if (int.TryParse(array[i], out var result))
					{
						GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(result);
						if (data != null)
						{
							list.Add(data);
						}
					}
				}
				GameData_DungeonChapterActivityEx data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonChapterActivityEx>(firstDungeonByDiff.chapterId);
				if (data2 != null)
				{
					long num = (long)(Misc.TimeStringDataTime(data2.startDate) - Misc.LocalDateTime197011()).TotalSeconds;
					if (num > commonActivityData.StartTimestamp)
					{
						Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Main_RefreshStoryHardTime>()?.Invoke(num, commonActivityData.EndTimestamp, list);
					}
					else
					{
						Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Main_RefreshStoryHardTime>()?.Invoke(commonActivityData.StartTimestamp, commonActivityData.EndTimestamp, list);
					}
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Main_RefreshStoryHardTime>()?.Invoke(commonActivityData.StartTimestamp, commonActivityData.EndTimestamp, list);
				}
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Main_RefreshStoryHardTime>()?.Invoke(0L, 0L, null);
			}
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Main_RefreshStoryHardTime>()?.Invoke(0L, 0L, null);
		}
	}

	private void FlushData_Explore_RefreshDeadline()
	{
		CommonActivityData exploreActivity = Model.GetExploreActivity();
		if (exploreActivity != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Main_RefreshExploreTime>()?.Invoke(exploreActivity.StartTimestamp, exploreActivity.EndTimestamp);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Main_RefreshExploreTime>()?.Invoke(0L, 0L);
		}
	}

	private void FlushData_Dungeon_RefreshStoryList()
	{
		if (Model.Chapter != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshStory>()?.Invoke(Model.Chapter, Model.DramaList);
		}
	}

	private void FlushData_Dungeon_RefreshCurrent()
	{
		if (Model.Current != null && Model.Current.ID != 0)
		{
			bool latest = !Singleton<DungeonDataManager>.Get().DungeonHistory.ContainsKey(Model.Current.ID);
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Dungeon_RequestCurrent>()?.Invoke(Model.Current, latest);
		}
	}

	private void FlushData_Dungeon_RefreshReward()
	{
		if (Model.Chapter != null)
		{
			int actChapterPassedCount = Singleton<DungeonDataManager>.Get().GetActChapterPassedCount(Model.Chapter.ID);
			int allMainCount = Model.GetAllMainCount();
			int state = (Singleton<RedManager>.Get().CheckActDungeonRewardRed(Model.Chapter.ID) ? 1 : ((actChapterPassedCount >= allMainCount) ? 2 : 0));
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshReward>()?.Invoke(actChapterPassedCount, allMainCount, state);
		}
	}

	private void FlushData_Dungeon_RefreshRewardInfo()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshRewardInfo>()?.Invoke(Model.Chapter);
	}

	private void FlushData_Dungeon_RefreshFinishRewardState()
	{
		if (Model.Chapter != null)
		{
			int actChapterPassedCount = Singleton<DungeonDataManager>.Get().GetActChapterPassedCount(Model.Chapter.ID);
			int allMainCount = Model.GetAllMainCount();
			int in_z = (Model.FinishRewardGot ? 1 : 0);
			VecInt3 prog = new VecInt3(actChapterPassedCount, allMainCount, in_z);
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshFinishRewardState>()?.Invoke(prog);
		}
	}

	private void FlushData_Dungeon_RefreshQuickBtnState()
	{
		if (Model.Chapter == null || string.IsNullOrEmpty(Model.Chapter.stageReward))
		{
			return;
		}
		int actChapterPassedCount = Singleton<DungeonDataManager>.Get().GetActChapterPassedCount(Model.Chapter.ID);
		int allMainCount = Model.GetAllMainCount();
		List<int> chapterRewards = Singleton<DungeonDataManager>.Get().GetChapterRewards(Model.Chapter.ID);
		List<int> list = new List<int>();
		string[] array = Model.Chapter.stageReward.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(';');
			if (array2.Length >= 2)
			{
				int.TryParse(array2[0], out var result);
				if (!chapterRewards.Contains(i) && actChapterPassedCount >= result)
				{
					list.Add(i);
				}
			}
		}
		bool canQuick = list.Count > 0 || (!chapterRewards.Contains(-1) && actChapterPassedCount >= allMainCount);
		Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshQuickBtnState>()?.Invoke(canQuick);
	}

	private void FlushData_Dungeon_RefreshStageRewardState()
	{
		if (Model.Chapter != null)
		{
			int actChapterPassedCount = Singleton<DungeonDataManager>.Get().GetActChapterPassedCount(Model.Chapter.ID);
			List<int> chapterRewards = Singleton<DungeonDataManager>.Get().GetChapterRewards(Model.Chapter.ID);
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshStageRewardState>()?.Invoke(actChapterPassedCount, chapterRewards);
		}
	}

	private void FlushData_Dungeon_RefreshPreOrNext()
	{
		if (Model.Chapter != null)
		{
			int chapterId = Model.Chapter.chapterId + 1;
			GameData_DungeonChapterActivity chapter = Model.GetChapter(chapterId, Model.Chapter.diff);
			if (chapter == null)
			{
				chapterId = 1;
				chapter = Model.GetChapter(chapterId, Model.Chapter.diff);
			}
			if (Model.Chapter.diff == 1)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshDiffLockState>()?.Invoke(null);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshDiffLockState>()?.Invoke(chapter);
			}
		}
	}

	private void RefreshFinishRewardState()
	{
		if (Model.Chapter == null)
		{
			return;
		}
		List<int> chapterRewards = Singleton<DungeonDataManager>.Get().GetChapterRewards(Model.Chapter.ID);
		bool finishRewardGot = false;
		if (chapterRewards != null)
		{
			for (int i = 0; i < chapterRewards.Count; i++)
			{
				if (chapterRewards.get_Item(i) == -1)
				{
					finishRewardGot = true;
					break;
				}
			}
		}
		Model.FinishRewardGot = finishRewardGot;
	}

	private void GetStageReward(int chapterId, int[] stage, Action<List<ProtoData_Item>> success)
	{
		string url = Proto_Dungeon_GetStageReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Dungeon_GetStageReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
				Singleton<DungeonDataManager>.Get().UpdateChapterReward(chapterId, stage);
				success?.Invoke(new List<ProtoData_Item>(proto.DATA));
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, chapterId, stage);
	}

	private void GetFinishReward(int chapterId, Action<List<ProtoData_Item>> success)
	{
		string url = Proto_Dungeon_GetFinishReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Dungeon_GetFinishReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
				Singleton<DungeonDataManager>.Get().UpdateChapterReward(chapterId, -1);
				Model.FinishRewardGot = true;
				success?.Invoke(new List<ProtoData_Item>(proto.DATA));
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, chapterId);
	}

	private (bool, int) CheckChapterUnlock(GameData_DungeonChapterActivity chapter)
	{
		bool item = true;
		int item2 = 0;
		string[] array = chapter.preDungeon.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			int.TryParse(array[i], out var result);
			if (result > 0 && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(result))
			{
				item = false;
				item2 = result;
				break;
			}
		}
		return (item, item2);
	}
}
