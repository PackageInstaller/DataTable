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

	public void Init(CommonUITask _1)
	{
		m_commonUITask = _1;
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
		Singleton<EventManager>.Instance._0024MNb(EventID.Common_WorldMap_OnloadComplete, WorldMapLoadComplete);
	}

	public void UnInit()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.Common_WorldMap_OnloadComplete, WorldMapLoadComplete);
	}

	public void ChangeStateTo(MapBaseState _1)
	{
		if (_1 != null)
		{
			PreState = CurrentState;
			if (PreState != null)
			{
				PreState.OnExit();
			}
			Debug.Log($"[MapStateMachine] ChangeStateTo {_1.state}");
			CurrentState = _1;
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

	public void EnterWorldMap(int _1, int _1, bool _1 = true, Action _1 = null)
	{
		m_worldMapLoadState.SetEnterMapParam(_1, _1, _1);
		m_worldMapState.SetEnterMapParam(_1, _1);
		ChangeStateTo(m_worldMapLoadState);
	}

	public void EnterCamp(Func<bool> _1 = null)
	{
		m_campMapState.SetParam("onenterend", _1);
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

	public void EnterMLSceneMap(int _1, UIIntent _1 = null)
	{
		m_mlSceneMapState.SetParam("activityID", _1);
		m_mlSceneMapState.SetParam("prevIntent", _1);
		ChangeStateTo(m_mlSceneMapState);
	}

	public void EnterActivityCampMap(int _1 = 0, Func<bool> _1 = null, UIIntent _1 = null)
	{
		m_activityCampMapState.SetParam("activityID", _1);
		m_activityCampMapState.SetParam("onenterend", _1);
		m_activityCampMapState.SetParam("prevIntent", _1);
		ChangeStateTo(m_activityCampMapState);
	}

	public void EnterXianJianMap(bool _1 = true, Action _1 = null)
	{
		m_xianJianMapState.SetEnterMapParam(_1, _1);
		ChangeStateTo(m_xianJianMapState);
	}

	public void EnterBaoQingTianMap(bool _1 = true, Action _1 = null)
	{
		m_baoQTMapState.SetEnterMapParam(_1, _1);
		ChangeStateTo(m_baoQTMapState);
	}

	public void EnterMidAutumnMap(int _1, int _1 = 1, Action _1 = null)
	{
		m_midAutumnMapState.SetParam(_1, _1, _1);
		ChangeStateTo(m_midAutumnMapState);
	}

	public void EnterStrangeMazeMap(bool _1 = true, Action _1 = null)
	{
		m_strangeMazeMapState.SetEnterMapParam(_1, _1);
		ChangeStateTo(m_strangeMazeMapState);
	}

	public void SetWorldMapLoadStateLoading(bool _1)
	{
		if (m_worldMapLoadState != null)
		{
			m_worldMapLoadState.SetStopLoading(_1);
		}
	}

	public void WaitPrevStateIsDone(Action _1)
	{
		m_corutineHelper.StartCorutine(WaitCoroutine(8f, _1));
	}

	private MapBaseState CreateState(WorldMapOrEnterBattleState _1)
	{
		MapBaseState mapBaseState = null;
		switch (_1)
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
			switch (_1)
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

	private IEnumerator WaitCoroutine(float _1, Action _1)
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
				_1 -= Time.unscaledDeltaTime;
				if (_1 < 0f)
				{
					Debug.LogErrorFormat("[CommonUITask]waiting state({0}) loading finish expired!!", CurrentState.ToString());
					break;
				}
				yield return null;
			}
			Debug.Log("[CommonUITask]end waiting prev state loading finish");
			_1?.Invoke();
			m_isSomeOneWaiting = false;
		}
		else
		{
			_1?.Invoke();
		}
	}
}
