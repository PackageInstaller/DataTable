using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class SimulationGameUtility
{
	private static List<int> m_tmpActorIds = new List<int>();

	private static List<int> m_emptyLst = new List<int>();

	private static List<int> m_playedTunes = new List<int>();

	private const int m_unlockedTune = 0;

	private const int m_playedTune = 1;

	public static int GetSimulationGameActivityId(bool p1 = false)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_SimulationGame);
		if (iLBOperationalActivityBase == null)
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return 0;
		}
		if (OperateActivityUIUtil.IsActivityOpen(iLBOperationalActivityBase._0024eke(), p1))
		{
			return iLBOperationalActivityBase._0024eke();
		}
		return 0;
	}

	public static int GetSimulationGameEntryId(bool p1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SimulationGame, p1))
		{
			return 0;
		}
		int simulationGameActivityId = GetSimulationGameActivityId(p1);
		if (simulationGameActivityId == 0)
		{
			return 0;
		}
		return GameStaticVar.gamePlayer._0024XZD(simulationGameActivityId)._0024Fke().OperationalActivityParms.get_Item(0).P1;
	}

	public static SimulationGameInfo GetSimulationGameInfo(bool p1 = false)
	{
		int simulationGameEntryId = GetSimulationGameEntryId(p1);
		return GameStaticVar.gamePlayer._0024nfe(simulationGameEntryId);
	}

	public static ConfigDataSimulationGameFameInfo GetCurFrameInfo()
	{
		SimulationGameInfo simulationGameInfo = GetSimulationGameInfo();
		if (simulationGameInfo == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataSimulationGameFameInfo(simulationGameInfo.CurFameInfo);
	}

	public static bool CanEnterSimulationGame(bool p1 = false)
	{
		if (GetSimulationGameEntryId(p1) == 0)
		{
			return false;
		}
		return true;
	}

	public static bool CanOperateSimulationGame(bool p1 = false, int p2 = 0)
	{
		if (p2 == 0)
		{
			p2 = GetSimulationGameEntryId(p1);
		}
		if (p2 == 0)
		{
			return false;
		}
		bool flag = GameStaticVar.gamePlayer._0024Kfe(p2, out var p3);
		if (!flag & p1)
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
		}
		return flag;
	}

	public static SimulationGameTuneTitleInfo FindActorTune(int p1)
	{
		SimulationGameInfo simulationGameInfo = GetSimulationGameInfo();
		if (simulationGameInfo == null)
		{
			return null;
		}
		foreach (SimulationGameTuneTitleInfo value in simulationGameInfo.UnlockedTuneTitles.Values)
		{
			if (value.JoinActorIds.Contains(p1))
			{
				return value;
			}
		}
		return null;
	}

	public static int CalcActorMatchShowCondsCount(int p1, int p2)
	{
		ConfigDataSimulationGameTuneTitleInfo configDataSimulationGameTuneTitleInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameTuneTitleInfo(p1);
		if (configDataSimulationGameTuneTitleInfo == null)
		{
			return 0;
		}
		int num = 0;
		m_tmpActorIds.Clear();
		m_tmpActorIds.Add(p2);
		foreach (SGShowCond showCond in configDataSimulationGameTuneTitleInfo.ShowConds)
		{
			bool flag = GameStaticVar.gamePlayer._0024rfe(m_tmpActorIds, showCond);
			num += (flag ? 1 : 0);
		}
		return num;
	}

	public static void RefreshAllRedPoint()
	{
		RefreshNewTuneTitleRedPoint();
		RefreshHallUpgradeRedPoint();
		RefreshNewCommentRedPoint();
		RefreshTaskCompleteRedPoint();
		RefreshRecuitActorRedPoint();
	}

	public static void RefreshHallUpgradeRedPoint()
	{
		int num = 0;
		SimulationGameInfo simulationGameInfo = GetSimulationGameInfo();
		if (simulationGameInfo != null && GameStaticVar.gamePlayer._0024Pfe(simulationGameInfo, simulationGameInfo.Conf.UnlockBuilding, null))
		{
			foreach (KeyValuePair<int, SimulationGameHallTechInfo> hallTech in simulationGameInfo.HallTechs)
			{
				int techId = hallTech.Value.TechId;
				if (GameStaticVar.gamePlayer._0024mfe(simulationGameInfo.EntryId, techId, out var _))
				{
					num++;
					break;
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SIMULATIONGAME_HALL_UPGRADE, num);
	}

	public static void RefreshNewCommentRedPoint()
	{
		int num = 0;
		SimulationGameInfo simulationGameInfo = GetSimulationGameInfo();
		if (simulationGameInfo != null && GameStaticVar.gamePlayer._0024Pfe(simulationGameInfo, simulationGameInfo.Conf.UnlockComment, null))
		{
			foreach (KeyValuePair<int, bool> item in GameStaticVar.gamePlayer._0024AcD(simulationGameInfo.EntryId))
			{
				if (GameStaticVar.gamePlayer._0024Mfe(simulationGameInfo.EntryId, item.Key, out var _))
				{
					num++;
					break;
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SIMULATIONGAME_NEW_COMMENT, num);
	}

	public static void RefreshTaskCompleteRedPoint()
	{
		int num = 0;
		num = (CommonActivityAchievementUITask.HasRedPoint(GetSimulationGameInfo()?.Conf.TaskIds) ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SIMULATIONGAME_TASK_COMPLETE, num);
	}

	public static void MarkAllUnlockedTuneTitlesAsRead()
	{
		SimulationGameInfo simulationGameInfo = GetSimulationGameInfo();
		if (simulationGameInfo == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (SimulationGameTuneTitleInfo value in simulationGameInfo.UnlockedTuneTitles.Values)
		{
			if (value.Conf != null)
			{
				list.Add(value.Conf.ID);
			}
		}
		List<int> readTuneTitleIds = GetReadTuneTitleIds();
		if (readTuneTitleIds == null || readTuneTitleIds.Count != list.Count)
		{
			GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_SimulationGame, 0);
			List<int> list2 = new List<int>();
			list2.AddRange(list);
			GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_SimulationGame, 0, list2);
		}
	}

	public static List<int> GetReadTuneTitleIds()
	{
		if (GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_SimulationGame, 0, out var p))
		{
			return p ?? m_emptyLst;
		}
		return m_emptyLst;
	}

	public static void RefreshNewTuneTitleRedPoint()
	{
		int num = 0;
		SimulationGameInfo simulationGameInfo = GetSimulationGameInfo();
		if (simulationGameInfo != null)
		{
			List<int> readTuneTitleIds = GetReadTuneTitleIds();
			foreach (SimulationGameTuneTitleInfo value in simulationGameInfo.UnlockedTuneTitles.Values)
			{
				if (value.Conf != null && !readTuneTitleIds.Contains(value.Conf.ID))
				{
					num++;
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SIMULATIONGAME_NEW_TUNETITLE, num);
	}

	public static void RefreshRecuitActorRedPoint()
	{
		int p = 0;
		SimulationGameInfo simulationGameInfo = GetSimulationGameInfo();
		if (simulationGameInfo != null && simulationGameInfo.Conf.GetRecruitCost(simulationGameInfo.RecuritActorIds.Count + 1) <= simulationGameInfo.CurInComes && simulationGameInfo.RecuritActorIds.Count < simulationGameInfo.UnlockedActorIds.Count)
		{
			p = 1;
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SIMULATIONGAME_RECUITACTOR, p);
	}

	public static void SavePlayedTunesToLocal()
	{
		if (!GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_SimulationGame, 1, out var p) || p.Count != m_playedTunes.Count)
		{
			GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_SimulationGame, 1);
			List<int> list = new List<int>();
			list.AddRange(m_playedTunes);
			GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_SimulationGame, 1, list);
		}
	}

	public static int GetPlayTuneId(List<int> p1)
	{
		if (p1 == null || p1.Count < 1)
		{
			return 0;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			int num = p1.get_Item(i);
			if (!m_playedTunes.Contains(num))
			{
				m_playedTunes.Add(num);
				return num;
			}
		}
		int index = Random.Range(0, p1.Count);
		return p1.get_Item(index);
	}

	public static void LoadPlayedTunes()
	{
		m_playedTunes.Clear();
		if (GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_SimulationGame, 1, out var p) && p != null)
		{
			m_playedTunes.AddRange(p);
		}
	}
}
