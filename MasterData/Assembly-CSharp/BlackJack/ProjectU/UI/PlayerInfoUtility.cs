using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class PlayerInfoUtility
{
	public static void OnChgSetFrameFlag(PeakArenaFlag _1, Action _1)
	{
		PeakArenaFlagSetNetTask peakArenaFlagSetNetTask = new PeakArenaFlagSetNetTask(_1);
		peakArenaFlagSetNetTask.EventOnStop += (Task task) =>
		{
			PeakArenaFlagSetNetTask peakArenaFlagSetNetTask2 = task as PeakArenaFlagSetNetTask;
			if (peakArenaFlagSetNetTask2.Result == 0)
			{
				if (_1 != null)
				{
					_1();
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(peakArenaFlagSetNetTask2.Result);
			}
		};
		peakArenaFlagSetNetTask.Start();
	}

	public static void OnChgClearFrameFlag(PeakArenaFlag _1, Action _1)
	{
		PeakArenaFlagClearNetTask peakArenaFlagClearNetTask = new PeakArenaFlagClearNetTask(_1);
		peakArenaFlagClearNetTask.EventOnStop += (Task task) =>
		{
			PeakArenaFlagClearNetTask peakArenaFlagClearNetTask2 = task as PeakArenaFlagClearNetTask;
			if (peakArenaFlagClearNetTask2.Result == 0)
			{
				if (_1 != null)
				{
					_1();
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(peakArenaFlagClearNetTask2.Result);
			}
		};
		peakArenaFlagClearNetTask.Start();
	}

	public static bool IsNameplateInfoTimeLimit(int _1, ref DateTime _1, ref DateTime _1)
	{
		ConfigDataNameplateInfo configDataNameplateInfo = ConfigDataLoader.Instance.GetConfigDataNameplateInfo(_1);
		if (configDataNameplateInfo == null)
		{
			return false;
		}
		if (configDataNameplateInfo.BindingSeasonInfo != null)
		{
			_1 = configDataNameplateInfo.BindingSeasonInfo.StartDate;
			_1 = configDataNameplateInfo.BindingSeasonInfo.FinishDate;
			return true;
		}
		if (!string.IsNullOrEmpty(configDataNameplateInfo.StartTime))
		{
			_1 = configDataNameplateInfo.StartDateTime;
			_1 = configDataNameplateInfo.EndDateTime;
			return true;
		}
		return false;
	}

	public static void SaveHeadPortraitRedMark(PlayerInfoHeadIconPanelType _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		switch (_1)
		{
		case PlayerInfoHeadIconPanelType.HeadPortrait:
		{
			IEnumerable<IStaticActor> enumerable = gamePlayer._0024AhD();
			List<int> list = new List<int>();
			foreach (IStaticActor item in enumerable)
			{
				list.Add(item._0024QeC());
			}
			gamePlayer._0024rUd(GameFunctionType.GameFunctionType_Pet, 1001);
			gamePlayer._0024QUd(GameFunctionType.GameFunctionType_Pet, 1001, list);
			break;
		}
		case PlayerInfoHeadIconPanelType.HeadPortraitCustom:
		{
			List<int> _2 = null;
			GetUnlockCustomHeadIds(ref _2);
			gamePlayer._0024rUd(GameFunctionType.GameFunctionType_Pet, 1002);
			gamePlayer._0024QUd(GameFunctionType.GameFunctionType_Pet, 1002, _2);
			break;
		}
		}
	}

	public static bool IsHeadPortratNew(int _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return false;
		}
		if (gamePlayer._0024RUd(GameFunctionType.GameFunctionType_Pet, 1001, out var _2) && _2.Contains(_1))
		{
			return false;
		}
		if (gamePlayer._0024RUd(GameFunctionType.GameFunctionType_Pet, 1002, out _2) && _2.Contains(_1))
		{
			return false;
		}
		return true;
	}

	public static void GetUnlockCustomHeadIds(ref List<int> _1)
	{
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		_1.Clear();
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		IEnumerable<int> enumerable = gamePlayer._0024eED();
		Dictionary<int, ConfigDataCharacterBaseInfo> allConfigDataCharacterBaseInfo = ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo();
		foreach (int item in enumerable)
		{
			if (!allConfigDataCharacterBaseInfo.ContainsKey(item))
			{
				_1.Add(item);
			}
		}
	}
}
