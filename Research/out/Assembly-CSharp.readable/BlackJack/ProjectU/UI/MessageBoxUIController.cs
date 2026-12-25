using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MessageBoxUIController : UIControllerBase
{
	public Action actionOnEnd;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_cancelBtn;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_yesBtn;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_yesBtnText;

	[AutoBind("./Detail/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_noBtn;

	[AutoBind("./Detail/ButtonGroup/CancelButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_noBtnText;

	[AutoBind("./Detail/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_contentText;

	[AutoBind("./Detail/ButtonGroup/Toggle", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleEx m_Toggle;

	[AutoBind("./Detail/ButtonGroup/Toggle/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_ToggleText;

	[AutoBind("./Detail/SlidingState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_scrolluiState;

	[AutoBind("./Detail/SlidingState/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollView;

	[AutoBind("./Detail/SlidingState/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scrolltext;

	private Action m_actionOnYesBtnClicked;

	private Action m_actionOnNoBtnClicked;

	private Action m_actionOnCancelBtnClicked;

	private Action<bool> m_actionOnToggleValueChanged;

	private bool m_cancelClickable;

	private bool m_canClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		EventTriggerListener.Get(m_cancelBtn).onClick = OnCancelBtnClicked;
		m_yesBtn.onClick.AddListener(OnYesBtnClicked);
		m_noBtn.onClick.AddListener(OnNoBtnClicked);
		m_Toggle.onValueChanged.AddListener(OnToggleValueChanged);
	}

	private void OnCancelBtnClicked(GameObject p1)
	{
		if (m_cancelClickable && m_canClick)
		{
			m_canClick = false;
			Inivoke(ref m_actionOnCancelBtnClicked);
			m_Toggle.isOn = false;
			HandleEnd();
		}
	}

	private void OnYesBtnClicked()
	{
		if (m_canClick)
		{
			m_canClick = false;
			Inivoke(ref m_actionOnYesBtnClicked);
			HandleEnd();
		}
	}

	private void OnNoBtnClicked()
	{
		if (m_canClick)
		{
			m_canClick = false;
			Inivoke(ref m_actionOnNoBtnClicked);
			if (!m_cancelClickable)
			{
				m_Toggle.isOn = false;
			}
			HandleEnd();
		}
	}

	private void HandleEnd()
	{
		m_actionOnYesBtnClicked = null;
		m_actionOnNoBtnClicked = null;
		m_actionOnCancelBtnClicked = null;
		m_actionOnToggleValueChanged = null;
		if (actionOnEnd != null)
		{
			actionOnEnd();
		}
	}

	private void OnToggleValueChanged(bool p1)
	{
		if (m_actionOnToggleValueChanged != null)
		{
			m_actionOnToggleValueChanged(p1);
		}
	}

	public void Show(MessageBoxParam p1)
	{
		Show(p1.contentStr, p1.actionOnBtn1Clicked1, p1.actionOnBtn1Clicked2, p1.actionOnBtn1Clicked3, p1.showBtns, p1.canClose, p1.actionOnToggleValueChanged, p1.toggleContentStr, p1.btnContentStr1, p1.btnContentStr2, p1.scrollView);
	}

	public void Show(string p1, Action p2, Action p3, Action p4, MessageBoxShowingBtn p5, bool p6, Action<bool> p7, string p8, string p9, string p10, bool p11)
	{
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			m_canClick = true;
		});
		Text text = null;
		if (p11)
		{
			text = m_scrolltext;
			m_scrollView.ScrollToTop();
			m_scrolluiState.SetToUIStateExtra("ScrollView", p2: true);
			m_contentText.SetActiveSafely(p2: false);
		}
		else
		{
			text = m_contentText;
			m_scrolluiState.SetToUIStateExtra("Normal", p2: true);
			m_contentText.SetActiveSafely(p2: true);
		}
		if (p1 != null && p1.Contains("\\n"))
		{
			p1 = p1.Replace("\\n", "\n");
		}
		text.text = p1;
		m_ToggleText.text = ((!string.IsNullOrEmpty(p8)) ? p8 : ConfigDataUtils._0024thb(StringTableId.StringTableId_DontShowThisLogin));
		m_yesBtnText.text = ((!string.IsNullOrEmpty(p9)) ? p9 : ConfigDataUtils._0024thb(StringTableId.StringTableId_MessageBoxSure));
		m_noBtnText.text = ((!string.IsNullOrEmpty(p10)) ? p10 : ConfigDataUtils._0024thb(StringTableId.StringTableId_MessageBoxCancel));
		m_Toggle.isOn = false;
		m_cancelClickable = (p5 == MessageBoxShowingBtn.None) | p6;
		m_yesBtn.SetActiveSafely((p5 & MessageBoxShowingBtn.Ensure) == MessageBoxShowingBtn.Ensure);
		m_noBtn.SetActiveSafely((p5 & MessageBoxShowingBtn.Cancel) == MessageBoxShowingBtn.Cancel);
		m_Toggle.SetActiveSafely((p5 & MessageBoxShowingBtn.Toggle) == MessageBoxShowingBtn.Toggle);
		m_actionOnYesBtnClicked = p2;
		m_actionOnNoBtnClicked = p3;
		m_actionOnCancelBtnClicked = p4;
		m_actionOnToggleValueChanged = p7;
	}

	public void Close(Action p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void Inivoke(ref Action p1)
	{
		if (p1 != null)
		{
			try
			{
				Action obj = p1;
				p1 = null;
				obj();
			}
			catch (Exception ex)
			{
				Debug.LogError(ex);
			}
		}
	}

	private void Inivoke(ref Action<bool> p1, bool p2)
	{
		if (p1 != null)
		{
			Action<bool> obj = p1;
			p1 = null;
			obj(p2);
		}
	}
}
