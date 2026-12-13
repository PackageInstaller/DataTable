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

	public void UpdateEntryList(IEnumerable<ConfigDataSixXuanXuEntryInfo> _1)
	{
		m_itemPool.Deactive();
		int num = 0;
		if (_1 == null)
		{
			return;
		}
		foreach (ConfigDataSixXuanXuEntryInfo item in _1)
		{
			SixXuanXuPeriodListItemUIController sixXuanXuPeriodListItemUIController = AllocItemCtrl();
			if (!(sixXuanXuPeriodListItemUIController == null))
			{
				sixXuanXuPeriodListItemUIController.UpdateView(item, num++);
			}
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(StateCtrl, _1 ? "Show" : "Close", false, true));
	}

	private void OnItemClick(ConfigDataSixXuanXuEntryInfo _1)
	{
		if (EventOnEntryClick != null)
		{
			EventOnEntryClick(_1);
		}
	}

	private void InitItemPool()
	{
		if (!(m_itemRoot == null) && m_itemRoot.transform.childCount > 0)
		{
			GameObject gameObject = m_itemRoot.transform.GetChild(0).gameObject;
			gameObject.SetActiveSafely(_1: false);
			m_itemPool.Setup(gameObject, m_itemRoot);
		}
	}

	private SixXuanXuPeriodListItemUIController AllocItemCtrl()
	{
		SixXuanXuPeriodListItemUIController sixXuanXuPeriodListItemUIController = m_itemPool.Allocate(out var );
		if (sixXuanXuPeriodListItemUIController == null)
		{
			return null;
		}
		if ()
		{
			sixXuanXuPeriodListItemUIController.EventOnClick -= OnItemClick;
			sixXuanXuPeriodListItemUIController.EventOnClick += OnItemClick;
			m_itemCtrls.Add(sixXuanXuPeriodListItemUIController);
		}
		return sixXuanXuPeriodListItemUIController;
	}
}
