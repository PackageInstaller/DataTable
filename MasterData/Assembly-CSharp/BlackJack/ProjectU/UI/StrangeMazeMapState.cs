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

	public void SetEnterMapParam(bool p1, Action p2)
	{
		m_stopLoading = p1;
		m_enterEndAction = p2;
	}

	public override void OnEnter()
	{
		int num = 7;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_StrangeMaze);
		if (activityInfo != null && activityInfo._0024Fke().ActivitionParam1 != 0)
		{
			num = activityInfo._0024Fke().ActivitionParam1;
		}
		if (WorldMapUtil.GetCurMapId() == num)
		{
			StopPreScene();
			m_corutineHelper.StartCorutine(OnLoadWorldMapCortine());
			return;
		}
		StopPreScene();
		Singleton<HappeningManager>.Instance.ChangeWorldMap(num, WorldMapPipeType.MapChange, (WorldMapPipeType p1) =>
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
		LoadingUITask p = LoadingUITask.StartLoadingUITask(LoadingType.Normal);
		yield return WaitUITask._0024mTb(p, WaitUITaskNtfType.LoadComplete);
		yield return new WaitSeconds(1.1f);
		GuideUITask p2 = GuideUITask.StartTask(null);
		yield return WaitUITask._0024mTb(p2, WaitUITaskNtfType.LoadComplete);
	}

	private IEnumerator LoadMazeScene()
	{
		WorldMapStrangeMapTask sceMapTask;
		if (WorldMapStrangeMapTask.Instance() == null)
		{
			sceMapTask = WorldMapStrangeMapTask.StartTask();
			yield return WaitSceneTask._0024PTb(sceMapTask, WaitUITaskNtfType.LoadComplete);
		}
		else
		{
			sceMapTask = WorldMapStrangeMapTask.StartTask();
		}
		yield return 1;
		WorldMapNewStrangeMazeUITask p = sceMapTask.StartMazeMapUITask();
		yield return WaitUITask._0024mTb(p, WaitUITaskNtfType.LoadComplete);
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
