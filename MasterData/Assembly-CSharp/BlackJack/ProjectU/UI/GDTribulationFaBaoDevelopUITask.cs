using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;
using IngameDebugConsole;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class GDTribulationFaBaoDevelopUITask(string _1) : UITask(typeof(GDTribulationFaBaoDevelopUITask).Name)
{
	private static string ParamKey_EntryId = "EntryId";

	private GDTribulationEntryInfo m_entryInfo;

	private ConfigDataGDTribulationEntryInfo m_entryConf;

	private ConfigDataGDTribulationFaBaoSetupInfo m_fabaoSetupConf;

	private Dictionary<int, ConfigDataFaBaoLevelInfo> m_fabaoLevelInfos;

	private IFaBaoActor m_fabaoActor;

	private static int m_triggerGroupId = -1;

	private GDTribulationFaBaoDevelopUIController m_fabaoDevUICtrl;

	private GDTribulationFaBaoSkillUIController m_fabaoSkillUICtrl;

	private GDTribulationFaBaoModuleUIController m_fabaoModuleUICtrl;

	private GDTribulationFaBaoStrengthUIController m_fabaoStrengthUICtrl;

	private GDTribulationFaBaoStrengthSlideUIController m_fabaoStrengthSlideUICtrl;

	private GDTribulationFaBaoResetUIController m_fabaoResetUICtrl;

	private GDTribulationFaBaoLevelUpUIController m_fabaoLevelUpUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[7]
	{
		new LayerDesc
		{
			m_layerName = "GDTribulationFaBaoDevelopUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/MagicWeaponDevelopmentPrefab_New.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GDTribulationFaBaoSkillDescUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/InformationPanel.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GDTribulationFaBaoModuleUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/ModuleNamePanel.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GDTribulationFaBaoStrengthUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/UpgradeItemNamePanel.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GDTribulationFaBaoStrengthSlideUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/StrengThenNamePanel.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GDTribulationFaBaoResetUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/RemakeProjectSelectionUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GDTribulationFaBaoLevelUpUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/MagicWeaponLevelUpUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[7]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationFaBaoDevelopUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationFaBaoDevelopUIController"),
			m_ctrlName = "GDTribulationFaBaoDevelopUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationFaBaoSkillDescUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationFaBaoSkillUIController"),
			m_ctrlName = "GDTribulationFaBaoSkillUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationFaBaoModuleUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationFaBaoModuleUIController"),
			m_ctrlName = "GDTribulationFaBaoModuleUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationFaBaoStrengthUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationFaBaoStrengthUIController"),
			m_ctrlName = "GDTribulationFaBaoStrengthUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationFaBaoStrengthSlideUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationFaBaoStrengthSlideUIController"),
			m_ctrlName = "GDTribulationFaBaoStrengthSlideUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationFaBaoResetUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationFaBaoResetUIController"),
			m_ctrlName = "GDTribulationFaBaoResetUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationFaBaoLevelUpUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationFaBaoLevelUpUIController"),
			m_ctrlName = "GDTribulationFaBaoLevelUpUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GDTribulationFaBaoDevelopUITask StartUITask(int _1, UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GDTribulationFaBaoDevelopUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as GDTribulationFaBaoDevelopUITask;
	}

	[ConsoleMethod("fabaoLevelUp", "测试法宝升级弹窗", new string[] { })]
	public static void TestFabaoLevelUp()
	{
		(UIManager.Instance.FindUITaskWithName("GDTribulationFaBaoDevelopUITask") as GDTribulationFaBaoDevelopUITask)?.TryShowFaBaoPointDrop();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_fabaoSetupConf = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoSetupInfo(m_entryConf.FaBaoSetup);
		if (m_fabaoSetupConf != null)
		{
			UpdateFabaoActor();
		}
	}

	private void UpdateFabaoActor()
	{
		if (((GamePlayer)GameStaticVar.gamePlayer)._0024Axd(m_entryInfo.Id, out var , out var _2, out var _3))
		{
			m_fabaoActor = ((GamePlayer)GameStaticVar.gamePlayer)._0024Hwd(, _2, _3);
			m_fabaoLevelInfos = m_fabaoActor._0024Dpd().LevelInfos.ToDictionary((ConfigDataFaBaoLevelInfo configDataFaBaoLevelInfo) => configDataFaBaoLevelInfo.Level);
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_fabaoDevUICtrl = m_uiCtrlArray[0] as GDTribulationFaBaoDevelopUIController;
		if (m_fabaoDevUICtrl != null)
		{
			m_fabaoDevUICtrl.ActionOnBackBtnClick = OnBackBtnClick;
			m_fabaoDevUICtrl.ActionOnResetBtnClick = OnResetBtnClick;
			m_fabaoDevUICtrl.ActionOnMainFaBaoClick = OnMainFaBaoClick;
			m_fabaoDevUICtrl.ActionOnFaBaoModuleClick = OnFaBaoSlotModuleClick;
			m_fabaoDevUICtrl.ActionOnFaBaoStrengthClick = OnFaBaoStrengthModuleClick;
			m_fabaoDevUICtrl.ActionOnFaBaoPointItemClick = OnFaBaoPointItemClick;
			m_fabaoDevUICtrl.ActionOnFaBaoLevelUp = OnCoolDownEnd;
		}
		m_fabaoSkillUICtrl = m_uiCtrlArray[1] as GDTribulationFaBaoSkillUIController;
		if (m_fabaoSkillUICtrl != null)
		{
			m_fabaoSkillUICtrl.ActionOnBackBtnClick = OnFaBaoSkillPanelBGClick;
		}
		m_fabaoModuleUICtrl = m_uiCtrlArray[2] as GDTribulationFaBaoModuleUIController;
		if (m_fabaoModuleUICtrl != null)
		{
			m_fabaoModuleUICtrl.ActionOnBackBtnClick = OnFaBaoModuleBackBtnClick;
			m_fabaoModuleUICtrl.ActionOnActiveBtnClick = OnFaBaoModuleActiveBtnClick;
			m_fabaoModuleUICtrl.ActionOnContentLinkTextClick = OnContentLinkTextClick;
		}
		m_fabaoStrengthUICtrl = m_uiCtrlArray[3] as GDTribulationFaBaoStrengthUIController;
		if (m_fabaoStrengthUICtrl != null)
		{
			m_fabaoStrengthUICtrl.OnBgBtnClickAction = OnFaBaoStrengthPanelBGClick;
			m_fabaoStrengthUICtrl.OnUpgradeBtnClickAction = OnFaBaoStrengthPanelUpgradeBtnClick;
		}
		m_fabaoStrengthSlideUICtrl = m_uiCtrlArray[4] as GDTribulationFaBaoStrengthSlideUIController;
		if (m_fabaoStrengthSlideUICtrl != null)
		{
			m_fabaoStrengthSlideUICtrl.ActionOnConfirm = OnFaBaoStrengthPanelUpgradeBtnClick;
			m_fabaoStrengthSlideUICtrl.ActionOnClose = OnStrengthSlidePanelCloseBtnClick;
		}
		m_fabaoResetUICtrl = m_uiCtrlArray[5] as GDTribulationFaBaoResetUIController;
		if (m_fabaoResetUICtrl != null)
		{
			m_fabaoResetUICtrl.ActionOnResetBtnClick = OnResetConfirmBtnClick;
		}
		m_fabaoLevelUpUICtrl = m_uiCtrlArray[6] as GDTribulationFaBaoLevelUpUIController;
		if (m_fabaoLevelUpUICtrl != null)
		{
			m_fabaoLevelUpUICtrl.actionOnBgBtnClick = OnFaBaoLevelUpPanelBGClick;
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_fabaoDevUICtrl.ShowUI(m_entryConf, m_fabaoActor, flag);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		TryShowFaBaoPointDrop();
	}

	private void OnBackBtnClick()
	{
		m_fabaoDevUICtrl.CloseUI(() =>
		{
			ReturnPrevUITask();
			Stop();
		});
	}

	private void OnCoolDownEnd()
	{
		TryShowFaBaoPointDrop();
	}

	private void OnResetBtnClick()
	{
		if (m_layerArray[5].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[5]);
		}
		int num = 0;
		foreach (int unlockFaBaoSlotId in m_entryInfo.UnlockFaBaoSlotIds)
		{
			ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(unlockFaBaoSlotId);
			if (configDataGDTribulationFaBaoInfo != null)
			{
				num += configDataGDTribulationFaBaoInfo.StudyNeedPoints;
			}
		}
		int num2 = 0;
		foreach (KeyValuePair<int, int> strengthLevelInfo in m_entryInfo.StrengthLevelInfos)
		{
			int value = strengthLevelInfo.Value;
			for (int i = 1; i <= value; i++)
			{
				FaBaoStrengthLevelInfo strengthLevelConfig = GDTribulationMainUtil.GetStrengthLevelConfig(m_fabaoSetupConf.FaBaoStrengthIds, strengthLevelInfo.Key, i);
				if (strengthLevelConfig != null)
				{
					num2 += strengthLevelConfig.NeedPoints;
				}
			}
		}
		m_fabaoResetUICtrl.ShowUI(m_fabaoSetupConf.SlotPointItemId, num, m_fabaoSetupConf.StrengthPointItemId, num2);
	}

	private void OnFaBaoSkillPanelBGClick()
	{
		m_fabaoSkillUICtrl.ClosePanel();
	}

	private void OnFaBaoModuleBackBtnClick()
	{
		m_fabaoModuleUICtrl.ClosePanel();
	}

	private void OnFaBaoModuleActiveBtnClick(int _1)
	{
		UnlockFaBaoModule(_1);
	}

	private void OnContentLinkTextClick(string _1, string _1, GameObject _1)
	{
		UIUtility.OnContentLinkTextClick(_1, _1, _1, _1: false);
	}

	private void OnMainFaBaoClick()
	{
		int key = m_entryInfo._0024wib();
		if (m_fabaoLevelInfos.ContainsKey(key))
		{
			if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_layerArray[1]);
			}
			ConfigDataFaBaoLevelInfo configDataFaBaoLevelInfo = m_fabaoLevelInfos.get_Item(key);
			ConfigDataFaBaoInfo configDataFaBaoInfo = m_fabaoActor?._0024Dpd();
			m_fabaoSkillUICtrl.ShowPanel(m_entryConf.ID, configDataFaBaoLevelInfo.SkillId, configDataFaBaoInfo, m_entryInfo.UnlockFaBaoSlotIds);
		}
	}

	private void OnFaBaoSlotModuleClick(int _1)
	{
		if (m_layerArray[2].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[2]);
		}
		m_fabaoModuleUICtrl.ShowModuleDescPanel(_1, m_entryInfo.UnlockFaBaoSlotIds.Contains(_1), m_fabaoSetupConf.SlotPointItemId);
	}

	private void OnFaBaoStrengthModuleClick(int _1)
	{
		ShowStrengthModule(_1);
	}

	private void ShowStrengthModule(int _1, bool _1 = true)
	{
		ConfigDataGDTribulationFabaoStrengthInfo configDataGDTribulationFabaoStrengthInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFabaoStrengthInfo(_1);
		if (configDataGDTribulationFabaoStrengthInfo.SType == GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_SlotLevel)
		{
			if (m_layerArray[4].State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_layerArray[4]);
			}
			m_fabaoStrengthSlideUICtrl.ShowUI(m_entryInfo.Id, _1, m_fabaoSetupConf.StrengthPointItemId, _1);
			return;
		}
		if (m_layerArray[3].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[3]);
		}
		m_entryInfo.StrengthLevelInfos.TryGetValue((int)configDataGDTribulationFabaoStrengthInfo.SType, out var value);
		m_fabaoStrengthUICtrl.ShowUI(m_entryConf.ID, _1, value, m_fabaoSetupConf.StrengthPointItemId, _1);
	}

	private void OnFaBaoStrengthPanelBGClick()
	{
		m_fabaoStrengthUICtrl.CloseUI();
	}

	private void OnStrengthSlidePanelCloseBtnClick()
	{
		m_fabaoStrengthSlideUICtrl.CloseUI();
	}

	private void OnFaBaoStrengthPanelUpgradeBtnClick(int _1, int _1, int _1)
	{
		new GDTribulationFaBaoStrengthNetTask(m_entryInfo.Id, _1, _1).Send((GDTribulationFaBaoStrengthNetTask gDTribulationFaBaoStrengthNetTask) =>
		{
			if (gDTribulationFaBaoStrengthNetTask.Result == 0)
			{
				StartUpdatePipeLine(CurrentIntent, _1: false, _1: false, _1: true, (bool flag) =>
				{
					if (flag)
					{
						ShowStrengthModule(_1, _1: false);
						m_fabaoDevUICtrl.ShowStrengthAnim(_1);
					}
				});
			}
		});
	}

	private void OnFaBaoPointItemClick(ItemType _1, int _1)
	{
		ItemGetApproachUITask.StartUITask(_1, _1, CurrentIntent);
	}

	private void UnlockFaBaoModule(int _1)
	{
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024iUD(m_entryInfo.Id, _1, out _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		new GDTribulationFaBaoUnlockNetTask(m_entryInfo.Id, _1).Send((GDTribulationFaBaoUnlockNetTask gDTribulationFaBaoUnlockNetTask) =>
		{
			if (gDTribulationFaBaoUnlockNetTask.Result == 0)
			{
				m_fabaoModuleUICtrl.ClosePanel(() =>
				{
					StartUpdatePipeLine(CurrentIntent, _1: false, _1: false, _1: true, (bool flag) =>
					{
						if (flag)
						{
							m_fabaoDevUICtrl.ShowModuleUnlockAnim(_1);
						}
					});
				});
			}
		});
	}

	public void OnResetConfirmBtnClick(int _1)
	{
		new GDTribulationFaBaoResetNetTask(m_entryInfo.Id, _1).Send((GDTribulationFaBaoResetNetTask gDTribulationFaBaoResetNetTask) =>
		{
			if (gDTribulationFaBaoResetNetTask.Result == 0)
			{
				m_fabaoResetUICtrl.CloseUI();
				StartUpdatePipeLine(CurrentIntent);
			}
		});
	}

	public void TryShowFaBaoPointDrop()
	{
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			Singleton<EventManager>.Instance._0024tNb<int>(EventID.GuideStepGroupFinished, OnGuideStepGroupFinished);
			Singleton<EventManager>.Instance._0024QNb<int>(EventID.GuideStepGroupFinished, OnGuideStepGroupFinished);
		}
		else
		{
			OnGuideStepGroupFinished(m_triggerGroupId);
		}
	}

	private void OnGuideStepGroupFinished(int _1)
	{
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.GuideStepGroupFinished, OnGuideStepGroupFinished);
		if (!GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_GDTribulationFaBao, m_entryInfo.Id, out var _2) || _2 < m_entryInfo._0024wib())
		{
			GameStaticVar.gamePlayer._0024zzd(GameFunctionType.GameFunctionType_GDTribulationFaBao, m_entryInfo.Id);
			GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_GDTribulationFaBao, m_entryInfo.Id, m_entryInfo._0024wib());
			UpdateFabaoActor();
			ShowOrHideLayer(_1: true, m_layerArray[6]);
			m_fabaoLevelUpUICtrl.ShowUI(m_entryConf.ID, m_fabaoActor);
		}
	}

	private void OnFaBaoLevelUpPanelBGClick()
	{
		m_fabaoLevelUpUICtrl.CloseUI((bool flag) =>
		{
			if (flag)
			{
				ShowOrHideLayer(_1: false, m_layerArray[6]);
				StartUpdatePipeLine(CurrentIntent);
			}
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			int structParam = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
			m_entryConf = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(structParam);
			m_entryInfo = GameStaticVar.gamePlayer._0024xWd(structParam);
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_DaTiQin_YuanChuangQu");
	}
}
