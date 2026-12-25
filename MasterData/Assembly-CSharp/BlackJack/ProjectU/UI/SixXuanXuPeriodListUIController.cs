using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuPeriodListUIController : UIControllerBase
{
	private readonly GameObjectPool<SixXuanXuPeriodListItemUIController> m_itemPool = new GameObjectPool<SixXuanXuPeriodListItemUIController>();

	private readonly List<SixXuanXuPeriodListItemUIController> m_itemCtrls = new List<SixXuanXuPeriodListItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController StateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Detail/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_helpButton;

	[AutoBind("./Detail/Root", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	public event Action<ConfigDataSixXuanXuEntryInfo> EventOnEntryClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitItemPool();
	}

	public override void Clear()
	{
		foreach (SixXuanXuPeriodListItemUIController itemCtrl in m_itemCtrls)
		{
			if (itemCtrl != null)
			{
				itemCtrl.EventOnClick -= OnItemClick;
			}
		}
		m_itemCtrls.Clear();
		m_itemPool.Destroy();
		EventOnEntryClick = null;
		base.Clear();
	}

	public void UpdateEntryList(IEnumerable<ConfigDataSixXuanXuEntryInfo> p1)
	{
		m_itemPool.Deactive();
		int num = 0;
		if (p1 == null)
		{
			return;
		}
		foreach (ConfigDataSixXuanXuEntryInfo item in p1)
		{
			SixXuanXuPeriodListItemUIController sixXuanXuPeriodListItemUIController = AllocItemCtrl();
			if (!(sixXuanXuPeriodListItemUIController == null))
			{
				sixXuanXuPeriodListItemUIController.UpdateView(item, num++);
			}
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(StateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	private void OnItemClick(ConfigDataSixXuanXuEntryInfo p1)
	{
		if (EventOnEntryClick != null)
		{
			EventOnEntryClick(p1);
		}
	}

	private void InitItemPool()
	{
		if (!(m_itemRoot == null) && m_itemRoot.transform.childCount > 0)
		{
			GameObject p = m_itemRoot.transform.GetChild(0).gameObject;
			p.SetActiveSafely(p2: false);
			m_itemPool.Setup(p, m_itemRoot);
		}
	}

	private SixXuanXuPeriodListItemUIController AllocItemCtrl()
	{
		SixXuanXuPeriodListItemUIController sixXuanXuPeriodListItemUIController = m_itemPool.Allocate(out var p);
		if (sixXuanXuPeriodListItemUIController == null)
		{
			return null;
		}
		if (p)
		{
			sixXuanXuPeriodListItemUIController.EventOnClick -= OnItemClick;
			sixXuanXuPeriodListItemUIController.EventOnClick += OnItemClick;
			m_itemCtrls.Add(sixXuanXuPeriodListItemUIController);
		}
		return sixXuanXuPeriodListItemUIController;
	}
}
