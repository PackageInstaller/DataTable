using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU;

public static class SpringMusicDataHelper
{
	private const int FLAG_MUSIC_SONG_UNREAD = 0;

	private const int FLAG_MUSIC_SONG_READ = 1;

	public static ILBSpringFestivalLionDanceOperationalActivityBase GetLionDanceActivity()
	{
		return OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance) as ILBSpringFestivalLionDanceOperationalActivityBase;
	}

	public static bool IsLionDanceActivityInTimeRange(ILBSpringFestivalLionDanceOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return false;
		}
		DateTime p2 = GameStaticVar.gamePlayer._0024PUd();
		return p1._0024ike(p2);
	}

	public static bool IsLionDanceActivityInRewardTimeRange(ILBSpringFestivalLionDanceOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			return false;
		}
		DateTime p2 = GameStaticVar.gamePlayer._0024PUd();
		if (p1._0024Kke(p2))
		{
			return !p1._0024Jke(p2);
		}
		return false;
	}

	public static bool IsUnlockSong(int p1)
	{
		return GetLionDanceActivity()?._0024bKe().Contains(p1) ?? false;
	}

	public static List<ConfigDataMusicalSongInfo> GetAllSongInfos()
	{
		try
		{
			List<ConfigDataSpringFestivalLionDanceInfo> list = ConfigDataLoader.Instance.GetAllConfigDataSpringFestivalLionDanceInfo().Values.ToList();
			List<ConfigDataMusicalSongInfo> list2 = new List<ConfigDataMusicalSongInfo>();
			foreach (ConfigDataSpringFestivalLionDanceInfo item in list)
			{
				ConfigDataMusicalSongInfo configDataMusicalSongInfo = ConfigDataLoader.Instance.GetConfigDataMusicalSongInfo(item.ID);
				if (configDataMusicalSongInfo != null)
				{
					list2.Add(configDataMusicalSongInfo);
				}
			}
			return list2;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
			return new List<ConfigDataMusicalSongInfo>();
		}
	}

	public static int GetEasySongHighestScore(MusicalSongType p1, out ConfigDataMusicalSongInfo p2)
	{
		p2 = MusicGameHelper.GetEasySongInfo(p1);
		if (p2 != null)
		{
			ILBSpringFestivalLionDanceOperationalActivityBase lionDanceActivity = GetLionDanceActivity();
			if (lionDanceActivity != null)
			{
				return lionDanceActivity._0024zke(p2.ID);
			}
		}
		return 0;
	}

	public static int GetHardSongHighestScore(MusicalSongType p1, out ConfigDataMusicalSongInfo p2)
	{
		p2 = MusicGameHelper.GetHardSongInfo(p1);
		if (p2 != null)
		{
			ILBSpringFestivalLionDanceOperationalActivityBase lionDanceActivity = GetLionDanceActivity();
			if (lionDanceActivity != null)
			{
				return lionDanceActivity._0024zke(p2.ID);
			}
		}
		return 0;
	}

	public static bool HasLionDanceRedPoint()
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SpringLionDance, p2: false))
		{
			return false;
		}
		if (HasLionDanceAchievementRedPoint())
		{
			return true;
		}
		if (HasUnlockSongRedPoint())
		{
			return true;
		}
		return false;
	}

	public static bool HasLionDanceAchievementRedPoint()
	{
		return CommonActivityAchievementUITask.HasReadPoint(MissionType.MissionType_SpringFestivalLionDance);
	}

	private static bool HasUnlockSongRedPoint()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return false;
		}
		List<ConfigDataSpringFestivalLionDanceInfo> list = ConfigDataLoader.Instance.GetAllConfigDataSpringFestivalLionDanceInfo().Values.ToList();
		if (list.IsNullOrEmpty())
		{
			return false;
		}
		foreach (ConfigDataSpringFestivalLionDanceInfo item in list)
		{
			if (IsUnlockSong(item.ID) && gamePlayer._0024BAD(GameFunctionType.GameFunctionType_SpringFestivalLionDance, item.ID, out var p) && p == 0)
			{
				return true;
			}
		}
		return false;
	}

	public static void MarkUnlockSongAsRead(List<int> p1)
	{
		if (p1.IsNullOrEmpty())
		{
			return;
		}
		foreach (int item in p1)
		{
			MarkUnlockSongAsRead(item);
		}
	}

	public static void MarkUnlockSongAsRead(int p1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer != null)
		{
			gamePlayer._0024bAD(GameFunctionType.GameFunctionType_SpringFestivalLionDance, p1);
			gamePlayer._0024AAD(GameFunctionType.GameFunctionType_SpringFestivalLionDance, p1, 1);
		}
	}

	public static void CheckAllSpringMusicSongFlags()
	{
		ILBSpringFestivalLionDanceOperationalActivityBase lionDanceActivity = GetLionDanceActivity();
		if (lionDanceActivity == null || (!IsLionDanceActivityInTimeRange(lionDanceActivity) && !IsLionDanceActivityInRewardTimeRange(lionDanceActivity)))
		{
			ClearAllSpringMusicSongFlags();
			return;
		}
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		foreach (ConfigDataSpringFestivalLionDanceInfo value in ConfigDataLoader.Instance.GetAllConfigDataSpringFestivalLionDanceInfo().Values)
		{
			int iD = value.ID;
			int p2;
			if (IsUnlockSong(iD))
			{
				if (!gamePlayer._0024BAD(GameFunctionType.GameFunctionType_SpringFestivalLionDance, iD, out var _))
				{
					gamePlayer._0024AAD(GameFunctionType.GameFunctionType_SpringFestivalLionDance, iD, 0);
				}
			}
			else if (gamePlayer._0024BAD(GameFunctionType.GameFunctionType_SpringFestivalLionDance, iD, out p2) && p2 == 1)
			{
				gamePlayer._0024bAD(GameFunctionType.GameFunctionType_SpringFestivalLionDance, iD);
				gamePlayer._0024AAD(GameFunctionType.GameFunctionType_SpringFestivalLionDance, iD, 0);
			}
		}
	}

	public static void ClearAllSpringMusicSongFlags()
	{
		GameStaticVar.gamePlayer?._0024aAD(GameFunctionType.GameFunctionType_SpringFestivalLionDance);
	}
}
