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

	public static bool IsBattleReportOpen(bool p1 = false)
	{
		bool result = true;
		if (!PlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_BattleReportWall, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_BattleReportWall);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_BattleReport, p1))
		{
			result = false;
		}
		return result;
	}

	public static void IsShowBattleReportRedPoint(Action<bool> p1)
	{
		if (!IsBattleReportOpen())
		{
			p1(obj: false);
			return;
		}
		DateTime thisWeekTime = UnnaturalTimeCalculator._0024dNb(DateTime.Now).AddDays(-7.0);
		int p2 = 0;
		int p3 = 0;
		int p4 = 0;
		PlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_BattleReportWall, 0, out p2);
		PlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_BattleReportWall, 1, out p3);
		PlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_BattleReportWall, 2, out p4);
		if (thisWeekTime.Year <= p2 || thisWeekTime.Month <= p3 || thisWeekTime.Day <= p4)
		{
			p1(obj: false);
			return;
		}
		if (m_lastWeeklyUpdateTime != DateTime.MinValue && m_lastRefreshWeekTime == thisWeekTime)
		{
			int p5 = 0;
			int p6 = 0;
			int p7 = 0;
			PlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_BattleReportWall, 3, out p5);
			PlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_BattleReportWall, 4, out p6);
			PlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_BattleReportWall, 5, out p7);
			if (m_lastWeeklyUpdateTime.Year != p5 || m_lastWeeklyUpdateTime.Month != p6 || m_lastWeeklyUpdateTime.Day != p7)
			{
				p1(obj: true);
				return;
			}
		}
		else
		{
			BattleReportWallNetTask netTask = new BattleReportWallNetTask(p1: false);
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
					int p8 = 0;
					int p9 = 0;
					int p10 = 0;
					PlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_BattleReportWall, 3, out p8);
					PlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_BattleReportWall, 4, out p9);
					PlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_BattleReportWall, 5, out p10);
					if (m_lastWeeklyUpdateTime.Year != p8 || m_lastWeeklyUpdateTime.Month != p9 || m_lastWeeklyUpdateTime.Day != p10)
					{
						result = true;
					}
				}
				if (p1 != null)
				{
					p1(result);
				}
			};
			netTask.Start();
		}
		p1(obj: false);
	}

	public static void SetBattleReportView(DateTime p1)
	{
		DateTime dateTime = UnnaturalTimeCalculator._0024dNb(DateTime.Now).AddDays(-7.0);
		PlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_BattleReportWall, 0);
		PlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_BattleReportWall, 1);
		PlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_BattleReportWall, 2);
		PlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_BattleReportWall, 0, dateTime.Year);
		PlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_BattleReportWall, 1, dateTime.Month);
		PlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_BattleReportWall, 2, dateTime.Day);
		PlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_BattleReportWall, 3);
		PlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_BattleReportWall, 4);
		PlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_BattleReportWall, 5);
		PlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_BattleReportWall, 3, p1.Year);
		PlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_BattleReportWall, 4, p1.Month);
		PlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_BattleReportWall, 5, p1.Day);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_BATTLEREPORTWALL, 0);
	}

	public static void GetPlayerName(ulong p1, ref string p2, ref string p3)
	{
		Random random = new Random((int)p1);
		Dictionary<int, ConfigDataBattleReportWallPlayerName> allConfigDataBattleReportWallPlayerName = ConfigDataLoader.Instance.GetAllConfigDataBattleReportWallPlayerName();
		if (allConfigDataBattleReportWallPlayerName == null || allConfigDataBattleReportWallPlayerName.Count <= 0)
		{
			p2 = string.Empty;
			p3 = string.Empty;
			return;
		}
		int num = random.Next(0, allConfigDataBattleReportWallPlayerName.Count - 1);
		int num2 = random.Next(0, allConfigDataBattleReportWallPlayerName.Count - 1);
		while (num == num2 && allConfigDataBattleReportWallPlayerName.Count > 1)
		{
			num2 = random.Next(0, allConfigDataBattleReportWallPlayerName.Count - 1);
		}
		p2 = ConfigDataUtils._0024Shb(allConfigDataBattleReportWallPlayerName.get_Item(num).NameStrKey);
		p3 = ConfigDataUtils._0024Shb(allConfigDataBattleReportWallPlayerName.get_Item(num2).NameStrKey);
	}
}
