using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateSoulScrollQuickUseUIController : UIControllerBase
{
	public Action<int> actionOnItemUseButtonClicked;

	private GameObjectPool<DelegateSoulScrollQuickUseItemUIController> m_itemPool = new GameObjectPool<DelegateSoulScrollQuickUseItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bgButton;

	[AutoBind("./Detail/Button", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_oneKeyButton;

	[AutoBind("./Detail/Button", AutoBindAttribute.InitState.NotInit, false)]
	public UIGraphicGrayComponent m_oneKeyButtonGray;

	[AutoBind("./Detail/ItemRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./Detail/ItemRoot/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemTemplate;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_itemTemplate, m_itemRoot);
		m_itemTemplate.SetActiveSafely(p2: false);
	}

	public void UpdateView(List<int> p1)
	{
		bool flag = false;
		m_itemPool.Deactive();
		for (int i = 0; i < p1.Count; i++)
		{
			DelegateSoulScrollQuickUseItemUIController delegateSoulScrollQuickUseItemUIController = m_itemPool.Allocate(out var p2, m_itemRoot);
			if (!(delegateSoulScrollQuickUseItemUIController == null))
			{
				if (p2)
				{
					delegateSoulScrollQuickUseItemUIController.actionOnUseButtonClicked = OnItemUseButtonClicked;
				}
				if (DelegateSoulScrollQuickUseUtility.CanQuickOpen(p1.get_Item(i), out var _, out var _))
				{
					flag = true;
				}
				delegateSoulScrollQuickUseItemUIController.UpdateView(p1.get_Item(i));
			}
		}
		m_oneKeyButtonGray.SetGrayState(!flag);
	}

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private void OnItemUseButtonClicked(int p1)
	{
		if (actionOnItemUseButtonClicked != null)
		{
			actionOnItemUseButtonClicked(p1);
		}
	}
}
