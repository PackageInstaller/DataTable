using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryLevelListUITask(string p1) : UITask(typeof(CloudGalleryLevelListUITask).Name)
{
	private CloudGalleryLevelListUIController m_mainCtrl;

	private CloudGalleryScoreRewardUIController m_scoreRewardCtrl;

	private CloudGalleryBattleReportUIController m_reportUIController;

	private CloudGalleryLevelSceneTask m_levelSceneTask;

	private bool m_waitLoadScene;

	private bool m_isPlayAnim;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[3]
	{
		new LayerDesc
		{
			m_layerName = "CloudGalleryLevelListUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/YiShiJiHuiPrefab_ABS/YIShiJiHuiScrollUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CloudGalleryScoreRewardUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/YiShiJiHuiPrefab_ABS/YIShiJiHuiRewardUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CloudGalleryBattleReportUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/YiShiJiHuiPrefab_ABS/YIShiJiHuiReportUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CloudGalleryLevelListUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CloudGalleryLevelListUIController"),
			m_ctrlName = "CloudGalleryLevelListUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CloudGalleryScoreRewardUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CloudGalleryScoreRewardUIController"),
			m_ctrlName = "CloudGalleryScoreRewardUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CloudGalleryBattleReportUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CloudGalleryBattleReportUIController"),
			m_ctrlName = "CloudGalleryBattleReportUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CloudGalleryLevelListUITask StartUITask(UIIntent p1, bool p2, Action<bool> p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(CloudGalleryLevelListUITask).Name);
		uIIntentReturnable.SetParam("isPlayAnim", p2);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3) as CloudGalleryLevelListUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.CloudGallery, p3: true);
	}

	protected override void OnPause()
	{
		base.OnPause();
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.CloudGallery, p3: true);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as CloudGalleryLevelListUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_backBtn", OnBackBtnClick);
			m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
			m_mainCtrl.SetButtonClickListener("m_equipBtn", OnEquipBtnClick);
			m_mainCtrl.SetButtonClickListener("m_giveupBtn", OnGiveUpBtnClick);
			m_mainCtrl.SetButtonClickListener("m_battleReportBtn", OnBattleReportBtnClick);
			m_mainCtrl.SetButtonClickListener("m_rewardBtn", OnRewardBtnClick);
			m_mainCtrl.SetButtonClickListener("m_formationLimitBtn", OnFormationLimitBtnClick);
			m_mainCtrl.SetButtonClickListener("m_battleButton", OnBattleBtnClick);
		}
		m_scoreRewardCtrl = m_uiCtrlArray[1] as CloudGalleryScoreRewardUIController;
		if (m_scoreRewardCtrl != null)
		{
			m_scoreRewardCtrl.ActionOnClaimButtonClick = OnClaimRewardBtnClick;
			m_scoreRewardCtrl.ActionOnCloseButtonClick = OnCloseRewardPanel;
		}
		m_reportUIController = m_uiCtrlArray[2] as CloudGalleryBattleReportUIController;
		if ((bool)m_reportUIController)
		{
			m_reportUIController.SetButtonClickListener("m_blackBGButton", OnReportUIBackBtnClick);
			m_reportUIController.SetButtonClickListener("m_closeButton", OnReportUIBackBtnClick);
		}
		UIUtility.SetLayerProperty(MainLayer, 100);
		UIUtility.SetLayerProperty(m_layerArray[1], 100);
		UIUtility.SetLayerProperty(m_layerArray[2], 100);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.RefreshUI();
			PlayUIProcess(m_mainCtrl.ShowMainUI(p1: true));
			ShowOrHideLayer(p1: false, m_layerArray[1]);
			ShowOrHideLayer(p1: false, m_layerArray[2]);
			if (WorldMapUtil.CurrentStateIsCamp)
			{
				if (CampMapTask.Instance != null)
				{
					CampMapTask.Instance.Pause();
				}
			}
			else if (WorldMapUtil.CurrentStateIsActivityCamp)
			{
				if (ActivityCampMapTask.Instance != null)
				{
					ActivityCampMapTask.Instance.Pause();
				}
			}
			else if (CommonUITask.Instance.EnterMapType == EnterMapType.Home)
			{
				UIManager.Instance.PauseUITask(typeof(HomeMainUITask).Name);
			}
			else
			{
				WorldMapTask.PauseTask();
			}
			m_waitLoadScene = true;
			EnableUIInput(p1: false, p2: false);
			if (m_levelSceneTask == null)
			{
				m_levelSceneTask = TaskManager.Instance.FindTaskByName<CloudGalleryLevelSceneTask>(typeof(CloudGalleryLevelSceneTask).Name);
				if (m_levelSceneTask == null)
				{
					m_levelSceneTask = new CloudGalleryLevelSceneTask(typeof(CloudGalleryLevelSceneTask).Name);
					m_levelSceneTask.Start();
				}
			}
		}
		else
		{
			m_mainCtrl.RefreshUI();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_isPlayAnim = uIIntentCustom.GetStructParam<bool>("isPlayAnim");
			uIIntentCustom.SetParam("isPlayAnim", false);
		}
		EquipSeparatorWrapper.SendEnterEquipSeparator(OperationalActivityType.OperationalActivityType_CloudGallery);
		ConfigDataEquipSeparatorTypeInfo equipSeparatorTypeInfoByActivity = EquipSeparatorWrapper.GetEquipSeparatorTypeInfoByActivity(OperationalActivityType.OperationalActivityType_CloudGallery, 0);
		if (equipSeparatorTypeInfoByActivity != null)
		{
			EquipSeparatorWrapper.EnterEquipSeparator(Name, equipSeparatorTypeInfoByActivity.ESType, p3: true);
		}
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.CloudGallery, p3: false);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_levelSceneTask != null)
		{
			if (m_levelSceneTask.m_isLoadComplete && m_waitLoadScene)
			{
				m_levelSceneTask.SetActive(p1: true);
				m_mainCtrl.m_battleButton.SetActiveSafely(p2: false);
				m_levelSceneTask.RefreshActors();
				m_waitLoadScene = false;
				bool smoothChangeProgress = CloudGalleryHelper.IsCurrentDifficultyHard();
				m_levelSceneTask.SetSmoothChangeProgress(smoothChangeProgress);
				int p = CloudGalleryHelper.CurrentCanStartLevelId();
				ConfigDataCloudGalleryLevelInfo configDataCloudGalleryLevelInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryLevelInfo(p);
				m_levelSceneTask.ShowPortal(configDataCloudGalleryLevelInfo, m_isPlayAnim, OnShowPortalEnd);
			}
			if (m_levelSceneTask != null)
			{
				m_levelSceneTask.Tick(Time.deltaTime);
			}
		}
	}

	private void OnBackBtnClick(UIControllerBase p1)
	{
		HandleReturn(p1: false);
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_CloudGallery);
	}

	private void OnEquipBtnClick(UIControllerBase p1)
	{
		m_mainCtrl.m_battleButton.SetActiveSafely(p2: false);
		EquipSeparatorMainUITask.StartUITask(OperationalActivityType.OperationalActivityType_CloudGallery, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnGiveUpBtnClick(UIControllerBase p1)
	{
		MessageBox.Show(StringTableId.StringTableId_CloudGalleryGiveUpTip.GetString(), HandleGiveUp, null);
	}

	private void HandleGiveUp()
	{
		new CloudGalleryBattleResetReqNetTask(CloudGalleryHelper.CurrentEntryId().Value).Send((CloudGalleryBattleResetReqNetTask p1) =>
		{
			if (p1.Result == 0)
			{
				HandleReturn(p1: true);
			}
		});
	}

	private void OnBattleReportBtnClick(UIControllerBase p1)
	{
		m_reportUIController.RefreshUI();
		ShowOrHideLayer(p1: true, m_layerArray[2]);
		PlayUIProcess(m_reportUIController.ShowMainUI(p1: true));
	}

	private void OnRewardBtnClick(UIControllerBase p1)
	{
		ScoreRewardPanelRefresh();
		SceneManager.Instance.BringLayerToTop(m_layerArray[1] as UISceneLayer);
		m_scoreRewardCtrl.ShowUI();
	}

	private void OnClaimRewardBtnClick(int p1)
	{
		if (!GameStaticVar.gamePlayer._0024rqD(p1, out var _))
		{
			return;
		}
		new CloudGalleryReceiveScoreRewardsReqNetTask(p1).Send((CloudGalleryReceiveScoreRewardsReqNetTask cloudGalleryReceiveScoreRewardsReqNetTask) =>
		{
			if (cloudGalleryReceiveScoreRewardsReqNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(cloudGalleryReceiveScoreRewardsReqNetTask.m_rewardItems, p2: false, ScoreRewardPanelRefresh);
			}
		});
	}

	private void OnCloseRewardPanel()
	{
		m_scoreRewardCtrl.CloseUI(() =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[1]);
		});
	}

	private void OnFormationLimitBtnClick(UIControllerBase p1)
	{
	}

	private void OnBattleBtnClick(UIControllerBase p1)
	{
		HandleBattleStart();
	}

	private void OnReportUIBackBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_reportUIController.ShowMainUI(p1: false));
	}

	private void OnShowPortalEnd()
	{
		AudioPlayUtility.PlaySoundIndependently("EFT_ExclamationMark_1");
		m_mainCtrl.m_battleButton.SetActiveSafely(p2: true);
		Vector3 zero = Vector3.zero;
		Transform transform = m_levelSceneTask.m_enemyObj.transform.Find("HudRoot");
		if (!transform)
		{
			Debug.LogError("hudRoot==null");
			m_mainCtrl.m_buttonGroup.transform.position = m_mainCtrl.m_originalButtonGroupPos;
			return;
		}
		zero = transform.transform.position;
		Vector3 vector = zero;
		Debug.LogError("hudRoot pos :" + vector.ToString());
		SetLocalPosByWorldPos(m_mainCtrl.m_buttonGroup.transform as RectTransform, zero, m_levelSceneTask.m_charCamera);
		EnableUIInput(p1: true, p2: true);
	}

	private void SetLocalPosByWorldPos(RectTransform p1, Vector3 p2, Camera p3)
	{
		Vector3 vector = p3.WorldToScreenPoint(p2);
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(p1.parent as RectTransform, vector, uiSceneGroup1Camera, out var localPoint);
		p1.anchoredPosition = localPoint;
	}

	private void ScoreRewardPanelRefresh()
	{
		int valueOrDefault = CloudGalleryHelper.CurrentEntryId().GetValueOrDefault();
		int p = GameStaticVar.gamePlayer._0024iwd(valueOrDefault);
		GameStaticVar.gamePlayer._0024Hwd(valueOrDefault, out var p2);
		ConfigDataCloudGalleryEntryInfo configDataCloudGalleryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(valueOrDefault);
		ConfigDataCloudGalleryDifficultyInfo currentActivityDifficultyInfo = CloudGalleryHelper.GetCurrentActivityDifficultyInfo(CloudGalleryDifficultyType.CloudGalleryDifficultyType_Hard);
		bool p3 = GameStaticVar.gamePlayer._0024Iwd(valueOrDefault, currentActivityDifficultyInfo.ID);
		m_scoreRewardCtrl.UpdatePanel(p, p3, p2, configDataCloudGalleryEntryInfo.ScoreRewardIdList);
		m_mainCtrl.RefreshRewardBtnRedPoint();
	}

	private void OnCloseUI(bool p1)
	{
		Debug.Log("OnCloseUI " + CommonUITask.Instance.EnterMapType);
		if (CommonUITask.Instance.EnterMapType != EnterMapType.Home)
		{
			if (CommonUITask.Instance.EnterMapType == EnterMapType.World)
			{
				WorldMapTask.StartTask(p1: true);
			}
			else if (CampMapTask.Instance != null)
			{
				CampMapTask.ResumeMapTask(-1);
			}
		}
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.HideItemDescView();
		}
		DialogUITask.PauseUITask();
		m_levelSceneTask.SetActive(p1: false);
		LoadingUITask.StopLoadingUITask();
		if (p1)
		{
			Stop();
			m_levelSceneTask.Stop();
		}
		else
		{
			Pause();
		}
	}

	private void HandleReturn(bool p1)
	{
		Action p2 = () =>
		{
			ReturnPrevUITask();
			OnCloseUI(p1);
		};
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, p2);
	}

	private void HandleBattleStart()
	{
		int num = CloudGalleryHelper.CurrentCanStartLevelId();
		ConfigDataCloudGalleryLevelInfo targetLevelConfig = ConfigDataLoader.Instance.GetConfigDataCloudGalleryLevelInfo(num);
		if (targetLevelConfig == null)
		{
			Debug.LogError($"targetLevelConfig==null targetLevelId:{num}");
			return;
		}
		new CloudGalleryBattleStartReqNetTask(num).Send((CloudGalleryBattleStartReqNetTask p1) =>
		{
			if (p1.Result == 0)
			{
				Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_CloudGallery, targetLevelConfig.BattleSceneId);
			}
		});
	}
}
