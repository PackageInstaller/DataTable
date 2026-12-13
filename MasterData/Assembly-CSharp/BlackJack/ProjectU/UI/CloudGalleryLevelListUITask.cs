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

public class CloudGalleryLevelListUITask(string _1) : UITask(typeof(CloudGalleryLevelListUITask).Name)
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

	public static CloudGalleryLevelListUITask StartUITask(UIIntent _1, bool _1, Action<bool> _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CloudGalleryLevelListUITask).Name);
		uIIntentReturnable.SetParam("isPlayAnim", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as CloudGalleryLevelListUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.CloudGallery, _1: true);
	}

	protected override void OnPause()
	{
		base.OnPause();
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.CloudGallery, _1: true);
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
			PlayUIProcess(m_mainCtrl.ShowMainUI(_1: true));
			ShowOrHideLayer(_1: false, m_layerArray[1]);
			ShowOrHideLayer(_1: false, m_layerArray[2]);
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
			EnableUIInput(false, false);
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_isPlayAnim = uIIntentCustom.GetStructParam<bool>("isPlayAnim");
			uIIntentCustom.SetParam("isPlayAnim", false);
		}
		EquipSeparatorWrapper.SendEnterEquipSeparator(OperationalActivityType.OperationalActivityType_CloudGallery);
		ConfigDataEquipSeparatorTypeInfo equipSeparatorTypeInfoByActivity = EquipSeparatorWrapper.GetEquipSeparatorTypeInfoByActivity(OperationalActivityType.OperationalActivityType_CloudGallery, 0);
		if (equipSeparatorTypeInfoByActivity != null)
		{
			EquipSeparatorWrapper.EnterEquipSeparator(Name, equipSeparatorTypeInfoByActivity.ESType, true);
		}
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.CloudGallery, _1: false);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_levelSceneTask != null)
		{
			if (m_levelSceneTask.m_isLoadComplete && m_waitLoadScene)
			{
				m_levelSceneTask.SetActive(_1: true);
				m_mainCtrl.m_battleButton.SetActiveSafely(_1: false);
				m_levelSceneTask.RefreshActors();
				m_waitLoadScene = false;
				bool smoothChangeProgress = CloudGalleryHelper.IsCurrentDifficultyHard();
				m_levelSceneTask.SetSmoothChangeProgress(smoothChangeProgress);
				int num = CloudGalleryHelper.CurrentCanStartLevelId();
				ConfigDataCloudGalleryLevelInfo configDataCloudGalleryLevelInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryLevelInfo(num);
				m_levelSceneTask.ShowPortal(configDataCloudGalleryLevelInfo, m_isPlayAnim, OnShowPortalEnd);
			}
			if (m_levelSceneTask != null)
			{
				m_levelSceneTask.Tick(Time.deltaTime);
			}
		}
	}

	private void OnBackBtnClick(UIControllerBase _1)
	{
		HandleReturn(_1: false);
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_CloudGallery);
	}

	private void OnEquipBtnClick(UIControllerBase _1)
	{
		m_mainCtrl.m_battleButton.SetActiveSafely(_1: false);
		EquipSeparatorMainUITask.StartUITask(OperationalActivityType.OperationalActivityType_CloudGallery, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnGiveUpBtnClick(UIControllerBase _1)
	{
		MessageBox.Show(StringTableId.StringTableId_CloudGalleryGiveUpTip.GetString(), HandleGiveUp, null);
	}

	private void HandleGiveUp()
	{
		new CloudGalleryBattleResetReqNetTask(CloudGalleryHelper.CurrentEntryId().Value).Send((CloudGalleryBattleResetReqNetTask cloudGalleryBattleResetReqNetTask) =>
		{
			if (cloudGalleryBattleResetReqNetTask.Result == 0)
			{
				HandleReturn(_1: true);
			}
		});
	}

	private void OnBattleReportBtnClick(UIControllerBase _1)
	{
		m_reportUIController.RefreshUI();
		ShowOrHideLayer(_1: true, m_layerArray[2]);
		PlayUIProcess(m_reportUIController.ShowMainUI(_1: true));
	}

	private void OnRewardBtnClick(UIControllerBase _1)
	{
		ScoreRewardPanelRefresh();
		SceneManager.Instance.BringLayerToTop(m_layerArray[1] as UISceneLayer);
		m_scoreRewardCtrl.ShowUI();
	}

	private void OnClaimRewardBtnClick(int _1)
	{
		if (!GameStaticVar.gamePlayer._0024ppD(_1, out var _))
		{
			return;
		}
		new CloudGalleryReceiveScoreRewardsReqNetTask(_1).Send((CloudGalleryReceiveScoreRewardsReqNetTask cloudGalleryReceiveScoreRewardsReqNetTask) =>
		{
			if (cloudGalleryReceiveScoreRewardsReqNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(cloudGalleryReceiveScoreRewardsReqNetTask.m_rewardItems, _1: false, ScoreRewardPanelRefresh);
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

	private void OnFormationLimitBtnClick(UIControllerBase _1)
	{
	}

	private void OnBattleBtnClick(UIControllerBase _1)
	{
		HandleBattleStart();
	}

	private void OnReportUIBackBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_reportUIController.ShowMainUI(_1: false));
	}

	private void OnShowPortalEnd()
	{
		AudioPlayUtility.PlaySoundIndependently("EFT_ExclamationMark_1");
		m_mainCtrl.m_battleButton.SetActiveSafely(_1: true);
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
		EnableUIInput(true, true);
	}

	private void SetLocalPosByWorldPos(RectTransform _1, Vector3 _1, Camera _1)
	{
		Vector3 vector = _1.WorldToScreenPoint(_1);
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(_1.parent as RectTransform, vector, uiSceneGroup1Camera, out var localPoint);
		_1.anchoredPosition = localPoint;
	}

	private void ScoreRewardPanelRefresh()
	{
		int valueOrDefault = CloudGalleryHelper.CurrentEntryId().GetValueOrDefault();
		int num = GameStaticVar.gamePlayer._0024gvd(valueOrDefault);
		GameStaticVar.gamePlayer._0024Fvd(valueOrDefault, out var );
		ConfigDataCloudGalleryEntryInfo configDataCloudGalleryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(valueOrDefault);
		ConfigDataCloudGalleryDifficultyInfo currentActivityDifficultyInfo = CloudGalleryHelper.GetCurrentActivityDifficultyInfo(CloudGalleryDifficultyType.CloudGalleryDifficultyType_Hard);
		bool flag = GameStaticVar.gamePlayer._0024Gvd(valueOrDefault, currentActivityDifficultyInfo.ID);
		m_scoreRewardCtrl.UpdatePanel(num, flag, , configDataCloudGalleryEntryInfo.ScoreRewardIdList);
		m_mainCtrl.RefreshRewardBtnRedPoint();
	}

	private void OnCloseUI(bool _1)
	{
		Debug.Log("OnCloseUI " + CommonUITask.Instance.EnterMapType);
		if (CommonUITask.Instance.EnterMapType != EnterMapType.Home)
		{
			if (CommonUITask.Instance.EnterMapType == EnterMapType.World)
			{
				WorldMapTask.StartTask(_1: true);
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
		m_levelSceneTask.SetActive(_1: false);
		LoadingUITask.StopLoadingUITask();
		if (_1)
		{
			Stop();
			m_levelSceneTask.Stop();
		}
		else
		{
			Pause();
		}
	}

	private void HandleReturn(bool _1)
	{
		Action action = () =>
		{
			ReturnPrevUITask();
			OnCloseUI(_1);
		};
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, action);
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
		new CloudGalleryBattleStartReqNetTask(num).Send((CloudGalleryBattleStartReqNetTask cloudGalleryBattleStartReqNetTask) =>
		{
			if (cloudGalleryBattleStartReqNetTask.Result == 0)
			{
				Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_CloudGallery, targetLevelConfig.BattleSceneId);
			}
		});
	}
}
