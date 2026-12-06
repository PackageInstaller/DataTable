using System;
using System.Collections.Generic;
using System.Text;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SystemOpenManager : IDisposable
{
	public enum enumSystemOpenType
	{
		HideTillTutoComplete = 1,
		HideTillTutoStart,
		HideTillDungeonComplete,
		HideTillPlayerLevel,
		HideTillBuddyCount,
		HideTillRogueAreaDiffClear
	}

	public class SystemOpenParam
	{
		private List<VecInt2> _params = new List<VecInt2>();

		private StringBuilder _closeNotify = new StringBuilder();

		public List<VecInt2> Params => _params;

		public string CloseNotify => _closeNotify.ToString();

		public void AddParam(int in_myType, int in_param, string in_closeNotify)
		{
			VecInt2 item = new VecInt2(in_myType, in_param);
			_params.Add(item);
			if (_closeNotify.Length > 0)
			{
				_closeNotify.Append("\n");
			}
			_closeNotify.Append(in_closeNotify);
		}

		public bool IsOpened()
		{
			bool result = true;
			for (int i = 0; i < _params.Count; i++)
			{
				if (!IsOk(_params.get_Item(i).x, _params.get_Item(i).y))
				{
					result = false;
					break;
				}
			}
			return result;
		}

		public static bool IsOk(int in_type, int in_param)
		{
			bool result = false;
			switch (in_type)
			{
			case 1:
				if (Singleton<DataHub>.Get().GetData<GameData_Tutorial>(in_param) != null)
				{
					if (Singleton<TaskManager>.Valid() && DataMisc.Param_get(TutorialManager.NAME_SKIP_TUTO_PARAM) == 1)
					{
						result = true;
					}
					else if (Singleton<TutorialManager>.Valid())
					{
						result = Singleton<TutorialManager>.Get().IsComplete(in_param);
					}
				}
				break;
			case 2:
				if (Singleton<DataHub>.Get().GetData<GameData_Tutorial>(in_param) != null)
				{
					if (Singleton<TaskManager>.Valid() && DataMisc.Param_get(TutorialManager.NAME_SKIP_TUTO_PARAM) == 1)
					{
						result = true;
					}
					else if (Singleton<TutorialManager>.Valid())
					{
						result = Singleton<TutorialManager>.Get().IsProcessing(in_param) || Singleton<TutorialManager>.Get().IsComplete(in_param);
					}
				}
				break;
			case 3:
				if (Singleton<DungeonDataManager>.Valid())
				{
					result = Singleton<DungeonDataManager>.Get().IsDungeonPassed(in_param);
				}
				break;
			case 4:
				if (Singleton<PlayerManager>.Valid() && Singleton<PlayerManager>.Get().Master != null)
				{
					result = Singleton<PlayerManager>.Get().Master.Level >= in_param;
				}
				break;
			case 5:
			{
				if (!Singleton<PlayerManager>.Valid())
				{
					break;
				}
				int num = 0;
				Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
				List<int> openShowGirlId = GlobalConfig.OpenShowGirlId;
				for (int i = 0; i < collection.Length; i++)
				{
					if (collection[i] != null && openShowGirlId.Contains(collection[i].ID))
					{
						num++;
					}
				}
				result = num >= in_param;
				break;
			}
			case 6:
				result = Singleton<RogueManager>.Get().CheckRogueDiffClear(in_type, in_param);
				break;
			}
			return result;
		}
	}

	private Dictionary<EnumSystemOpen, SystemOpenParam> _dictSystemNeedOpen = new Dictionary<EnumSystemOpen, SystemOpenParam>();

	private List<EnumSystemOpen> _lockSystemList = new List<EnumSystemOpen>();

	private List<CSV_systemOpen> waitShowList = new List<CSV_systemOpen>();

	private bool isInited;

	public void Dispose()
	{
		waitShowList.Clear();
		_lockSystemList.Clear();
	}

	public bool IsSystemOpen(EnumSystemOpen in_sys)
	{
		if (VGMain.SCI != null && VGMain.SCI.systemControl != null && VGMain.SCI.systemControl.Length != 0 && VGMain.SCI.systemControl.ArrayContains((int)in_sys))
		{
			return false;
		}
		if (DataMisc.Param_get(TutorialManager.NAME_SKIP_TUTO_PARAM) == 1)
		{
			return true;
		}
		if (_dictSystemNeedOpen.ContainsKey(in_sys))
		{
			return _dictSystemNeedOpen.get_Item(in_sys).IsOpened();
		}
		return true;
	}

	public string GetCloseNotifyText(EnumSystemOpen in_sys)
	{
		string result = string.Empty;
		if (_dictSystemNeedOpen.ContainsKey(in_sys) && !string.IsNullOrEmpty(_dictSystemNeedOpen.get_Item(in_sys).CloseNotify))
		{
			result = _dictSystemNeedOpen.get_Item(in_sys).CloseNotify;
		}
		return result;
	}

	public void Init()
	{
		_dictSystemNeedOpen.Clear();
		List<CSV_systemOpen> all_systemOpen = ClientCsvCacheSystem.GetAll_systemOpen();
		for (int i = 0; i < all_systemOpen.Count; i++)
		{
			CSV_systemOpen cSV_systemOpen = all_systemOpen.get_Item(i);
			if (cSV_systemOpen.param > 0)
			{
				EnumSystemOpen system = (EnumSystemOpen)cSV_systemOpen.system;
				if (!_dictSystemNeedOpen.ContainsKey(system))
				{
					_dictSystemNeedOpen.Add(system, new SystemOpenParam());
				}
				_dictSystemNeedOpen.get_Item(system).AddParam(cSV_systemOpen.type, cSV_systemOpen.param, GLMisc.StringText(cSV_systemOpen.close_notify));
				if (!_dictSystemNeedOpen.get_Item(system).IsOpened())
				{
					_lockSystemList.Add(system);
				}
			}
		}
		CheckAutoBattleOpen();
	}

	public void UpdateCloseNotify()
	{
		_dictSystemNeedOpen.Clear();
		List<CSV_systemOpen> all_systemOpen = ClientCsvCacheSystem.GetAll_systemOpen();
		for (int i = 0; i < all_systemOpen.Count; i++)
		{
			CSV_systemOpen cSV_systemOpen = all_systemOpen.get_Item(i);
			if (cSV_systemOpen.param > 0)
			{
				EnumSystemOpen system = (EnumSystemOpen)cSV_systemOpen.system;
				if (!_dictSystemNeedOpen.ContainsKey(system))
				{
					_dictSystemNeedOpen.Add(system, new SystemOpenParam());
				}
				_dictSystemNeedOpen.get_Item(system).AddParam(cSV_systemOpen.type, cSV_systemOpen.param, GLMisc.StringText(cSV_systemOpen.close_notify));
			}
		}
	}

	public void UpdateMe()
	{
		CheckCanShowFunctionUnlock();
	}

	public bool CheckAutoBattleOpen()
	{
		bool flag = IsSystemOpen(EnumSystemOpen.AutoBattle);
		if (!flag)
		{
			BATTSET row = new BATTSET
			{
				aided_battle = 0,
				prompt_aided_battle = 0
			};
			Singleton<PlayerDataCacheManager>.Get().Save(row);
		}
		return flag;
	}

	public void CheckSystemUnlock()
	{
		if (_lockSystemList.Count == 0)
		{
			return;
		}
		List<EnumSystemOpen> list = new List<EnumSystemOpen>();
		for (int i = 0; i < _lockSystemList.Count; i++)
		{
			if (IsSystemOpen(_lockSystemList.get_Item(i)))
			{
				list.Add(_lockSystemList.get_Item(i));
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		for (int j = 0; j < list.Count; j++)
		{
			EnumSystemOpen enumSystemOpen = list.get_Item(j);
			Singleton<SignalManager>.Get().Find<Signal_Player__NewSystemOpened>()?.Invoke((int)enumSystemOpen);
			bool flag = true;
			if (enumSystemOpen == EnumSystemOpen.DailySign)
			{
				flag = false;
				Singleton<SignRewardManager>.Get().PlayDailySign(force: true);
				Singleton<SignRewardManager>.Get().PlayCharacterSign();
				UI_SpecialSupply.ShouldShowSpecialSupplyBought();
				Singleton<SignRewardManager>.Get().Proto_GetSupplyInfo(() =>
				{
					bool isSurvey = Singleton<SignRewardManager>.Get().IsSurvey;
					Singleton<SignalManager>.Get().Find<Signal_Flush_Main_SupplyState>()?.Invoke(isSurvey);
				});
			}
			else if (enumSystemOpen == EnumSystemOpen.Play)
			{
				flag = false;
				Singleton<SignRewardManager>.Get().PlayGachaSign();
				MonoSingleton<CityMainMgr>.Get()?.PlayEvaluation();
			}
			else
			{
				switch (enumSystemOpen)
				{
				case EnumSystemOpen.Notice:
					flag = Singleton<NoticeManager>.Get().PlayNotice();
					break;
				case EnumSystemOpen.SevenDaySign:
					flag = Singleton<SignRewardManager>.Get().PlaySevenDaySign();
					break;
				case EnumSystemOpen.Play:
				case EnumSystemOpen.Investigate:
				case EnumSystemOpen.Member:
					Singleton<PlayerManager>.Get().Master.ShowGirlSystem.CheckAndAddShowGirl();
					break;
				case EnumSystemOpen.Message:
					Singleton<ShortMessageManager>.Get().Proto_GetMessageHistory(() =>
					{
						Singleton<ShortMessageManager>.Get().Proto_GetUnfinishMessage(() =>
						{
							Singleton<ShortMessageManager>.Get().PushUnreadDailyMessage();
						}, null);
					}, null);
					break;
				case EnumSystemOpen.Task:
					MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Task>().RP_RefreshFirstTask();
					break;
				case EnumSystemOpen.DailyDungeon:
					Singleton<SignRewardManager>.Get().Proto_GetSurveyInfo(() =>
					{
						bool isSurvey = Singleton<SignRewardManager>.Get().IsSurvey;
						Singleton<SignalManager>.Get().Find<Signal_Flush_Main_SurveyState>()?.Invoke(isSurvey);
					});
					break;
				case EnumSystemOpen.ActivityEntrance:
					Singleton<SignalManager>.Get().Find<Signal_Flush_Main_WeeklyRecharge>()?.Invoke();
					break;
				}
			}
			if (flag)
			{
				CheckAddNewFunctionOpen(enumSystemOpen);
			}
			_lockSystemList.Remove(enumSystemOpen);
		}
	}

	public void InitShowFunctionUnlock()
	{
		if (!isInited)
		{
			isInited = true;
		}
	}

	public void CheckAddNewFunctionOpen(EnumSystemOpen openType)
	{
		if (!CheckShowedFunctionUnlock(openType))
		{
			return;
		}
		List<CSV_systemOpen> all_systemOpen = ClientCsvCacheSystem.GetAll_systemOpen();
		for (int i = 0; i < all_systemOpen.Count; i++)
		{
			if (all_systemOpen.get_Item(i).system == (int)openType && !all_systemOpen.get_Item(i).title.IsNullOrEmpty())
			{
				waitShowList.Add(all_systemOpen.get_Item(i));
				break;
			}
		}
		CheckCanShowFunctionUnlock();
	}

	public static bool IsSystemUnlockCanShow(CSV_systemOpen in_csv)
	{
		if (in_csv != null)
		{
			if (in_csv.only_show_at_ui.IsNullOrEmpty())
			{
				return true;
			}
			if (MonoSingleton<UIMgr>.Valid() && MonoSingleton<UIMgr>.Get().GetTopUI() != null && MonoSingleton<UIMgr>.Get().GetTopUI().PrefabName == in_csv.only_show_at_ui)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckShowedFunctionUnlock(EnumSystemOpen openType)
	{
		if (!IsSystemOpen(openType))
		{
			return false;
		}
		int num = (int)openType;
		return !GLMisc.CheckTagNotValid("FunctionUnlockShow" + num);
	}

	public void CheckCanShowFunctionUnlock()
	{
		if (!GLMisc.InCity() || Time.timeSinceLevelLoad < 1.5f || waitShowList.Count <= 0)
		{
			return;
		}
		CSV_systemOpen cSV_systemOpen = null;
		for (int i = 0; i < waitShowList.Count; i++)
		{
			if (IsSystemUnlockCanShow(waitShowList.get_Item(i)))
			{
				cSV_systemOpen = waitShowList.get_Item(i);
				break;
			}
		}
		if (cSV_systemOpen != null && !MonoSingleton<UIMgr>.Get().IsWaitActionKey(WaitPipe.CityOnly, Name_UI.UI_FunctionUnlock) && !MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_FunctionUnlock))
		{
			MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.CityOnly, Name_UI.UI_FunctionUnlock, WaitActionSort.SystemOpen, () =>
			{
				TryOpenFunctionUnlockPanel();
			});
		}
	}

	public void TryOpenFunctionUnlockPanel()
	{
		if (waitShowList.Count > 0)
		{
			OpenFunctionUnlockPanel();
		}
	}

	public void OpenFunctionUnlockPanel()
	{
		if (waitShowList.Count > 0 && DataMisc.Param_get(TutorialManager.NAME_SKIP_TUTO_PARAM) != 1)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FunctionUnlock });
		}
	}

	public List<CSV_systemOpen> GetNeedShowFunctionList()
	{
		return waitShowList;
	}
}
