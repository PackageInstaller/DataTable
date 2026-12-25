using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ComposeQualityChooseUIController : UIControllerBase
{
	public Action<bool, bool, bool> EventOnSelect;

	private bool m_isSsrSel;

	private bool m_isRSel;

	private bool m_isSRSel;

	[AutoBind("./Detail/ToggleGroup/RToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_rToggleEx;

	[AutoBind("./Detail/ToggleGroup/SRToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_srToggleEx;

	[AutoBind("./Detail/ToggleGroup/SSRToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_ssrToggleEx;

	[AutoBind("./Detail/PutInValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_putValueText;

	[AutoBind("./Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGButton;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelUICtrl;

	public void ShowView(int p1)
	{
		m_panelUICtrl.SetToUIStateExtra("Show");
		m_putValueText.text = p1.ToString();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cancelButton.OnClick.AddListener(OnCloseCb);
		m_blackBGButton.onClick.AddListener(OnCloseCb);
		m_confirmButton.onClick.AddListener(OnConfirmCb);
		m_ssrToggleEx.onValueChanged.AddListener(OnSSRToggleChg);
		m_rToggleEx.onValueChanged.AddListener(OnRToggleChg);
		m_srToggleEx.onValueChanged.AddListener(OnSRToggleChg);
	}

	private void OnCloseCb()
	{
		m_panelUICtrl.SetToUIStateExtra("Close");
	}

	private void OnConfirmCb()
	{
		m_panelUICtrl.SetToUIStateExtra("Close");
		if (EventOnSelect != null)
		{
			EventOnSelect(m_isRSel, m_isSRSel, m_isSsrSel);
		}
	}

	private void OnSSRToggleChg(bool p1)
	{
		m_isSsrSel = p1;
	}

	private void OnRToggleChg(bool p1)
	{
		m_isRSel = p1;
	}

	private void OnSRToggleChg(bool p1)
	{
		m_isSRSel = p1;
	}
}
