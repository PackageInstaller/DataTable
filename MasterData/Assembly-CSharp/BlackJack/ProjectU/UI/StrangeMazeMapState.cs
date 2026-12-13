using System;
using System.Collections;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class StrangeMazeMapState : MapBaseState
{
	private bool m_stopLoading;

	private Action m_enterEndAction;

	public StrangeMazeMapState()
	{
		m_state = WorldMapOrEnterBattleState.NewStrangeMaze;
	}

	public void SetEnterMapParam(bool _1, Action _1)
	{
		m_stopLoading = _1;
		m_enterEndAction = _1;
	}

	public override void OnEnter()
	{
		int num = 7;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_StrangeMaze);
		if (activityInfo != null && activityInfo._0024QIe().ActivitionParam1 != 0)
		{
			num = activityInfo._0024QIe().ActivitionParam1;
		}
		if (WorldMapUtil.GetCurMapId() == num)
		{
			StopPreScene();
			m_corutineHelper.StartCorutine(OnLoadWorldMapCortine());
			return;
		}
		StopPreScene();
		Singleton<HappeningManager>.Instance.ChangeWorldMap(num, WorldMapPipeType.MapChange, delegate
		{
			StopPreScene();
			m_corutineHelper.StartCorutine(OnLoadWorldMapCortine());
		});
	}

	public override void OnExit()
	{
		base.OnExit();
		WorldMapStrangeMapTask.StopTask();
	}

	private IEnumerator OnLoadWorldMapCortine()
	{
		yield return LoadPreUI();
		yield return LoadMazeScene();
		base.OnEnter();
	}

	private void StopPreScene()
	{
		if (WorldMapTask.Instance() != null)
		{
			WorldMapTask.StopTask();
		}
		if (CampMapTask.Instance != null)
		{
			CampMapTask.StopTask();
		}
		if (ActivityCampMapTask.Instance != null)
		{
			ActivityCampMapTask.StopTask();
		}
		Singleton<BattleManager>.DestroyInstance();
		AudioPlayUtility.ClearMusicStack();
	}

	private IEnumerator LoadPreUI()
	{
		LoadingUITask loadingUITask = LoadingUITask.StartLoadingUITask(LoadingType.Normal);
		yield return WaitUITask._0024Etb(loadingUITask, WaitUITaskNtfType.LoadComplete);
		yield return new WaitSeconds(1.1f);
		GuideUITask guideUITask = GuideUITask.StartTask(null);
		yield return WaitUITask._0024Etb(guideUITask, WaitUITaskNtfType.LoadComplete);
	}

	private IEnumerator LoadMazeScene()
	{
		WorldMapStrangeMapTask sceMapTask;
		if (WorldMapStrangeMapTask.Instance() == null)
		{
			sceMapTask = WorldMapStrangeMapTask.StartTask();
			yield return WaitSceneTask._0024itb(sceMapTask, WaitUITaskNtfType.LoadComplete);
		}
		else
		{
			sceMapTask = WorldMapStrangeMapTask.StartTask();
		}
		yield return 1;
		WorldMapNewStrangeMazeUITask worldMapNewStrangeMazeUITask = sceMapTask.StartMazeMapUITask();
		yield return WaitUITask._0024Etb(worldMapNewStrangeMazeUITask, WaitUITaskNtfType.LoadComplete);
		sceMapTask.EnterWorldMapNextStep();
		yield return 1;
		if (m_stopLoading)
		{
			LoadingUITask.StopLoadingUITask();
		}
		sceMapTask.EnterWorldAftLoading();
		if (m_enterEndAction != null)
		{
			m_enterEndAction();
		}
		yield return 1;
	}
}
