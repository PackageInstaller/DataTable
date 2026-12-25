using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RiftReviewUITask(string p1) : UITask(typeof(RiftReviewUITask).Name)
{
	private RiftReviewUIController m_mainCtrl;

	private ConfigDataRiftReviewInfo m_confRiftInfo;

	public RiftChapterDifficult m_difficult = RiftChapterDifficult.RiftChapterDifficult_Hard;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "RiftReviewUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TheShadowPrefab_ABS/TheShadowMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "RiftReviewUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RiftReviewUIController"),
			m_ctrlName = "RiftReviewUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static RiftReviewUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(RiftReviewUITask).Name);
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) as RiftReviewUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_exchangeButton", null);
			m_mainCtrl.SetButtonClickListener("m_loadoutButton", null);
			m_mainCtrl.SetButtonClickListener("m_difficultySelection", null);
			m_mainCtrl.m_enterLvCtrl.EventOnAttack = null;
			m_mainCtrl.EventOnClickHero = null;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as RiftReviewUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_exchangeButton", OnExchangeCb);
			m_mainCtrl.SetButtonClickListener("m_loadoutButton", OnEquip);
			m_mainCtrl.SetButtonClickListener("m_difficultySelection", OnHardCb);
			m_mainCtrl.m_enterLvCtrl.EventOnAttack = OnEnterSection;
			m_mainCtrl.EventOnClickHero = OnClickHero;
			m_mainCtrl.EventOnShowIndexCurrency = OnShowIndexCurrency;
		}
	}

	private void OnShowIndexCurrency(int p1)
	{
		RiftShowReward valueSafely = m_confRiftInfo.ShowReward.GetValueSafely(p1);
		if (valueSafely != null)
		{
			ItemGetApproachUITask.StartFromCurrency(ConfigDataLoader.Instance.GetConfigDataItemInfo(valueSafely.ItemId).ItemType, valueSafely.ItemId, m_currIntent);
		}
	}

	private void OnExchangeCb(UIControllerBase p1)
	{
		if (RiftReviewUtils.IsActivityOpen())
		{
			RiftReviewMissionUITask.StartUITask(MissionType.MissionType_RiftReview);
		}
	}

	private void OnEquip(UIControllerBase p1)
	{
		if (!RiftReviewUtils.IsActivityOpen())
		{
			return;
		}
		EquipSeparatorMainUITask.StartUITask(OperationalActivityType.OperationalActivityType_RiftReview, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_confRiftInfo = RiftReviewUtils.GetReviewInfo();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
			EquipSeparatorWrapper.SendEnterEquipSeparator(OperationalActivityType.OperationalActivityType_RiftReview);
			ShowHard();
		}
		m_mainCtrl.UpdateView(m_confRiftInfo, m_difficult);
		RiftReviewUtils.SetRiftDifficult((int)m_difficult);
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask((bool flag2) =>
			{
				if (flag2)
				{
					Stop();
				}
			});
		});
	}

	private void OnEnterSection(ConfigDataRiftReviewSectionInfo p1)
	{
		int p2 = 0;
		if (!GameStaticVar.gamePlayer._0024pde(p1.ID, out p2))
		{
			WorldMapUtil.HanleEnterLevelError(p2);
			return;
		}
		RifReviewSectionStartNetTask rifReviewSectionStartNetTask = new RifReviewSectionStartNetTask(p1.ID);
		rifReviewSectionStartNetTask.EventOnStop += (Task task) =>
		{
			RifReviewSectionStartNetTask rifReviewSectionStartNetTask2 = task as RifReviewSectionStartNetTask;
			if (rifReviewSectionStartNetTask2.Result == 0)
			{
				ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(p1.ID);
				ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(configDataRiftReviewSectionInfo.RiftLevelId);
				ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(configDataRiftReviewSectionInfo.DialogBeforeId);
				Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_RiftReview, configDataRiftReviewLevelInfo.BattleSceneId, configDataDialogueInfo);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(rifReviewSectionStartNetTask2.Result);
			}
		};
		rifReviewSectionStartNetTask.Start();
	}

	private void OnClickHero(int p1)
	{
		if (RiftReviewUtils.IsActivityOpen())
		{
			RiftReviewLimitedHeroDisplayUITask.StartUITask();
		}
	}

	private void OnHardCb(UIControllerBase p1)
	{
		if (RiftReviewUtils.IsActivityOpen())
		{
			RiftReviewDifficultySelectionUITask.StartUITask(m_difficult, m_difficult, OnDifficultyChange);
		}
	}

	private void ShowHard()
	{
		string value = PlayerPrefs.GetString(GameStaticVar.gamePlayer._0024qkD() + "RiftChapterDifficult");
		RiftChapterDifficult difficult = m_difficult;
		if (string.IsNullOrEmpty(value))
		{
			ConfigDataRiftReviewDifficultyInfo difficultConf = RiftReviewUtils.GetDifficultConf(RiftChapterDifficult.RiftChapterDifficult_Difficult);
			difficult = ((GameStaticVar.gamePlayer._0024wjD() < difficultConf.RecommendLevel) ? RiftChapterDifficult.RiftChapterDifficult_Hard : RiftChapterDifficult.RiftChapterDifficult_Difficult);
			PlayerPrefs.SetString(GameStaticVar.gamePlayer._0024qkD() + "RiftChapterDifficult", "1");
			PlayerPrefs.Save();
			RiftReviewDifficultySelectionUITask.StartUITask(m_difficult, difficult, OnDifficultyChange);
		}
	}

	private void OnDifficultyChange(RiftChapterDifficult p1)
	{
		m_difficult = p1;
		m_mainCtrl.m_curChapterItemCtrl = null;
		StartUpdatePipeLine();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
		int riftDifficult = RiftReviewUtils.GetRiftDifficult();
		m_difficult = ((riftDifficult <= 0) ? RiftChapterDifficult.RiftChapterDifficult_Hard : ((RiftChapterDifficult)riftDifficult));
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_BingLi");
	}
}
