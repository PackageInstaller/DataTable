using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuXiShuaiBuyPanelUIController : UIControllerBase
{
	private const string StateNormal = "Normal";

	private const string StateGray = "Gray";

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./ButtonGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addButton;

	[AutoBind("./ButtonGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_addButtonState;

	[AutoBind("./ButtonGroup/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_minusButton;

	[AutoBind("./ButtonGroup/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_minusButtonState;

	[AutoBind("./ButtonGroup/MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_maxButton;

	[AutoBind("./ButtonGroup/MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_maxButtonState;

	[AutoBind("./ButtonGroup/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buyButton;

	[AutoBind("./ButtonGroup/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buyButtonState;

	[AutoBind("./ButtonGroup/BuyButton/Group/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buyText;

	[AutoBind("./ButtonGroup/BuyButton/Group/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_buyIcon;

	[AutoBind("./ButtonGroup/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_inputField;

	public void Refresh(int p1, ConfigDataTaiWuXiShuaiToolInfo p2, int p3, bool p4)
	{
		bool flag = p2 != null;
		gameObject.SetActiveSafely(flag);
		if (flag)
		{
			int num = Mathf.Max(1, TaiWuXiShuaiViewDataUtility.GetToolBuyMaxCount(p1, p2));
			p3 = Mathf.Clamp(p3, 1, num);
			if (m_titleText != null)
			{
				m_titleText.text = p2.ToolName;
			}
			if (m_descText != null)
			{
				m_descText.text = p2.ToolDesc;
			}
			if (m_iconImage != null)
			{
				m_iconImage.sprite = (string.IsNullOrEmpty(p2.ToolIcon) ? null : AssetUtility.GetSprite(p2.ToolIcon));
			}
			if (m_inputField != null)
			{
				m_inputField.interactable = true;
				m_inputField.text = p3.ToString();
			}
			if (m_buyText != null)
			{
				m_buyText.text = (p2.CostItemCount * p3).ToString();
			}
			RefreshCountButtonStates(p3, num);
			ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
			ConfigDataItemInfo configDataItemInfo = ((configDataTaiWuXiShuaiEntryInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTaiWuXiShuaiEntryInfo.CurrencyItemId));
			if (m_buyIcon != null && configDataItemInfo != null)
			{
				m_buyIcon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			}
			if (m_buyButtonState != null)
			{
				m_buyButtonState.SetToUIStateExtra(p4 ? "Normal" : "Gray");
			}
		}
	}

	private void RefreshCountButtonStates(int p1, int p2)
	{
		string p3 = ((p1 > 1) ? "Normal" : "Gray");
		string p4 = ((p1 < p2) ? "Normal" : "Gray");
		if (m_minusButtonState != null)
		{
			m_minusButtonState.SetToUIStateExtra(p3);
		}
		if (m_addButtonState != null)
		{
			m_addButtonState.SetToUIStateExtra(p4);
		}
		if (m_maxButtonState != null)
		{
			m_maxButtonState.SetToUIStateExtra(p4);
		}
	}

	public void AddInputValueChangedListener(UnityAction<string> p1)
	{
		if (m_inputField != null && p1 != null)
		{
			m_inputField.onValueChanged.AddListener(p1);
		}
	}

	public void RemoveInputValueChangedListener(UnityAction<string> p1)
	{
		if (m_inputField != null && p1 != null)
		{
			m_inputField.onValueChanged.RemoveListener(p1);
		}
	}

	public string GetInputText()
	{
		if (!(m_inputField == null))
		{
			return m_inputField.text;
		}
		return string.Empty;
	}
}
