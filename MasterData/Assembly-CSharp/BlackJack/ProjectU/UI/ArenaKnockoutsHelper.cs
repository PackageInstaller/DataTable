using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public static class ArenaKnockoutsHelper
{
	public static int DefaultBetCount = 1;

	public static PeakArenaPlayOffMatchupInfo GetRoundFourMatch(ArenaKnockoutsGroupType _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = null;
		int num = ((_1 == ArenaKnockoutsGroupType.Finals) ? 8 : 4);
		if (projectUPlayerContext != null)
		{
			foreach (PeakArenaPlayOffMatchupInfo item in projectUPlayerContext.GamePlayer._0024jYd(_1))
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

	public static ArenaKnockoutsMatchState GetMatchState(int _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.GamePlayer._0024kYd(_1);
		}
		return ArenaKnockoutsMatchState.NoMatch;
	}

	public static string GetCompetitionTypeDes(int _1)
	{
		return _1 switch
		{
			1 => ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaPlayOffBO1), 
			3 => ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaPlayOffBO3), 
			_ => null, 
		};
	}

	public static bool CheckArenaRoundFinish(int _1)
	{
		foreach (PeakArenaPlayOffMatchupInfo item in (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024JYd(_1))
		{
			if (string.IsNullOrEmpty(item.WinnerId) || !item.WinnerId._0024FJb())
			{
				Debug.Log($"Round : {_1.ToString()} 正在进行");
				return false;
			}
		}
		Debug.Log($"Round : {_1.ToString()} 已结束");
		return true;
	}

	public static string GetGroupTxt(ArenaKnockoutsGroupType _1)
	{
		return _1 switch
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

	public static bool CheckIsTodayMatch(PeakArenaPlayOffMatchupInfo _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		DateTime dateTime = PeakArenaHelper._0024fJb(projectUPlayerContext.GetCurrServerTime(), _1.Round);
		Debug.Log("CheckIsTodayMatch : startDateTime: {0}, GetCurrServerTime: {1}, round: {2}", dateTime.ToString(), projectUPlayerContext.GetCurrServerTime().ToString(), _1.Round.ToString());
		if (dateTime.DayOfYear == projectUPlayerContext.GetCurrServerTime().DayOfYear)
		{
			return true;
		}
		return false;
	}

	public static bool CheckIsMatchCanFight(PeakArenaPlayOffMatchupInfo _1)
	{
		Debug.Log($"CheckIsMatchCanFight left:{_1.PlayerOnLeft.UserId}  right:{_1.PlayerOnRight.UserId}");
		if (_1.PlayerOnLeft.UserId._0024gJb())
		{
			return _1.PlayerOnRight.UserId._0024gJb();
		}
		return false;
	}

	public static bool IsTicketFuncActive()
	{
		return true;
	}

	public static long GetPlayerCurrency(CurrencyType _1)
	{
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024ajD(_1);
	}

	public static int GetCurrentOrBreakSeasonId()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int num = PeakArenaHelper._0024BJb(projectUPlayerContext.GetCurrServerTime());
		if (num != -1)
		{
			return num;
		}
		return PeakArenaHelper._0024HJb(projectUPlayerContext.GetCurrServerTime())?.ID ?? 1;
	}

	public static int GetCurrentOrBreakSeasonShowId()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int num = PeakArenaHelper._0024BJb(projectUPlayerContext.GetCurrServerTime());
		if (num != -1)
		{
			return ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(num).PlayOffSeasonNum;
		}
		return PeakArenaHelper._0024HJb(projectUPlayerContext.GetCurrServerTime())?.PlayOffSeasonNum ?? 1;
	}

	public static int GetCurrentPlayOffRound()
	{
		return PeakArenaHelper._0024EJb((GameManager.Instance.PlayerContext as ProjectUPlayerContext).GetCurrServerTime());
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

	public static string GetRoundTextByIndex(int _1)
	{
		switch (_1)
		{
		default:
			return string.Empty;
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
			return string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaKORace), (1 << 9 - _1).ToString(), (1 << 8 - _1).ToString());
		case 7:
			return ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaPlayOff4);
		case 8:
			return ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaPlayOff2);
		}
	}

	public static bool GetRoundStartTime(int _1, int _1, out DateTime _1)
	{
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(_1);
		if (configDataPeakArenaSeasonInfo == null)
		{
			_1 = DateTime.Now;
			return false;
		}
		switch (_1)
		{
		case 1:
			_1 = configDataPeakArenaSeasonInfo.PlayOff256StartDateTime;
			break;
		case 2:
			_1 = configDataPeakArenaSeasonInfo.PlayOff128StartDateTime;
			break;
		case 3:
			_1 = configDataPeakArenaSeasonInfo.PlayOff64StartDateTime;
			break;
		case 4:
			_1 = configDataPeakArenaSeasonInfo.PlayOff32StartDateTime;
			break;
		case 5:
			_1 = configDataPeakArenaSeasonInfo.PlayOff16StartDateTime;
			break;
		case 6:
			_1 = configDataPeakArenaSeasonInfo.PlayOff8StartDateTime;
			break;
		case 7:
			_1 = configDataPeakArenaSeasonInfo.PlayOff4StartDateTime;
			break;
		case 8:
			_1 = configDataPeakArenaSeasonInfo.PlayOff2StartDateTime;
			break;
		default:
			_1 = DateTime.Now;
			return false;
		}
		return true;
	}

	public static int GetSeasonShowId(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(_1).PlayOffSeasonNum;
	}

	public static UserSummary GetUserSummaryFromId(string _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.GamePlayer._0024mYd(_1);
		}
		return null;
	}

	public static int GetPlayerTotalTicketCount()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return 0;
		}
		return projectUPlayerContext.GamePlayer._0024QYd();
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
		return projectUPlayerContext.GamePlayer._0024RYd();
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
		return projectUPlayerContext.GamePlayer._0024rYd();
	}

	public static bool CanByJetton()
	{
		int ;
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024Cae(1, out );
	}
}
