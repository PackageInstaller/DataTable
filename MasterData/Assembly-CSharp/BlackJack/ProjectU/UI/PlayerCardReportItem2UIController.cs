using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PlayerCardReportItem2UIController : PlayerCardReportItemUIController
{
	[AutoBind("./ShowButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_showButton;

	public event Action<PlayerCardReportItem2UIController> EventOnShowCb;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_showButton.onClick.AddListener(OnShowClick);
	}

	public void SetSelect(bool p1)
	{
		CommonUIStateController component = m_showButton.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra(p1 ? "Activate" : "Inactivate");
		}
	}

	protected override void ShowInternal()
	{
		base.ShowInternal();
	}

	private void OnShowClick()
	{
		if (EventOnShowCb != null)
		{
			EventOnShowCb(this);
		}
	}
}
