using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStepActionDialogBefore : WorldMapStepActionBase
{
	public WorldMapStepActionDialogBefore()
	{
		m_setp = HappeningStep.DialogBefore;
	}

	protected override void OnStart()
	{
		CommonUITask.Instance.HideItemDescView();
		ConfigDataDialogueInfo classParam = GetClassParam<ConfigDataDialogueInfo>("DialogInfo");
		WayPointEventInfo classParam2 = GetClassParam<WayPointEventInfo>("WayPointEvent");
		List<int> list = new List<int>();
		if (classParam2 != null && ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(classParam2.m_eventConfInfo.ID) != null)
		{
			RepeatedField<int> option = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(classParam2.m_eventConfInfo.ID).Option;
			int num = 0;
			foreach (int item in option)
			{
				if (m_playerContext.GamePlayer._0024dWD(classParam2.m_eventConfInfo.ID, num + 1) && item - 1 >= 0)
				{
					list.Add(num);
				}
				num++;
			}
		}
		DialogUITask.StartDialogUITask(classParam.ID, DialogCallType.WorldMapWayPonit, DialogEnd, _1: true, list);
		if (WorldMapUtil.GetCurMapInfo() != null && WorldMapUITask.Instance != null)
		{
			WorldMapType type = WorldMapUtil.GetCurMapInfo().Type;
			if (type == WorldMapType.WorldMapType_Maze || type == WorldMapType.WorldMapType_Maze2)
			{
				WorldMapUITask.Instance.ShowOrHideMazeUI(_1: false);
			}
		}
		Singleton<EventManager>.Instance._0024vNb(EventID.WorldMapStepDialogBeforeStart);
	}

	protected void DialogEnd(int _1)
	{
		if (HappeningManager.IsOncePerformanceEnable())
		{
			HappeningManager.SetDialogOrSceneIsPlayed(GetClassParam<ConfigDataDialogueInfo>("DialogInfo").ID, BossPerformanceEnum.Before_Dialog);
		}
		if (!Singleton<HappeningManager>.HasInstance)
		{
			return;
		}
		if (WorldMapUtil.GetCurMapInfo() != null && WorldMapUITask.Instance != null)
		{
			WorldMapType type = WorldMapUtil.GetCurMapInfo().Type;
			if (type == WorldMapType.WorldMapType_Maze || type == WorldMapType.WorldMapType_Maze2)
			{
				WorldMapUITask.Instance.ShowOrHideMazeUI(_1: true);
			}
		}
		if ((m_happeningManager != null && m_happeningManager.Happening.m_battleType == BattleType.BattleType_WayPointEvent) || m_happeningManager.Happening.m_battleType == BattleType.BattleType_WayPointRandomEvent)
		{
			m_happeningManager.Happening.m_dialogBeforeIndex = 0;
			if (_1 >= 0)
			{
				m_happeningManager.Happening.m_dialogBeforeIndex = _1 + 1;
			}
		}
		if (m_happeningManager != null)
		{
			m_happeningManager.NextHappeningStep();
		}
		Singleton<EventManager>.Instance._0024vNb(EventID.WorldMapStepDialogBeforeEnd);
		End();
	}
}
