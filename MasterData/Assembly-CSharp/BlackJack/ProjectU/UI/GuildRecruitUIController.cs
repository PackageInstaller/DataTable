using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildRecruitUIController : UIControllerBase
{
	private Action m_okCallBack;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/TextGroup/TextGroup2/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numTxt;

	[AutoBind("./Detail/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_okBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cancelBtn.OnClick.AddListener(OnCancelBtnClick);
		m_okBtn.OnClick.AddListener(OnOKBtnClick);
	}

	public void Show(int _1, Action _1)
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		m_okCallBack = _1;
		m_numTxt.text = _1.ToString();
	}

	private void OnCancelBtnClick()
	{
		m_stateCtrl.SetToUIStateExtra("Close");
	}

	private void OnOKBtnClick()
	{
		if (m_okCallBack != null)
		{
			m_okCallBack();
		}
		m_stateCtrl.SetToUIStateExtra("Close");
	}
}
