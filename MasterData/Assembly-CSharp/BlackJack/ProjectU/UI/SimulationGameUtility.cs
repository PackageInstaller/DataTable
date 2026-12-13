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

	public static int GetSimulationGameActivityId(bool _1 = false)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_SimulationGame);
		if (iLBOperationalActivityBase == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return 0;
		}
		if (OperateActivityUIUtil.IsActivityOpen(iLBOperationalActivityBase._0024pIe(), _1))
		{
			return iLBOperationalActivityBase._0024pIe();
		}
		return 0;
	}

	public static int GetSimulationGameEntryId(bool _1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SimulationGame, _1))
		{
			return 0;
		}
		int simulationGameActivityId = GetSimulationGameActivityId(_1);
		if (simulationGameActivityId == 0)
		{
			return 0;
		}
		return GameStaticVar.gamePlayer._0024VYD(simulationGameActivityId)._0024QIe().OperationalActivityParms.get_Item(0).P1;
	}

	public static SimulationGameInfo GetSimulationGameInfo(bool _1 = false)
	{
		int simulationGameEntryId = GetSimulationGameEntryId(_1);
		return GameStaticVar.gamePlayer._0024Eee(simulationGameEntryId);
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

	public static bool CanEnterSimulationGame(bool _1 = false)
	{
		if (GetSimulationGameEntryId(_1) == 0)
		{
			return false;
		}
		return true;
	}

	public static bool CanOperateSimulationGame(bool _1 = false, int _1 = 0)
	{
		if (_1 == 0)
		{
			_1 = GetSimulationGameEntryId(_1);
		}
		if (_1 == 0)
		{
			return false;
		}
		bool flag = GameStaticVar.gamePlayer._0024cee(_1, out var _2);
		if (!flag & _1)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		return flag;
	}

	public static SimulationGameTuneTitleInfo FindActorTune(int _1)
	{
		SimulationGameInfo simulationGameInfo = GetSimulationGameInfo();
		if (simulationGameInfo == null)
		{
			return null;
		}
		foreach (SimulationGameTuneTitleInfo value in simulationGameInfo.UnlockedTuneTitles.Values)
		{
			if (value.JoinActorIds.Contains(_1))
			{
				return value;
			}
		}
		return null;
	}

	public static int CalcActorMatchShowCondsCount(int _1, int _1)
	{
		ConfigDataSimulationGameTuneTitleInfo configDataSimulationGameTuneTitleInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameTuneTitleInfo(_1);
		if (configDataSimulationGameTuneTitleInfo == null)
		{
			return 0;
		}
		int num = 0;
		m_tmpActorIds.Clear();
		m_tmpActorIds.Add(_1);
		foreach (SGShowCond showCond in configDataSimulationGameTuneTitleInfo.ShowConds)
		{
			bool flag = GameStaticVar.gamePlayer._0024Iee(m_tmpActorIds, showCond);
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
		if (simulationGameInfo != null && GameStaticVar.gamePlayer._0024hee(simulationGameInfo, simulationGameInfo.Conf.UnlockBuilding, null))
		{
			foreach (KeyValuePair<int, SimulationGameHallTechInfo> hallTech in simulationGameInfo.HallTechs)
			{
				int techId = hallTech.Value.TechId;
				if (GameStaticVar.gamePlayer._0024Dee(simulationGameInfo.EntryId, techId, out var _))
				{
					num++;
					break;
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SIMULATIONGAME_HALL_UPGRADE, num);
	}

	public static void RefreshNewCommentRedPoint()
	{
		int num = 0;
		SimulationGameInfo simulationGameInfo = GetSimulationGameInfo();
		if (simulationGameInfo != null && GameStaticVar.gamePlayer._0024hee(simulationGameInfo, simulationGameInfo.Conf.UnlockComment, null))
		{
			foreach (KeyValuePair<int, bool> item in GameStaticVar.gamePlayer._0024YAD(simulationGameInfo.EntryId))
			{
				if (GameStaticVar.gamePlayer._0024eee(simulationGameInfo.EntryId, item.Key, out var _))
				{
					num++;
					break;
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SIMULATIONGAME_NEW_COMMENT, num);
	}

	public static void RefreshTaskCompleteRedPoint()
	{
		int num = 0;
		num = (CommonActivityAchievementUITask.HasRedPoint(GetSimulationGameInfo()?.Conf.TaskIds) ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SIMULATIONGAME_TASK_COMPLETE, num);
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
			GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_SimulationGame, 0);
			List<int> list2 = new List<int>();
			list2.AddRange(list);
			GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_SimulationGame, 0, list2);
		}
	}

	public static List<int> GetReadTuneTitleIds()
	{
		if (GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_SimulationGame, 0, out var ))
		{
			return  ?? m_emptyLst;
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
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SIMULATIONGAME_NEW_TUNETITLE, num);
	}

	public static void RefreshRecuitActorRedPoint()
	{
		int num = 0;
		SimulationGameInfo simulationGameInfo = GetSimulationGameInfo();
		if (simulationGameInfo != null && simulationGameInfo.Conf.GetRecruitCost(simulationGameInfo.RecuritActorIds.Count + 1) <= simulationGameInfo.CurInComes && simulationGameInfo.RecuritActorIds.Count < simulationGameInfo.UnlockedActorIds.Count)
		{
			num = 1;
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SIMULATIONGAME_RECUITACTOR, num);
	}

	public static void SavePlayedTunesToLocal()
	{
		if (!GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_SimulationGame, 1, out var ) || .Count != m_playedTunes.Count)
		{
			GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_SimulationGame, 1);
			List<int> list = new List<int>();
			list.AddRange(m_playedTunes);
			GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_SimulationGame, 1, list);
		}
	}

	public static int GetPlayTuneId(List<int> _1)
	{
		if (_1 == null || _1.Count < 1)
		{
			return 0;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			int num = _1.get_Item(i);
			if (!m_playedTunes.Contains(num))
			{
				m_playedTunes.Add(num);
				return num;
			}
		}
		int index = Random.Range(0, _1.Count);
		return _1.get_Item(index);
	}

	public static void LoadPlayedTunes()
	{
		m_playedTunes.Clear();
		if (GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_SimulationGame, 1, out var ) &&  != null)
		{
			m_playedTunes.AddRange();
		}
	}
}
