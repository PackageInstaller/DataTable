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
		if (CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestival, p2: false))
		{
			return UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SpringFestival, p2: false);
		}
		return false;
	}

	public static ILBSpringFestivalOperationalBase GetFestivalInfo(bool p1 = false)
	{
		if (!CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestival, p1))
		{
			return null;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = GameStaticVar.gamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_SpringFestival);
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

	public static bool CheckFestivalFunOpen(GameFunctionType p1, bool p2 = false)
	{
		if (!UIUtility.CheckFunctionOpen(p1, p2))
		{
			return false;
		}
		return p1 switch
		{
			GameFunctionType.GameFunctionType_SpringFestivalLionDance => CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance, p2), 
			GameFunctionType.GameFunctionType_WordsAuspicious => CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, p2), 
			GameFunctionType.GameFunctionType_SpringFestivalMission => CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestival, p2), 
			GameFunctionType.GameFunctionType_SpringFestivallMakeMoney => CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney, p2), 
			GameFunctionType.GameFunctionType_SpringFestivallevel => CheckActivityOpenBetweenStartAndEnd(OperationalActivityType.OperationalActivityType_SpringFestivalLevel, p2), 
			GameFunctionType.GameFunctionType_Fish => CheckActivityOpenBetweenStartAndEnd(OperationalActivityType.OperationalActivityType_Fish, p2), 
			GameFunctionType.GameFunctionType_Crossword => CheckActivityOpenBetweenStartAndEnd(OperationalActivityType.OperationalActivityType_Crossword, p2), 
			GameFunctionType.GameFunctionType_HotSpring => CheckActivityOpenBetweenStartAndEnd(OperationalActivityType.OperationalActivityType_HotSpring, p2), 
			_ => true, 
		};
	}

	public static bool CheckFestivalFunOpen(IFestivalSubEntryParam p1, bool p2 = false)
	{
		if (p1 == null)
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(-33, TipWindowUITask.TipType.Normal);
			}
			return false;
		}
		if (p1.FuncType != GameFunctionType.GameFunctionType_None && !UIUtility.CheckFunctionOpen(p1.FuncType, p2))
		{
			return false;
		}
		if (p1.ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			return CheckActivityOpenBetweenStartAndRewardEnd(p1.ActivityType, p2);
		}
		return true;
	}

	public static void JumpFestivalSubEntry(IFestivalSubEntryParam p1, UITask p2)
	{
		if (!CheckFestivalFunOpen(p1, p2: true))
		{
			return;
		}
		UIIntent uIIntent = ((p2 != null) ? p2.CurrentIntent : null);
		if (p1.FuncType == GameFunctionType.GameFunctionType_SpringFestivalLionDance)
		{
			if (SpringMusicSelectUITask.StartTask(uIIntent) && p2 != null)
			{
				p2.Pause();
			}
		}
		else if (p1.FuncType == GameFunctionType.GameFunctionType_WordsAuspicious)
		{
			IEnumerable<ReceiveWordInfo> enumerable = GameStaticVar.gamePlayer._0024TvD();
			if (enumerable == null || !enumerable.Any())
			{
				FestivalWordUITask.StartUITask();
			}
			else
			{
				FestivalEnvelopeUITask.StartUITaskWithNet();
			}
		}
		else if (p1.FuncType == GameFunctionType.GameFunctionType_SpringFestivalMission)
		{
			FestivalMissionUITask.StartUITask();
		}
		else if (p1.FuncType == GameFunctionType.GameFunctionType_SpringFestivallMakeMoney)
		{
			TianLuNaCaiEntryUITask.StartUITask(uIIntent);
		}
		else if (p1.FuncType == GameFunctionType.GameFunctionType_SpringFestivallevel)
		{
			if (p1.Version == 1)
			{
				FestivalLevelUITask.StartUITask(FestivalUtility.GetFestivalLevelInfo()._0024eke(), uIIntent);
			}
			else
			{
				FestivalSpLevelUITask.StartUITask(GetFestivalLevelInfo()._0024eke(), uIIntent);
			}
		}
		else if (p1.FuncType == GameFunctionType.GameFunctionType_Fish)
		{
			MiniFishGameEntranceUITask.StartUITask(uIIntent);
		}
		else if (p1.FuncType == GameFunctionType.GameFunctionType_HotSpring)
		{
			if (HotSpringMainUITask.StartUITask(uIIntent) != null && p2 != null)
			{
				p2.Pause();
			}
		}
		else if (p1.FuncType == GameFunctionType.GameFunctionType_Crossword)
		{
			if (CrosswordMainUITask.StartUITask(uIIntent) != null && p2 != null)
			{
				p2.Pause();
			}
		}
		else
		{
			if (p1.ActivityType != OperationalActivityType.OperationalActivityType_SpringFestivalShiTang)
			{
				return;
			}
			FestivalShiTangUITask.StartUITask(uIIntent, () =>
			{
				if (p2 != null)
				{
					p2.Stop();
				}
			});
		}
	}

	public static void GetFestivalValue(ref List<ConfigDataFestiveValueInfo> p1)
	{
		p1.Clear();
	}

	public static bool CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType p1, bool p2 = true)
	{
		IEnumerable<ILBOperationalActivityBase> enumerable = GameStaticVar.gamePlayer._0024VZD(p1);
		if (enumerable == null || !enumerable.Any())
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = enumerable.First();
		if (iLBOperationalActivityBase._0024Jke(GameStaticVar.gamePlayer._0024PUd()) || !iLBOperationalActivityBase._0024Kke(GameStaticVar.gamePlayer._0024PUd()))
		{
			if (p2)
			{
				ShowActivityTimePopUp(iLBOperationalActivityBase);
			}
			return false;
		}
		return true;
	}

	public static bool CheckActivityOpenBetweenStartAndEnd(OperationalActivityType p1, bool p2 = true)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (iLBOperationalActivityBase._0024jke(GameStaticVar.gamePlayer._0024PUd()) || !iLBOperationalActivityBase._0024Kke(GameStaticVar.gamePlayer._0024PUd()))
		{
			if (p2)
			{
				ShowActivityTimePopUp(iLBOperationalActivityBase);
			}
			return false;
		}
		return true;
	}

	private static void ShowActivityTimePopUp(ILBOperationalActivityBase p1)
	{
		DateTime dateTime = p1._0024Gke();
		TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SpringFestivalTip8), dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour));
	}

	public static bool CanReceiveReward(out int p1)
	{
		p1 = 0;
		ILBSpringFestivalOperationalBase festivalInfo = GetFestivalInfo();
		if (festivalInfo == null)
		{
			return false;
		}
		int num = festivalInfo._0024hKe();
		int maxLevel = ConfigDataFestiveValueInfo.GetMaxLevel(festivalInfo._0024gKe());
		if (num >= maxLevel)
		{
			return GameStaticVar.gamePlayer._0024iae(out p1);
		}
		return GameStaticVar.gamePlayer._0024hae(out p1);
	}
}
