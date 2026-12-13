using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class UnRealSea3DBLZCMainUITask(string _1) : UITask(_1)
{
	private UnRealSea3DBLZCMainUIController m_mainCtrl;

	private Dictionary<string, UnRealSea3DBLZCSceneItemInfo> m_sceneItemInfoDict = new Dictionary<string, UnRealSea3DBLZCSceneItemInfo>();

	private int m_settingId;

	private int m_currentSeaInfoId;

	private UnRealSea3DBLZCSceneItemController m_curFocusItemCtrl;

	private bool m_isBattleSuccAndUnlockNext;

	private const int SavePVKey = -1102;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "UnRealSea3DBLZCMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BailangzhuchaoPrefab_ABS/BailangzhuchaoMainUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "UnRealSea3DBLZCMainSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/Seaside01Series/Maps/Camp_BLZC_ABS/BLZC.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "UnRealSea3DBLZCMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnRealSea3DBLZCMainUIController"),
			m_ctrlName = "UnRealSea3DBLZCMainUIController"
		}
	};

	public UnRealSea3DBLZCSceneController m_sceneCtrl { get; private set; }

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool IsActivityOpen(int _1, bool _1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, _1))
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1);
		if (activityInfo == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (activityInfo != null && !activityInfo._0024hCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static bool IsUnrealSeaSettingOpen(int _1, bool _1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, _1))
		{
			return false;
		}
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(_1);
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(unrealSeaSettingIdByActivityId);
		ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(unrealSeaSettingIdByActivityId);
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1);
		if (activityInfo == null && configDataTianDiCollectGodDemonStoryInfo == null && configDataTianDiCollectXunTianJiInfo == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (activityInfo != null && !activityInfo._0024hCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static UITaskBase StartUITask(UIIntent _1, int _1 = 0, Action _1 = null, int _1 = 0)
	{
		if (!IsUnrealSeaSettingOpen(_1, _1: true))
		{
			return null;
		}
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(_1);
		Action _2 = null;
		WorldMapUtil.DestroySceneByUITaskWithFade<UnRealSea3DBLZCMainUITask>(out _2, _1);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(UnRealSea3DBLZCMainUITask).Name);
		uIIntentReturnable.SetParam("id", unrealSeaSettingIdByActivityId);
		uIIntentReturnable.SetParam("battleId", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _2) as UnRealSea3DBLZCMainUITask;
	}

	public static UITaskBase StartUITaskFromBattle(UIIntent _1, int _1, int _1)
	{
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(_1);
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		if (unrealSeaSettingIdByActivityId <= 0 || configDataUnrealSeaLevelInfo == null)
		{
			Debug.LogError("UnRealSeaLiBaiUITask StartUITask settingId is invalid, activityId:" + _1);
			return null;
		}
		return StartUITask(_1, _1, null, configDataUnrealSeaLevelInfo.Belong.Belong.ID);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		m_sceneCtrl.Clear();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as UnRealSea3DBLZCMainUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnFunctionClick);
			m_mainCtrl.SetButtonClickListener("m_shopButton", OnShopBtnClick);
			m_mainCtrl.SetButtonClickListener("m_voiceButton", OnVoiceBtnClick);
			m_mainCtrl.SetButtonClickListener("m_newsButton", OnNewsBtnClick);
			m_mainCtrl.SetButtonClickListener("m_playButton", delegate
			{
				PlayPv();
			});
			m_mainCtrl.EventOnBattleButtonClick = OnBattleButtonClick;
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
		if (!(unitySceneLayer == null))
		{
			m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSea3DBLZCSceneController>(unitySceneLayer.LayerCamera.gameObject);
			m_sceneCtrl.EventOn3DSceneItemClick = On3DSceneItemClick;
			m_sceneCtrl.EventOnFocusCameraTouchEnd = OnFocusCameraTouchEnd;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_sceneItemInfoDict.Clear();
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		m_settingId = uIIntentCustom.GetStructParam<int>("id");
		int structParam = (m_currIntent as UIIntentCustom).GetStructParam<int>("battleId");
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		int currentSeaInfoId = configDataUnrealSeaSetting.StartID;
		int  = 0;
		int num = 1;
		bool flag = false;
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i) != null)
			{
				string key = "gq" + num;
				num++;
				UnRealSea3DBLZCSceneItemInfo value = new UnRealSea3DBLZCSceneItemInfo
				{
					ItemType = UnRealSea3DBLZCSceneItemType.SeaInfo,
					ConfigID = i,
					UnrealSeaSettingID = m_settingId,
					IsPrevCompleted = flag,
					IsFirstSeaCnf = (i == configDataUnrealSeaSetting.StartID)
				};
				bool flag2 = GameStaticVar.gamePlayer._0024yTD(configDataUnrealSeaSetting.ActivityID, i, out );
				flag = GameStaticVar.gamePlayer._0024xTD(i);
				if ((flag2 && !flag) | flag)
				{
					currentSeaInfoId = i;
				}
				m_sceneItemInfoDict.set_Item(key, value);
			}
		}
		num = 1;
		ConfigDataUnrealSeaAnniversaryExtInfo configDataUnrealSeaAnniversaryExtInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryExtInfo(m_settingId);
		if (configDataUnrealSeaAnniversaryExtInfo != null)
		{
			foreach (int newsId in configDataUnrealSeaAnniversaryExtInfo.NewsIds)
			{
				ConfigDataUnrealSeaAnniversaryNewsInfo configDataUnrealSeaAnniversaryNewsInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryNewsInfo(newsId);
				if (configDataUnrealSeaAnniversaryNewsInfo != null)
				{
					string key2 = "cw" + num;
					num++;
					UnRealSea3DBLZCSceneItemInfo value2 = new UnRealSea3DBLZCSceneItemInfo
					{
						ItemType = UnRealSea3DBLZCSceneItemType.News,
						ConfigID = newsId,
						UnrealSeaSettingID = m_settingId
					};
					m_sceneItemInfoDict.set_Item(key2, value2);
				}
			}
			num = 1;
			foreach (int actionId in configDataUnrealSeaAnniversaryExtInfo.ActionIds)
			{
				ConfigDataUnrealSeaAnniversaryActionInfo configDataUnrealSeaAnniversaryActionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryActionInfo(actionId);
				if (configDataUnrealSeaAnniversaryActionInfo != null)
				{
					string key3 = "hd" + num;
					num++;
					UnRealSea3DBLZCSceneItemInfo value3 = new UnRealSea3DBLZCSceneItemInfo
					{
						ItemType = UnRealSea3DBLZCSceneItemType.Action,
						ConfigID = actionId,
						UnrealSeaSettingID = m_settingId
					};
					m_sceneItemInfoDict.set_Item(key3, value3);
				}
			}
		}
		m_currentSeaInfoId = currentSeaInfoId;
		bool flag3 = GameStaticVar.gamePlayer._0024xTD(m_currentSeaInfoId);
		m_isBattleSuccAndUnlockNext = structParam > 0 && !flag3 && m_currentSeaInfoId != structParam;
	}

	protected override void UpdateView()
	{
		bool num = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		Action action = () =>
		{
			m_sceneCtrl.InitLayer(m_layerArray[1] as UnitySceneLayer, m_sceneItemInfoDict);
			m_mainCtrl.UpdateInfo(m_settingId);
			PlayUIProcess(m_mainCtrl.GetShowUIProcess(_1: true));
			Face3DItemOfCurSeaInfo();
		};
		if (num)
		{
			if (NeedPlayPV())
			{
				PlayPv(action);
			}
			else
			{
				action();
			}
		}
		else
		{
			m_mainCtrl.UpdateInfo(m_settingId);
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		if (null != m_curFocusItemCtrl)
		{
			SwitchToOrbitCameraAfterFocus();
			return;
		}
		Stop();
		WorldMapUtil.CreateCampScene(() =>
		{
			ReturnPrevUITask();
		}, true, true);
	}

	private bool Can3DItemInteraction(UnRealSea3DBLZCSceneItemController _1, bool _1 = true)
	{
		if (null == _1 || _1.SceneItemInfo == null)
		{
			return false;
		}
		int _2;
		switch (_1.SceneItemInfo.ItemType)
		{
		case UnRealSea3DBLZCSceneItemType.SeaInfo:
			if (!GameStaticVar.gamePlayer._0024yTD(_1.SceneItemInfo.ActivityID, _1.SceneItemInfo.ConfigID, out _2))
			{
				if (_1)
				{
					CommonUtility.ShowErrorCodeStringInfo(_2);
				}
				return false;
			}
			return true;
		case UnRealSea3DBLZCSceneItemType.News:
			if (!GameStaticVar.gamePlayer._0024EuD(_1.SceneItemInfo.ActivityID, _1.SceneItemInfo.ConfigID, out _2))
			{
				return false;
			}
			return true;
		case UnRealSea3DBLZCSceneItemType.Action:
			if (!GameStaticVar.gamePlayer._0024FuD(_1.SceneItemInfo.ActivityID, _1.SceneItemInfo.ConfigID, out _2))
			{
				return false;
			}
			return true;
		default:
			return false;
		}
	}

	private void On3DItemFocusOpen(UnRealSea3DBLZCSceneItemController _1)
	{
		if (!(null == _1) && _1.SceneItemInfo != null && Can3DItemInteraction(_1))
		{
			switch (_1.SceneItemInfo.ItemType)
			{
			case UnRealSea3DBLZCSceneItemType.SeaInfo:
				PlayUIProcess(m_mainCtrl.GetLevelPanelShowUIProcess(_1: true));
				m_mainCtrl.UpdateBattleLevelPanel(_1.SceneItemInfo.UnrealSeaSettingID, _1.SceneItemInfo.ConfigID);
				break;
			case UnRealSea3DBLZCSceneItemType.News:
				ShowNewsDialogAndSendFinishMsg(_1);
				break;
			case UnRealSea3DBLZCSceneItemType.Action:
				SendActionFinishMsg(_1);
				break;
			}
		}
	}

	private void On3DItemFocusClose(UnRealSea3DBLZCSceneItemController _1)
	{
		if (!(null == _1) && _1.SceneItemInfo != null && _1.SceneItemInfo.ItemType == UnRealSea3DBLZCSceneItemType.SeaInfo)
		{
			PlayUIProcess(m_mainCtrl.GetLevelPanelCloseUIProcess());
		}
	}

	private void OnBattleButtonClick(int _1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
		UnRealSeaBattleReqNetTask unRealSeaBattleReqNetTask = new UnRealSeaBattleReqNetTask(configDataUnrealSeaSetting.ActivityID, configDataUnrealSeaLevelInfo);
		unRealSeaBattleReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is UnRealSeaBattleReqNetTask { IsNetworkError: false, Result: 0 })
			{
				BattleStaticVar.PreIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
				Stop();
			}
			else
			{
				PlayUIProcess(m_mainCtrl.GetShowUIProcess(_1: true));
			}
		};
		unRealSeaBattleReqNetTask.Start();
	}

	private void ShowNewsDialogAndSendFinishMsg(UnRealSea3DBLZCSceneItemController _1)
	{
		int newsId = _1.SceneItemInfo.ConfigID;
		ConfigDataUnrealSeaAnniversaryNewsInfo configDataUnrealSeaAnniversaryNewsInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryNewsInfo(newsId);
		if (configDataUnrealSeaAnniversaryNewsInfo == null)
		{
			return;
		}
		Action sendMsg = () =>
		{
			new UnrealSeaAnniversaryNewFinishNetTask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId).ActivityID, newsId).Send((UnrealSeaAnniversaryNewFinishNetTask unrealSeaAnniversaryNewFinishNetTask) =>
			{
				if (unrealSeaAnniversaryNewFinishNetTask.Result == 0)
				{
					m_mainCtrl.ShowGainPanel(newsId, _1: false);
					m_mainCtrl.UpdateInfo(m_settingId);
					_1.UpdateSceneItemState();
				}
			});
		};
		DialogUITask.StartDialogUITask(configDataUnrealSeaAnniversaryNewsInfo.DialogId, DialogCallType.Normal, delegate
		{
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(DialogUITask).Name);
			if (uITaskBase != null && uITaskBase.State != TaskState.Stopped)
			{
				sendMsg();
			}
		});
	}

	private void SendActionFinishMsg(UnRealSea3DBLZCSceneItemController _1)
	{
		int actionId = _1.SceneItemInfo.ConfigID;
		new UnrealSeaAnniversaryActionFinishNetTask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId).ActivityID, actionId).Send((UnrealSeaAnniversaryActionFinishNetTask unrealSeaAnniversaryActionFinishNetTask) =>
		{
			if (unrealSeaAnniversaryActionFinishNetTask.Result == 0)
			{
				_1.Interaction(() =>
				{
					m_mainCtrl.ShowGainPanel(UnRealSea3DBLZCUtil.GetUnlockVoiceId(actionId), _1: true);
					m_mainCtrl.UpdateInfo(m_settingId);
					_1.UpdateSceneItemState();
					m_sceneCtrl.CameraStatusSetting(UnRealSea3DBLZCSceneCameraManager.CameraStatus.none, UnRealSea3DBLZCSceneCameraManager.CameraStatus.fixForFunc, null);
				});
				m_sceneCtrl.CameraStatusSetting(UnRealSea3DBLZCSceneCameraManager.CameraStatus.fixForFunc, UnRealSea3DBLZCSceneCameraManager.CameraStatus.none, null);
			}
		});
	}

	private void OnFunctionClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_UnrealSeaAnniversary);
	}

	private void OnShopBtnClick(UIControllerBase _1)
	{
		ConfigDataUnrealSeaSetting settingCnf = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (!IsActivityOpen(settingCnf?.ActivityID ?? 0, _1: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			ActivityStoreExchangeUITask.StartTask(settingCnf.StoreID, CurrentIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
			});
		});
	}

	private void OnVoiceBtnClick(UIControllerBase _1)
	{
		if (IsUnrealSeaSettingOpen(ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId)?.ActivityID ?? 0, _1: true))
		{
			UnRealSea3DBLZCVoiceUITask.StartUITask(m_currIntent, m_settingId);
		}
	}

	private void OnNewsBtnClick(UIControllerBase _1)
	{
		if (IsUnrealSeaSettingOpen(ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId)?.ActivityID ?? 0, _1: true))
		{
			UnRealSea3DBLZCNewsUITask.StartUITask(m_currIntent, m_settingId);
		}
	}

	private void Face3DItemOfCurSeaInfo()
	{
		UnRealSea3DBLZCSceneItemController sceneItemCtrlByConfigId = m_sceneCtrl.GetSceneItemCtrlByConfigId(UnRealSea3DBLZCSceneItemType.SeaInfo, m_currentSeaInfoId);
		if (null != sceneItemCtrlByConfigId)
		{
			ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
			int num = 1;
			for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID && m_currentSeaInfoId != i; i++)
			{
				num++;
			}
			Face3DItemOfCurSeaInfoImp(sceneItemCtrlByConfigId, num);
		}
	}

	private void Face3DItemOfCurSeaInfoImp(UnRealSea3DBLZCSceneItemController _1, int _1)
	{
		UIManager.Instance.GlobalUIInputEnable("UnRealSea3DBLZCMainUITask", _1: false);
		float num = 10000f;
		m_sceneCtrl.OrbitSetting(OrbitCameraMoveMode.Smooth, num);
		m_sceneCtrl.FaceToSceneItem(_1, delegate
		{
			m_sceneCtrl.OrbitSetting(OrbitCameraMoveMode.Damping, 1f);
			Action action = () =>
			{
				m_sceneCtrl.UpdateSceneItems();
				UIManager.Instance.GlobalUIInputEnable("UnRealSea3DBLZCMainUITask", _1: true);
			};
			if (m_isBattleSuccAndUnlockNext)
			{
				_1.UnlockOpen(action);
			}
			else
			{
				action();
			}
		});
	}

	private void On3DSceneItemClick(UnRealSea3DBLZCSceneItemController _1)
	{
		if (!Can3DItemInteraction(_1))
		{
			return;
		}
		UIManager.Instance.GlobalUIInputEnable("UnRealSea3DBLZCMainUITask", _1: false);
		if (_1.SceneItemInfo.ItemType == UnRealSea3DBLZCSceneItemType.Action)
		{
			m_sceneCtrl.FaceToSceneItem(_1, (bool flag) =>
			{
				On3DSceneItemFocusEnd(flag, _1);
			});
		}
		else
		{
			m_sceneCtrl.FaceFocusSceneItem(_1, (bool flag) =>
			{
				On3DSceneItemFocusEnd(flag, _1);
			});
		}
	}

	private void On3DSceneItemFocusEnd(bool _1, UnRealSea3DBLZCSceneItemController _1)
	{
		UIManager.Instance.GlobalUIInputEnable("UnRealSea3DBLZCMainUITask", _1: true);
		if (_1)
		{
			m_curFocusItemCtrl = _1;
			On3DItemFocusOpen(_1);
		}
	}

	private void OnFocusCameraTouchEnd(List<UnRealSea3DBLZCSceneItemController> _1)
	{
		SwitchToOrbitCameraAfterFocus();
	}

	private void SwitchToOrbitCameraAfterFocus()
	{
		UnRealSea3DBLZCSceneItemController curFocusItemCtrl = m_curFocusItemCtrl;
		m_curFocusItemCtrl = null;
		On3DItemFocusClose(curFocusItemCtrl);
		UIManager.Instance.GlobalUIInputEnable("UnRealSea3DBLZCMainUITask", _1: false);
		m_sceneCtrl.SwitchToOrbitCamera(delegate
		{
			UIManager.Instance.GlobalUIInputEnable("UnRealSea3DBLZCMainUITask", _1: true);
		});
	}

	private void PlayPv(Action _1 = null)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (configDataUnrealSeaSetting == null)
		{
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataUnrealSeaSetting.Video);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				if (_1 != null)
				{
					_1();
				}
			});
		}
		else if (_1 != null)
		{
			_1();
		}
	}

	private bool NeedPlayPV()
	{
		int num;
		if (GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_UnrealSeaAnniversary, -1102, out var ))
		{
			num = (( != m_settingId) ? 1 : 0);
			if (num == 0)
			{
				goto IL_0059;
			}
		}
		else
		{
			num = 1;
		}
		GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_UnrealSeaAnniversary, -1102);
		GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_UnrealSeaAnniversary, -1102, m_settingId);
		goto IL_0059;
		IL_0059:
		return (byte)num != 0;
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_BuYanChou");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
