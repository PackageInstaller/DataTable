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

	public static bool IsLionDanceActivityInTimeRange(ILBSpringFestivalLionDanceOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		DateTime dateTime = GameStaticVar.gamePlayer._0024NTd();
		return _1._0024tIe(dateTime);
	}

	public static bool IsLionDanceActivityInRewardTimeRange(ILBSpringFestivalLionDanceOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		DateTime dateTime = GameStaticVar.gamePlayer._0024NTd();
		if (_1._0024VIe(dateTime))
		{
			return !_1._0024UIe(dateTime);
		}
		return false;
	}

	public static bool IsUnlockSong(int _1)
	{
		return GetLionDanceActivity()?._0024mje().Contains(_1) ?? false;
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

	public static int GetEasySongHighestScore(MusicalSongType _1, out ConfigDataMusicalSongInfo _1)
	{
		_1 = MusicGameHelper.GetEasySongInfo(_1);
		if (_1 != null)
		{
			ILBSpringFestivalLionDanceOperationalActivityBase lionDanceActivity = GetLionDanceActivity();
			if (lionDanceActivity != null)
			{
				return lionDanceActivity._0024kje(_1.ID);
			}
		}
		return 0;
	}

	public static int GetHardSongHighestScore(MusicalSongType _1, out ConfigDataMusicalSongInfo _1)
	{
		_1 = MusicGameHelper.GetHardSongInfo(_1);
		if (_1 != null)
		{
			ILBSpringFestivalLionDanceOperationalActivityBase lionDanceActivity = GetLionDanceActivity();
			if (lionDanceActivity != null)
			{
				return lionDanceActivity._0024kje(_1.ID);
			}
		}
		return 0;
	}

	public static bool HasLionDanceRedPoint()
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SpringLionDance, _1: false))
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
			if (IsUnlockSong(item.ID) && gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_SpringFestivalLionDance, item.ID, out var ) &&  == 0)
			{
				return true;
			}
		}
		return false;
	}

	public static void MarkUnlockSongAsRead(List<int> _1)
	{
		if (_1.IsNullOrEmpty())
		{
			return;
		}
		foreach (int item in _1)
		{
			MarkUnlockSongAsRead(item);
		}
	}

	public static void MarkUnlockSongAsRead(int _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer != null)
		{
			gamePlayer._0024zzd(GameFunctionType.GameFunctionType_SpringFestivalLionDance, _1);
			gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_SpringFestivalLionDance, _1, 1);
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
			int _2;
			if (IsUnlockSong(iD))
			{
				if (!gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_SpringFestivalLionDance, iD, out var _))
				{
					gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_SpringFestivalLionDance, iD, 0);
				}
			}
			else if (gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_SpringFestivalLionDance, iD, out _2) && _2 == 1)
			{
				gamePlayer._0024zzd(GameFunctionType.GameFunctionType_SpringFestivalLionDance, iD);
				gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_SpringFestivalLionDance, iD, 0);
			}
		}
	}

	public static void ClearAllSpringMusicSongFlags()
	{
		GameStaticVar.gamePlayer?._0024yzd(GameFunctionType.GameFunctionType_SpringFestivalLionDance);
	}
}
