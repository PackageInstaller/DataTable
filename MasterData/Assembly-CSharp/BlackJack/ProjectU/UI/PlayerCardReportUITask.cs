using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PlayerCardReportUITask(string p1) : UITask(typeof(PlayerCardReportUITask).Name)
{
	private Dictionary<CharacterShowSwitchType, bool> m_tmpDic = new Dictionary<CharacterShowSwitchType, bool>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "PlayerCardReportUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/PlayerInfoPrefab_ABS/PlayerBattleReportPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PlayerCardReportUI",
			m_attachPath = "/",
			m_ctrlName = "PlayerCardReportUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCardReportUIController")
		}
	};

	private PlayerCardReportUIController m_mainCtrl;

	private BusinessCard m_arenaInfos;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PlayerCardReportUITask StartUITask(UIIntent p1, BusinessCard p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(PlayerCardReportUITask).Name);
		uIIntentReturnable.SetParam("BusinessCard", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is PlayerCardReportUITask result))
		{
			Debug.LogError("start PlayerCardReportUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		return m_assets;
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
		UIUtility.SetLayerProperty(MainLayer, 150);
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as PlayerCardReportUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseCb);
				m_mainCtrl.SetButtonClickListener("m_button", OnShowHistoryCb);
				m_mainCtrl.EventOnSelect += PlayerInfoUIController_OnSelectedPeakArenaIndexSet;
				m_mainCtrl.SetButtonClickListener("m_zhuluToggle", OnZhuLuToggleClick);
				m_mainCtrl.SetButtonClickListener("m_heroToggle", OnHeroToggleClick);
				m_mainCtrl.EventOnCharShowSettingClick += OnHeroSettingClick;
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnSelect -= PlayerInfoUIController_OnSelectedPeakArenaIndexSet;
			m_mainCtrl.EventOnCharShowSettingClick -= OnHeroSettingClick;
		}
		base.ClearAllContextAndRes();
	}

	private void OnShowHistoryCb(UIControllerBase p1)
	{
		bool flag = m_arenaInfos.Summary._0024ZIb(PeakArenaFlag.HistoryRecord);
		string userId = m_arenaInfos.Summary.UserId;
		if (flag)
		{
			PlayerInfoUtility.OnChgClearFrameFlag(PeakArenaFlag.HistoryRecord, () =>
			{
				StartBusinessCardNetTask(userId);
			});
		}
		else
		{
			PlayerInfoUtility.OnChgSetFrameFlag(PeakArenaFlag.HistoryRecord, () =>
			{
				StartBusinessCardNetTask(userId);
			});
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.ShowHeroToggle(p1: true);
		m_mainCtrl.ShowZhuLuToggle(p1: true);
		m_mainCtrl.SetData(m_arenaInfos);
		if (!m_arenaInfos.Summary.UserId.Equals(GameStaticVar.gamePlayer._0024qkD()))
		{
			m_mainCtrl.ShowHeroToggle(p1: false);
			m_mainCtrl.SwitchAndUpdateReportUI();
		}
		else if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_PeakArena, p2: false))
		{
			m_mainCtrl.ShowZhuLuToggle(p1: false);
			m_mainCtrl.SwitchAndUpdateCharSettingUI();
		}
		else if (m_arenaInfos.CardInfo.PeakArenaInfos.Count == 0)
		{
			m_mainCtrl.ShowZhuLuToggle(p1: false);
			m_mainCtrl.SwitchAndUpdateCharSettingUI();
		}
		else
		{
			m_mainCtrl.SwitchAndUpdateReportUI();
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void OnCloseCb(UIControllerBase p1)
	{
		Stop();
	}

	private void OnZhuLuToggleClick(UIControllerBase p1)
	{
		m_mainCtrl.SwitchAndUpdateReportUI();
	}

	private void OnHeroToggleClick(UIControllerBase p1)
	{
		m_mainCtrl.SwitchAndUpdateCharSettingUI();
	}

	private void OnHeroSettingClick(PlayerCardHeroSettingItemUI p1, bool p2)
	{
		p1.SetIsShow(p2);
		if (IsNeedUpdateCharSetting())
		{
			StartUpdateCharSettingNetTask(null);
		}
	}

	private void InitIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_arenaInfos = p1.GetClassParam<BusinessCard>("BusinessCard");
		}
	}

	private void PlayerInfoUIController_OnSelectedPeakArenaIndexSet(PlayerCardReportItem2UIController p1, bool p2)
	{
		int p3 = p1.m_index;
		if (p2)
		{
			p3 = -1;
		}
		SelectedPeakArenaIndexSetNetTask selectedPeakArenaIndexSetNetTask = new SelectedPeakArenaIndexSetNetTask(p3);
		selectedPeakArenaIndexSetNetTask.EventOnStop += (Task task) =>
		{
			SelectedPeakArenaIndexSetNetTask selectedPeakArenaIndexSetNetTask2 = task as SelectedPeakArenaIndexSetNetTask;
			if (selectedPeakArenaIndexSetNetTask2.Result == 0)
			{
				StartBusinessCardNetTask(m_arenaInfos.Summary.UserId);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(selectedPeakArenaIndexSetNetTask2.Result);
			}
		};
		selectedPeakArenaIndexSetNetTask.Start();
	}

	public void StartBusinessCardNetTask(string p1)
	{
		BusinessCardGetNetTask businessCardGetNetTask = new BusinessCardGetNetTask(p1);
		businessCardGetNetTask.EventOnStop += (Task task) =>
		{
			BusinessCardGetNetTask businessCardGetNetTask2 = task as BusinessCardGetNetTask;
			if (businessCardGetNetTask2.Result == 0)
			{
				BusinessCard p2 = (m_arenaInfos = businessCardGetNetTask2.BusinessCard);
				StartUpdatePipeLine();
				Singleton<EventManager>.Instance._0024BOb(EventID.BusinessCard_InfoChg, p2);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(businessCardGetNetTask2.Result);
			}
		};
		businessCardGetNetTask.Start();
	}

	private bool IsNeedUpdateCharSetting()
	{
		if (!m_arenaInfos.Summary.UserId.Equals(GameStaticVar.gamePlayer._0024qkD()))
		{
			return false;
		}
		foreach (PlayerCardHeroSettingItemUI charSettingItemUI in m_mainCtrl.m_charSettingItemUIList)
		{
			if (GameStaticVar.gamePlayer._0024aKD(charSettingItemUI.m_characterShowSwitchType) != charSettingItemUI.m_isShow)
			{
				return true;
			}
		}
		return false;
	}

	private void StartUpdateCharSettingNetTask(Action<bool> p1)
	{
		m_tmpDic.Clear();
		foreach (PlayerCardHeroSettingItemUI charSettingItemUI in m_mainCtrl.m_charSettingItemUIList)
		{
			m_tmpDic.Add(charSettingItemUI.m_characterShowSwitchType, charSettingItemUI.m_isShow);
		}
		UpdatePlayerCharacterShowStateNetTask updatePlayerCharacterShowStateNetTask = new UpdatePlayerCharacterShowStateNetTask(m_tmpDic);
		updatePlayerCharacterShowStateNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is UpdatePlayerCharacterShowStateNetTask updatePlayerCharacterShowStateNetTask2))
			{
				if (p1 != null)
				{
					p1(obj: false);
				}
			}
			else if (updatePlayerCharacterShowStateNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(updatePlayerCharacterShowStateNetTask2.Result);
				if (p1 != null)
				{
					p1(obj: false);
				}
			}
			else if (p1 != null)
			{
				p1(obj: true);
			}
		};
		updatePlayerCharacterShowStateNetTask.Start();
	}
}
