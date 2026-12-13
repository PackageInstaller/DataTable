using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PlayerCardReportUITask(string _1) : UITask(typeof(PlayerCardReportUITask).Name)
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

	public static PlayerCardReportUITask StartUITask(UIIntent _1, BusinessCard _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(PlayerCardReportUITask).Name);
		uIIntentReturnable.SetParam("BusinessCard", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is PlayerCardReportUITask result))
		{
			Debug.LogError("start PlayerCardReportUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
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
		InitIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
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

	private void OnShowHistoryCb(UIControllerBase _1)
	{
		bool flag = m_arenaInfos.Summary._0024Tib(PeakArenaFlag.HistoryRecord);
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
		m_mainCtrl.ShowHeroToggle(_1: true);
		m_mainCtrl.ShowZhuLuToggle(_1: true);
		m_mainCtrl.SetData(m_arenaInfos);
		if (!m_arenaInfos.Summary.UserId.Equals(GameStaticVar.gamePlayer._0024ojD()))
		{
			m_mainCtrl.ShowHeroToggle(_1: false);
			m_mainCtrl.SwitchAndUpdateReportUI();
		}
		else if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_PeakArena, _1: false))
		{
			m_mainCtrl.ShowZhuLuToggle(_1: false);
			m_mainCtrl.SwitchAndUpdateCharSettingUI();
		}
		else if (m_arenaInfos.CardInfo.PeakArenaInfos.Count == 0)
		{
			m_mainCtrl.ShowZhuLuToggle(_1: false);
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

	private void OnCloseCb(UIControllerBase _1)
	{
		Stop();
	}

	private void OnZhuLuToggleClick(UIControllerBase _1)
	{
		m_mainCtrl.SwitchAndUpdateReportUI();
	}

	private void OnHeroToggleClick(UIControllerBase _1)
	{
		m_mainCtrl.SwitchAndUpdateCharSettingUI();
	}

	private void OnHeroSettingClick(PlayerCardHeroSettingItemUI _1, bool _1)
	{
		_1.SetIsShow(_1);
		if (IsNeedUpdateCharSetting())
		{
			StartUpdateCharSettingNetTask(null);
		}
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_arenaInfos = _1.GetClassParam<BusinessCard>("BusinessCard");
		}
	}

	private void PlayerInfoUIController_OnSelectedPeakArenaIndexSet(PlayerCardReportItem2UIController _1, bool _1)
	{
		int num = _1.m_index;
		if (_1)
		{
			num = -1;
		}
		SelectedPeakArenaIndexSetNetTask selectedPeakArenaIndexSetNetTask = new SelectedPeakArenaIndexSetNetTask(num);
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

	public void StartBusinessCardNetTask(string _1)
	{
		BusinessCardGetNetTask businessCardGetNetTask = new BusinessCardGetNetTask(_1);
		businessCardGetNetTask.EventOnStop += (Task task) =>
		{
			BusinessCardGetNetTask businessCardGetNetTask2 = task as BusinessCardGetNetTask;
			if (businessCardGetNetTask2.Result == 0)
			{
				BusinessCard businessCard = (m_arenaInfos = businessCardGetNetTask2.BusinessCard);
				StartUpdatePipeLine();
				Singleton<EventManager>.Instance._0024VNb(EventID.BusinessCard_InfoChg, businessCard);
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
		if (!m_arenaInfos.Summary.UserId.Equals(GameStaticVar.gamePlayer._0024ojD()))
		{
			return false;
		}
		foreach (PlayerCardHeroSettingItemUI charSettingItemUI in m_mainCtrl.m_charSettingItemUIList)
		{
			if (GameStaticVar.gamePlayer._0024yjD(charSettingItemUI.m_characterShowSwitchType) != charSettingItemUI.m_isShow)
			{
				return true;
			}
		}
		return false;
	}

	private void StartUpdateCharSettingNetTask(Action<bool> _1)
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
				if (_1 != null)
				{
					_1(obj: false);
				}
			}
			else if (updatePlayerCharacterShowStateNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(updatePlayerCharacterShowStateNetTask2.Result);
				if (_1 != null)
				{
					_1(obj: false);
				}
			}
			else if (_1 != null)
			{
				_1(obj: true);
			}
		};
		updatePlayerCharacterShowStateNetTask.Start();
	}
}
