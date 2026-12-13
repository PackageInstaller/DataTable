using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnchartedTabUIController : UIControllerBase
{
	public Action<UnchartedTabUIController> actionOnSelect;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_redMark;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnBtnClick);
	}

	private void OnBtnClick()
	{
		if (actionOnSelect != null)
		{
			actionOnSelect(this);
		}
	}

	public void SetState(bool _1, bool _1 = false)
	{
		string text = (_1 ? "On" : "Off");
		m_mainStateCtrl.SetToUIStateExtra(text, _1, false);
	}

	public void UpdateRedMark(bool _1)
	{
		m_redMark.SetActiveSafely(_1);
	}
}
