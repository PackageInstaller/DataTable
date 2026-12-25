using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using Cinemachine;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.MLActivity;

public class MultiplexLinearActivityMapTask(string p1) : MapSceneTaskBase(p1)
{
	private static bool testb;

	public Dictionary<ActivitySceneActionType, ConfigDataActivitySceneAction> mMapActionState = new Dictionary<ActivitySceneActionType, ConfigDataActivitySceneAction>();

	public bool mFinishAllNode;

	private LayerDesc[] m_layerDes = new LayerDesc[0];

	public List<string> dynamicResPrefab = new List<string>(16);

	public string msScenePrefab;

	public MLSceneCamera mCameraCtrl;

	public GameObject mCameraCtrlObj;

	private BattleSceneOverlay m_sceneOverlay;

	public MLCharacterSlotSetting[] mSlotSettings;

	public MLMovePathSetting mMoveSetting;

	public MLSceneObjSetting mScnObjSetting;

	public CampTimeLinePlayer mTimelinePlayer = new CampTimeLinePlayer();

	public MLSceneActionPlayer mSceneActionPlayer = new MLSceneActionPlayer();

	public MultiplexLinearActivityUITask mUITask;

	public ConfigDataUnrealSeaSetting mSetting;

	public List<ConfigDataUnrealSeaInfo> mCfgs = new List<ConfigDataUnrealSeaInfo>();

	public bool mbRetCampOrWorld;

	public MLActivityHudTask m_mapHudTask;

	public bool HasReady => IsAllLoaded;

	private bool IsUpdatePipeLineEnd
	{
		get
		{
			if (m_runingPipeLineCtxList.Count == 0)
			{
				return m_pipeLineWait2Start.Count == 0;
			}
			return false;
		}
	}

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDes;

