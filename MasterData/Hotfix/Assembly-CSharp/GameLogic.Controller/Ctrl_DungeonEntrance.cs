using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_DungeonEntrance : UIController<DungeonEntranceModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainLine_GotoDungeon>(CallBack_GotoDungeon);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainLine_GetStageReward>(CallBack_GetStageReward);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainLine_GotoDungeon>(CallBack_GotoDungeon);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainLine_GetStageReward>(CallBack_GetStageReward);
	}

	public void RP_RequestData()
	{
		RefreshFinishRewardState();
		FlushData_RefreshDramaList();
		FlushData_RefreshCurrent();
		FlushData_RefreshReward();
		FlushData_RefreshHoldUp();
	}

	public void RP_RequestRewardData()
	{
		RefreshFinishRewardState();
		FlushData_RefreshRewardInfo();
		FlushData_RefreshFinishRewardState();
		FlushData_RefreshStageRewardState();
		FlushData_RefreshQuickBtnState();
	}

	public void RP_ShowReward()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_DungeonStageReward });
	}

	public void RP_ShowFinishReward()
	{
		bool flag = false;
		if (Model.Chapter != null)
		{
			flag = Singleton<DungeonDataManager>.Get().IsChapterAllMainCompleted(Model.Chapter.ID);
		}
		if (flag)
		{
			if (Model.FinishRewardGot)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Reward_Got"));
				return;
			}
			int iD = Model.Chapter.ID;
			GetFinishReward(iD, (List<ProtoData_Item> rewards) =>
			{
				FlushData_RefreshFinishRewardState();
				FlushData_RefreshReward();
				FlushData_RefreshQuickBtnState();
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
		int current = Singleton<DungeonDataManager>.Get().GetChapterPassedCount(Model.Chapter.ID);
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
						FlushData_RefreshStageRewardState();
						FlushData_RefreshFinishRewardState();
						FlushData_RefreshQuickBtnState();
						FlushData_RefreshReward();
						Singleton<SignalManager>.Get().Find<RedUpdate_Dungeon_RewardRed>()?.Invoke();
						CommonUI.ShowRewardList(rewardList);
					});
				}
				else
				{
					FlushData_RefreshStageRewardState();
					FlushData_RefreshReward();
					FlushData_RefreshQuickBtnState();
					Singleton<SignalManager>.Get().Find<RedUpdate_Dungeon_RewardRed>()?.Invoke();
					CommonUI.ShowRewardList(rewardList);
				}
			});
		}
		else if (!rewards.Contains(-1) && current >= max)
		{
			GetFinishReward(chapterId, (List<ProtoData_Item> show) =>
			{
				FlushData_RefreshFinishRewardState();
				FlushData_RefreshQuickBtnState();
				FlushData_RefreshReward();
				Singleton<SignalManager>.Get().Find<RedUpdate_Dungeon_RewardRed>()?.Invoke();
				CommonUI.ShowRewardList(show);
			});
		}
		else
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_Task_Tip1"));
		}
	}

	private void CallBack_GotoDungeon(int chapterId)
	{
		if (Model.Chapter != null && chapterId == Model.Chapter.ID)
		{
			HelperGotoUI.Go(12 + ";" + Model.Chapter.chapterId + ";0");
		}
	}

	private void CallBack_GetStageReward(int stage, int chapterId)
	{
		if (Model.Chapter != null && chapterId == Model.Chapter.ID)
		{
			int[] stage2 = new int[1] { stage };
			GetStageReward(chapterId, stage2, (List<ProtoData_Item> rewards) =>
			{
				FlushData_RefreshStageRewardState();
				FlushData_RefreshReward();
				FlushData_RefreshQuickBtnState();
				Singleton<SignalManager>.Get().Find<RedUpdate_Dungeon_RewardRed>()?.Invoke();
				CommonUI.ShowRewardList(rewards);
			});
		}
	}

	private void FlushData_RefreshDramaList()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_MainLine_RequestData>()?.Invoke(Model.Chapter, Model.DramaList);
	}

	private void FlushData_RefreshCurrent()
	{
		if (Model.Current != null && Model.Current.ID != 0)
		{
			bool latest = !Singleton<DungeonDataManager>.Get().DungeonHistory.ContainsKey(Model.Current.ID);
			Singleton<SignalManager>.Get().Find<Signal_Flush_MainLine_RequestCurrent>()?.Invoke(Model.Current, latest);
		}
	}

	private void FlushData_RefreshReward()
	{
		int chapterPassedCount = Singleton<DungeonDataManager>.Get().GetChapterPassedCount(Model.Chapter.ID);
		int allMainCount = Model.GetAllMainCount();
		int state = (Singleton<RedManager>.Get().CheckDungeonRewardRed(Model.Chapter.ID) ? 1 : ((chapterPassedCount >= allMainCount) ? 2 : 0));
		Singleton<SignalManager>.Get().Find<Signal_Flush_MainLine_RefreshReward>()?.Invoke(chapterPassedCount, allMainCount, state);
	}

	private void FlushData_RefreshRewardInfo()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_MainLine_RefreshRewardInfo>()?.Invoke(Model.Chapter);
	}

	private void FlushData_RefreshFinishRewardState()
	{
		int chapterPassedCount = Singleton<DungeonDataManager>.Get().GetChapterPassedCount(Model.Chapter.ID);
		int allMainCount = Model.GetAllMainCount();
		int in_z = (Model.FinishRewardGot ? 1 : 0);
		VecInt3 prog = new VecInt3(chapterPassedCount, allMainCount, in_z);
		Singleton<SignalManager>.Get().Find<Signal_Flush_MainLine_RefreshFinishRewardState>()?.Invoke(prog);
	}

	private void FlushData_RefreshQuickBtnState()
	{
		if (Model.Chapter == null || string.IsNullOrEmpty(Model.Chapter.stageReward))
		{
			return;
		}
		int chapterPassedCount = Singleton<DungeonDataManager>.Get().GetChapterPassedCount(Model.Chapter.ID);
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
				if (!chapterRewards.Contains(i) && chapterPassedCount >= result)
				{
					list.Add(i);
				}
			}
		}
		bool canQuick = list.Count > 0 || (!chapterRewards.Contains(-1) && chapterPassedCount >= allMainCount);
		Singleton<SignalManager>.Get().Find<Signal_Flush_MainLine_RefreshQuickBtnState>()?.Invoke(canQuick);
	}

	private void FlushData_RefreshStageRewardState()
	{
		int chapterPassedCount = Singleton<DungeonDataManager>.Get().GetChapterPassedCount(Model.Chapter.ID);
		List<int> chapterRewards = Singleton<DungeonDataManager>.Get().GetChapterRewards(Model.Chapter.ID);
		Singleton<SignalManager>.Get().Find<Signal_Flush_MainLine_RefreshStageRewardState>()?.Invoke(chapterPassedCount, chapterRewards);
	}

	private void FlushData_RefreshHoldUp()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_MainLine_RefreshHoldUp>()?.Invoke();
	}

	private void RefreshFinishRewardState()
	{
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
}
