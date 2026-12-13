using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapChangeState : WorldMapHappenStateBase
{
	private int m_wayPointId;

	private int m_changeMapId;

	private WorldMapPipeType m_mapChangeType;

	private Action m_endAction;

	public WorldMapTask WorldMapTask => m_mapTask as WorldMapTask;

	public WorldMapChangeState()
	{
		m_state = E_WorldMap_STATE.E_WORLD_CHANGE_MAP;
	}

	public override void OnEnter()
	{
		ChangeWorldMap(m_changeMapId, m_mapChangeType);
		base.OnEnter();
	}

	public override void OnExit()
	{
		if (m_endAction != null)
		{
			m_endAction();
		}
		m_endAction = null;
		if (CommonUITask.Instance.IsFading())
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		}
		m_mapTask.MapStageController.ShowInAni();
		if (m_wayPointId != 0)
		{
			Singleton<TimerManager>.Instance.Start(1f, () =>
			{
				WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024cWD(m_wayPointId);
				Singleton<EventManager>.Instance._0024VNb(EventID.WolrdMap_OnRoadPointClick, wayPointInfo);
			});
		}
		else if (m_mapChangeType == WorldMapPipeType.MapChange || m_mapChangeType == WorldMapPipeType.WorldMapTime)
		{
			CommonUtility.FireWorldMapEnterEnd();
		}
	}

	public void SetChangeMapParam(int _1, WorldMapPipeType _1 = WorldMapPipeType.MapChange, int _1 = 0, Action _1 = null)
	{
		m_changeMapId = _1;
		m_mapChangeType = _1;
		m_wayPointId = _1;
		m_endAction = _1;
	}

	private void ChangeWorldMap(int _1, WorldMapPipeType _1 = WorldMapPipeType.MapChange)
	{
		ChangeWorldMapNetTask changeWorldMapNetTask = new ChangeWorldMapNetTask(_1);
		changeWorldMapNetTask.EventOnStop += (Task task) =>
		{
			if (task is ChangeWorldMapNetTask { IsNetworkError: false } changeWorldMapNetTask2)
			{
				if (changeWorldMapNetTask2.Result == 0)
				{
					CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
					{
						WorldMapTask.HandleChangeWorldMap(_1);
					});
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(changeWorldMapNetTask2.Result);
				}
			}
		};
		changeWorldMapNetTask.Start();
	}
}
