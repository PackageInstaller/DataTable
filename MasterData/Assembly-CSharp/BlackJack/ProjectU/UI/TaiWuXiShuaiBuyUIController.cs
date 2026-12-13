using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiBuyUIController : UIControllerBase
{
	private const string StateShow = "Show";

	private const string StateClose = "Close";

	private readonly TaiWuXiShuaiBuyPanelUIController[] m_panelCtrls = new TaiWuXiShuaiBuyPanelUIController[2];

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgButton;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/LeftPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPanel;

	[AutoBind("./Detail/RightPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPanel;

	[AutoBind("./Detail/PlayerCurrency/Energy/ClickAreaButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_currencyButton;

	[AutoBind("./Detail/PlayerCurrency/Energy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currencyText;

	[AutoBind("./Detail/PlayerCurrency/Energy/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyIcon;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		EnsurePanelControllers();
	}

	public void UpdateInfo(int _1, IReadOnlyList<ConfigDataTaiWuXiShuaiToolInfo> _1, IReadOnlyDictionary<int, int> _1, IReadOnlyDictionary<int, bool> _1)
	{
		EnsurePanelControllers();
		RefreshCurrency(_1);
		RefreshPanel(_1, 0, _1, _1, _1);
		RefreshPanel(_1, 1, _1, _1, _1);
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		if (m_mainState == null)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainState, _1 ? "Show" : "Close", false, true));
	}

	public void SetPanelButtonClickListener(int _1, string _1, Action<UIControllerBase> _1)
	{
		TaiWuXiShuaiBuyPanelUIController panelController = GetPanelController(_1);
		if (panelController != null)
		{
			panelController.SetButtonClickListener(_1, _1);
		}
	}

	public void AddPanelInputValueChangedListener(int _1, UnityAction<string> _1)
	{
		TaiWuXiShuaiBuyPanelUIController panelController = GetPanelController(_1);
		if (panelController != null)
		{
			panelController.AddInputValueChangedListener(_1);
		}
	}

	public void RemovePanelInputValueChangedListener(int _1, UnityAction<string> _1)
	{
		TaiWuXiShuaiBuyPanelUIController panelController = GetPanelController(_1);
		if (panelController != null)
		{
			panelController.RemoveInputValueChangedListener(_1);
		}
	}

	public string GetPanelInputText(int _1)
	{
		TaiWuXiShuaiBuyPanelUIController panelController = GetPanelController(_1);
		if (!(panelController == null))
		{
			return panelController.GetInputText();
		}
		return string.Empty;
	}

	private void RefreshCurrency(int _1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			if (m_currencyText != null)
			{
				m_currencyText.text = "0";
			}
			if (m_currencyIcon != null)
			{
				m_currencyIcon.sprite = null;
			}
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTaiWuXiShuaiEntryInfo.CurrencyItemId);
		if (m_currencyText != null)
		{
			m_currencyText.text = TaiWuXiShuaiViewDataUtility.GetCurrencyCount(_1).ToString();
		}
		if (m_currencyIcon != null)
		{
			m_currencyIcon.sprite = ((configDataItemInfo == null) ? null : AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		}
	}

	private void RefreshPanel(int _1, int _1, IReadOnlyList<ConfigDataTaiWuXiShuaiToolInfo> _1, IReadOnlyDictionary<int, int> _1, IReadOnlyDictionary<int, bool> _1)
	{
		TaiWuXiShuaiBuyPanelUIController panelController = GetPanelController(_1);
		if (!(panelController == null))
		{
			ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ((_1 != null && _1 >= 0 && _1 < _1.Count) ? _1.get_Item(_1) : null);
			int num = 1;
			bool value = false;
			if (configDataTaiWuXiShuaiToolInfo != null && _1 != null && _1.TryGetValue(configDataTaiWuXiShuaiToolInfo.ID, out var value2))
			{
				num = value2;
			}
			if (configDataTaiWuXiShuaiToolInfo != null)
			{
				_1?.TryGetValue(configDataTaiWuXiShuaiToolInfo.ID, out value);
			}
			panelController.Refresh(_1, configDataTaiWuXiShuaiToolInfo, num, value);
		}
	}

	private TaiWuXiShuaiBuyPanelUIController GetPanelController(int _1)
	{
		EnsurePanelControllers();
		if (_1 < 0 || _1 >= m_panelCtrls.Length)
		{
			return null;
		}
		return m_panelCtrls[_1];
	}

	private void EnsurePanelControllers()
	{
		if (m_panelCtrls[0] == null && m_leftPanel != null)
		{
			m_panelCtrls[0] = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiBuyPanelUIController>(m_leftPanel);
		}
		if (m_panelCtrls[1] == null && m_rightPanel != null)
		{
			m_panelCtrls[1] = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiBuyPanelUIController>(m_rightPanel);
		}
	}
}
