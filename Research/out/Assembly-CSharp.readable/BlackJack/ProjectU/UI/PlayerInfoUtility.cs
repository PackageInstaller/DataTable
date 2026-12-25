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
	public static void OnChgSetFrameFlag(PeakArenaFlag p1, Action p2)
	{
		PeakArenaFlagSetNetTask peakArenaFlagSetNetTask = new PeakArenaFlagSetNetTask(p1);
		peakArenaFlagSetNetTask.EventOnStop += (Task task) =>
		{
			PeakArenaFlagSetNetTask peakArenaFlagSetNetTask2 = task as PeakArenaFlagSetNetTask;
			if (peakArenaFlagSetNetTask2.Result == 0)
			{
				if (p2 != null)
				{
					p2();
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(peakArenaFlagSetNetTask2.Result);
			}
		};
		peakArenaFlagSetNetTask.Start();
	}

	public static void OnChgClearFrameFlag(PeakArenaFlag p1, Action p2)
	{
		PeakArenaFlagClearNetTask peakArenaFlagClearNetTask = new PeakArenaFlagClearNetTask(p1);
		peakArenaFlagClearNetTask.EventOnStop += (Task task) =>
		{
			PeakArenaFlagClearNetTask peakArenaFlagClearNetTask2 = task as PeakArenaFlagClearNetTask;
			if (peakArenaFlagClearNetTask2.Result == 0)
			{
				if (p2 != null)
				{
					p2();
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(peakArenaFlagClearNetTask2.Result);
			}
		};
		peakArenaFlagClearNetTask.Start();
	}

	public static bool IsNameplateInfoTimeLimit(int p1, ref DateTime p2, ref DateTime p3)
	{
		ConfigDataNameplateInfo configDataNameplateInfo = ConfigDataLoader.Instance.GetConfigDataNameplateInfo(p1);
		if (configDataNameplateInfo == null)
		{
			return false;
		}
		if (configDataNameplateInfo.BindingSeasonInfo != null)
		{
			p2 = configDataNameplateInfo.BindingSeasonInfo.StartDate;
			p3 = configDataNameplateInfo.BindingSeasonInfo.FinishDate;
			return true;
		}
		if (!string.IsNullOrEmpty(configDataNameplateInfo.StartTime))
		{
			p2 = configDataNameplateInfo.StartDateTime;
			p3 = configDataNameplateInfo.EndDateTime;
			return true;
		}
		return false;
	}

	public static void SaveHeadPortraitRedMark(PlayerInfoHeadIconPanelType p1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		switch (p1)
		{
		case PlayerInfoHeadIconPanelType.HeadPortrait:
		{
			IEnumerable<IStaticActor> enumerable = gamePlayer._0024SnD();
			List<int> list = new List<int>();
			foreach (IStaticActor item in enumerable)
			{
				list.Add(item._0024IJC());
			}
			gamePlayer._0024dAD(GameFunctionType.GameFunctionType_Pet, 1001);
			gamePlayer._0024CAD(GameFunctionType.GameFunctionType_Pet, 1001, list);
			break;
		}
		case PlayerInfoHeadIconPanelType.HeadPortraitCustom:
		{
			List<int> p2 = null;
			GetUnlockCustomHeadIds(ref p2);
			gamePlayer._0024dAD(GameFunctionType.GameFunctionType_Pet, 1002);
			gamePlayer._0024CAD(GameFunctionType.GameFunctionType_Pet, 1002, p2);
			break;
		}
		}
	}

	public static bool IsHeadPortratNew(int p1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return false;
		}
		if (gamePlayer._0024DAD(GameFunctionType.GameFunctionType_Pet, 1001, out var p2) && p2.Contains(p1))
		{
			return false;
		}
		if (gamePlayer._0024DAD(GameFunctionType.GameFunctionType_Pet, 1002, out p2) && p2.Contains(p1))
		{
			return false;
		}
		return true;
	}

	public static void GetUnlockCustomHeadIds(ref List<int> p1)
	{
		if (p1 == null)
		{
			p1 = new List<int>();
		}
		p1.Clear();
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		IEnumerable<int> enumerable = gamePlayer._0024EKD();
		Dictionary<int, ConfigDataCharacterBaseInfo> allConfigDataCharacterBaseInfo = ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo();
		foreach (int item in enumerable)
		{
			if (!allConfigDataCharacterBaseInfo.ContainsKey(item))
			{
				p1.Add(item);
			}
		}
	}
}
