using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class FestivalSpUtils
{
	public static bool IsOpen()
	{
		if (CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestival, _1: false))
		{
			return UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SpringFestival, _1: false);
		}
		return false;
	}

	public static ILBSpringFestivalOperationalBase GetFestivalInfo(bool _1 = false)
	{
		if (!CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestival, _1))
		{
			return null;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = GameStaticVar.gamePlayer._0024cTD(OperationalActivityType.OperationalActivityType_SpringFestival);
		if (enumerable == null || !enumerable.Any())
		{
			return null;
		}
		if (!(enumerable.First() is ILBSpringFestivalOperationalBase result))
		{
			Debug.LogError("================ GetFestivalInfo GetFestivalInfo, info is null ~~~ ");
			return null;
		}
		return result;
	}

	public static ILBOperationalActivityBase GetFestivalLevelInfo()
	{
		return OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_SpringFestivalLevel);
	}

	public static bool CheckFestivalFunOpen(GameFunctionType _1, bool _1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(_1, _1))
		{
			return false;
		}
		return _1 switch
		{
			GameFunctionType.GameFunctionType_SpringFestivalLionDance => CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance, _1), 
			GameFunctionType.GameFunctionType_WordsAuspicious => CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, _1), 
			GameFunctionType.GameFunctionType_SpringFestivalMission => CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestival, _1), 
			GameFunctionType.GameFunctionType_SpringFestivallMakeMoney => CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney, _1), 
			GameFunctionType.GameFunctionType_SpringFestivallevel => CheckActivityOpenBetweenStartAndEnd(OperationalActivityType.OperationalActivityType_SpringFestivalLevel, _1), 
			GameFunctionType.GameFunctionType_Fish => CheckActivityOpenBetweenStartAndEnd(OperationalActivityType.OperationalActivityType_Fish, _1), 
			GameFunctionType.GameFunctionType_Crossword => CheckActivityOpenBetweenStartAndEnd(OperationalActivityType.OperationalActivityType_Crossword, _1), 
			GameFunctionType.GameFunctionType_HotSpring => CheckActivityOpenBetweenStartAndEnd(OperationalActivityType.OperationalActivityType_HotSpring, _1), 
			_ => true, 
		};
	}

	public static bool CheckFestivalFunOpen(IFestivalSubEntryParam _1, bool _1 = false)
	{
		if (_1 == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(-33, TipWindowUITask.TipType.Normal);
			}
			return false;
		}
		if (_1.FuncType != GameFunctionType.GameFunctionType_None && !UIUtility.CheckFunctionOpen(_1.FuncType, _1))
		{
			return false;
		}
		if (_1.ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			return CheckActivityOpenBetweenStartAndRewardEnd(_1.ActivityType, _1);
		}
		return true;
	}

	public static void JumpFestivalSubEntry(IFestivalSubEntryParam _1, UITask _1)
	{
		if (!CheckFestivalFunOpen(_1, _1: true))
		{
			return;
		}
		UIIntent uIIntent = ((_1 != null) ? _1.CurrentIntent : null);
		if (_1.FuncType == GameFunctionType.GameFunctionType_SpringFestivalLionDance)
		{
			if (SpringMusicSelectUITask.StartTask(uIIntent) && _1 != null)
			{
				_1.Pause();
			}
		}
		else if (_1.FuncType == GameFunctionType.GameFunctionType_WordsAuspicious)
		{
			IEnumerable<ReceiveWordInfo> enumerable = GameStaticVar.gamePlayer._0024BpD();
			if (enumerable == null || !enumerable.Any())
			{
				FestivalWordUITask.StartUITask();
			}
			else
			{
				FestivalEnvelopeUITask.StartUITaskWithNet();
			}
		}
		else if (_1.FuncType == GameFunctionType.GameFunctionType_SpringFestivalMission)
		{
			FestivalMissionUITask.StartUITask();
		}
		else if (_1.FuncType == GameFunctionType.GameFunctionType_SpringFestivallMakeMoney)
		{
			TianLuNaCaiEntryUITask.StartUITask(uIIntent);
		}
		else if (_1.FuncType == GameFunctionType.GameFunctionType_SpringFestivallevel)
		{
			if (_1.Version == 1)
			{
				FestivalLevelUITask.StartUITask(FestivalUtility.GetFestivalLevelInfo()._0024dCe(), uIIntent);
			}
			else
			{
				FestivalSpLevelUITask.StartUITask(GetFestivalLevelInfo()._0024dCe(), uIIntent);
			}
		}
		else if (_1.FuncType == GameFunctionType.GameFunctionType_Fish)
		{
			MiniFishGameEntranceUITask.StartUITask(uIIntent);
		}
		else if (_1.FuncType == GameFunctionType.GameFunctionType_HotSpring)
		{
			if (HotSpringMainUITask.StartUITask(uIIntent) != null && _1 != null)
			{
				_1.Pause();
			}
		}
		else if (_1.FuncType == GameFunctionType.GameFunctionType_Crossword)
		{
			if (CrosswordMainUITask.StartUITask(uIIntent) != null && _1 != null)
			{
				_1.Pause();
			}
		}
		else
		{
			if (_1.ActivityType != OperationalActivityType.OperationalActivityType_SpringFestivalShiTang)
			{
				return;
			}
			FestivalShiTangUITask.StartUITask(uIIntent, () =>
			{
				if (_1 != null)
				{
					_1.Stop();
				}
			});
		}
	}

	public static void GetFestivalValue(ref List<ConfigDataFestiveValueInfo> _1)
	{
		_1.Clear();
	}

	public static bool CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType _1, bool _1 = true)
	{
		IEnumerable<ILBOperationalActivityBase> enumerable = GameStaticVar.gamePlayer._0024cTD(_1);
		if (enumerable == null || !enumerable.Any())
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = enumerable.First();
		if (iLBOperationalActivityBase._0024ICe(GameStaticVar.gamePlayer._0024Jpd()) || !iLBOperationalActivityBase._0024JCe(GameStaticVar.gamePlayer._0024Jpd()))
		{
			if (_1)
			{
				ShowActivityTimePopUp(iLBOperationalActivityBase);
			}
			return false;
		}
		return true;
	}

	public static bool CheckActivityOpenBetweenStartAndEnd(OperationalActivityType _1, bool _1 = true)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (iLBOperationalActivityBase._0024iCe(GameStaticVar.gamePlayer._0024Jpd()) || !iLBOperationalActivityBase._0024JCe(GameStaticVar.gamePlayer._0024Jpd()))
		{
			if (_1)
			{
				ShowActivityTimePopUp(iLBOperationalActivityBase);
			}
			return false;
		}
		return true;
	}

	private static void ShowActivityTimePopUp(ILBOperationalActivityBase _1)
	{
		DateTime dateTime = _1._0024FCe();
		TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SpringFestivalTip8), dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour));
	}

	public static bool CanReceiveReward(out int _1)
	{
		_1 = 0;
		ILBSpringFestivalOperationalBase festivalInfo = GetFestivalInfo();
		if (festivalInfo == null)
		{
			return false;
		}
		int num = festivalInfo._0024gde();
		int maxLevel = ConfigDataFestiveValueInfo.GetMaxLevel(festivalInfo._0024fde());
		if (num >= maxLevel)
		{
			return GameStaticVar.gamePlayer._0024OTD(out _1);
		}
		return GameStaticVar.gamePlayer._0024NTD(out _1);
	}
}
