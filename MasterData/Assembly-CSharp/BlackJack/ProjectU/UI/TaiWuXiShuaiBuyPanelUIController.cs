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

	public void Refresh(int _1, ConfigDataTaiWuXiShuaiToolInfo _1, int _1, bool _1)
	{
		bool flag = _1 != null;
		gameObject.SetActiveSafely(flag);
		if (flag)
		{
			int num = Mathf.Max(1, TaiWuXiShuaiViewDataUtility.GetToolBuyMaxCount(_1, _1));
			_1 = Mathf.Clamp(_1, 1, num);
			if (m_titleText != null)
			{
				m_titleText.text = _1.ToolName;
			}
			if (m_descText != null)
			{
				m_descText.text = _1.ToolDesc;
			}
			if (m_iconImage != null)
			{
				m_iconImage.sprite = (string.IsNullOrEmpty(_1.ToolIcon) ? null : AssetUtility.GetSprite(_1.ToolIcon));
			}
			if (m_inputField != null)
			{
				m_inputField.interactable = true;
				m_inputField.text = _1.ToString();
			}
			if (m_buyText != null)
			{
				m_buyText.text = (_1.CostItemCount * _1).ToString();
			}
			RefreshCountButtonStates(_1, num);
			ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
			ConfigDataItemInfo configDataItemInfo = ((configDataTaiWuXiShuaiEntryInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTaiWuXiShuaiEntryInfo.CurrencyItemId));
			if (m_buyIcon != null && configDataItemInfo != null)
			{
				m_buyIcon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			}
			if (m_buyButtonState != null)
			{
				m_buyButtonState.SetToUIStateExtra(_1 ? "Normal" : "Gray");
			}
		}
	}

	private void RefreshCountButtonStates(int _1, int _1)
	{
		string text = ((_1 > 1) ? "Normal" : "Gray");
		string text2 = ((_1 < _1) ? "Normal" : "Gray");
		if (m_minusButtonState != null)
		{
			m_minusButtonState.SetToUIStateExtra(text);
		}
		if (m_addButtonState != null)
		{
			m_addButtonState.SetToUIStateExtra(text2);
		}
		if (m_maxButtonState != null)
		{
			m_maxButtonState.SetToUIStateExtra(text2);
		}
	}

	public void AddInputValueChangedListener(UnityAction<string> _1)
	{
		if (m_inputField != null && _1 != null)
		{
			m_inputField.onValueChanged.AddListener(_1);
		}
	}

	public void RemoveInputValueChangedListener(UnityAction<string> _1)
	{
		if (m_inputField != null && _1 != null)
		{
			m_inputField.onValueChanged.RemoveListener(_1);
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
