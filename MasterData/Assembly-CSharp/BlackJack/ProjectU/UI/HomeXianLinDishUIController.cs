using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Tools;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeXianLinDishUIController : UIControllerBase
{
	public struct AutoDishInfo
	{
		public int m_dishID;

		public string m_dishName;

		public string m_dishDesc;

		public bool m_isUnlocked;

		public Sprite m_sprite;
	}

	private int m_currChooseDishID;

	private HomeXianLinDishItemController m_currChooseDishCtrl;

	private GameObjectPool<HomeXianLinDishItemController> m_dishItemPool = new GameObjectPool<HomeXianLinDishItemController>();

	[Header("主UI状态控制器")]
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[Header("返回按钮")]
	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[Header("菜品条目挂载Content")]
	[AutoBind("./ScrollRect/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_contentTransform;

	[Header("菜品条目")]
	[AutoBind("./ScrollRect/ViewPort/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dishItem;

	[AutoBind("./ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	public event Action EventOnBackButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitDishItemPool();
		SetButtonClickListener("m_backButton", OnBackButtonClick);
	}

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public int GetCurChooseDishID()
	{
		return m_currChooseDishID;
	}

	public void UpdateView(int _1, List<AutoDishInfo> _1)
	{
		m_currChooseDishID = _1;
		m_dishItemPool.Deactive();
		int num = 0;
		int num2 = -1;
		List<int> homeAutoDishIds = HomeUtility.GetHomeAutoDishIds();
		foreach (AutoDishInfo item in _1)
		{
			HomeXianLinDishItemController homeXianLinDishItemController = m_dishItemPool.Allocate(out var _2);
			if (_2)
			{
				homeXianLinDishItemController.RegisterDishItemClickEvent(OnDishItemClick);
			}
			homeXianLinDishItemController.SetLockInitState(item.m_isUnlocked);
			if (_1 == item.m_dishID && item.m_isUnlocked)
			{
				homeXianLinDishItemController.SetUIState(HomeXianLinDishItemController.UIState.InuseState);
				m_currChooseDishCtrl = homeXianLinDishItemController;
			}
			num2++;
			homeXianLinDishItemController.UpdateInfo(item);
			if (homeAutoDishIds != null && !homeAutoDishIds.Contains(item.m_dishID) && item.m_isUnlocked)
			{
				if (num <= 0)
				{
					num = num2;
				}
				homeXianLinDishItemController.SetRedPoint(_1: true);
			}
		}
		UIUtility.SetNormalizeOfScrollIndex(m_scrollRect, num, _1.Count);
		List<int> list = GameStaticVar.gamePlayer._0024uVD();
		if (list.Count > 0)
		{
			HomeUtility.SetHomeAutoDishIds(list);
		}
	}

	private void InitDishItemPool()
	{
		FrameworkUnityUtil.SetGameObjectActive(m_dishItem, _1: false);
		m_dishItemPool.Setup(m_dishItem, m_contentTransform.gameObject);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		if (EventOnBackButtonClick != null)
		{
			EventOnBackButtonClick();
		}
	}

	private void OnDishItemClick(UIControllerBase _1)
	{
		HomeXianLinDishItemController homeXianLinDishItemController = _1 as HomeXianLinDishItemController;
		switch (homeXianLinDishItemController.GetUIState())
		{
		case HomeXianLinDishItemController.UIState.NormalState:
			m_currChooseDishID = homeXianLinDishItemController.GetItemID();
			if (m_currChooseDishCtrl != null)
			{
				m_currChooseDishCtrl.SetUIState(HomeXianLinDishItemController.UIState.NormalState);
			}
			homeXianLinDishItemController.SetUIState(HomeXianLinDishItemController.UIState.InuseState);
			m_currChooseDishCtrl = homeXianLinDishItemController;
			break;
		case HomeXianLinDishItemController.UIState.LockState:
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_HomeXianLinAutoFoodLock));
			break;
		case HomeXianLinDishItemController.UIState.InuseState:
			break;
		}
	}
}
