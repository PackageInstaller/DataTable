using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CampMapState : MapBaseState
{
	public CampMapState()
	{
		m_state = WorldMapOrEnterBattleState.CampMap;
	}

	public override void OnEnter()
	{
		UIUtility.StopUITask(typeof(HomeMainUITask).Name);
		WorldMapTask.PauseTask();
		Singleton<BattleManager>.DestroyInstance();
		m_corutineHelper.StartCorutine(OnEnterCampCortine(m_param.GetClassParam<Func<bool>>("onenterend")));
		Debug.Log("[CommonUITask]EnterCamp isStateLoading = true");
		base.OnEnter();
	}

	private IEnumerator OnEnterCampCortine(Func<bool> _1)
	{
		int campId = CommonLogicUtil.GetCurCampId();
		if (CommonUITask.s_itestCampID > 0)
		{
			campId = CommonUITask.s_itestCampID;
		}
		if (!(UIManager.Instance.FindUITaskWithName(typeof(LoadingUITask).Name) is LoadingUITask { State: Task.TaskState.Running }))
		{
			LoadingUITask loadingTask2 = LoadingUITask.StartLoadingUITask(LoadingType.Normal);
			while (!loadingTask2.IsOpen)
			{
				yield return 0;
			}
		}
		yield return CommonUITask.Instance.OnReleaseAssetWhenEnterCamp();
		CampMapTask campTask = CampMapTask.StartTask(campId, _1);
		while (!campTask.HasReady)
		{
			yield return 0;
		}
		CampCharacterUITask hudtask = campTask.StartHudUITask();
		while (!hudtask.IsLayerInStack())
		{
			yield return 0;
		}
		CommonUITask.Instance.InitWhenEnterMap();
		GuideUITask guideUITask = GuideUITask.StartTask(null);
		yield return WaitUITask._0024atb(guideUITask, WaitUITaskNtfType.LoadComplete);
		WorldMapUITask wldtask = campTask.StartWorldUITask();
		while (!wldtask.IsLayerInStack())
		{
			yield return 0;
		}
		campTask.Initial();
		Debug.LogWarning("start waiting loading res");
		float timestarttowait = Time.realtimeSinceStartup;
		while (ResourceManager.Instance.WaitingUnloading())
		{
			if (Time.realtimeSinceStartup - timestarttowait > 5f)
			{
				Debug.LogError("WaitUnLoading expired");
				ResourceManager.Instance.LogUnLoadingState();
				break;
			}
			yield return 0;
		}
		while (!campTask.m_nextHappenStepComplete)
		{
			yield return null;
		}
		if (CommonUITask.Instance.InitShowSubTask != null)
		{
			UITaskBase initShowSubTask = CommonUITask.Instance.InitShowSubTask;
			if (initShowSubTask != null)
			{
				yield return WaitUITask._0024atb(initShowSubTask, WaitUITaskNtfType.LoadComplete);
			}
			CommonUITask.Instance.InitShowSubTask = null;
		}
		yield return 1;
		LoadingUITask.StopLoadingUITask();
		campTask.EnterWorldAftLoading();
		yield return null;
		Debug.Log("[CommonUITask]EnterCamp isStateLoading = false");
	}
}
