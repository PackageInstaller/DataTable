using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;

namespace GameLogic.GameModules.MessageModule;

public class PopupManager : IDisposable
{
	public static readonly string POPUP_TODAY_NOT_TIP = "AcitivityPopupShow";

	private List<int> _showedPopup = new List<int>();

	private PopupManager()
	{
	}

	public void Dispose()
	{
	}

	public void CheckShowPopupPanel()
	{
		if (GLMisc.CheckTodayNotTip(POPUP_TODAY_NOT_TIP))
		{
			return;
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_ActivityPopup> dataList);
		List<GameData_ActivityPopup> list = new List<GameData_ActivityPopup>();
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_ActivityPopup gameData_ActivityPopup = dataList.get_Item(i);
			if (IsActivityInTime(gameData_ActivityPopup.start_date, gameData_ActivityPopup.end_date) && IsActivityOpenConditionArrived(gameData_ActivityPopup.open_condition) && !IsActivityCloseConditionArrived(gameData_ActivityPopup.close_condition) && !_showedPopup.Contains(gameData_ActivityPopup.ID) && gameData_ActivityPopup.subType != 2)
			{
				list.Add(gameData_ActivityPopup);
			}
		}
		if (list.Count > 0)
		{
			list.Sort((GameData_ActivityPopup x, GameData_ActivityPopup y) => y.sort - x.sort);
			ShowPopupPanel(list);
		}
	}

	public void ShowPopupPanel(List<GameData_ActivityPopup> showList)
	{
		MonoSingleton<UIMgr>.Get().ClearWaitAction(Name_UI.UIPop_ActivityPopup);
		MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.Main, Name_UI.UIPop_ActivityPopup, WaitActionSort.Popup, () =>
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ActivityPopup });
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityPopup_ShowPanel>()(showList);
		});
	}

	public void AddShowedPopup(int id)
	{
		if (!_showedPopup.Contains(id))
		{
			_showedPopup.Add(id);
		}
	}

	public bool IsActivityInTime(string openTime, string closeTime)
	{
		if (closeTime.IsNullOrEmpty())
		{
			return true;
		}
		return GLMisc.CheckInDateTime(openTime, closeTime);
	}

	public bool IsActivityOpenConditionArrived(string openCondition)
	{
		if (!openCondition.IsNullOrEmpty())
		{
			if (CheckConditionArrived(openCondition))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public bool IsActivityCloseConditionArrived(string closeCondition)
	{
		if (!closeCondition.IsNullOrEmpty())
		{
			if (CheckConditionArrived(closeCondition))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	private bool CheckConditionArrived(string condition)
	{
		bool result = true;
		List<List<int>> list = GLMisc.ParseMultiIntFromStr_noCache(condition);
		for (int i = 0; i < list.Count; i++)
		{
			List<int> list2 = list.get_Item(i);
			if (list2.Count > 0 && !IsOk(list2))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	private bool IsOk(List<int> cond)
	{
		bool result = false;
		int num = cond.get_Item(0);
		int num2 = ((cond.Count > 1) ? cond.get_Item(1) : 0);
		switch (num)
		{
		case 1:
			if (Singleton<DataHub>.Get().GetData<GameData_Tutorial>(num2) != null)
			{
				if (Singleton<TaskManager>.Valid() && DataMisc.Param_get(TutorialManager.NAME_SKIP_TUTO_PARAM) == 1)
				{
					result = true;
				}
				else if (Singleton<TutorialManager>.Valid())
				{
					result = Singleton<TutorialManager>.Get().IsComplete(num2);
				}
			}
			break;
		case 3:
			if (Singleton<DungeonDataManager>.Valid())
			{
				result = Singleton<DungeonDataManager>.Get().IsDungeonPassed(num2);
			}
			break;
		case 4:
			if (Singleton<PlayerManager>.Valid() && Singleton<PlayerManager>.Get().Master != null)
			{
				result = Singleton<PlayerManager>.Get().Master.Level >= num2;
			}
			break;
		case 5:
		{
			if (!Singleton<PlayerManager>.Valid())
			{
				break;
			}
			int num3 = 0;
			Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
			List<int> openShowGirlId = GlobalConfig.OpenShowGirlId;
			for (int i = 0; i < collection.Length; i++)
			{
				if (collection[i] != null && openShowGirlId.Contains(collection[i].ID))
				{
					num3++;
				}
			}
			result = num3 >= num2;
			break;
		}
		case 6:
			result = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>().CheckIsGettedAnyTotalRechargeReward();
			break;
		}
		return result;
	}
}
