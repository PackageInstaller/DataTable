using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaoBaoUnLockSuccessUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Detail/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text1;

	[AutoBind("./Detail/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text2;

	[AutoBind("./Detail/Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text3;

	[AutoBind("./Detail/Text4", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text4;

	public void UpdatePanel(int p1, Action p2)
	{
		LockUITask.ShowLockUI(LockUIType.GameLock);
		m_panelState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			LockUITask.HideLockUI();
			if (p2 != null)
			{
				p2();
			}
			p2 = null;
		});
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
