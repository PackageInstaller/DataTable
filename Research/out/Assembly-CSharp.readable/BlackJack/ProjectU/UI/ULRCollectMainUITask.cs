using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using Cinemachine;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ULRCollectMainUITask(string p1) : UITask(typeof(ULRCollectMainUITask).Name)
{
	private bool m_isDraging;

	private Vector2 m_sceenPos;

	private bool m_isPlayTimeLine;

	private List<Touch> m_touchStatus = new List<Touch>();

	private float m_originDis;

	public ULRBoxInfo m_boxInfo;

	private ConfigDataULRBoxOtherInfo m_confBoxOther;

	private ULRCollectMainUIController m_mainCtrl;

	private ULRCollectMainSceneController m_sceneCtrl;

	private UnitySceneLayer m_unitySceneLayer;

	public ULRCollectActorBase m_virCamActor;

	private CampTimeLinePlayer m_timeLinePlayer = new CampTimeLinePlayer();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "ULRCollectMainUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CollectionPrefab_ABS/CollectionMainUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_isUILayer = false,
			m_layerName = "ULRCollectMainScene",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/DianCang01Series/Maps/DianCang01_Desktop_ABS/DianCang01_Desktop.unity"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ULRCollectMainUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ULRCollectMainUIController"),
			m_ctrlName = "ULRCollectMainUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ULRCollectMainUITask StartUITask(ULRBoxInfo p1, UIIntent p2, Action p3 = null, Action<bool> p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(ULRCollectMainUITask).Name);
		uIIntentReturnable.SetParam("ULRBoxInfo", p1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3, p4) as ULRCollectMainUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.ActivityEntryBase);
		}
		WorldMapUtil.HideScene();
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_confirmButton", null);
		}
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.ActivityEntryBase);
		}
		base.OnStop();
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.Tick();
		}
		m_timeLinePlayer.Update(null);
		UpdateTouch();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ULRCollectMainUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_resetButton", OnResetCb);
			m_mainCtrl.SetBelongTask(this);
		}
		if (m_layerArray.Length > 1)
		{
			m_unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
			m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<ULRCollectMainSceneController>(m_unitySceneLayer.gameObject);
			m_sceneCtrl.Init(m_unitySceneLayer, m_boxInfo);
			ShowScene(p1: true, m_unitySceneLayer);
			m_sceneCtrl.mCameraCtrl.m_MainCamera = m_sceneCtrl.CampCamera;
		}
		Singleton<EventManager>.Instance._0024xob<ULRBoxPosIndex, int>(EventID.ULR_Type_Click, OnCollectionTypeCb);
		m_sceneCtrl.mCameraCtrl.EventOnTouchBegan += EventOnFingerDragBegin;
		m_sceneCtrl.mCameraCtrl.EventOnTouchMoved += EventOnFingerDrag;
		m_sceneCtrl.mCameraCtrl.EventOnTouchEnded += EventOnFingerDragEnd;
		m_mainCtrl.UpdateTitlePos(0f);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		m_sceneCtrl.mCameraCtrl.EventOnTouchBegan -= EventOnFingerDragBegin;
		m_sceneCtrl.mCameraCtrl.EventOnTouchMoved -= EventOnFingerDrag;
		m_sceneCtrl.mCameraCtrl.EventOnTouchEnded -= EventOnFingerDragEnd;
		Singleton<EventManager>.Instance._0024Zob<ULRBoxPosIndex, int>(EventID.ULR_Type_Click, OnCollectionTypeCb);
	}

	protected void EventOnFingerDragBegin(Vector2 p1)
	{
		if (!(m_virCamActor == null))
		{
			m_sceenPos = p1;
		}
	}

	protected void EventOnFingerDrag(Vector2 p1)
	{
		if (!(m_virCamActor == null))
		{
			if (m_virCamActor.PosIndex == ULRBoxPosIndex.ULRBoxPosIndex_HeroCard)
			{
				_ = m_virCamActor as ULRCollectCharActor != null;
			}
			m_virCamActor.UpdateRotation(p1 - m_sceenPos);
		}
	}

	protected void EventOnFingerDragEnd(Vector2 p1)
	{
		m_isDraging = false;
		m_sceenPos = Vector2.zero;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			PlayFirstShowTimeLine();
		}
		ULRCollectUtils.UpdateRedPoint();
		m_mainCtrl.UpdatePanel();
		LocalUserConfig.Instance.Data.m_ulrDefaultId = m_boxInfo.BoxId;
		LocalUserConfig.Instance.Save();
	}

	private void PlayFirstShowTimeLine()
	{
		if (LocalUserConfig.Instance.Data.m_ulrDefaultId != m_boxInfo.BoxId && !string.IsNullOrEmpty(m_boxInfo._0024aNb().StartTimeLineAsset))
		{
			m_sceneCtrl.SetAllActorVis(p1: false);
			m_mainCtrl.SetActiveSafely(p2: false);
			ULRCollectActorBase actor = m_sceneCtrl.GetActor(ULRBoxPosIndex.ULRBoxPosIndex_EntryBox);
			if (actor != null)
			{
				actor.SetActiveSafely(p2: true);
				actor.PlayOpenAni();
			}
			PlayTimeLine(m_boxInfo._0024aNb().StartTimeLineAsset, () =>
			{
			});
			Singleton<TimerManager>.Instance.Start(1.5f, () =>
			{
				m_mainCtrl.SetActiveSafely(p2: true);
				m_sceneCtrl.SetAllActorVis(p1: true);
			});
		}
	}

	public bool PlayTimeLine(string p1, Action p2, GameObject p3 = null)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return true;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(p1);
		if (asset != null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
			if (gameObject != null && p3 != null)
			{
				gameObject.SetParent(p3);
				gameObject.transform.localPosition = Vector3.zero;
				Button componentInChildren = gameObject.GetComponentInChildren<Button>(includeInactive: true);
				if (componentInChildren != null)
				{
					componentInChildren.onClick.RemoveAllListeners();
					componentInChildren.onClick.AddListener(OnTimelineStop);
				}
			}
			m_isPlayTimeLine = true;
			m_timeLinePlayer.PlayTimeLine(gameObject, p2: true, m_sceneCtrl.CampCamera.GetComponent<CinemachineBrain>(), () =>
			{
				if (p2 != null)
				{
					p2();
				}
				m_isPlayTimeLine = false;
			}, null);
			return true;
		}
		return false;
	}

	private void OnTimelineStop()
	{
		m_timeLinePlayer.ForceStop();
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		if (m_virCamActor != null)
		{
			ReleaseVirCamActor();
			return;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				WorldMapUtil.ShowScene();
				ReturnPrevUITask();
				Stop();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		});
	}

	private void OnResetCb(UIControllerBase p1)
	{
		if (m_virCamActor == null)
		{
			Debug.LogWarning("m_virCamActor is null ");
		}
		else
		{
			m_virCamActor.ResetRotationAndScale();
		}
	}

	public void OnCollectionTypeCb(ULRBoxPosIndex p1, int p2 = 0)
	{
		switch (p1)
		{
		case ULRBoxPosIndex.ULRBoxPosIndex_HeroDisplay:
			ULRCollectCharacterUITask.StartUITask(m_currIntent, m_boxInfo.BoxId);
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HeroCard:
		{
			int p3 = 0;
			ConfigDataULRBoxCardInfo configDataULRBoxCardInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxCardInfo(p2);
			if (configDataULRBoxCardInfo != null && !GameStaticVar.gamePlayer._0024cQD(configDataULRBoxCardInfo.UnlockConds, out p3))
			{
				TipWindowUITask.ShowTipWindow(configDataULRBoxCardInfo.NormalUnlockStr);
			}
			else
			{
				EnableSlotVirCam(p1, p2);
			}
			break;
		}
		case ULRBoxPosIndex.ULRBoxPosIndex_Sound:
			ULRCollectSoundUITask.StartUITask(m_boxInfo.BoxId, m_currIntent);
			Pause();
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_Clay:
			EnableSlotVirCam(p1, p2);
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HangSet:
			ULRCollectCharacterDesignCollectionUITask.StartUITask(m_boxInfo.BoxId, m_currIntent);
			Pause();
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HangPicture:
			ULRCollectHangingPictureUITask.StartUITask(m_boxInfo.BoxId, m_currIntent);
			Pause();
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HeadPorite:
			OnShowHeroFrame();
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_EntryBox:
			ShowEntryBox();
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_Box:
			break;
		}
	}

	private void ShowEntryBox()
	{
		if (string.IsNullOrEmpty(m_boxInfo._0024aNb().TimeLineAsset))
		{
			StartBoxDisplayTask();
		}
		else
		{
			PlayTimeLine(m_boxInfo._0024aNb().TimeLineAsset, StartBoxDisplayTask);
		}
	}

	private void StartBoxDisplayTask()
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			Stop();
			ULRCollectBoxDisplayUITask.StartUITask(m_currIntent, m_boxInfo.BoxId, null, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ULRCollectBoxDisplayUITask));
			});
		});
	}

	private void ReleaseVirCamActor()
	{
		if (m_virCamActor != null)
		{
			m_sceneCtrl.SetAllActorVis(p1: true);
			m_sceneCtrl.m_environment.SetActiveSafely(p2: true);
			m_virCamActor.EnableVirtualCamera(p1: false);
			m_virCamActor.ResetRotationAndScale();
			m_virCamActor.PlayAnimation(m_virCamActor.m_idleAni);
			m_virCamActor = null;
			m_mainCtrl.m_textDummy.SetActiveSafely(p2: true);
			m_sceneCtrl.ProcessLock4TouchMove(p1: false);
		}
		m_mainCtrl.m_resetButton.SetActiveSafely(p2: false);
	}

	private void EnableSlotVirCam(ULRBoxPosIndex p1, int p2 = 0)
	{
		m_sceneCtrl.SetAllActorVis(p1: false);
		m_virCamActor = m_sceneCtrl.GetSlotActor(p1, p2);
		if (m_virCamActor != null)
		{
			m_virCamActor.EnableVirtualCamera(p1: true);
			m_virCamActor.SetActiveSafely(p2: true);
			m_mainCtrl.m_textDummy.SetActiveSafely(p2: false);
			m_sceneCtrl.m_environment.SetActiveSafely(p2: false);
			m_sceneCtrl.ProcessLock4TouchMove(p1: true);
			m_mainCtrl.m_resetButton.SetActiveSafely(p2: true);
		}
	}

	private void OnShowHeroFrame()
	{
		int unlockHeadFrame = m_boxInfo._0024aNb().UnlockHeadFrame;
		if (unlockHeadFrame == 0)
		{
			int p = m_boxInfo.BoxConf.OtherIds.get_Item((!m_boxInfo.ULRVersion) ? 1 : 0);
			unlockHeadFrame = ConfigDataLoader.Instance.GetConfigDataULRBoxOtherInfo(p).UnlockHeadFrame;
			if (unlockHeadFrame == 0)
			{
				Debug.LogError("in OnShowHeroFrame, get item error !!!");
				return;
			}
		}
		if (!GameStaticVar.gamePlayer._0024eKD().ToList().Contains(unlockHeadFrame))
		{
			ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(unlockHeadFrame);
			TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_ULRTip1.GetString(), configDataHeadFrameInfo.Name));
		}
		else
		{
			PlayerInfoUITask.StartTask(null, PlayerInfoUITask.PlayerInfoMode.HeadIconChange, PlayerInfoHeadIconPanelType.HeadFrame, unlockHeadFrame, p5: true);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_boxInfo = uIIntentCustom.GetClassParam<ULRBoxInfo>("ULRBoxInfo");
			if (m_boxInfo == null)
			{
				m_boxInfo = ULRCollectUtils.GetBoxInfoDefault();
			}
		}
	}

	private void UpdateTouch()
	{
		int touchCount = Input.touchCount;
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (m_virCamActor == null)
		{
			return;
		}
		float num = 0f;
		if (Math.Abs(axis) > 0.01f)
		{
			num = axis * m_mainCtrl.m_scaleSpeed;
			m_virCamActor.UpdateScale(num);
		}
		else
		{
			if (touchCount != 2)
			{
				return;
			}
			Vector2 vector = Vector2.zero;
			Vector2 vector2 = Vector2.zero;
			Vector2 vector3 = Vector2.zero;
			Vector2 vector4 = Vector2.zero;
			for (int i = 0; i < Input.touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (touch.phase == TouchPhase.Moved)
				{
					if (i == 0)
					{
						vector = touch.deltaPosition;
					}
					else
					{
						vector2 = touch.deltaPosition;
					}
				}
				if (i == 0)
				{
					vector3 = touch.position;
				}
				else
				{
					vector4 = touch.position;
				}
			}
			float magnitude = (vector4 - vector3).magnitude;
			num = ((vector4 + vector2 - (vector3 + vector)).magnitude - magnitude) * 0.1f;
			m_virCamActor.UpdateScale(num);
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_DianCang");
	}

	public ULRCollectMainSceneController SceneController()
	{
		return m_sceneCtrl;
	}
}
