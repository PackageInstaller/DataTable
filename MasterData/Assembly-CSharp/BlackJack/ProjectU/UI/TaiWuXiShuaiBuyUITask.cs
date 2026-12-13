using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.Events;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiBuyUITask(string _1) : UITask(_1)
{
	private const string ParamEntryId = "EntryId";

	private const string ParamSelectedToolId = "SelectedToolId";

	private const string ParamActionOnBuySuccess = "ActionOnBuySuccess";

	private int m_entryId;

	private int m_selectedToolId;

	private Action m_actionOnBuySuccess;

	private TaiWuXiShuaiBuyUIController m_mainCtrl;

	private bool m_isRefreshingView;

	private readonly List<ConfigDataTaiWuXiShuaiToolInfo> m_toolConfigs = new List<ConfigDataTaiWuXiShuaiToolInfo>();

	private readonly Dictionary<int, int> m_buyCounts = new Dictionary<int, int>();

	private readonly Dictionary<int, bool> m_canBuyStates = new Dictionary<int, bool>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TaiWuXiShuaiBuyLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB72TaiWuPrefab_ABS/OB72TaiWuBuyUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TaiWuXiShuaiBuyLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TaiWuXiShuaiBuyUIController"),
			m_ctrlName = "TaiWuXiShuaiBuyUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static TaiWuXiShuaiBuyUITask StartUITask(int _1, UIIntent _1, int _1 = 0, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(TaiWuXiShuaiBuyUITask).Name);
		uIIntentReturnable.SetParam("EntryId", _1);
		uIIntentReturnable.SetParam("SelectedToolId", _1);
		uIIntentReturnable.SetParam("ActionOnBuySuccess", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as TaiWuXiShuaiBuyUITask;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (CurrentIntent is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
			m_selectedToolId = uIIntentCustom.GetStructParam<int>("SelectedToolId");
			m_actionOnBuySuccess = uIIntentCustom.GetClassParam<Action>("ActionOnBuySuccess");
			RefreshToolConfigs();
			ResetBuyCounts();
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as TaiWuXiShuaiBuyUIController;
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.SetButtonClickListener("m_bgButton", OnCloseClick);
			m_mainCtrl.SetButtonClickListener("m_currencyButton", OnCurrencyClick);
			BindPanelEvents(0, OnLeftAddClick, OnLeftMinusClick, OnLeftMaxClick, OnLeftBuyClick, OnLeftInputValueChanged);
			BindPanelEvents(1, OnRightAddClick, OnRightMinusClick, OnRightMaxClick, OnRightBuyClick, OnRightInputValueChanged);
		}
	}

	protected override void UpdateView()
	{
		RefreshCanBuyStates();
		m_isRefreshingView = true;
		try
		{
			m_mainCtrl?.UpdateInfo(m_entryId, m_toolConfigs, m_buyCounts, m_canBuyStates);
		}
		finally
		{
			m_isRefreshingView = false;
		}
		if (m_mainCtrl != null && (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume))
		{
			UIProcess uIProcess = m_mainCtrl.CreateUIProcess(_1: true);
			if (uIProcess != null)
			{
				PlayUIProcess(uIProcess);
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_bgButton", null);
			m_mainCtrl.SetButtonClickListener("m_currencyButton", null);
			UnbindPanelEvents(0, OnLeftInputValueChanged);
			UnbindPanelEvents(1, OnRightInputValueChanged);
		}
		m_actionOnBuySuccess = null;
		base.ClearAllContextAndRes();
	}

	private void BindPanelEvents(int _1, Action<UIControllerBase> _1, Action<UIControllerBase> _1, Action<UIControllerBase> _1, Action<UIControllerBase> _1, UnityAction<string> _1)
	{
		m_mainCtrl.SetPanelButtonClickListener(_1, "m_addButton", _1);
		m_mainCtrl.SetPanelButtonClickListener(_1, "m_minusButton", _1);
		m_mainCtrl.SetPanelButtonClickListener(_1, "m_maxButton", _1);
		m_mainCtrl.SetPanelButtonClickListener(_1, "m_buyButton", _1);
		m_mainCtrl.AddPanelInputValueChangedListener(_1, _1);
	}

	private void UnbindPanelEvents(int _1, UnityAction<string> _1)
	{
		m_mainCtrl.SetPanelButtonClickListener(_1, "m_addButton", null);
		m_mainCtrl.SetPanelButtonClickListener(_1, "m_minusButton", null);
		m_mainCtrl.SetPanelButtonClickListener(_1, "m_maxButton", null);
		m_mainCtrl.SetPanelButtonClickListener(_1, "m_buyButton", null);
		m_mainCtrl.RemovePanelInputValueChangedListener(_1, _1);
	}

	private void OnCloseClick(UIControllerBase _1)
	{
		UIProcess uIProcess = ((m_mainCtrl == null) ? null : m_mainCtrl.CreateUIProcess(_1: false));
		if (uIProcess == null)
		{
			Pause();
			return;
		}
		PlayUIProcess(uIProcess, _1: true, delegate
		{
			Pause();
		});
	}

	private void OnCurrencyClick(UIControllerBase _1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(m_entryId);
		if (configDataTaiWuXiShuaiEntryInfo != null && configDataTaiWuXiShuaiEntryInfo.CurrencyItemId > 0 && !(m_mainCtrl == null) && !(m_mainCtrl.m_currencyButton == null))
		{
			ItemGetApproachUITask.StartUITask(ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTaiWuXiShuaiEntryInfo.CurrencyItemId)?.ItemType ?? ItemType.ItemType_Item, configDataTaiWuXiShuaiEntryInfo.CurrencyItemId, CurrentIntent);
		}
	}

	private void OnLeftAddClick(UIControllerBase _1)
	{
		AddCount(0, 1);
	}

	private void OnLeftMinusClick(UIControllerBase _1)
	{
		AddCount(0, -1);
	}

	private void OnLeftMaxClick(UIControllerBase _1)
	{
		SetMaxCount(0);
	}

	private void OnLeftBuyClick(UIControllerBase _1)
	{
		BuyTool(0);
	}

	private void OnRightAddClick(UIControllerBase _1)
	{
		AddCount(1, 1);
	}

	private void OnRightMinusClick(UIControllerBase _1)
	{
		AddCount(1, -1);
	}

	private void OnRightMaxClick(UIControllerBase _1)
	{
		SetMaxCount(1);
	}

	private void OnRightBuyClick(UIControllerBase _1)
	{
		BuyTool(1);
	}

	private void OnLeftInputValueChanged(string _1)
	{
		OnInputValueChanged(0, _1);
	}

	private void OnRightInputValueChanged(string _1)
	{
		OnInputValueChanged(1, _1);
	}

	private void OnInputValueChanged(int _1, string _1)
	{
		if (!m_isRefreshingView)
		{
			SetInputCount(_1, _1, _1: false);
		}
	}

	private void AddCount(int _1, int _1)
	{
		ConfigDataTaiWuXiShuaiToolInfo toolConfig = GetToolConfig(_1);
		if (toolConfig != null)
		{
			int val = Math.Max(1, TaiWuXiShuaiViewDataUtility.GetToolBuyMaxCount(m_entryId, toolConfig));
			m_buyCounts.set_Item(toolConfig.ID, Math.Max(1, Math.Min(val, GetBuyCount(toolConfig.ID) + _1)));
			UpdateView();
		}
	}

	private void SetMaxCount(int _1)
	{
		ConfigDataTaiWuXiShuaiToolInfo toolConfig = GetToolConfig(_1);
		if (toolConfig != null)
		{
			m_buyCounts.set_Item(toolConfig.ID, Math.Max(1, TaiWuXiShuaiViewDataUtility.GetToolBuyMaxCount(m_entryId, toolConfig)));
			UpdateView();
		}
	}

	private bool SetInputCount(int _1, string _1, bool _1)
	{
		ConfigDataTaiWuXiShuaiToolInfo toolConfig = GetToolConfig(_1);
		if (toolConfig == null)
		{
			return false;
		}
		int result = 1;
		if (string.IsNullOrEmpty(_1))
		{
			m_buyCounts.set_Item(toolConfig.ID, 1);
			UpdateView();
			return true;
		}
		if (!int.TryParse(_1, out result))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(16181, TipWindowUITask.TipType.Normal);
			}
			UpdateView();
			return false;
		}
		int val = Math.Max(1, TaiWuXiShuaiViewDataUtility.GetToolBuyMaxCount(m_entryId, toolConfig));
		m_buyCounts.set_Item(toolConfig.ID, Math.Max(1, Math.Min(val, result)));
		UpdateView();
		return true;
	}

	private void BuyTool(int _1)
	{
		if (!SetInputCount(_1, (m_mainCtrl == null) ? string.Empty : m_mainCtrl.GetPanelInputText(_1), _1: true))
		{
			return;
		}
		ConfigDataTaiWuXiShuaiToolInfo toolCfg = GetToolConfig(_1);
		if (toolCfg == null)
		{
			return;
		}
		int buyCount = GetBuyCount(toolCfg.ID);
		if (!GameStaticVar.gamePlayer._0024vzD(m_entryId, toolCfg.ID, buyCount, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		new TaiWuXiShuaiToolBuyNetTask(m_entryId, toolCfg.ID, buyCount).Send((TaiWuXiShuaiToolBuyNetTask taiWuXiShuaiToolBuyNetTask) =>
		{
			if (taiWuXiShuaiToolBuyNetTask.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(taiWuXiShuaiToolBuyNetTask.Result, TipWindowUITask.TipType.Normal);
				UpdateView();
			}
			else
			{
				m_actionOnBuySuccess?.Invoke();
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RechargePaySuccess);
				m_buyCounts.set_Item(toolCfg.ID, 1);
				ClampBuyCounts();
				UpdateView();
			}
		});
	}

	private void ClampBuyCounts()
	{
		foreach (ConfigDataTaiWuXiShuaiToolInfo toolConfig in m_toolConfigs)
		{
			if (toolConfig != null)
			{
				int val = Math.Max(1, TaiWuXiShuaiViewDataUtility.GetToolBuyMaxCount(m_entryId, toolConfig));
				m_buyCounts.set_Item(toolConfig.ID, Math.Max(1, Math.Min(val, GetBuyCount(toolConfig.ID))));
			}
		}
	}

	private void RefreshCanBuyStates()
	{
		m_canBuyStates.Clear();
		foreach (ConfigDataTaiWuXiShuaiToolInfo toolConfig in m_toolConfigs)
		{
			if (toolConfig != null)
			{
				int buyCount = GetBuyCount(toolConfig.ID);
				m_canBuyStates.set_Item(toolConfig.ID, GameStaticVar.gamePlayer._0024vzD(m_entryId, toolConfig.ID, buyCount, out var _));
			}
		}
	}

	private int GetBuyCount(int _1)
	{
		if (!m_buyCounts.TryGetValue(_1, out var value))
		{
			return 1;
		}
		return Math.Max(1, value);
	}

	private ConfigDataTaiWuXiShuaiToolInfo GetToolConfig(int _1)
	{
		if (_1 < 0 || _1 >= m_toolConfigs.Count)
		{
			return null;
		}
		return m_toolConfigs.get_Item(_1);
	}

	private void RefreshToolConfigs()
	{
		m_toolConfigs.Clear();
		List<ConfigDataTaiWuXiShuaiToolInfo> toolConfigs = TaiWuXiShuaiViewDataUtility.GetToolConfigs();
		if (m_selectedToolId > 0)
		{
			ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = toolConfigs.Find((ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo2) => configDataTaiWuXiShuaiToolInfo2.ID == m_selectedToolId);
			if (configDataTaiWuXiShuaiToolInfo != null)
			{
				m_toolConfigs.Add(configDataTaiWuXiShuaiToolInfo);
			}
		}
		foreach (ConfigDataTaiWuXiShuaiToolInfo item in toolConfigs)
		{
			if (item != null && item.ID != m_selectedToolId)
			{
				m_toolConfigs.Add(item);
				if (m_toolConfigs.Count >= 2)
				{
					break;
				}
			}
		}
	}

	private void ResetBuyCounts()
	{
		m_buyCounts.Clear();
		foreach (ConfigDataTaiWuXiShuaiToolInfo toolConfig in m_toolConfigs)
		{
			if (toolConfig != null)
			{
				m_buyCounts.set_Item(toolConfig.ID, 1);
			}
		}
	}
}
