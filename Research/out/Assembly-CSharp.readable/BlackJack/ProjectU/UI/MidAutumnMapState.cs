using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MidAutumnMapState : MapBaseState
{
	private int m_activityID;

	private int m_activitySceneEntryID;

	private Action m_enterEndAction;

	public MidAutumnMapState()
	{
		m_state = WorldMapOrEnterBattleState.MidAutumnMap;
	}

	public void SetParam(int p1, int p2 = 1, Action p3 = null)
	{
		m_activityID = p1;
		m_activitySceneEntryID = p2;
		m_enterEndAction = p3;
	}

	public override void OnEnter()
	{
		base.OnEnter();
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.ShowFade(p1: true);
		}
		m_corutineHelper.StartCorutine(CoroutineEntry());
	}

	public override void OnExit()
	{
		UIManager.Instance.StopUITask(typeof(MidAutumnActivityEntryUITask).Name);
		base.OnExit();
	}

	private void StopPreScene()
	{
		WorldMapTask.StopTask();
		CampMapTask.StopTask();
		XianJianMapTask.StopTask();
		ActivityCampMapTask.StopTask();
		CaveRaidSceneTask.StopTask();
		XuanYuanSwordMainSceneTask.StopTask();
		WorldMapStrangeMapTask.StopTask();
		Singleton<BattleManager>.DestroyInstance();
		AudioPlayUtility.ClearMusicStack();
	}

	private IEnumerator CoroutineEntry()
	{
		StopPreScene();
		yield return FirstEnterPlayVideo();
		yield return LoadPreUI();
		yield return ReleaseAsset();
		yield return LoadMidAutumnScene();
		CoroutineEnd();
	}

	private IEnumerator FirstEnterPlayVideo()
	{
		ConfigDataUnrealSeaSetting settingConfig = MidAutumnActivityUtils.GetSettingConfig(m_activityID);
		if (settingConfig == null)
		{
			yield break;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(settingConfig.Video);
		if (configDataCutInVideo != null && IsFirstEnter() && CommonUITask.Instance != null && !(CommonUITask.Instance.m_videoCtrl == null))
		{
			bool isVideoEnd = false;
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				isVideoEnd = true;
			});
			while (!isVideoEnd)
			{
				yield return null;
			}
		}
	}

	private IEnumerator LoadPreUI()
	{
		LoadingUITask p = LoadingUITask.StartLoadingUITask(LoadingType.Normal);
		yield return WaitUITask._0024mTb(p, WaitUITaskNtfType.LoadComplete);
		GuideUITask p2 = GuideUITask.StartTask(null);
		yield return WaitUITask._0024mTb(p2, WaitUITaskNtfType.LoadComplete);
	}

	private IEnumerator ReleaseAsset()
	{
		yield return ResourceManager.Instance.UnloadUnusedAssetDirectWithoutBundle();
		float timestarttowait = Time.realtimeSinceStartup;
		while (ResourceManager.Instance.WaitingUnloading())
		{
			if (Time.realtimeSinceStartup - timestarttowait > 5f)
			{
				ResourceManager.Instance.LogUnLoadingState();
				break;
			}
			yield return null;
		}
	}

	private IEnumerator LoadMidAutumnScene()
	{
		MidAutumnActivityEntryUITask sceneTask = MidAutumnActivityEntryUITask.StartUITask(m_activitySceneEntryID, null);
		yield return WaitUITask._0024mTb(sceneTask, WaitUITaskNtfType.LoadComplete);
		Singleton<HappeningManager>.Instance.NextHappeningStep();
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.HideItemDescView();
			CommonUITask.Instance.ShowFade(p1: false);
			if (CommonUITask.Instance.InitShowSubTask != null)
			{
				UITaskBase initShowSubTask = CommonUITask.Instance.InitShowSubTask;
				CommonUITask.Instance.InitShowSubTask = null;
				yield return WaitUITask._0024mTb(initShowSubTask, WaitUITaskNtfType.LoadComplete);
			}
			yield return null;
		}
		LoadingUITask.StopLoadingUITask();
		sceneTask.EventOnLoadingEnd();
	}

	private bool IsFirstEnter()
	{
		if (m_activityID <= 0)
		{
			return false;
		}
		ProjectUPlayerContext playerContext = GameStaticVar.playerContext;
		if (!playerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_UnrealSea, m_activityID))
		{
			playerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_UnrealSea, m_activityID);
			return true;
		}
		return false;
	}

	private void CoroutineEnd()
	{
		if (m_enterEndAction != null)
		{
			Action enterEndAction = m_enterEndAction;
			m_enterEndAction = null;
			enterEndAction();
		}
	}
}
