using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class EightDiagramUITask(string p1) : UITask(typeof(EightDiagramUITask).Name)
{
	private ConfigDataEightDiagramEntryInfo m_entryInfo;

	private EightDiagramUIController m_mainCtrl;

	public EightDiagramEnterLvCtrl m_enterLvCtrl;

	private EightDiagramUISceneController m_sceneCtrl;

	private UnitySceneLayer m_unitySceneLayer;

	private PlayerCurrencyUIController m_playerCurrency;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[3]
	{
		new LayerDesc
		{
			m_layerName = "EightDiagramUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/EightDiagramPrefab_ABS/EightDiagramMainUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "EightDiagramEnterLvUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/EightDiagramPrefab_ABS/EightDiagramStageInfoUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "EightDiagramUI3DUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/EightDiagramPrefab_ABS/EightDiagramHero3DPrefab.prefab",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[4]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "EightDiagramUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EightDiagramUIController"),
			m_ctrlName = "EightDiagramUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "EightDiagramEnterLvUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EightDiagramEnterLvCtrl"),
			m_ctrlName = "EightDiagramEnterLvCtrl"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "EightDiagramUI3DUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EightDiagramUISceneController"),
			m_ctrlName = "EightDiagramUISceneController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "EightDiagramUI",
			m_attachPath = "./ZongPanel/PlayerCurrencyPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController"),
			m_ctrlName = "PlayerCurrencyUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static EightDiagramUITask StartUITask(UIIntent p1, Action p2)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(EightDiagramUITask).Name);
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) as EightDiagramUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		WorldMapUtil.HideScene();
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		ShowOrHideLayer(p1: true, m_layerArray[2]);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", null);
		}
		WorldMapUtil.ShowScene();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as EightDiagramUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_achievementButton", OnShowRewardCb);
			m_mainCtrl.SetButtonClickListener("m_limitBattleAssistButton", OnFazhengCb);
			m_mainCtrl.SetButtonClickListener("m_loadoutButton", OnEquip);
			m_mainCtrl.SetButtonClickListener("m_doorButton", OnDoorCb);
			m_mainCtrl.EventOnBattleClick = EventOnBattleClick;
			m_mainCtrl.EventOnAssisClick = EventOnAssistClick;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_enterLvCtrl = m_uiCtrlArray[1] as EightDiagramEnterLvCtrl;
			m_enterLvCtrl.SetButtonClickListener("m_attackButton", OnEnterBack);
			m_enterLvCtrl.SetButtonClickListener("m_resetButton", OnResetBack);
			m_enterLvCtrl.SetButtonClickListener("m_blackBGButton", OnEnterClose);
		}
		if (m_layerArray.Length > 2)
		{
			m_sceneCtrl = m_uiCtrlArray[2] as EightDiagramUISceneController;
			m_sceneCtrl.Init(m_entryInfo);
			ShowOrHideLayer(p1: true, m_layerArray[2]);
		}
		m_playerCurrency = m_uiCtrlArray[3] as PlayerCurrencyUIController;
		if (null != m_playerCurrency)
		{
			m_playerCurrency.InitCurrencyInfo(ShowCurrencyType.Energy);
			m_playerCurrency.UpdatePlayerResource();
		}
	}

	private void EventOnAssistClick(EightDiagramItemUICtrl p1)
	{
		EightDiagramDetailUITask.StartUITask(ConfigDataLoader.Instance.GetConfigDataEightDiagramAssistInfo(p1.m_assistInfo.ID), p1.m_isUsed, p1.gameObject);
	}

	private void EventOnBattleClick(ConfigDataEightDiagramLevelInfo p1)
	{
		if (EightDiagramUtils.IsActivityOpen(p1: true))
		{
			ShowOrHideLayer(p1: true, m_layerArray[1]);
			m_enterLvCtrl.ShowView(p1, EightDiagramUtils.HasPassHard(m_entryInfo));
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
			EquipSeparatorWrapper.SendEnterEquipSeparator(OperationalActivityType.OperationalActivityType_EightDiagram);
		}
		m_mainCtrl.ShowView(m_entryInfo);
		m_sceneCtrl.UpdateChars();
		if (m_enterLvCtrl.gameObject.activeInHierarchy)
		{
			m_enterLvCtrl.ShowInternal();
		}
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		m_mainCtrl.CleanCache();
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	private void OnEquip(UIControllerBase p1)
	{
		if (EightDiagramUtils.IsActivityOpen(p1: true))
		{
			EquipSeparatorMainUITask.StartUITask(OperationalActivityType.OperationalActivityType_EightDiagram, m_currIntent, (bool flag) =>
			{
				Pause();
			});
		}
	}

	private void OnDoorCb(UIControllerBase p1)
	{
		if (EightDiagramUtils.IsActivityOpen(p1: true))
		{
			ConfigDataEightDiagramLevelInfo bossConf = EightDiagramUtils.GetBossConf(m_entryInfo);
			ShowOrHideLayer(p1: true, m_layerArray[1]);
			m_enterLvCtrl.ShowView(bossConf, EightDiagramUtils.HasPassHard(m_entryInfo));
		}
	}

	private void OnShowRewardCb(UIControllerBase p1)
	{
		if (EightDiagramUtils.IsActivityOpen(p1: true))
		{
			EightDiagramRewardListUITask.StartUITask(m_currIntent);
		}
	}

	private void OnFazhengCb(UIControllerBase p1)
	{
		if (EightDiagramUtils.IsActivityOpen(p1: true))
		{
			EightDiagramLimitedDiagramUITask.StartUITask(m_currIntent);
		}
	}

	private void OnEnterBack(UIControllerBase p1)
	{
		OnEventEnterBattle(m_enterLvCtrl.m_confSection, m_enterLvCtrl.m_isHard);
	}

	private void OnResetBack(UIControllerBase p1)
	{
		MessageBox.Show(StringTableId.StringTableId_EightDiagramTip1, () =>
		{
			OnResetLevel(m_enterLvCtrl.m_confSection, m_enterLvCtrl.m_isHard);
		}, null);
	}

	protected void OnEnterClose(UIControllerBase p1)
	{
		m_enterLvCtrl.Close(() =>
		{
			ShowOrHideLayer(p1: false, m_layerArray[1]);
		});
	}

	private void OnEventEnterBattle(ConfigDataEightDiagramLevelInfo p1, bool p2)
	{
		int p3 = 0;
		if (!GameStaticVar.gamePlayer._0024rRD(p1.ID, p2, out p3))
		{
			WorldMapUtil.HanleEnterLevelError(p3);
			return;
		}
		EightDiagramStartBattleNetTask eightDiagramStartBattleNetTask = new EightDiagramStartBattleNetTask(p1.ID, p2);
		eightDiagramStartBattleNetTask.EventOnStop += (Task task) =>
		{
			EightDiagramStartBattleNetTask eightDiagramStartBattleNetTask2 = task as EightDiagramStartBattleNetTask;
			if (eightDiagramStartBattleNetTask2.Result == 0)
			{
				Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_EightDiagram, p2 ? p1.HardSceneId : p1.NormalSceneId);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(eightDiagramStartBattleNetTask2.Result);
			}
		};
		eightDiagramStartBattleNetTask.Start();
	}

	private void OnResetLevel(ConfigDataEightDiagramLevelInfo p1, bool p2)
	{
		int p3 = 0;
		if (!GameStaticVar.gamePlayer._0024RRD(p1.ID, out p3))
		{
			WorldMapUtil.HanleEnterLevelError(p3);
			return;
		}
		EightDiagramResetNetTask eightDiagramResetNetTask = new EightDiagramResetNetTask(p1.ID);
		eightDiagramResetNetTask.EventOnStop += (Task task) =>
		{
			EightDiagramResetNetTask eightDiagramResetNetTask2 = task as EightDiagramResetNetTask;
			if (eightDiagramResetNetTask2.Result == 0)
			{
				ShowOrHideLayer(p1: false, m_layerArray[1]);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(eightDiagramResetNetTask2.Result);
			}
		};
		eightDiagramResetNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
		m_entryInfo = EightDiagramUtils.GetCurEntryInfo();
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Burdened_2");
	}
}