	public static MultiplexLinearActivityMapTask StartTask(int p1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = null;
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
		{
			if (item.Value.ActivityID == p1)
			{
				configDataUnrealSeaSetting = item.Value;
				break;
			}
		}
		if (configDataUnrealSeaSetting == null)
		{
			return null;
		}
		MultiplexLinearActivityMapTask multiplexLinearActivityMapTask = new MultiplexLinearActivityMapTask("MultiplexLinearActivityMapTask");
		multiplexLinearActivityMapTask.SetScene("Snow01Series/Maps/MishiY_Snow_ABS/MishiY_Snow.unity");
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.Pause();
			multiplexLinearActivityMapTask.mbRetCampOrWorld = true;
		}
		else
		{
			WorldMapTask.PauseTask();
			multiplexLinearActivityMapTask.mbRetCampOrWorld = false;
		}
		multiplexLinearActivityMapTask.Start(configDataUnrealSeaSetting);
		return multiplexLinearActivityMapTask;
	}

	public MultiplexLinearActivityUITask StartUITask(UIIntent p1)
	{
		mUITask = MultiplexLinearActivityUITask.StartTask(p1);
		mUITask.MapTask = this;
		return mUITask;
	}

	public void ReturnToPrevMapTask(Action p1)
	{
		if (mbRetCampOrWorld)
		{
			CommonUITask.Instance.EnterCamp(() =>
			{
				if (p1 != null)
				{
					p1();
				}
				return true;
			});
		}
		else
		{
			CommonUITask.Instance.EnterWorldMap(0, 0, p3: true, p1);
		}
	}

	public void Close(Action p1)
	{
		Stop();
		ReturnToPrevMapTask(p1);
	}

	public void Initial()
	{
		if (mSlotSettings != null)
		{
			for (int i = 0; i < mSlotSettings.Length; i++)
			{
				mSlotSettings[i].mTask = this;
			}
		}
		mSceneActionPlayer.mTask = this;
		CreateHud();
	}

	public void Enter()
	{
		ShowScene(p1: true);
		CreateCharacters();
		mMoveSetting.Initial(this);
		ShowHud();
		FocusToMoveCharacter();
		mUITask.m_ctrl.Initial();
		if (!string.IsNullOrEmpty(mSetting.BGM))
		{
			AudioPlayUtility.PlayBackGroundMusic(mSetting.BGM);
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(mSetting.Video);
		if (IsFirstEnter(p1: true) && (!string.IsNullOrEmpty(mSetting.StartTimeline) || configDataCutInVideo != null))
		{
			if (configDataCutInVideo != null)
			{
				CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
				{
					PlayTimeLine(mSetting.StartTimeline, OnEnterEnd);
				});
			}
			else
			{
				PlayTimeLine(mSetting.StartTimeline, OnEnterEnd);
			}
		}
		else
		{
			OnEnterEnd();
		}
		RefreshRedMark();
	}

	public void RefreshRedMark()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int dayOfYear = UnnaturalTimeCalculator._0024bNb(projectUPlayerContext.GetCurrServerTime()).DayOfYear;
		if (!projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear))
		{
			projectUPlayerContext.GamePlayer._0024yaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward);
			projectUPlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear);
		}
	}

	public void PlayVideo()
	{
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(mSetting.Video);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, null);
			return;
		}
		configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(mSetting.VideoEnd);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, null);
		}
	}

	public bool CanPlayVideo()
	{
		if (ConfigDataLoader.Instance.GetConfigDataCutInVideo(mSetting.Video) != null)
		{
			return true;
		}
		if (mFinishAllNode && ConfigDataLoader.Instance.GetConfigDataCutInVideo(mSetting.VideoEnd) != null)
		{
			return true;
		}
		return false;
	}

	protected override void PostUpdateView(MapSceneUpdatePipeLineCtxBase p1)
	{
		base.PostUpdateView(p1);
		if (m_mainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			BlackJack.BJFramework.Runtime.Scene.SceneManager.Instance.PushLayer(m_mainLayer);
		}
	}

	public bool CanInteractionWithScene(bool p1 = false)
	{
		if (!IsUpdatePipeLineEnd)
		{
			if (p1)
			{
				Debug.Log("CanInteractionWithScene:IsUpdatePipeLineEnd");
			}
			return false;
		}
		return true;
	}

	public void ShowScene(bool p1)
	{
		UnitySceneLayer unitySceneLayer = m_layerArray[0] as UnitySceneLayer;
		if (unitySceneLayer != null)
		{
			foreach (GameObject unitySceneRootObj in unitySceneLayer.UnitySceneRootObjs)
			{
				unitySceneRootObj.SetActiveSafely(p1);
			}
		}
		if (p1)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(unitySceneLayer.Scene);
		}
	}

	protected override void StartLoadStaticRes(MapSceneUpdatePipeLineCtxBase p1)
	{
		m_layerDes = new LayerDesc[1];
		m_layerDes[0].m_isUILayer = false;
		m_layerDes[0].m_layerName = Path.GetFileName(msScenePrefab);
		m_layerDes[0].m_layerResPath = msScenePrefab;
		base.StartLoadStaticRes(p1);
	}

	protected override bool OnStart(object p1, Action<bool> p2)
	{
		mSetting = (ConfigDataUnrealSeaSetting)p1;
		mCfgs.Clear();
		foreach (KeyValuePair<int, ConfigDataUnrealSeaInfo> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaInfo())
		{
			if (item.Value.ID >= mSetting.StartID && item.Value.ID <= mSetting.EndID)
			{
				mCfgs.Add(item.Value);
			}
		}
		UnRegisterEvent();
		RegisterEvent();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(object p1 = null, Action<bool> p2 = null)
	{
		StartUpdatePipeLine();
		return base.OnResume(p1, p2);
	}

	protected override void OnUpdate()
	{
		if (mCameraCtrl != null)
		{
			mCameraCtrl.Tick(Time.deltaTime);
		}
		mTimelinePlayer.Update(null);
		mSceneActionPlayer.Update(Time.deltaTime);
		base.OnUpdate();
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		if (mCameraCtrl != null)
		{
			mCameraCtrl.UnInitialize();
		}
		Clear();
		if (mUITask != null)
		{
			mUITask.Stop();
		}
		if (m_mapHudTask != null)
		{
			m_mapHudTask.Stop();
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		mUITask.Pause();
		base.OnPause();
	}

	private void ClearActors()
	{
		if (mSlotSettings != null)
		{
			for (int i = 0; i < mSlotSettings.Length; i++)
			{
				mSlotSettings[i].Clear();
			}
		}
	}

	protected override bool IsNeedCollectAllDynamicResForLoad(MapSceneUpdatePipeLineCtxBase p1)
	{
		return mSlotSettings != null;
	}

	protected override List<string> CollectAllDynamicResForLoad(MapSceneUpdatePipeLineCtxBase p1)
	{
		dynamicResPrefab.Clear();
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
		}
		if (IsFirstEnter() && !string.IsNullOrEmpty(mSetting.StartTimeline))
		{
			dynamicResPrefab.Add(mSetting.StartTimeline);
		}
		return dynamicResPrefab;
	}

	protected override void StartLoadDynamicRes(List<string> p1, MapSceneUpdatePipeLineCtxBase p2)
	{
		base.StartLoadDynamicRes(p1, p2);
	}

	protected override void OnLoadStaticResCompleted(MapSceneUpdatePipeLineCtxBase p1)
	{
		mSlotSettings = null;
		UnitySceneLayer unitySceneLayer = m_layerArray[0] as UnitySceneLayer;
		Camera camera = null;
		NewCharacterPass newCharacterPass = null;
		if (unitySceneLayer != null)
		{
			foreach (GameObject unitySceneRootObj in unitySceneLayer.UnitySceneRootObjs)
			{
				if (unitySceneRootObj.name.Equals("MapCinemachineCamera"))
				{
					mCameraCtrlObj = unitySceneRootObj;
				}
				else if (unitySceneRootObj.name == "Logic")
				{
					mSlotSettings = unitySceneRootObj.GetComponentsInChildren<MLCharacterSlotSetting>();
					mMoveSetting = unitySceneRootObj.GetComponentInChildren<MLMovePathSetting>();
				}
				else if (unitySceneRootObj.name == "MainCamera")
				{
					camera = unitySceneRootObj.GetComponent<Camera>();
					m_sceneOverlay = unitySceneRootObj.GetComponent<BattleSceneOverlay>();
					SceneUtility.IgnoreCameraCullMask(camera);
				}
				else if (unitySceneRootObj.name == "SceneObjRoot")
				{
					mScnObjSetting = unitySceneRootObj.GetComponentInChildren<MLSceneObjSetting>();
				}
			}
		}
		if (mCameraCtrlObj != null)
		{
			mCameraCtrl = new MLSceneCamera(mCameraCtrlObj);
			mCameraCtrl.Init(this);
			mCameraCtrl.RegisterEvent();
		}
		if (newCharacterPass == null && camera != null)
		{
			m_newCharacterManager = new NewCharacterManager();
			m_newCharacterManager.Init(null, camera);
		}
		base.OnLoadStaticResCompleted(p1);
	}

	protected override void UpdateView(MapSceneUpdatePipeLineCtxBase p1)
	{
		base.UpdateView(p1);
	}

	public void ShowHud()
	{
		if (m_mapHudTask == null)
		{
			return;
		}
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].Hud != null)
			{
				mSlotSettings[i].Hud.StartShow();
			}
		}
	}

	public void FocusToMoveCharacter(bool p1 = true)
	{
		mCameraCtrl.SetCameraPosition(mMoveSetting.MoveTrans.position, 0f, p3: true, null, -1f);
	}

	public void FollowMoveCharacter(bool p1)
	{
		if (p1)
		{
			mCameraCtrl.SetFollowActorMode(mMoveSetting.MoveTrans, CameraFollowMode.Follow);
		}
		else
		{
			mCameraCtrl.SetFollowActorMode(null);
		}
	}

	public void FocusToNode(int p1)
	{
		if (p1 >= 0 && p1 < mMoveSetting.Nodes.Length)
		{
			MLCharacterSlotSetting mLCharSlotSetting = mMoveSetting.Nodes[p1].MLCharSlotSetting;
			if (mLCharSlotSetting != null && mLCharSlotSetting.Character != null && mLCharSlotSetting.Character.ChrObj != null)
			{
				mCameraCtrl.SetCameraPosition(mMoveSetting.Nodes[p1].MLCharSlotSetting.Character.ChrObj.transform.position, 0f, p3: false, null, -1f);
			}
		}
	}

	public MLCharacter GetNodeCharacter(int p1)
	{
		if (p1 >= 0 && p1 < mMoveSetting.Nodes.Length)
		{
			MLCharacterSlotSetting mLCharSlotSetting = mMoveSetting.Nodes[p1].MLCharSlotSetting;
			if (mLCharSlotSetting != null && mLCharSlotSetting.Character != null && mLCharSlotSetting.Character.ChrObj != null)
			{
				return mLCharSlotSetting.Character;
			}
		}
		return null;
	}

	public void ActivateSceneNodeByIdx(int p1, bool p2)
	{
		if (!(mScnObjSetting == null) && mScnObjSetting.SceneObjs != null && mScnObjSetting.SceneObjs.Count != 0 && p1 >= 0 && p1 < mScnObjSetting.SceneObjs.Count && !(mScnObjSetting.SceneObjs.get_Item(p1) == null))
		{
			mScnObjSetting.SceneObjs.get_Item(p1).SetActiveSafely(p2);
		}
	}

	public void ActivateSceneNodeByName(string p1, bool p2)
	{
		if (mScnObjSetting == null || mScnObjSetting.SceneObjs == null || mScnObjSetting.SceneObjs.Count == 0)
		{
			return;
		}
		for (int i = 0; i < mScnObjSetting.SceneObjs.Count; i++)
		{
			if (mScnObjSetting.SceneObjs.get_Item(i) != null && mScnObjSetting.SceneObjs.get_Item(i).name == p1)
			{
				mScnObjSetting.SceneObjs.get_Item(i).SetActiveSafely(p2);
			}
		}
	}

	public void CreateHud()
	{
		if (m_mapHudTask == null)
		{
			return;
		}
		m_mapHudTask.Clear();
		if (mSlotSettings != null)
		{
			for (int i = 0; i < mSlotSettings.Length; i++)
			{
				m_mapHudTask.CreateNodeHud(mSlotSettings[i]);
			}
		}
	}

	public void Refresh()
	{
		if (m_mapHudTask != null)
		{
			for (int i = 0; i < mSlotSettings.Length; i++)
			{
				m_mapHudTask.Refresh();
			}
		}
	}

	protected void Clear()
	{
		if (m_mapHudTask != null)
		{
			m_mapHudTask.Clear();
		}
		ClearActors();
		mMoveSetting.UnInitialize();
	}

	protected void CreateCharacters()
	{
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			MLCharacterSlotSetting mLCharacterSlotSetting = mSlotSettings[i];
			mLCharacterSlotSetting.CreateChr();
			m_newCharacterManager.AddActor(mLCharacterSlotSetting.CharacterShowID, mLCharacterSlotSetting.Character.ChrObj);
		}
	}

	protected IEnumerator StartViewCoroutine(bool p1 = true)
	{
		_ = p1;
		yield return 0;
	}

	public bool IsFirstEnter(bool p1 = false)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (mSetting != null && !projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_UnrealSea, mSetting.ActivityID))
		{
			if (p1)
			{
				projectUPlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_UnrealSea, mSetting.ActivityID);
			}
			return true;
		}
		return false;
	}

	public static bool IsFirstUnLockNode(int p1, bool p2 = false)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (!projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_UnrealSeaDialog, p1))
		{
			if (p2)
			{
				projectUPlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_UnrealSeaDialog, p1);
			}
			return true;
		}
		return false;
	}

	public bool PlayTimeLine(string p1, Action p2)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return true;
		}
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(p1);
		if (gameObject != null)
		{
			GameObject p3 = GameObjectInstanteUtil.Instantiate(gameObject);
			mUITask.m_ctrl.Hide();
			mTimelinePlayer.PlayTimeLine(p3, p2: true, mCameraCtrl.MainCamera.GetComponent<CinemachineBrain>(), () =>
			{
				mUITask.m_ctrl.Show();
				if (p2 != null)
				{
					p2();
				}
			}, null);
			return true;
		}
		return false;
	}

	public void CollapseActionState(int p1)
	{
		mMapActionState.Clear();
		for (int num = p1; num >= 0; num--)
		{
			RepeatedField<int> unLockAfterAction = mMoveSetting.Nodes[num].Cfg.UnLockAfterAction;
			for (int num2 = unLockAfterAction.Count - 1; num2 >= 0; num2--)
			{
				ConfigDataActivitySceneAction configDataActivitySceneAction = ConfigDataLoader.Instance.GetConfigDataActivitySceneAction(unLockAfterAction.get_Item(num2));
				if (configDataActivitySceneAction != null)
				{
					if (configDataActivitySceneAction.ActionType == ActivitySceneActionType.ActivitySceneActionType_Music)
					{
						if (!mMapActionState.ContainsKey(configDataActivitySceneAction.ActionType))
						{
							mMapActionState.Add(configDataActivitySceneAction.ActionType, configDataActivitySceneAction);
						}
					}
					else
					{
						mMoveSetting.Nodes[num].CollapseActionState(configDataActivitySceneAction);
					}
				}
			}
		}
		foreach (KeyValuePair<ActivitySceneActionType, ConfigDataActivitySceneAction> item in mMapActionState)
		{
			if (item.Value.ActionType == ActivitySceneActionType.ActivitySceneActionType_Music && !string.IsNullOrEmpty(item.Value.Param2.get_Item(0)))
			{
				AudioPlayUtility.PlayBackGroundMusic(item.Value.Param2.get_Item(0));
			}
		}
	}

	public void OnEnterEnd()
	{
		if (IsFirstUnLockNode(mMoveSetting.Nodes[mMoveSetting.CurNodeIdx].Cfg.ID, p2: true))
		{
			CollapseActionState(mMoveSetting.CurNodeIdx - 1);
			if (mMoveSetting.CurNodeIdx == mMoveSetting.Nodes.Length - 1)
			{
				mSceneActionPlayer.PlayActionList(mMoveSetting.Nodes[mMoveSetting.CurNodeIdx].Cfg.UnLockAfterAction, () =>
				{
					ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(mSetting.VideoEnd);
					if (configDataCutInVideo != null)
					{
						CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, null);
					}
				});
			}
			else
			{
				mSceneActionPlayer.PlayActionList(mMoveSetting.Nodes[mMoveSetting.CurNodeIdx].Cfg.UnLockAfterAction, null);
			}
		}
		else
		{
			CollapseActionState(mMoveSetting.CurNodeIdx);
		}
	}

	public void OnCurNodeFinish(ConfigDataUnrealSeaInfo p1)
	{
		int num = -1;
		for (int i = 0; i < mMoveSetting.Nodes.Length && mMoveSetting.Nodes[i].Cfg != null && mMoveSetting.Nodes[i].IsComplete(); i++)
		{
			num++;
		}
		if (num >= 0)
		{
			mCameraCtrl.SetMaxRightMargin(mMoveSetting.Nodes[num].transform.position.x);
		}
		mFinishAllNode = num == mMoveSetting.Nodes.Length - 1;
		if (!IsFirstUnLockNode(p1.ID, p2: true))
		{
			return;
		}
		if (mFinishAllNode)
		{
			ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(mSetting.VideoEnd);
			if (configDataCutInVideo != null)
			{
				CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
				{
					mSceneActionPlayer.PlayActionList(p1.UnLockAfterAction, null);
				});
			}
			else
			{
				mSceneActionPlayer.PlayActionList(p1.UnLockAfterAction, null);
			}
		}
		else
		{
			mSceneActionPlayer.PlayActionList(p1.UnLockAfterAction, null);
		}
	}

	public void SetScene(string p1)
	{
		msScenePrefab = "Assets/GameProject/RuntimeAssets/Scenes/" + p1;
	}

	public void StartCoroutine(IEnumerator p1)
	{
		m_corutineHelper.StartCorutine(p1);
	}

	protected override void ClearAllContextAndRes()
	{
		Clear();
		mSlotSettings = null;
		base.ClearAllContextAndRes();
	}

	public void OnClick(Transform p1)
	{
		for (int i = 0; i < mSlotSettings.Length; i++)
		{
			if (mSlotSettings[i].GetClickChr(p1) != null)
			{
				if (mSlotSettings[i].Node != null)
				{
					InteractionWithNode(mSlotSettings[i].Node);
				}
				return;
			}
		}
		if (p1 == mMoveSetting.MoveTrans || p1.IsChildOf(mMoveSetting.MoveTrans))
		{
			mMoveSetting.mMoveCharacter.OnInteraction();
		}
	}

	public void InteractionWithNode(MLMovePathNode p1)
	{
		if (mSceneActionPlayer.IsActionFinish())
		{
			mMoveSetting.OnClickNode(p1);
		}
	}

	private void RegisterEvent()
	{
	}

	private void UnRegisterEvent()
	{
	}

	public MLActivityHudTask StartHudUITask()
	{
		m_mapHudTask = MLActivityHudTask.Start();
		return m_mapHudTask;
	}
}
