using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU;

public class ProjectUGameEntryMsgBoxUICtrl : UIControllerBase
{
	public Action actionOnEnd;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_yesBtn;

	[AutoBind("./Detail/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_noBtn;

	[AutoBind("./Detail/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_contentText;

	private Action m_actionOnYesBtnClicked;

	private Action m_actionOnNoBtnClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_yesBtn.onClick.AddListener(OnYesBtnClicked);
		m_noBtn.onClick.AddListener(OnNoBtnClicked);
	}

	private void OnYesBtnClicked()
	{
		if (m_actionOnYesBtnClicked != null)
		{
			m_actionOnYesBtnClicked();
		}
		HandleEnd();
	}

	private void OnNoBtnClicked()
	{
		if (m_actionOnNoBtnClicked != null)
		{
			m_actionOnNoBtnClicked();
		}
		HandleEnd();
	}

	private void HandleEnd()
	{
		if (actionOnEnd != null)
		{
			actionOnEnd();
		}
		Close(null);
	}

	public void Show(string _1, Action _1, Action _1, int _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
		if (_1.Contains("\\n"))
		{
			_1 = _1.Replace("\\n", "\n");
		}
		m_contentText.text = _1;
		m_yesBtn.SetActiveSafely(_1 >= 1);
		m_noBtn.SetActiveSafely(_1 >= 2);
		m_actionOnYesBtnClicked = _1;
		m_actionOnNoBtnClicked = _1;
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
}
