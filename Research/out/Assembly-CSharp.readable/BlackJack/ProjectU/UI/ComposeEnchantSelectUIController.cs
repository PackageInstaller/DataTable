using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ComposeEnchantSelectUIController : UIControllerBase
{
	private List<BagItem> m_allEnchantmentItems = new List<BagItem>();

	private GameObjectPool<ComposeEnchantSelectItemUIController> m_equiptSuitPool = new GameObjectPool<ComposeEnchantSelectItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Panel/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Panel/Detail/InfoScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_infoScrollView;

	[AutoBind("./Panel/Detail/InfoScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Panel/Detail/InfoScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_item;

	[AutoBind("./CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cancelButton;

	public event Action EventOnCloseCb;

	public void ResetScrollViewToTop()
	{
		m_infoScrollView.normalizedPosition = Vector2.one;
	}

	private void EventOnClickCb(ComposeEnchantSelectItemUIController p1)
	{
		if (p1.IsActive)
		{
			m_panelStateCtrl.SetToUIStateExtra("Close");
			m_panelStateCtrl.SetActiveSafely(p2: false);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeButton.onClick.AddListener(OnCloeCb);
		m_equiptSuitPool.Setup(m_item.gameObject, m_content);
		m_item.SetActiveSafely(p2: false);
		m_cancelButton.onClick.AddListener(OnCanCelCb);
	}

	private void OnCloeCb()
	{
		m_panelStateCtrl.SetToUIStateExtra("Close");
		m_panelStateCtrl.SetActiveSafely(p2: false);
		if (EventOnCloseCb != null)
		{
			EventOnCloseCb();
		}
	}

	private void OnCanCelCb()
	{
		m_panelStateCtrl.SetToUIStateExtra("Close");
		m_panelStateCtrl.SetActiveSafely(p2: false);
	}
}
