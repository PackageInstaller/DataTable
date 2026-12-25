using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.Utils;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MapStateMachine
{
	public CommonUITask m_commonUITask;

	private bool m_isSomeOneWaiting;

	private TinyCorutineHelper m_corutineHelper = new TinyCorutineHelper();

	private WorldMapLoadState m_worldMapLoadState;

	private WorldMapState m_worldMapState;

	private CampMapState m_campMapState;

	private EnterBattleState m_enterBattleState;

	private XianJianMapState m_xianJianMapState;

	private PvpBattleAgainState m_pvpBattleAgainState;

	private BaoQTMapState m_baoQTMapState;

	private MidAutumnMapState m_midAutumnMapState;

	private MLSceneMapState m_mlSceneMapState;

	private ActivityCampMapState m_activityCampMapState;

	private StrangeMazeMapState m_strangeMazeMapState;

	public MapBaseState CurrentState { get; set; }

	public MapBaseState PreState { get; set; }

	public void Init(CommonUITask p1)
	{
		m_commonUITask = p1;
		m_worldMapState = CreateState(WorldMapOrEnterBattleState.WorldMap) as WorldMapState;
		m_worldMapLoadState = CreateState(WorldMapOrEnterBattleState.WorldMapLoad) as WorldMapLoadState;
		m_enterBattleState = CreateState(WorldMapOrEnterBattleState.EnterBattle) as EnterBattleState;
		m_xianJianMapState = CreateState(WorldMapOrEnterBattleState.XianJianMap) as XianJianMapState;
		m_campMapState = CreateState(WorldMapOrEnterBattleState.CampMap) as CampMapState;
		m_pvpBattleAgainState = CreateState(WorldMapOrEnterBattleState.PvpBattleAgain) as PvpBattleAgainState;
		m_baoQTMapState = CreateState(WorldMapOrEnterBattleState.BaoQTMap) as BaoQTMapState;
		m_midAutumnMapState = CreateState(WorldMapOrEnterBattleState.MidAutumnMap) as MidAutumnMapState;
		m_mlSceneMapState = CreateState(WorldMapOrEnterBattleState.MLSceneMap) as MLSceneMapState;
		m_activityCampMapState = CreateState(WorldMapOrEnterBattleState.ActivityCampMap) as ActivityCampMapState;
		m_strangeMazeMapState = CreateState(WorldMapOrEnterBattleState.NewStrangeMaze) as StrangeMazeMapState;
		Singleton<EventManager>.Instance._0024wob(EventID.Common_WorldMap_OnloadComplete, WorldMapLoadComplete);
	}

	public void UnInit()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Common_WorldMap_OnloadComplete, WorldMapLoadComplete);
	}

	public void ChangeStateTo(MapBaseState p1)
	{
		if (p1 != null)
		{
			PreState = CurrentState;
			if (PreState != null)
			{
				PreState.OnExit();
			}
			Debug.Log($"[MapStateMachine] ChangeStateTo {p1.state}");
			CurrentState = p1;
			CurrentState.OnEnter();
		}
	}

	public void Update()
	{
		m_corutineHelper.Tick();
		if (CurrentState != null)
		{
			CurrentState.OnUpdate();
		}
	}

	public void EnterWorldMap(int p1, int p2, bool p3 = true, Action p4 = null)
	{
		m_worldMapLoadState.SetEnterMapParam(p1, p2, p3);
		m_worldMapState.SetEnterMapParam(p1, p4);
		ChangeStateTo(m_worldMapLoadState);
	}

	public void EnterCamp(Func<bool> p1 = null)
	{
		m_campMapState.SetParam("onenterend", p1);
		ChangeStateTo(m_campMapState);
	}

	public void EnterBattleState()
	{
		ChangeStateTo(m_enterBattleState);
	}

	public void EnterPvpBattleAgainState()
	{
		ChangeStateTo(m_pvpBattleAgainState);
	}

	public void EnterMLSceneMap(int p1, UIIntent p2 = null)
	{
		m_mlSceneMapState.SetParam("activityID", p1);
		m_mlSceneMapState.SetParam("prevIntent", p2);
		ChangeStateTo(m_mlSceneMapState);
	}

	public void EnterActivityCampMap(int p1 = 0, Func<bool> p2 = null, UIIntent p3 = null)
	{
		m_activityCampMapState.SetParam("activityID", p1);
		m_activityCampMapState.SetParam("onenterend", p2);
		m_activityCampMapState.SetParam("prevIntent", p3);
		ChangeStateTo(m_activityCampMapState);
	}

	public void EnterXianJianMap(bool p1 = true, Action p2 = null)
	{
		m_xianJianMapState.SetEnterMapParam(p1, p2);
		ChangeStateTo(m_xianJianMapState);
	}

	public void EnterBaoQingTianMap(bool p1 = true, Action p2 = null)
	{
		m_baoQTMapState.SetEnterMapParam(p1, p2);
		ChangeStateTo(m_baoQTMapState);
	}

	public void EnterMidAutumnMap(int p1, int p2 = 1, Action p3 = null)
	{
		m_midAutumnMapState.SetParam(p1, p2, p3);
		ChangeStateTo(m_midAutumnMapState);
	}

	public void EnterStrangeMazeMap(bool p1 = true, Action p2 = null)
	{
		m_strangeMazeMapState.SetEnterMapParam(p1, p2);
		ChangeStateTo(m_strangeMazeMapState);
	}

	public void SetWorldMapLoadStateLoading(bool p1)
	{
		if (m_worldMapLoadState != null)
		{
			m_worldMapLoadState.SetStopLoading(p1);
		}
	}

	public void WaitPrevStateIsDone(Action p1)
	{
		m_corutineHelper.StartCorutine(WaitCoroutine(8f, p1));
	}

	private MapBaseState CreateState(WorldMapOrEnterBattleState p1)
	{
		MapBaseState mapBaseState = null;
		switch (p1)
		{
		case WorldMapOrEnterBattleState.WorldMapLoad:
			mapBaseState = new WorldMapLoadState();
			mapBaseState.Init(this);
			break;
		case WorldMapOrEnterBattleState.WorldMap:
			mapBaseState = new WorldMapState();
			mapBaseState.Init(this);
			break;
		case WorldMapOrEnterBattleState.EnterBattle:
			mapBaseState = new EnterBattleState();
			mapBaseState.Init(this);
			break;
		case WorldMapOrEnterBattleState.CampMap:
			mapBaseState = new CampMapState();
			mapBaseState.Init(this);
			break;
		case WorldMapOrEnterBattleState.XianJianMap:
			mapBaseState = new XianJianMapState();
			mapBaseState.Init(this);
			break;
		default:
			switch (p1)
			{
			case WorldMapOrEnterBattleState.CampMap:
				mapBaseState = new CampMapState();
				mapBaseState.Init(this);
				break;
			case WorldMapOrEnterBattleState.PvpBattleAgain:
				mapBaseState = new PvpBattleAgainState();
				mapBaseState.Init(this);
				break;
			case WorldMapOrEnterBattleState.BaoQTMap:
				mapBaseState = new BaoQTMapState();
				mapBaseState.Init(this);
				break;
			case WorldMapOrEnterBattleState.MidAutumnMap:
				mapBaseState = new MidAutumnMapState();
				mapBaseState.Init(this);
				break;
			case WorldMapOrEnterBattleState.MLSceneMap:
				mapBaseState = new MLSceneMapState();
				mapBaseState.Init(this);
				break;
			case WorldMapOrEnterBattleState.ActivityCampMap:
				mapBaseState = new ActivityCampMapState();
				mapBaseState.Init(this);
				break;
			case WorldMapOrEnterBattleState.NewStrangeMaze:
				mapBaseState = new StrangeMazeMapState();
				mapBaseState.Init(this);
				break;
			default:
				mapBaseState = new MapBaseState();
				mapBaseState.Init(this);
				break;
			}
			break;
		}
		return mapBaseState;
	}

	private void WorldMapLoadComplete()
	{
		ChangeStateTo(m_worldMapState);
	}

	private IEnumerator WaitCoroutine(float p1, Action p2)
	{
		if (CurrentState != null)
		{
			if (m_corutineHelper.GetCount() > 0)
			{
				while (m_isSomeOneWaiting)
				{
					yield return null;
				}
			}
			m_isSomeOneWaiting = true;
			Debug.Log("[CommonUITask]start waiting prev state loading finish");
			while (CurrentState.m_corutineHelper.GetCount() > 0)
			{
				p1 -= Time.unscaledDeltaTime;
				if (p1 < 0f)
				{
					Debug.LogErrorFormat("[CommonUITask]waiting state({0}) loading finish expired!!", CurrentState.ToString());
					break;
				}
				yield return null;
			}
			Debug.Log("[CommonUITask]end waiting prev state loading finish");
			p2?.Invoke();
			m_isSomeOneWaiting = false;
		}
		else
		{
			p2?.Invoke();
		}
	}
}
