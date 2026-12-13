using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryMainUITask(string _1) : UITask(typeof(CloudGalleryMainUITask).Name)
{
	private CloudGalleryMainUIController m_mainCtrl;

	private CloudGallerySelectDifficultyUI m_selectDifficultyUI;

	private CloudGalleryExtraScoreActorListUI m_extraScoreActorListUI;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "CloudGalleryMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/YiShiJiHuiPrefab_ABS/YiShiJiHuiUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CloudGalleryDifficultyUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/YiShiJiHuiPrefab_ABS/YIShiJiHuiDifficultySelectionUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CloudGalleryMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CloudGalleryMainUIController"),
			m_ctrlName = "CloudGalleryMainUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CloudGalleryMainUILayer",
			m_attachPath = "./HeroUIPrefab",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CloudGalleryExtraScoreActorListUI"),
			m_ctrlName = "CloudGalleryExtraScoreActorListUI"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CloudGalleryDifficultyUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CloudGallerySelectDifficultyUI"),
			m_ctrlName = "CloudGallerySelectDifficultyUI"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CloudGalleryMainUITask StartUITask(UIIntent _1, Action<bool> _1 = null)
	{
		EquipSeparatorWrapper.SendEnterEquipSeparator(OperationalActivityType.OperationalActivityType_CloudGallery);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CloudGalleryMainUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as CloudGalleryMainUITask;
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

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as CloudGalleryMainUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_backBtn", OnBackBtnClick);
			m_mainCtrl.SetButtonClickListener("m_enterBtn", OnEnterBtnClick);
			m_mainCtrl.SetButtonClickListener("m_equipBtn", OnEquipBtnClick);
			m_mainCtrl.SetButtonClickListener("m_scoreBonusBtn", OnScoreBonusBtnClick);
			m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
			m_mainCtrl.EventOnRewardBtnClick += OnRewardBtnClick;
			m_mainCtrl.EventOnEventBtnClick += OnEventBtnClick;
		}
		m_extraScoreActorListUI = m_uiCtrlArray[1] as CloudGalleryExtraScoreActorListUI;
		if ((bool)m_extraScoreActorListUI)
		{
			m_extraScoreActorListUI.SetButtonClickListener("m_bgBtn", OnExtraScoreActorListBgBtnClick);
		}
		m_selectDifficultyUI = m_uiCtrlArray[2] as CloudGallerySelectDifficultyUI;
		if ((bool)m_selectDifficultyUI)
		{
			m_selectDifficultyUI.SetButtonClickListener("m_backBtn", OnSelectDifficultyUIBackBtnClick);
			m_selectDifficultyUI.SetButtonClickListener("m_confirmBtn", OnSelectDifficultyUIConfirmBtnClick);
			m_selectDifficultyUI.SetButtonClickListener("m_cancelBtn", OnSelectDifficultyUICancelBtnClick);
			m_selectDifficultyUI.SetButtonClickListener("m_normalBtn", OnSelectDifficultyUINormalBtnClick);
			m_selectDifficultyUI.SetButtonClickListener("m_hardBtn", OnSelectDifficultyUIHardBtnClick);
		}
		UIUtility.SetLayerProperty(MainLayer, 100);
		UIUtility.SetLayerProperty(m_layerArray[1], 100);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			ShowOrHideLayer(_1: true, MainLayer);
			ShowOrHideLayer(_1: false, m_layerArray[1]);
			m_mainCtrl.RefreshUI(_1: true);
			PlayUIProcess(m_mainCtrl.ShowMainUI(_1: true));
		}
		else
		{
			m_mainCtrl.RefreshUI(_1: false);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void OnBackBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.ShowMainUI(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnEnterBtnClick(UIControllerBase _1)
	{
		if (CloudGalleryHelper.HasActiveLevelList())
		{
			EnterLevelListUI(_1: false);
		}
		else
		{
			ShowSelectDifficultyUI();
		}
	}

	private void OnEquipBtnClick(UIControllerBase _1)
	{
		EquipSeparatorMainUITask.StartUITask(OperationalActivityType.OperationalActivityType_CloudGallery, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnScoreBonusBtnClick(UIControllerBase _1)
	{
		m_extraScoreActorListUI.RefreshUI();
		PlayUIProcess(m_extraScoreActorListUI.ShowMainUI(_1: true));
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_CloudGallery);
	}

	private void OnRewardBtnClick(int _1, GameObject _1)
	{
		if (!CloudGalleryHelper.CanGetReward(_1))
		{
			int num = CloudGalleryHelper.GetEntryInfo().ScoreRewardIdList.IndexOf(_1);
			if (!CloudGalleryHelper.HasPassedHardMode() && num >= CloudGalleryHelper.FirstRewardIdAfterPassHardMode())
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CloudGalleryNotPassHardTip);
				return;
			}
			ConfigDataCloudGalleryScoreRewardInfo configDataCloudGalleryScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(_1);
			ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(configDataCloudGalleryScoreRewardInfo.RewardGroupId);
			ItemInfo itemInfo = null;
			itemInfo = ((configDataDropGroupInfo.ConstantDropIds.Count <= 0) ? ConfigDataLoader.Instance.GetConfigDataRandomDropRewardInfo(configDataDropGroupInfo.RandomDropIds.get_Item(0)).ShowItems.get_Item(0) : ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(configDataDropGroupInfo.ConstantDropIds.get_Item(0)).DropRewards.get_Item(0));
			CommonUITask.Instance.ShowItemDescView(itemInfo.ItemType, itemInfo.ItemId, _1);
			return;
		}
		new CloudGalleryReceiveScoreRewardsReqNetTask(_1).Send((CloudGalleryReceiveScoreRewardsReqNetTask cloudGalleryReceiveScoreRewardsReqNetTask) =>
		{
			if (cloudGalleryReceiveScoreRewardsReqNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(cloudGalleryReceiveScoreRewardsReqNetTask.m_rewardItems);
				StartUpdatePipeLine();
			}
		});
	}

	private void OnEventBtnClick()
	{
		DialogUITask.StartDialogUITask(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_CloudGalleryEventDialogId));
	}

	private void OnSelectDifficultyUIBackBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_selectDifficultyUI.ShowMainUI(_1: false));
	}

	private void OnSelectDifficultyUIConfirmBtnClick(UIControllerBase _1)
	{
		InitTargetDifficultyBattle((bool flag) =>
		{
			if (flag)
			{
				EnterLevelListUI(_1: true);
			}
		});
	}

	private void OnSelectDifficultyUICancelBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_selectDifficultyUI.ShowMainUI(_1: false));
	}

	private void OnSelectDifficultyUINormalBtnClick(UIControllerBase _1)
	{
		m_selectDifficultyUI.SetDifficulty(CloudGalleryDifficultyType.CloudGalleryDifficultyType_Normal);
	}

	private void OnSelectDifficultyUIHardBtnClick(UIControllerBase _1)
	{
		m_selectDifficultyUI.SetDifficulty(CloudGalleryDifficultyType.CloudGalleryDifficultyType_Hard);
	}

	private void OnExtraScoreActorListBgBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_extraScoreActorListUI.ShowMainUI(_1: false));
	}

	private void ShowSelectDifficultyUI()
	{
		ShowOrHideLayer(_1: true, m_layerArray[1]);
		m_selectDifficultyUI.RefreshUI();
		PlayUIProcess(m_selectDifficultyUI.ShowMainUI(_1: true));
	}

	private void InitTargetDifficultyBattle(Action<bool> _1)
	{
		ConfigDataCloudGalleryDifficultyInfo currentActivityDifficultyInfo = CloudGalleryHelper.GetCurrentActivityDifficultyInfo(m_selectDifficultyUI.m_selectHardDifficulty);
		if (currentActivityDifficultyInfo == null)
		{
			Debug.LogError("selectedDifficultyConfig==null");
			if (_1 != null)
			{
				_1(obj: false);
			}
			return;
		}
		new CloudGalleryBattleInitReqNetTask(currentActivityDifficultyInfo.ID).Send((CloudGalleryBattleInitReqNetTask cloudGalleryBattleInitReqNetTask) =>
		{
			if (_1 != null)
			{
				_1(cloudGalleryBattleInitReqNetTask.Result == 0);
			}
		});
	}

	private void EnterLevelListUI(bool _1)
	{
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, () =>
		{
			CloudGalleryLevelListUITask.StartUITask(m_currIntent, _1, (bool flag) =>
			{
				if (flag)
				{
					Pause();
				}
				LoadingUITask.StopLoadingUITask();
			});
		});
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_HuanHaiMiCheng");
	}
}
