using System.Collections;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.MLActivity;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MLSceneMapState : MapBaseState
{
	public MLSceneMapState()
	{
		m_state = WorldMapOrEnterBattleState.MLSceneMap;
	}

	public override void OnEnter()
	{
		UIUtility.StopUITask(typeof(HomeMainUITask).Name);
		WorldMapTask.PauseTask();
		Singleton<BattleManager>.DestroyInstance();
		m_corutineHelper.StartCorutine(OnEnterMLSceneCoroutine(m_param.GetStructParam<int>("activityID"), m_param.GetClassParam<UIIntent>("prevIntent")));
		Debug.Log("[CommonUITask]MLSceneMapState isStateLoading = true");
		base.OnEnter();
	}

	public override void OnExit()
	{
		TaskManager.Instance.StopTaskWithTaskName(typeof(MultiplexLinearActivityMapTask).Name);
		base.OnExit();
	}

	private IEnumerator OnEnterMLSceneCoroutine(int _1, UIIntent _1 = null)
	{
		if (!(UIManager.Instance.FindUITaskWithName(typeof(LoadingUITask).Name) is LoadingUITask { State: Task.TaskState.Running }))
		{
			LoadingUITask loadingTask2 = LoadingUITask.StartLoadingUITask(LoadingType.Normal);
			while (!loadingTask2.IsOpen)
			{
				yield return 0;
			}
		}
		yield return CommonUITask.Instance.OnReleaseAssetWhenEnterCamp();
		MultiplexLinearActivityMapTask sceneTask = MultiplexLinearActivityMapTask.StartTask(_1);
		if (sceneTask == null)
		{
			LoadingUITask.StopLoadingUITask();
			yield break;
		}
		while (!sceneTask.HasReady)
		{
			yield return 0;
		}
		CommonUITask.Instance.InitWhenEnterMap();
		GuideUITask guideUITask = GuideUITask.StartTask(null);
		yield return WaitUITask._0024atb(guideUITask, WaitUITaskNtfType.LoadComplete);
		MLActivityHudTask hudtask = sceneTask.StartHudUITask();
		while (!hudtask.IsLayerInStack())
		{
			yield return 0;
		}
		MultiplexLinearActivityUITask wldtask = sceneTask.StartUITask(_1);
		while (!wldtask.IsLayerInStack())
		{
			yield return 0;
		}
		sceneTask.Initial();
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
		LoadingUITask.StopLoadingUITask();
		sceneTask.Enter();
		yield return null;
		Debug.Log("[CommonUITask]MLSceneMapState isStateLoading = false");
	}
}
