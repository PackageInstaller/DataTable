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

	public void Show(string p1, Action p2, Action p3, int p4)
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
		if (p1.Contains("\\n"))
		{
			p1 = p1.Replace("\\n", "\n");
		}
		m_contentText.text = p1;
		m_yesBtn.SetActiveSafely(p4 >= 1);
		m_noBtn.SetActiveSafely(p4 >= 2);
		m_actionOnYesBtnClicked = p2;
		m_actionOnNoBtnClicked = p3;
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
}
