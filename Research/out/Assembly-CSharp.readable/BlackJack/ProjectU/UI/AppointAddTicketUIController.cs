using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AppointAddTicketUIController : UIControllerBase
{
	public Action actionOnCloseBtnClicked;

	public AppointAddTicketInternalUIController m_leftCtrl;

	public AppointAddTicketInternalUIController m_rightCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_typeStateCtrl1;

	[AutoBind("./Detail01", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_typeStateCtrl2;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_leftCtrl = GameObjectUtility.AddControllerToGameObject<AppointAddTicketInternalUIController>(m_typeStateCtrl1.gameObject);
		m_rightCtrl = GameObjectUtility.AddControllerToGameObject<AppointAddTicketInternalUIController>(m_typeStateCtrl2.gameObject);
	}

	public void UpdateView(List<AddTicketContext> p1)
	{
		if (p1.Count > 0)
		{
			m_leftCtrl.UpdateView(p1.get_Item(0));
		}
		if (p1.Count > 1)
		{
			m_rightCtrl.UpdateView(p1.get_Item(1));
		}
	}

	public void PlayShow()
	{
		LockUITask.ShowLockUI(LockUIType.GameLock);
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
		{
			LockUITask.HideLockUI();
		});
	}

	public void PlayClose(Action p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OnCloseBtnClicked()
	{
		if (actionOnCloseBtnClicked != null)
		{
			actionOnCloseBtnClicked();
		}
	}
}
