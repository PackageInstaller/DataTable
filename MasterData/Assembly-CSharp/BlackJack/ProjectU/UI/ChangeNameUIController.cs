using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ChangeNameUIController : UIControllerBase
{
	private int m_playerNameLimit;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./QuitBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quitButton;

	[AutoBind("./MainRoot/InputField/ComfirmBtn/CostCoin", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_changeNamePriceImage;

	[AutoBind("./MainRoot/InputField/ComfirmBtn/CostNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_changeNamePriceText;

	[AutoBind("./MainRoot/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_changeNameInputField;

	[AutoBind("./MainRoot/InputField/ComfirmBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeNameBtn;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action OnEventClose;

	public event Action<string> OnEventChangeName;

	public void ShowInfo()
	{
		m_panelState.SetToUIStateExtra("Open");
		UIUtility.SetCurrencyImg(m_changeNamePriceImage, CurrencyType.CurrencyType_Crystal);
		m_changeNamePriceText.text = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_ChangeNameCostNums).ToString();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_quitButton.onClick.AddListener(OnQuitCb);
		m_changeNameBtn.onClick.AddListener(OnSureBtnCb);
		m_changeNameInputField.onEndEdit.AddListener(OnChangeNameInputField_OnEndEdit);
		SetPlayerNameLimit(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_PlayerNameMaxLength));
	}

	public void SetPlayerNameLimit(int _1)
	{
		m_changeNameInputField.characterLimit = UIUtility.GetInputFieldCharacterLimit(_1);
		m_playerNameLimit = _1;
	}

	public void OnQuitCb()
	{
		m_panelState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			m_changeNameInputField.text = string.Empty;
			if (OnEventClose != null)
			{
				OnEventClose();
			}
		});
	}

	private void OnSureBtnCb()
	{
		if (!GameStaticVar.gamePlayer._0024reD(CurrencyType.CurrencyType_Crystal, ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_ChangeNameCostNums)))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CrystalNotEnough);
			return;
		}
		string text = m_changeNameInputField.text;
		text = CommonUtility.FilterEmoji(text);
		text = CommonUtility.FilterUnvalidChar(text);
		if (!PlayerNameCheck._0024Hdb("", text, out var ))
		{
			CommonUtility.ShowErrorCodeStringInfo();
		}
		else if (OnEventChangeName != null)
		{
			OnEventChangeName(text);
		}
	}

	private void OnChangeNameInputField_OnEndEdit(string _1)
	{
		if (m_playerNameLimit > 0 && _1.Length > m_playerNameLimit)
		{
			m_changeNameInputField.text = _1.Substring(0, m_playerNameLimit);
		}
	}
}
