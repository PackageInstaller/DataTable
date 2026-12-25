using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public static class ArenaKnockoutsHelper
{
	public static int DefaultBetCount = 1;

	public static PeakArenaPlayOffMatchupInfo GetRoundFourMatch(ArenaKnockoutsGroupType p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = null;
		int num = ((p1 == ArenaKnockoutsGroupType.Finals) ? 8 : 4);
		if (projectUPlayerContext != null)
		{
			foreach (PeakArenaPlayOffMatchupInfo item in projectUPlayerContext.GamePlayer._0024lZd(p1))
			{
				if (item.Round == num)
				{
					peakArenaPlayOffMatchupInfo = item;
					break;
				}
			}
		}
		if (peakArenaPlayOffMatchupInfo == null)
		{
			Debug.LogError("roundFourmatchupInfo is null");
		}
		return peakArenaPlayOffMatchupInfo;
	}

	public static ArenaKnockoutsMatchState GetMatchState(int p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.GamePlayer._0024mZd(p1);
		}
		return ArenaKnockoutsMatchState.NoMatch;
	}

	public static string GetCompetitionTypeDes(int p1)
	{
		return p1 switch
		{
			1 => ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaPlayOffBO1), 
			3 => ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaPlayOffBO3), 
			_ => null, 
		};
	}

	public static bool CheckArenaRoundFinish(int p1)
	{
		foreach (PeakArenaPlayOffMatchupInfo item in (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024LZd(p1))
		{
			if (string.IsNullOrEmpty(item.WinnerId) || !item.WinnerId._0024Lkb())
			{
				Debug.Log($"Round : {p1.ToString()} 正在进行");
				return false;
			}
		}
		Debug.Log($"Round : {p1.ToString()} 已结束");
		return true;
	}

	public static string GetGroupTxt(ArenaKnockoutsGroupType p1)
	{
		return p1 switch
		{
			ArenaKnockoutsGroupType.GroupA => "A", 
			ArenaKnockoutsGroupType.GroupB => "B", 
			ArenaKnockoutsGroupType.GroupC => "C", 
			ArenaKnockoutsGroupType.GroupD => "D", 
			ArenaKnockoutsGroupType.GroupE => "E", 
			ArenaKnockoutsGroupType.GroupF => "F", 
			ArenaKnockoutsGroupType.GroupG => "G", 
			ArenaKnockoutsGroupType.GroupH => "H", 
			ArenaKnockoutsGroupType.GroupI => "I", 
			ArenaKnockoutsGroupType.GroupJ => "J", 
			ArenaKnockoutsGroupType.GroupK => "K", 
			ArenaKnockoutsGroupType.GroupL => "L", 
			ArenaKnockoutsGroupType.GroupM => "M", 
			ArenaKnockoutsGroupType.GroupN => "N", 
			ArenaKnockoutsGroupType.GroupO => "O", 
			ArenaKnockoutsGroupType.GroupP => "P", 
			_ => null, 
		};
	}

	public static bool CheckIsTodayMatch(PeakArenaPlayOffMatchupInfo p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		DateTime dateTime = PeakArenaHelper._0024lkb(projectUPlayerContext.GetCurrServerTime(), p1.Round);
		Debug.Log("CheckIsTodayMatch : startDateTime: {0}, GetCurrServerTime: {1}, round: {2}", dateTime.ToString(), projectUPlayerContext.GetCurrServerTime().ToString(), p1.Round.ToString());
		if (dateTime.DayOfYear == projectUPlayerContext.GetCurrServerTime().DayOfYear)
		{
			return true;
		}
		return false;
	}

	public static bool CheckIsMatchCanFight(PeakArenaPlayOffMatchupInfo p1)
	{
		Debug.Log($"CheckIsMatchCanFight left:{p1.PlayerOnLeft.UserId}  right:{p1.PlayerOnRight.UserId}");
		if (p1.PlayerOnLeft.UserId._0024mkb())
		{
			return p1.PlayerOnRight.UserId._0024mkb();
		}
		return false;
	}

	public static bool IsTicketFuncActive()
	{
		return true;
	}

	public static long GetPlayerCurrency(CurrencyType p1)
	{
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024ckD(p1);
	}

	public static int GetCurrentOrBreakSeasonId()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int num = PeakArenaHelper._0024Hkb(projectUPlayerContext.GetCurrServerTime());
		if (num != -1)
		{
			return num;
		}
		return PeakArenaHelper._0024Nkb(projectUPlayerContext.GetCurrServerTime())?.ID ?? 1;
	}

	public static int GetCurrentOrBreakSeasonShowId()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int num = PeakArenaHelper._0024Hkb(projectUPlayerContext.GetCurrServerTime());
		if (num != -1)
		{
			return ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(num).PlayOffSeasonNum;
		}
		return PeakArenaHelper._0024Nkb(projectUPlayerContext.GetCurrServerTime())?.PlayOffSeasonNum ?? 1;
	}

	public static int GetCurrentPlayOffRound()
	{
		return PeakArenaHelper._0024Kkb((GameManager.Instance.PlayerContext as ProjectUPlayerContext).GetCurrServerTime());
	}

	public static int GetNextNotFinishRound()
	{
		for (int i = 1; i < 9; i++)
		{
			if (!CheckArenaRoundFinish(i))
			{
				return i;
			}
		}
		return -1;
	}

	public static string GetRoundTextByIndex(int p1)
	{
		switch (p1)
		{
		default:
			return string.Empty;
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
			return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKORace), (1 << 9 - p1).ToString(), (1 << 8 - p1).ToString());
		case 7:
			return ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaPlayOff4);
		case 8:
			return ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaPlayOff2);
		}
	}

	public static bool GetRoundStartTime(int p1, int p2, out DateTime p3)
	{
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(p1);
		if (configDataPeakArenaSeasonInfo == null)
		{
			p3 = DateTime.Now;
			return false;
		}
		switch (p2)
		{
		case 1:
			p3 = configDataPeakArenaSeasonInfo.PlayOff256StartDateTime;
			break;
		case 2:
			p3 = configDataPeakArenaSeasonInfo.PlayOff128StartDateTime;
			break;
		case 3:
			p3 = configDataPeakArenaSeasonInfo.PlayOff64StartDateTime;
			break;
		case 4:
			p3 = configDataPeakArenaSeasonInfo.PlayOff32StartDateTime;
			break;
		case 5:
			p3 = configDataPeakArenaSeasonInfo.PlayOff16StartDateTime;
			break;
		case 6:
			p3 = configDataPeakArenaSeasonInfo.PlayOff8StartDateTime;
			break;
		case 7:
			p3 = configDataPeakArenaSeasonInfo.PlayOff4StartDateTime;
			break;
		case 8:
			p3 = configDataPeakArenaSeasonInfo.PlayOff2StartDateTime;
			break;
		default:
			p3 = DateTime.Now;
			return false;
		}
		return true;
	}

	public static int GetSeasonShowId(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(p1).PlayOffSeasonNum;
	}

	public static UserSummary GetUserSummaryFromId(string p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.GamePlayer._0024oZd(p1);
		}
		return null;
	}

	public static int GetPlayerTotalTicketCount()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return 0;
		}
		return projectUPlayerContext.GamePlayer._0024SZd();
	}

	public static int GetMaxBuyTicketCountOneDay()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeMaxPurchaseCount);
	}

	public static int GetAlreadyBuyTicketToday()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return 0;
		}
		return projectUPlayerContext.GamePlayer._0024TZd();
	}

	public static int GetMaxBetTicketCountOneDay()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeMaxCountPerDay);
	}

	public static int GetUsedTicketCountToday()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return 0;
		}
		return projectUPlayerContext.GamePlayer._0024tZd();
	}

	public static bool CanByJetton()
	{
		int p;
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024Ebe(1, out p);
	}
}
