using System.Collections;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class WorldMapLoadState : MapBaseState
{
	private int m_eventId;

	private int m_worldMapId;

	private bool m_stopLoading;

	public static bool s_delayLoadWorldMap;

	public static bool s_enableReleaseMemory;

	public WorldMapLoadState()
	{
		m_state = WorldMapOrEnterBattleState.WorldMapLoad;
	}

	public override void OnEnter()
	{
		StopPreScene();
		m_corutineHelper.StartCorutine(OnLoadWorldMapCoroutine());
	}

	public void SetEnterMapParam(int _1, int _1, bool _1 = true)
	{
		m_eventId = _1;
		m_worldMapId = _1;
		m_stopLoading = _1;
	}

	public void SetStopLoading(bool _1)
	{
		m_stopLoading = _1;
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

	private IEnumerator OnLoadWorldMapCoroutine()
	{
		Debug.Log("[CommonUITask]WorldMapLoadState m_stateMachine.m_isStateLoading = true");
		yield return LoadPreUI();
		if (s_delayLoadWorldMap)
		{
			yield return new WaitForSecondsRealtime(8f);
		}
		yield return LoadWorldMapScene();
		Singleton<EventManager>.Instance._0024vNb(EventID.Common_WorldMap_OnloadComplete);
		base.OnEnter();
	}

	private IEnumerator LoadPreUI()
	{
		LoadingUITask loadingUITask = LoadingUITask.StartLoadingUITask(LoadingType.Normal);
		yield return WaitUITask._0024Etb(loadingUITask, WaitUITaskNtfType.LoadComplete);
		if (!s_enableReleaseMemory)
		{
			yield return new WaitSeconds(1.1f);
		}
		else
		{
			IEnumerator ite = ResourceManager.Instance.ReleaseMemoryCoroutineTimeout(3f);
			ite.MoveNext();
			yield return new WaitSeconds(1.1f);
			yield return ite;
		}
		GuideUITask guideUITask = GuideUITask.StartTask(null);
		yield return WaitUITask._0024Etb(guideUITask, WaitUITaskNtfType.LoadComplete);
	}

	private IEnumerator LoadWorldMapScene()
	{
		WorldMapTask sceMapTask;
		if (WorldMapTask.Instance() == null)
		{
			sceMapTask = WorldMapTask.StartTask();
			yield return WaitSceneTask._0024itb(sceMapTask, WaitUITaskNtfType.LoadComplete);
		}
		else
		{
			sceMapTask = WorldMapTask.StartTask();
		}
		WorldMapUITask worldMapUITask = sceMapTask.StartWorldMapUITask();
		yield return WaitUITask._0024Etb(worldMapUITask, WaitUITaskNtfType.LoadComplete);
		CommonUITask.Instance.InitWhenEnterMap();
		sceMapTask.EnterWorldMapNextStep();
		if (CommonUITask.Instance.InitShowSubTask != null)
		{
			UITaskBase initShowSubTask = CommonUITask.Instance.InitShowSubTask;
			if (initShowSubTask != null)
			{
				yield return WaitUITask._0024Etb(initShowSubTask, WaitUITaskNtfType.LoadComplete);
			}
			CommonUITask.Instance.InitShowSubTask = null;
		}
		yield return 1;
		if (m_stopLoading)
		{
			LoadingUITask.StopLoadingUITask(OnLoadFinished);
		}
		else
		{
			OnLoadFinished();
		}
	}

	private void OnLoadFinished()
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.WorldMap_OnLoadStateEnd);
	}

	public override void OnExit()
	{
		m_eventId = 0;
		m_worldMapId = 0;
		m_stopLoading = true;
		base.OnExit();
	}
}
