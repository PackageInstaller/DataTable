using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ActivityCampMapState : MapBaseState
{
	public ActivityCampMapState()
	{
		m_state = WorldMapOrEnterBattleState.ActivityCampMap;
	}

	public override void OnEnter()
	{
		UIUtility.StopUITask(typeof(HomeMainUITask).Name);
		m_corutineHelper.StartCorutine(OnEnterActivityCampCoroutine(m_param.GetStructParam<int>("activityID"), m_param.GetClassParam<Func<bool>>("onenterend")));
		Debug.Log("[CommonUITask]ActivityCampMapState isStateLoading = true");
		base.OnEnter();
	}

	public override void OnExit()
	{
		ActivityCampMapTask.StopTask();
		base.OnExit();
	}

	private IEnumerator OnEnterActivityCampCoroutine(int _1, Func<bool> _1)
	{
		ConfigDataUnrealSeaSetting cfgSetting = null;
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
		{
			if (item.Value.ActivityID == _1)
			{
				cfgSetting = item.Value;
				break;
			}
		}
		if (cfgSetting != null)
		{
			ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(cfgSetting.Video);
			if (ActivityCampMapTask.IsFirstEnter(_1, _1: true) && configDataCutInVideo != null)
			{
				bool videoend = false;
				CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
				{
					videoend = true;
				});
				while (!videoend)
				{
					yield return 0;
				}
			}
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(cfgSetting.StartID);
			if (configDataUnrealSeaInfo != null)
			{
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
				if (configDataUnrealSeaBattleSectionInfo != null)
				{
					ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
					if (configDataUnrealSeaLevelInfo != null && !m_playerContext.GamePlayer._0024ozD(configDataUnrealSeaLevelInfo.ID))
					{
						new UnRealSeaBattleReqNetTask(cfgSetting.ActivityID, configDataUnrealSeaLevelInfo).Start();
						yield break;
					}
				}
			}
		}
		XianJianMapTask.StopTask();
		WorldMapTask.StopTask();
		CaveRaidSceneTask.StopTask();
		XuanYuanSwordMainSceneTask.StopTask();
		WorldMapStrangeMapTask.StopTask();
		Singleton<BattleManager>.DestroyInstance();
		int campId = 0;
		if (_1 == 0)
		{
			campId = m_playerContext.GamePlayer._0024VlD(CampType.CampType_Activity);
		}
		else
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1);
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_QianNv)
			{
				campId = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
			}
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
		ActivityCampMapTask campTask = ActivityCampMapTask.StartTask(_1, campId, _1);
		while (!campTask.HasReady)
		{
			yield return 0;
		}
		ActivityCampCharacterUITask hudtask = campTask.StartHudUITask();
		while (!hudtask.IsLayerInStack())
		{
			yield return 0;
		}
		CommonUITask.Instance.InitWhenEnterMap();
		GuideUITask guideUITask = GuideUITask.StartTask(null);
		yield return WaitUITask._0024Etb(guideUITask, WaitUITaskNtfType.LoadComplete);
		UIIntent classParam = m_param.GetClassParam<UIIntent>("prevIntent");
		ActivityCampUITask camptask = campTask.StartCampUITask(classParam);
		while (!camptask.IsLayerInStack())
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
		LoadingUITask.StopLoadingUITask();
		campTask.EnterWorldAftLoading();
		yield return null;
		Debug.Log("[CommonUITask]ActivityCampMapState isStateLoading = false");
	}
}
