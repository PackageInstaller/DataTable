using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_ActivityBoss : UIController<ActivityBossModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_ActivityCharacterSup_Boss_SelectDungeon>(CallBack_SelectDungeon);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActivityCrossDay_RefreskData>(CallBack_CrossDay);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActivityCharacterSup_Boss_SelectDungeon>(CallBack_SelectDungeon);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActivityCrossDay_RefreskData>(CallBack_CrossDay);
	}

	public void RP_RequestData()
	{
		FlashData_RefreshTickets();
		FlushData_RefreshDeadline();
		FlushData_RefreshSeasonEnv();
		FlushData_InitDungeonList();
		FlushData_RefreshDungeonSelect();
		FlushData_RefreshCurrentDungeon();
	}

	public void RP_BackRefreshUI()
	{
		FlashData_RefreshTickets();
	}

	public void RP_RequestRankData()
	{
		if (Model.Activity == null || Model.DungeonActDataList == null)
		{
			return;
		}
		GameData_DungeonGeneralActivity gameData_DungeonGeneralActivity = null;
		for (int i = 0; i < Model.DungeonActDataList.Count; i++)
		{
			if (Model.DungeonActDataList.get_Item(i).dungeonType == 2)
			{
				gameData_DungeonGeneralActivity = Model.DungeonActDataList.get_Item(i);
				break;
			}
		}
		if (gameData_DungeonGeneralActivity != null)
		{
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(gameData_DungeonGeneralActivity.ID);
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityBossRank_RefreshTitle>()?.Invoke(data);
			Singleton<ActivityCharacterManager>.Get().Proto_GetBossRank(Model.Activity.csvData.ID, gameData_DungeonGeneralActivity.ID, 100, (ProtoData_Boss_Rank rank) =>
			{
				if (rank != null)
				{
					Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityBossRank_RefreshList>()?.Invoke(new List<ProtoData_Boss_UserRank>(rank.tops));
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityBossRank_RefreshList>()?.Invoke(new List<ProtoData_Boss_UserRank>());
				}
			}, () =>
			{
				CommonUI.ShowFloatText(Localization.Get("UI_DaiBi_RankNotExist"));
			});
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_DaiBi_RankNotExist"));
		}
	}

	public void RP_OpenBossDetails()
	{
		if (Model.Current != null)
		{
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(Model.Current.ID);
			if (data != null)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonInfo });
				Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_DungeonInfo>()?.Invoke(data);
			}
		}
	}

	public void RP_TryEnterBoss()
	{
		if (Model.Current != null)
		{
			GameData_Item item = Singleton<ActivityCharacterManager>.Get().GetActTicket(Model.Current.activityId).Item1;
			int num = 0;
			if (item != null)
			{
				num = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(item.ID);
			}
			if (num < 1)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Activity_NewYear_ticketNotEnough"));
				return;
			}
			Singleton<DataModelManager>.Get().GetModel<TeamModel>().InitData(Model.Current.ID, EnumDungeonType.BossChallenge);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Team });
		}
	}

	public void RP_SweepOverBoss()
	{
		if (Model.Current != null)
		{
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(Model.Current.ID);
			if (data != null)
			{
				if (Singleton<DungeonDataManager>.Get().IsDungeonPassed(data.ID))
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SweepPop });
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_SweepPop_Activity__SetContent>(new object[2] { data, Model.Current });
				}
				else
				{
					CommonUI.ShowFloatText(Localization.Get("UI_CatalogStoryList_LockTip"));
				}
			}
			else
			{
				CommonUI.ShowFloatText(Localization.Get("UI_BuddyPlay_NoDungeon"));
			}
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_BuddyPlay_NoDungeon"));
		}
	}

	public void RP_Env()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AbyssEffect });
		if (Model.Season != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssEnvPop_RefreshData>()?.Invoke(Model.Season.seasonEffectName, Model.Season.seasonEffectDesc);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssEnvPop_RefreshData>()?.Invoke(string.Empty, string.Empty);
		}
	}

	public void RP_Rank()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_AbyssAreaRank });
		Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssAreaRank_RefreshData>()?.Invoke(EnumRankType.ActivityBoss);
	}

	public void RP_Task()
	{
		CommonActivityData taskActivity = Singleton<DataModelManager>.Get().GetModel<ActivityCharacterModel>().GetTaskActivity();
		if (taskActivity != null)
		{
			if (Singleton<ActivityCharacterManager>.Get().IsActivityProcessing(taskActivity.csvData.ID))
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ActivityCharacterTask });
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

	public void RP_Shop()
	{
		CommonActivityData shopActivity = Singleton<DataModelManager>.Get().GetModel<ActivityCharacterModel>().GetShopActivity();
		if (shopActivity != null)
		{
			if (Singleton<ActivityCharacterManager>.Get().IsActivityProcessing(shopActivity.csvData.ID))
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ActivityCharacterShop });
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

	private void CallBack_SelectDungeon(int index)
	{
		if (Model.Index != index)
		{
			Model.Index = index;
			FlushData_RefreshDungeonSelect();
			FlushData_RefreshCurrentDungeon();
		}
	}

	private void CallBack_CrossDay()
	{
		if (Model.Activity != null)
		{
			Singleton<ActivityCharacterManager>.Get().Proto_ActivityTickets(new List<int> { Model.Activity.csvData.ID }, () =>
			{
				FlashData_RefreshTickets();
			}, null);
		}
	}

	private void FlushData_RefreshDeadline()
	{
		if (Model.Activity != null)
		{
			long endTimestamp = Model.Activity.EndTimestamp;
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacter_Boss_RefreshDeadline>()?.Invoke(endTimestamp);
		}
	}

	private void FlushData_RefreshSeasonEnv()
	{
		if (Model.Season != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacter_Boss_RefreshDungeonEnv>()?.Invoke(Model.Season);
		}
	}

	private void FlushData_InitDungeonList()
	{
		List<GameData_DungeonGeneralActivity> dungeonActDataList = Model.DungeonActDataList;
		if (dungeonActDataList == null)
		{
			return;
		}
		for (int i = 0; i < dungeonActDataList.Count; i++)
		{
			if (Singleton<DungeonDataManager>.Get().IsDungeonPassed(dungeonActDataList.get_Item(i).preDungeon))
			{
				Model.Index = i;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacter_Boss_RefreshDungeonList>()?.Invoke(dungeonActDataList, Model.Index);
	}

	private void FlushData_RefreshDungeonSelect()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacter_Boss_RefreshDungeonSelect>()?.Invoke(Model.Index);
	}

	private void FlushData_RefreshCurrentDungeon()
	{
		if (Model.Current != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacter_Boss_RefreshCurrentDungeon>()?.Invoke(Model.Current);
		}
	}

	private void FlashData_RefreshTickets()
	{
		if (Model.Activity != null && Model.Activity.csvData != null)
		{
			GameData_Item item = Singleton<ActivityCharacterManager>.Get().GetActTicket(Model.Current.activityId).Item1;
			int tickets = 0;
			if (item != null)
			{
				tickets = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(item.ID);
			}
			GameData_ActivityEx data = Singleton<DataHub>.Get().GetData<GameData_ActivityEx>(Model.Activity.csvData.ID);
			if (data != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacter_Boss_RefreshDungeonTickets>()?.Invoke(item, tickets, data.dailyPoint);
			}
		}
	}
}
