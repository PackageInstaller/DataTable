using System;
using System.Collections;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class WorldMapState : MapBaseState
{
	private int m_eventId;

	private Action m_enterEndAction;

	public WorldMapState()
	{
		m_state = WorldMapOrEnterBattleState.WorldMap;
	}

	public void SetEnterMapParam(int p1, Action p2)
	{
		m_eventId = p1;
		m_enterEndAction = p2;
	}

	public override void OnEnter()
	{
		m_corutineHelper.StartCorutine(OnEnterWorldMapCortine());
	}

	private IEnumerator OnEnterWorldMapCortine()
	{
		yield return LoadAfterUI();
		Debug.Log("[CommonUITask]WorldMapLoadState m_stateMachine.m_isStateLoading = false");
	}

	private IEnumerator LoadAfterUI()
	{
		yield return 1;
		WorldMapTask.Instance().EnterWorldAftLoading();
		if (m_eventId > 0)
		{
			WorldMapTask.Instance().EnterWayPointByScenarid(m_eventId);
		}
		if (m_enterEndAction != null)
		{
			m_enterEndAction();
		}
		m_enterEndAction = null;
		StopPreScene();
		GameDoPay.CheckOrderReward();
	}

	private void StopPreScene()
	{
		if (CampMapTask.Instance != null)
		{
			CampMapTask.PauseTask();
		}
		Singleton<BattleManager>.DestroyInstance();
		AudioPlayUtility.ClearMusicStack();
	}

	public override void OnExit()
	{
		base.OnExit();
	}
}
