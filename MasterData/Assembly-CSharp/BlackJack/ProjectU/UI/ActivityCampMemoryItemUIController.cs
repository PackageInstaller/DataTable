using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ActivityCampMemoryItemUIController : UIControllerBase
{
	public Action<ActivityCampMemoryItemUIController> EventOnReviewCb;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ReviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_reviewButton;

	public ConfigDataActivityOperationInCamp OperationInCamp { get; private set; }

	public void ShowView(ConfigDataActivityOperationInCamp _1)
	{
		OperationInCamp = _1;
		int _2 = 0;
		bool flag = GameStaticVar.gamePlayer._0024aPD(_1.AppearCondition, out _2);
		m_panelState.SetToUIStateExtra(flag ? "Normal" : "Lock");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_reviewButton != null)
		{
			m_reviewButton.onClick.AddListener(OnClickCb);
		}
	}

	private void OnClickCb()
	{
		if (EventOnReviewCb != null)
		{
			EventOnReviewCb(this);
		}
	}
}
