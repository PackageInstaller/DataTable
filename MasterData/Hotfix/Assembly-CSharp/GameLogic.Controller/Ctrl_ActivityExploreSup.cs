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

public class Ctrl_ActivityExploreSup : UIController<ActivityExploreSupModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SwitchTeam>(CallBack_TeamChange);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SwitchTeam>(CallBack_TeamChange);
	}

	public void RP_RequestData()
	{
		FlushData_RefreshDeadline();
		FlushData_RefreshDungeonInfo();
		FlushData_RefreshExploreProg();
		FlushData_RefreshExploreItem();
		FlushData_RefreshTeam();
	}

	public void RP_Coin()
	{
	}

	public void RP_GotoGacha()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ActivityGacha });
	}

	public void RP_GotoTeam()
	{
		if (Model.CurrentBase != null)
		{
			Singleton<DataModelManager>.Get().GetModel<TeamModel>().InitData(Model.CurrentBase.ID, EnumDungeonType.Explore);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Team });
		}
	}

	public void RP_Explore()
	{
		if (Model.CurrentBase != null)
		{
			MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(Model.CurrentBase.ID, EnumDungeonType.Explore);
		}
		else
		{
			CommonUI.ShowFloatText("未找到对应关卡配置");
		}
	}

	public void RP_CheckWeak()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_TeamWeakIntro });
	}

	public void RP_CheckEnemy()
	{
		if (Model.CurrentBase != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonInfo });
			Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_DungeonInfo>()?.Invoke(Model.CurrentBase);
		}
	}

	public void RP_Shop()
	{
		CommonActivityData shopActivity = Singleton<DataModelManager>.Get().GetModel<ActivityCharacterSupModel>().GetShopActivity();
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

	public void RP_Task()
	{
		CommonActivityData taskActivity = Singleton<DataModelManager>.Get().GetModel<ActivityCharacterSupModel>().GetTaskActivity();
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

	private void CallBack_TeamChange()
	{
		FlushData_RefreshTeam();
	}

	private void FlushData_RefreshDeadline()
	{
		if (Model.Activity != null)
		{
			long endTimestamp = Model.Activity.EndTimestamp;
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Explore_RefreshDeadline>()?.Invoke(endTimestamp);
		}
	}

	private void FlushData_RefreshDungeonInfo()
	{
		if (Model.CurrentBase != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Explore_RefreshDungeonInfo>()?.Invoke(Model.CurrentBase);
		}
	}

	private void FlushData_RefreshExploreProg()
	{
		int currentProg = Model.GetCurrentProg();
		int maxProg = Model.MaxProg;
		Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Explore_RefreshProg>()?.Invoke(currentProg, maxProg);
	}

	private void FlushData_RefreshExploreItem()
	{
		GameData_Item itemData = null;
		int count = 0;
		if (Model.ExploreItemList != null && Model.ExploreItemList.Count > 0)
		{
			itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(Model.ExploreItemList.get_Item(0));
			ProtoData_Item itemOfCsvId = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfCsvId(Model.ExploreItemList.get_Item(0));
			if (itemOfCsvId != null)
			{
				count = itemOfCsvId.itemNum;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Explore_RefreshItem>()?.Invoke(itemData, count);
	}

	private void FlushData_RefreshTeam()
	{
		if (Model.CurrentBase == null)
		{
			return;
		}
		CompTeammateData[] array = new CompTeammateData[TeamSystem.TEAM_COUNT_MAX];
		Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(Model.CurrentBase.ID);
		if (team?.Standings != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				TeammateState teammateState = team.GetTeammateState(i);
				array[i] = new CompTeammateData(team.Standings[i], i == 0, teammateState);
			}
		}
		List<int> dungeonWeak = Model.CurrentBase.DungeonWeak;
		Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Explore_RefreshTeam>()?.Invoke(array, dungeonWeak);
	}
}
