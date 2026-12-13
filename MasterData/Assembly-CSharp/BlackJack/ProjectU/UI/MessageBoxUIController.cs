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

	private void OnCancelBtnClicked(GameObject _1)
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

	private void OnToggleValueChanged(bool _1)
	{
		if (m_actionOnToggleValueChanged != null)
		{
			m_actionOnToggleValueChanged(_1);
		}
	}

	public void Show(MessageBoxParam _1)
	{
		Show(_1.contentStr, _1.actionOnBtn1Clicked1, _1.actionOnBtn1Clicked2, _1.actionOnBtn1Clicked3, _1.showBtns, _1.canClose, _1.actionOnToggleValueChanged, _1.toggleContentStr, _1.btnContentStr1, _1.btnContentStr2, _1.scrollView);
	}

	public void Show(string _1, Action _1, Action _1, Action _1, MessageBoxShowingBtn _1, bool _1, Action<bool> _1, string _1, string _1, string _1, bool _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			m_canClick = true;
		});
		Text text = null;
		if (_1)
		{
			text = m_scrolltext;
			m_scrollView.ScrollToTop();
			m_scrolluiState.SetToUIStateExtra("ScrollView", true);
			m_contentText.SetActiveSafely(_1: false);
		}
		else
		{
			text = m_contentText;
			m_scrolluiState.SetToUIStateExtra("Normal", true);
			m_contentText.SetActiveSafely(_1: true);
		}
		if (_1 != null && _1.Contains("\\n"))
		{
			_1 = _1.Replace("\\n", "\n");
		}
		text.text = _1;
		m_ToggleText.text = ((!string.IsNullOrEmpty(_1)) ? _1 : ConfigDataUtils._0024nGb(StringTableId.StringTableId_DontShowThisLogin));
		m_yesBtnText.text = ((!string.IsNullOrEmpty(_1)) ? _1 : ConfigDataUtils._0024nGb(StringTableId.StringTableId_MessageBoxSure));
		m_noBtnText.text = ((!string.IsNullOrEmpty(_1)) ? _1 : ConfigDataUtils._0024nGb(StringTableId.StringTableId_MessageBoxCancel));
		m_Toggle.isOn = false;
		m_cancelClickable = (_1 == MessageBoxShowingBtn.None) | _1;
		m_yesBtn.SetActiveSafely((_1 & MessageBoxShowingBtn.Ensure) == MessageBoxShowingBtn.Ensure);
		m_noBtn.SetActiveSafely((_1 & MessageBoxShowingBtn.Cancel) == MessageBoxShowingBtn.Cancel);
		m_Toggle.SetActiveSafely((_1 & MessageBoxShowingBtn.Toggle) == MessageBoxShowingBtn.Toggle);
		m_actionOnYesBtnClicked = _1;
		m_actionOnNoBtnClicked = _1;
		m_actionOnCancelBtnClicked = _1;
		m_actionOnToggleValueChanged = _1;
	}

	public void Close(Action _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void Inivoke(ref Action _1)
	{
		if (_1 != null)
		{
			try
			{
				Action obj = _1;
				_1 = null;
				obj();
			}
			catch (Exception ex)
			{
				Debug.LogError(ex);
			}
		}
	}

	private void Inivoke(ref Action<bool> _1, bool _1)
	{
		if (_1 != null)
		{
			Action<bool> obj = _1;
			_1 = null;
			obj(_1);
		}
	}
}
