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

public class ULRCollectMainUITask(string _1) : UITask(typeof(ULRCollectMainUITask).Name)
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

	public static ULRCollectMainUITask StartUITask(ULRBoxInfo _1, UIIntent _1, Action _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ULRCollectMainUITask).Name);
		uIIntentReturnable.SetParam("ULRBoxInfo", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1, _1) as ULRCollectMainUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.ActivityEntryBase);
		}
		WorldMapUtil.HideScene();
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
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
			ShowScene(_1: true, m_unitySceneLayer);
			m_sceneCtrl.mCameraCtrl.m_MainCamera = m_sceneCtrl.CampCamera;
		}
		Singleton<EventManager>.Instance._0024NNb<ULRBoxPosIndex, int>(EventID.ULR_Type_Click, OnCollectionTypeCb);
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
		Singleton<EventManager>.Instance._0024qNb<ULRBoxPosIndex, int>(EventID.ULR_Type_Click, OnCollectionTypeCb);
	}

	protected void EventOnFingerDragBegin(Vector2 _1)
	{
		if (!(m_virCamActor == null))
		{
			m_sceenPos = _1;
		}
	}

	protected void EventOnFingerDrag(Vector2 _1)
	{
		if (!(m_virCamActor == null))
		{
			if (m_virCamActor.PosIndex == ULRBoxPosIndex.ULRBoxPosIndex_HeroCard)
			{
				_ = m_virCamActor as ULRCollectCharActor != null;
			}
			m_virCamActor.UpdateRotation(_1 - m_sceenPos);
		}
	}

	protected void EventOnFingerDragEnd(Vector2 _1)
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			PlayFirstShowTimeLine();
		}
		ULRCollectUtils.UpdateRedPoint();
		m_mainCtrl.UpdatePanel();
		LocalUserConfig.Instance.Data.m_ulrDefaultId = m_boxInfo.BoxId;
		LocalUserConfig.Instance.Save();
	}

	private void PlayFirstShowTimeLine()
	{
		if (LocalUserConfig.Instance.Data.m_ulrDefaultId != m_boxInfo.BoxId && !string.IsNullOrEmpty(m_boxInfo._0024QMb().StartTimeLineAsset))
		{
			m_sceneCtrl.SetAllActorVis(_1: false);
			m_mainCtrl.SetActiveSafely(_1: false);
			ULRCollectActorBase actor = m_sceneCtrl.GetActor(ULRBoxPosIndex.ULRBoxPosIndex_EntryBox);
			if (actor != null)
			{
				actor.SetActiveSafely(_1: true);
				actor.PlayOpenAni();
			}
			PlayTimeLine(m_boxInfo._0024QMb().StartTimeLineAsset, () =>
			{
			});
			Singleton<TimerManager>.Instance.Start(1.5f, () =>
			{
				m_mainCtrl.SetActiveSafely(_1: true);
				m_sceneCtrl.SetAllActorVis(_1: true);
			});
		}
	}

	public bool PlayTimeLine(string _1, Action _1, GameObject _1 = null)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return true;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(_1);
		if (asset != null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
			if (gameObject != null && _1 != null)
			{
				gameObject.SetParent(_1);
				gameObject.transform.localPosition = Vector3.zero;
				Button componentInChildren = gameObject.GetComponentInChildren<Button>(includeInactive: true);
				if (componentInChildren != null)
				{
					componentInChildren.onClick.RemoveAllListeners();
					componentInChildren.onClick.AddListener(OnTimelineStop);
				}
			}
			m_isPlayTimeLine = true;
			m_timeLinePlayer.PlayTimeLine(gameObject, _1: true, m_sceneCtrl.CampCamera.GetComponent<CinemachineBrain>(), () =>
			{
				if (_1 != null)
				{
					_1();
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

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		if (m_virCamActor != null)
		{
			ReleaseVirCamActor();
			return;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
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

	private void OnResetCb(UIControllerBase _1)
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

	public void OnCollectionTypeCb(ULRBoxPosIndex _1, int _1 = 0)
	{
		switch (_1)
		{
		case ULRBoxPosIndex.ULRBoxPosIndex_HeroDisplay:
			ULRCollectCharacterUITask.StartUITask(m_currIntent, m_boxInfo.BoxId);
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HeroCard:
		{
			int _2 = 0;
			ConfigDataULRBoxCardInfo configDataULRBoxCardInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxCardInfo(_1);
			if (configDataULRBoxCardInfo != null && !GameStaticVar.gamePlayer._0024kkD(configDataULRBoxCardInfo.UnlockConds, out _2))
			{
				TipWindowUITask.ShowTipWindow(configDataULRBoxCardInfo.NormalUnlockStr);
			}
			else
			{
				EnableSlotVirCam(_1, _1);
			}
			break;
		}
		case ULRBoxPosIndex.ULRBoxPosIndex_Sound:
			ULRCollectSoundUITask.StartUITask(m_boxInfo.BoxId, m_currIntent);
			Pause();
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_Clay:
			EnableSlotVirCam(_1, _1);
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
		if (string.IsNullOrEmpty(m_boxInfo._0024QMb().TimeLineAsset))
		{
			StartBoxDisplayTask();
		}
		else
		{
			PlayTimeLine(m_boxInfo._0024QMb().TimeLineAsset, StartBoxDisplayTask);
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
			m_sceneCtrl.SetAllActorVis(_1: true);
			m_sceneCtrl.m_environment.SetActiveSafely(_1: true);
			m_virCamActor.EnableVirtualCamera(_1: false);
			m_virCamActor.ResetRotationAndScale();
			m_virCamActor.PlayAnimation(m_virCamActor.m_idleAni);
			m_virCamActor = null;
			m_mainCtrl.m_textDummy.SetActiveSafely(_1: true);
			m_sceneCtrl.ProcessLock4TouchMove(_1: false);
		}
		m_mainCtrl.m_resetButton.SetActiveSafely(_1: false);
	}

	private void EnableSlotVirCam(ULRBoxPosIndex _1, int _1 = 0)
	{
		m_sceneCtrl.SetAllActorVis(_1: false);
		m_virCamActor = m_sceneCtrl.GetSlotActor(_1, _1);
		if (m_virCamActor != null)
		{
			m_virCamActor.EnableVirtualCamera(_1: true);
			m_virCamActor.SetActiveSafely(_1: true);
			m_mainCtrl.m_textDummy.SetActiveSafely(_1: false);
			m_sceneCtrl.m_environment.SetActiveSafely(_1: false);
			m_sceneCtrl.ProcessLock4TouchMove(_1: true);
			m_mainCtrl.m_resetButton.SetActiveSafely(_1: true);
		}
	}

	private void OnShowHeroFrame()
	{
		int unlockHeadFrame = m_boxInfo._0024QMb().UnlockHeadFrame;
		if (unlockHeadFrame == 0)
		{
			int num = m_boxInfo.BoxConf.OtherIds.get_Item((!m_boxInfo.ULRVersion) ? 1 : 0);
			unlockHeadFrame = ConfigDataLoader.Instance.GetConfigDataULRBoxOtherInfo(num).UnlockHeadFrame;
			if (unlockHeadFrame == 0)
			{
				Debug.LogError("in OnShowHeroFrame, get item error !!!");
				return;
			}
		}
		if (!GameStaticVar.gamePlayer._0024DED().ToList().Contains(unlockHeadFrame))
		{
			ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(unlockHeadFrame);
			TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_ULRTip1.GetString(), configDataHeadFrameInfo.Name));
		}
		else
		{
			PlayerInfoUITask.StartTask(null, PlayerInfoUITask.PlayerInfoMode.HeadIconChange, PlayerInfoHeadIconPanelType.HeadFrame, unlockHeadFrame, _1: true);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
