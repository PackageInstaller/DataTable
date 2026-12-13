using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class BattleReportWallUtil
{
	private static DateTime m_lastRefreshWeekTime = DateTime.MinValue;

	private static DateTime m_lastWeeklyUpdateTime = DateTime.MinValue;

	public static bool IsShowCurReportDanmoku
	{
		get
		{
			if (Singleton<BattleManager>.Instance != null && Singleton<BattleManager>.Instance.isReportReplay)
			{
				return Singleton<BattleManager>.Instance.replayContext.reportSource == 8;
			}
			return false;
		}
	}

	private static ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static bool IsBattleReportOpen(bool _1 = false)
	{
		bool result = true;
		if (!PlayerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_BattleReportWall, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_BattleReportWall);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_BattleReport, _1))
		{
			result = false;
		}
		return result;
	}

	public static void IsShowBattleReportRedPoint(Action<bool> _1)
	{
		if (!IsBattleReportOpen())
		{
			_1(obj: false);
			return;
		}
		DateTime thisWeekTime = UnnaturalTimeCalculator._0024xMb(DateTime.Now).AddDays(-7.0);
		int _2 = 0;
		int _3 = 0;
		int _4 = 0;
		PlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BattleReportWall, 0, out _2);
		PlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BattleReportWall, 1, out _3);
		PlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BattleReportWall, 2, out _4);
		if (thisWeekTime.Year <= _2 || thisWeekTime.Month <= _3 || thisWeekTime.Day <= _4)
		{
			_1(obj: false);
			return;
		}
		if (m_lastWeeklyUpdateTime != DateTime.MinValue && m_lastRefreshWeekTime == thisWeekTime)
		{
			int _5 = 0;
			int _6 = 0;
			int _7 = 0;
			PlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BattleReportWall, 3, out _5);
			PlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BattleReportWall, 4, out _6);
			PlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BattleReportWall, 5, out _7);
			if (m_lastWeeklyUpdateTime.Year != _5 || m_lastWeeklyUpdateTime.Month != _6 || m_lastWeeklyUpdateTime.Day != _7)
			{
				_1(obj: true);
				return;
			}
		}
		else
		{
			BattleReportWallNetTask netTask = new BattleReportWallNetTask(_1: false);
			bool result = true;
			netTask.EventOnStop += (Task task) =>
			{
				if ((task as BattleReportWallNetTask).Result != 0)
				{
					result = false;
					Debug.LogError("BattleReportWallUtil.IsShowBattleReportRedPoint fail");
				}
				else
				{
					m_lastWeeklyUpdateTime = netTask.WeeklyReportUpdateTime;
					m_lastRefreshWeekTime = thisWeekTime;
					int _8 = 0;
					int _9 = 0;
					int _10 = 0;
					PlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BattleReportWall, 3, out _8);
					PlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BattleReportWall, 4, out _9);
					PlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BattleReportWall, 5, out _10);
					if (m_lastWeeklyUpdateTime.Year != _8 || m_lastWeeklyUpdateTime.Month != _9 || m_lastWeeklyUpdateTime.Day != _10)
					{
						result = true;
					}
				}
				if (_1 != null)
				{
					_1(result);
				}
			};
			netTask.Start();
		}
		_1(obj: false);
	}

	public static void SetBattleReportView(DateTime _1)
	{
		DateTime dateTime = UnnaturalTimeCalculator._0024xMb(DateTime.Now).AddDays(-7.0);
		PlayerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_BattleReportWall, 0);
		PlayerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_BattleReportWall, 1);
		PlayerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_BattleReportWall, 2);
		PlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_BattleReportWall, 0, dateTime.Year);
		PlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_BattleReportWall, 1, dateTime.Month);
		PlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_BattleReportWall, 2, dateTime.Day);
		PlayerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_BattleReportWall, 3);
		PlayerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_BattleReportWall, 4);
		PlayerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_BattleReportWall, 5);
		PlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_BattleReportWall, 3, _1.Year);
		PlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_BattleReportWall, 4, _1.Month);
		PlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_BattleReportWall, 5, _1.Day);
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_BATTLEREPORTWALL, 0);
	}

	public static void GetPlayerName(ulong _1, ref string _1, ref string _1)
	{
		Random random = new Random((int)_1);
		Dictionary<int, ConfigDataBattleReportWallPlayerName> allConfigDataBattleReportWallPlayerName = ConfigDataLoader.Instance.GetAllConfigDataBattleReportWallPlayerName();
		if (allConfigDataBattleReportWallPlayerName == null || allConfigDataBattleReportWallPlayerName.Count <= 0)
		{
			_1 = string.Empty;
			_1 = string.Empty;
			return;
		}
		int num = random.Next(0, allConfigDataBattleReportWallPlayerName.Count - 1);
		int num2 = random.Next(0, allConfigDataBattleReportWallPlayerName.Count - 1);
		while (num == num2 && allConfigDataBattleReportWallPlayerName.Count > 1)
		{
			num2 = random.Next(0, allConfigDataBattleReportWallPlayerName.Count - 1);
		}
		_1 = ConfigDataUtils._0024MGb(allConfigDataBattleReportWallPlayerName.get_Item(num).NameStrKey);
		_1 = ConfigDataUtils._0024MGb(allConfigDataBattleReportWallPlayerName.get_Item(num2).NameStrKey);
	}
}
