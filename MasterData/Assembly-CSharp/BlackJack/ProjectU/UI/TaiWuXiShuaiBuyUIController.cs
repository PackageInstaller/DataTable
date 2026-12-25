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

	public void UpdateInfo(int p1, IReadOnlyList<ConfigDataTaiWuXiShuaiToolInfo> p2, IReadOnlyDictionary<int, int> p3, IReadOnlyDictionary<int, bool> p4)
	{
		EnsurePanelControllers();
		RefreshCurrency(p1);
		RefreshPanel(p1, 0, p2, p3, p4);
		RefreshPanel(p1, 1, p2, p3, p4);
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		if (m_mainState == null)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainState, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void SetPanelButtonClickListener(int p1, string p2, Action<UIControllerBase> p3)
	{
		TaiWuXiShuaiBuyPanelUIController panelController = GetPanelController(p1);
		if (panelController != null)
		{
			panelController.SetButtonClickListener(p2, p3);
		}
	}

	public void AddPanelInputValueChangedListener(int p1, UnityAction<string> p2)
	{
		TaiWuXiShuaiBuyPanelUIController panelController = GetPanelController(p1);
		if (panelController != null)
		{
			panelController.AddInputValueChangedListener(p2);
		}
	}

	public void RemovePanelInputValueChangedListener(int p1, UnityAction<string> p2)
	{
		TaiWuXiShuaiBuyPanelUIController panelController = GetPanelController(p1);
		if (panelController != null)
		{
			panelController.RemoveInputValueChangedListener(p2);
		}
	}

	public string GetPanelInputText(int p1)
	{
		TaiWuXiShuaiBuyPanelUIController panelController = GetPanelController(p1);
		if (!(panelController == null))
		{
			return panelController.GetInputText();
		}
		return string.Empty;
	}

	private void RefreshCurrency(int p1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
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
			m_currencyText.text = TaiWuXiShuaiViewDataUtility.GetCurrencyCount(p1).ToString();
		}
		if (m_currencyIcon != null)
		{
			m_currencyIcon.sprite = ((configDataItemInfo == null) ? null : AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		}
	}

	private void RefreshPanel(int p1, int p2, IReadOnlyList<ConfigDataTaiWuXiShuaiToolInfo> p3, IReadOnlyDictionary<int, int> p4, IReadOnlyDictionary<int, bool> p5)
	{
		TaiWuXiShuaiBuyPanelUIController panelController = GetPanelController(p2);
		if (!(panelController == null))
		{
			ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ((p3 != null && p2 >= 0 && p2 < p3.Count) ? p3.get_Item(p2) : null);
			int p6 = 1;
			bool value = false;
			if (configDataTaiWuXiShuaiToolInfo != null && p4 != null && p4.TryGetValue(configDataTaiWuXiShuaiToolInfo.ID, out var value2))
			{
				p6 = value2;
			}
			if (configDataTaiWuXiShuaiToolInfo != null)
			{
				p5?.TryGetValue(configDataTaiWuXiShuaiToolInfo.ID, out value);
			}
			panelController.Refresh(p1, configDataTaiWuXiShuaiToolInfo, p6, value);
		}
	}

	private TaiWuXiShuaiBuyPanelUIController GetPanelController(int p1)
	{
		EnsurePanelControllers();
		if (p1 < 0 || p1 >= m_panelCtrls.Length)
		{
			return null;
		}
		return m_panelCtrls[p1];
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
