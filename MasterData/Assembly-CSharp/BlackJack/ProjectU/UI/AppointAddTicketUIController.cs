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

	public void UpdateView(List<AddTicketContext> _1)
	{
		if (_1.Count > 0)
		{
			m_leftCtrl.UpdateView(_1.get_Item(0));
		}
		if (_1.Count > 1)
		{
			m_rightCtrl.UpdateView(_1.get_Item(1));
		}
	}

	public void PlayShow()
	{
		LockUITask.ShowLockUI(LockUIType.GameLock);
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			LockUITask.HideLockUI();
		});
	}

	public void PlayClose(Action _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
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
