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

public class UnRealSea3DBLZCMainUITask(string p1) : UITask(p1)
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

	public static bool IsActivityOpen(int p1, bool p2 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, p2))
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p1);
		if (activityInfo == null)
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (activityInfo != null && !activityInfo._0024ike(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static bool IsUnrealSeaSettingOpen(int p1, bool p2 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, p2))
		{
			return false;
		}
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p1);
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(unrealSeaSettingIdByActivityId);
		ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(unrealSeaSettingIdByActivityId);
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p1);
		if (activityInfo == null && configDataTianDiCollectGodDemonStoryInfo == null && configDataTianDiCollectXunTianJiInfo == null)
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (activityInfo != null && !activityInfo._0024ike(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static UITaskBase StartUITask(UIIntent p1, int p2 = 0, Action p3 = null, int p4 = 0)
	{
		if (!IsUnrealSeaSettingOpen(p2, p2: true))
		{
			return null;
		}
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p2);
		Action p5 = null;
		WorldMapUtil.DestroySceneByUITaskWithFade<UnRealSea3DBLZCMainUITask>(out p5, p3);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(UnRealSea3DBLZCMainUITask).Name);
		uIIntentReturnable.SetParam("id", unrealSeaSettingIdByActivityId);
		uIIntentReturnable.SetParam("battleId", p4);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p5) as UnRealSea3DBLZCMainUITask;
	}

	public static UITaskBase StartUITaskFromBattle(UIIntent p1, int p2, int p3)
	{
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p2);
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p3);
		if (unrealSeaSettingIdByActivityId <= 0 || configDataUnrealSeaLevelInfo == null)
		{
			Debug.LogError("UnRealSeaLiBaiUITask StartUITask settingId is invalid, activityId:" + p2);
			return null;
		}
		return StartUITask(p1, p2, null, configDataUnrealSeaLevelInfo.Belong.Belong.ID);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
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
			m_mainCtrl.SetButtonClickListener("m_playButton", (UIControllerBase p1) =>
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
		int p = 0;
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
				bool flag2 = GameStaticVar.gamePlayer._0024Rae(configDataUnrealSeaSetting.ActivityID, i, out p);
				flag = GameStaticVar.gamePlayer._0024Qae(i);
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
		bool flag3 = GameStaticVar.gamePlayer._0024Qae(m_currentSeaInfoId);
		m_isBattleSuccAndUnlockNext = structParam > 0 && !flag3 && m_currentSeaInfoId != structParam;
	}

	protected override void UpdateView()
	{
		bool num = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		Action action = () =>
		{
			m_sceneCtrl.InitLayer(m_layerArray[1] as UnitySceneLayer, m_sceneItemInfoDict);
			m_mainCtrl.UpdateInfo(m_settingId);
			PlayUIProcess(m_mainCtrl.GetShowUIProcess(p1: true));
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

	private void OnBackButtonClick(UIControllerBase p1)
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
		}, p2: true);
	}

	private bool Can3DItemInteraction(UnRealSea3DBLZCSceneItemController p1, bool p2 = true)
	{
		if (null == p1 || p1.SceneItemInfo == null)
		{
			return false;
		}
		int p3;
		switch (p1.SceneItemInfo.ItemType)
		{
		case UnRealSea3DBLZCSceneItemType.SeaInfo:
			if (!GameStaticVar.gamePlayer._0024Rae(p1.SceneItemInfo.ActivityID, p1.SceneItemInfo.ConfigID, out p3))
			{
				if (p2)
				{
					CommonUtility.ShowErrorCodeStringInfo(p3);
				}
				return false;
			}
			return true;
		case UnRealSea3DBLZCSceneItemType.News:
			if (!GameStaticVar.gamePlayer._0024yae(p1.SceneItemInfo.ActivityID, p1.SceneItemInfo.ConfigID, out p3))
			{
				return false;
			}
			return true;
		case UnRealSea3DBLZCSceneItemType.Action:
			if (!GameStaticVar.gamePlayer._0024zae(p1.SceneItemInfo.ActivityID, p1.SceneItemInfo.ConfigID, out p3))
			{
				return false;
			}
			return true;
		default:
			return false;
		}
	}

	private void On3DItemFocusOpen(UnRealSea3DBLZCSceneItemController p1)
	{
		if (!(null == p1) && p1.SceneItemInfo != null && Can3DItemInteraction(p1))
		{
			switch (p1.SceneItemInfo.ItemType)
			{
			case UnRealSea3DBLZCSceneItemType.SeaInfo:
				PlayUIProcess(m_mainCtrl.GetLevelPanelShowUIProcess(p1: true));
				m_mainCtrl.UpdateBattleLevelPanel(p1.SceneItemInfo.UnrealSeaSettingID, p1.SceneItemInfo.ConfigID);
				break;
			case UnRealSea3DBLZCSceneItemType.News:
				ShowNewsDialogAndSendFinishMsg(p1);
				break;
			case UnRealSea3DBLZCSceneItemType.Action:
				SendActionFinishMsg(p1);
				break;
			}
		}
	}

	private void On3DItemFocusClose(UnRealSea3DBLZCSceneItemController p1)
	{
		if (!(null == p1) && p1.SceneItemInfo != null && p1.SceneItemInfo.ItemType == UnRealSea3DBLZCSceneItemType.SeaInfo)
		{
			PlayUIProcess(m_mainCtrl.GetLevelPanelCloseUIProcess());
		}
	}

	private void OnBattleButtonClick(int p1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1);
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
		UnRealSeaBattleReqNetTask unRealSeaBattleReqNetTask = new UnRealSeaBattleReqNetTask(p2: ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel), p1: configDataUnrealSeaSetting.ActivityID);
		unRealSeaBattleReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is UnRealSeaBattleReqNetTask { IsNetworkError: false, Result: 0 })
			{
				BattleStaticVar.PreIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
				Stop();
			}
			else
			{
				PlayUIProcess(m_mainCtrl.GetShowUIProcess(p1: true));
			}
		};
		unRealSeaBattleReqNetTask.Start();
	}

	private void ShowNewsDialogAndSendFinishMsg(UnRealSea3DBLZCSceneItemController p1)
	{
		int newsId = p1.SceneItemInfo.ConfigID;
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
					m_mainCtrl.ShowGainPanel(newsId, p2: false);
					m_mainCtrl.UpdateInfo(m_settingId);
					p1.UpdateSceneItemState();
				}
			});
		};
		DialogUITask.StartDialogUITask(configDataUnrealSeaAnniversaryNewsInfo.DialogId, DialogCallType.Normal, (int num) =>
		{
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(DialogUITask).Name);
			if (uITaskBase != null && uITaskBase.State != TaskState.Stopped)
			{
				sendMsg();
			}
		});
	}

	private void SendActionFinishMsg(UnRealSea3DBLZCSceneItemController p1)
	{
		int actionId = p1.SceneItemInfo.ConfigID;
		new UnrealSeaAnniversaryActionFinishNetTask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId).ActivityID, actionId).Send((UnrealSeaAnniversaryActionFinishNetTask unrealSeaAnniversaryActionFinishNetTask) =>
		{
			if (unrealSeaAnniversaryActionFinishNetTask.Result == 0)
			{
				p1.Interaction(() =>
				{
					m_mainCtrl.ShowGainPanel(UnRealSea3DBLZCUtil.GetUnlockVoiceId(actionId), p2: true);
					m_mainCtrl.UpdateInfo(m_settingId);
					p1.UpdateSceneItemState();
					m_sceneCtrl.CameraStatusSetting(UnRealSea3DBLZCSceneCameraManager.CameraStatus.none, UnRealSea3DBLZCSceneCameraManager.CameraStatus.fixForFunc, null);
				});
				m_sceneCtrl.CameraStatusSetting(UnRealSea3DBLZCSceneCameraManager.CameraStatus.fixForFunc, UnRealSea3DBLZCSceneCameraManager.CameraStatus.none, null);
			}
		});
	}

	private void OnFunctionClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_UnrealSeaAnniversary);
	}

	private void OnShopBtnClick(UIControllerBase p1)
	{
		ConfigDataUnrealSeaSetting settingCnf = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (!IsActivityOpen(settingCnf?.ActivityID ?? 0, p2: true))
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

	private void OnVoiceBtnClick(UIControllerBase p1)
	{
		if (IsUnrealSeaSettingOpen(ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId)?.ActivityID ?? 0, p2: true))
		{
			UnRealSea3DBLZCVoiceUITask.StartUITask(m_currIntent, m_settingId);
		}
	}

	private void OnNewsBtnClick(UIControllerBase p1)
	{
		if (IsUnrealSeaSettingOpen(ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId)?.ActivityID ?? 0, p2: true))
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

	private void Face3DItemOfCurSeaInfoImp(UnRealSea3DBLZCSceneItemController p1, int p2)
	{
		UIManager.Instance.GlobalUIInputEnable("UnRealSea3DBLZCMainUITask", p2: false);
		float p3 = 10000f;
		m_sceneCtrl.OrbitSetting(OrbitCameraMoveMode.Smooth, p3);
		m_sceneCtrl.FaceToSceneItem(p1, (bool flag) =>
		{
			m_sceneCtrl.OrbitSetting(OrbitCameraMoveMode.Damping, 1f);
			Action action = () =>
			{
				m_sceneCtrl.UpdateSceneItems();
				UIManager.Instance.GlobalUIInputEnable("UnRealSea3DBLZCMainUITask", p2: true);
			};
			if (m_isBattleSuccAndUnlockNext)
			{
				p1.UnlockOpen(action);
			}
			else
			{
				action();
			}
		});
	}

	private void On3DSceneItemClick(UnRealSea3DBLZCSceneItemController p1)
	{
		if (!Can3DItemInteraction(p1))
		{
			return;
		}
		UIManager.Instance.GlobalUIInputEnable("UnRealSea3DBLZCMainUITask", p2: false);
		if (p1.SceneItemInfo.ItemType == UnRealSea3DBLZCSceneItemType.Action)
		{
			m_sceneCtrl.FaceToSceneItem(p1, (bool p2) =>
			{
				On3DSceneItemFocusEnd(p2, p1);
			});
		}
		else
		{
			m_sceneCtrl.FaceFocusSceneItem(p1, (bool p2) =>
			{
				On3DSceneItemFocusEnd(p2, p1);
			});
		}
	}

	private void On3DSceneItemFocusEnd(bool p1, UnRealSea3DBLZCSceneItemController p2)
	{
		UIManager.Instance.GlobalUIInputEnable("UnRealSea3DBLZCMainUITask", p2: true);
		if (p1)
		{
			m_curFocusItemCtrl = p2;
			On3DItemFocusOpen(p2);
		}
	}

	private void OnFocusCameraTouchEnd(List<UnRealSea3DBLZCSceneItemController> p1)
	{
		SwitchToOrbitCameraAfterFocus();
	}

	private void SwitchToOrbitCameraAfterFocus()
	{
		UnRealSea3DBLZCSceneItemController curFocusItemCtrl = m_curFocusItemCtrl;
		m_curFocusItemCtrl = null;
		On3DItemFocusClose(curFocusItemCtrl);
		UIManager.Instance.GlobalUIInputEnable("UnRealSea3DBLZCMainUITask", p2: false);
		m_sceneCtrl.SwitchToOrbitCamera((bool p1) =>
		{
			UIManager.Instance.GlobalUIInputEnable("UnRealSea3DBLZCMainUITask", p2: true);
		});
	}

	private void PlayPv(Action p1 = null)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (configDataUnrealSeaSetting == null)
		{
			if (p1 != null)
			{
				p1();
			}
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataUnrealSeaSetting.Video);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				if (p1 != null)
				{
					p1();
				}
			});
		}
		else if (p1 != null)
		{
			p1();
		}
	}

	private bool NeedPlayPV()
	{
		int num;
		if (GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_UnrealSeaAnniversary, -1102, out var p))
		{
			num = ((p != m_settingId) ? 1 : 0);
			if (num == 0)
			{
				goto IL_0059;
			}
		}
		else
		{
			num = 1;
		}
		GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_UnrealSeaAnniversary, -1102);
		GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_UnrealSeaAnniversary, -1102, m_settingId);
		goto IL_0059;
		IL_0059:
		return (byte)num != 0;
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_BuYanChou");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
