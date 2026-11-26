using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleMainMenuRightGroup : UIModule
{
	private const string ONCLICK_SHOP_BTN = "onclick_shop_btn";

	private const string ONCLICK_ENTRUST_BTN = "onclick_entrust_btn";

	private const string ACTIVE_SHOP_LOCK = "active_shop_lock";

	private const string ACTIVE_SHOP_UNLOCK = "active_shop_unlock";

	private const string ACTIVE_ENTRUST_LOCK = "active_entrust_lock";

	private const string ACTIVE_ENTRUST_UNLOCK = "active_entrust_unlock";

	private LButtonBinderWrap<UnityAction> m_onclickShopBtn;

	private LButtonBinderWrap<UnityAction> m_onclickEntrustBtn;

	private GameObjectBinderWrapBool m_activeShopLock;

	private GameObjectBinderWrapBool m_activeShopUnlock;

	private GameObjectBinderWrapBool m_activeEntrustLock;

	private GameObjectBinderWrapBool m_activeEntrustUnlock;

	private const string RECT_ENTRUST_RED_DOT = "rect_entrust_red_dot";

	private const string RECT_SHOP_BTN = "rect_shop_btn";

	private const string RECT_ENTRUST_BTN = "rect_entrust_btn";

	private const string RECT_SHOP_RED_DOT = "rect_shop_red_dot";

	private const string RECT_MODULE_ACTIVITY_BANNER = "rect_moduleActivityBanner";

	private RectTransform m_rectEntrustRedDot;

	private RectTransform m_rectShopBtn;

	private RectTransform m_rectEntrustBtn;

	private RectTransform m_rectShopRedDot;

	private RectTransform m_rectModuleActivityBanner;

	private ModuleActivityBanner m_moduleActivityBanner;

	private LSelectable m_shopBtnSelectable;

	private LSelectable m_entrustBtnSelectable;

	private Dictionary<int, SystemLocker> m_systemId2LockerDic = new Dictionary<int, SystemLocker>();

	private Dictionary<int, RectTransform> m_systemId2RectTranDic = new Dictionary<int, RectTransform>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectEntrustRedDot = bind.GetComponent<RectTransform>("rect_entrust_red_dot");
		m_rectShopBtn = bind.GetComponent<RectTransform>("rect_shop_btn");
		m_rectEntrustBtn = bind.GetComponent<RectTransform>("rect_entrust_btn");
		m_rectShopRedDot = bind.GetComponent<RectTransform>("rect_shop_red_dot");
		m_rectModuleActivityBanner = bind.GetComponent<RectTransform>("rect_moduleActivityBanner");
		m_onclickShopBtn = new LButtonBinderWrap<UnityAction>("onclick_shop_btn", bind);
		m_onclickEntrustBtn = new LButtonBinderWrap<UnityAction>("onclick_entrust_btn", bind);
		m_activeShopLock = new GameObjectBinderWrapBool("active_shop_lock", bind);
		m_activeShopUnlock = new GameObjectBinderWrapBool("active_shop_unlock", bind);
		m_activeEntrustLock = new GameObjectBinderWrapBool("active_entrust_lock", bind);
		m_activeEntrustUnlock = new GameObjectBinderWrapBool("active_entrust_unlock", bind);
	}

	public override void UnBindComponent()
	{
		m_onclickShopBtn.Remove = OnShopBtnClick;
		m_onclickEntrustBtn.Remove = OnEntrustBtnClick;
		if (m_shopBtnSelectable != null)
		{
			m_shopBtnSelectable.onSelected.RemoveListener(OnShopBtnSelected);
			m_shopBtnSelectable = null;
		}
		if (m_entrustBtnSelectable != null)
		{
			m_entrustBtnSelectable.onSelected.RemoveListener(OnEntrustBtnSelected);
			m_entrustBtnSelectable = null;
		}
		AzurWorld.RedDotMgr.UnBindRedDotRenderer("Mall_Reddot");
		base.UnBindComponent();
	}

	public override void Created()
	{
		m_moduleActivityBanner = AddModule<ModuleActivityBanner, GameObject>(this, bind.GetComponent<RectTransform>("rect_moduleActivityBanner")?.gameObject);
		m_onclickShopBtn.Add = OnShopBtnClick;
		m_onclickEntrustBtn.Add = OnEntrustBtnClick;
		m_shopBtnSelectable = ((m_rectShopBtn != null) ? m_rectShopBtn.GetComponent<LSelectable>() : null);
		if (m_shopBtnSelectable != null)
		{
			m_shopBtnSelectable.onSelected.AddListener(OnShopBtnSelected);
		}
		m_entrustBtnSelectable = ((m_rectEntrustBtn != null) ? m_rectEntrustBtn.GetComponent<LSelectable>() : null);
		if (m_entrustBtnSelectable != null)
		{
			m_entrustBtnSelectable.onSelected.AddListener(OnEntrustBtnSelected);
		}
		m_systemId2LockerDic.Clear();
		m_systemId2RectTranDic.Clear();
		m_systemId2RectTranDic.Add(44, m_rectShopBtn);
		m_systemId2RectTranDic.Add(72, m_rectModuleActivityBanner);
		m_systemId2RectTranDic.Add(173, m_rectEntrustBtn);
		AzurWorld.RedDotMgr.BindRedDotRenderer("Mall_Reddot", m_rectShopRedDot.gameObject);
		LuaShitManager.ReddotManager.DoAction("registerReddot", m_rectEntrustRedDot, "EntrustTaskEnter");
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		InputManager.AddKeyListener(EInputKeyType.EMainOpenMall, OnShopBtnShortCut);
		m_moduleActivityBanner.Init();
		foreach (int key in m_systemId2RectTranDic.Keys)
		{
			RefreshSystemUnlockState(key);
		}
	}

	private void RefreshSystemUnlockState(int systemId)
	{
		if (systemId == 173)
		{
			if (!GameUtil.CheckGameCondition("ESC_DUNGEON_SHOWCONDITION"))
			{
				m_systemId2RectTranDic.get_Item(173).gameObject.SetActive(value: false);
				return;
			}
			m_systemId2RectTranDic.get_Item(173).gameObject.SetActive(value: true);
		}
		bool flag = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(systemId).buttonShow == 1;
		bool systemIsOpen = StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(systemId);
		RectTransform value2;
		if (!flag)
		{
			SystemLocker systemLocker = AzurWorld.IntegrateMgr.SystemUnlockModule.TryGenerateLocker(systemId);
			if (systemLocker != null)
			{
				if (m_systemId2LockerDic.TryGetValue(systemId, out var value))
				{
					AzurWorld.IntegrateMgr.SystemUnlockModule.RemoveLocker(value);
				}
				m_systemId2LockerDic.set_Item(systemId, systemLocker);
				RefreshSystem(systemId, isUnlock: false);
				systemLocker.SetCallback(RefreshSystem, null, gameObject);
			}
		}
		else if (m_systemId2RectTranDic.TryGetValue(systemId, out value2))
		{
			switch (systemId)
			{
			case 44:
				m_activeShopLock.Value = !systemIsOpen;
				m_activeShopUnlock.Value = systemIsOpen;
				break;
			case 173:
				m_activeEntrustLock.Value = !systemIsOpen;
				m_activeEntrustUnlock.Value = systemIsOpen;
				break;
			}
		}
	}

	private void RefreshSystem(int systemId, bool isUnlock)
	{
		if (m_systemId2RectTranDic.TryGetValue(systemId, out var value) && m_systemId2LockerDic.TryGetValue(systemId, out var value2))
		{
			value2.tryShowOrHide(value, isUnlock);
		}
	}

	public override void OnClose()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EMainOpenMall, OnShopBtnShortCut);
		base.OnClose();
		foreach (KeyValuePair<int, SystemLocker> item in m_systemId2LockerDic)
		{
			AzurWorld.IntegrateMgr.SystemUnlockModule.RemoveLocker(item.Value);
		}
		m_systemId2LockerDic.Clear();
	}

	private void OnShopBtnShortCut(bool isPress)
	{
		if (isPress && !(m_rectShopBtn == null) && m_rectShopBtn.gameObject.activeSelf)
		{
			OnShopBtnClick();
		}
	}

	private void OnShopBtnSelected()
	{
		if (m_shopBtnSelectable != null)
		{
			m_shopBtnSelectable.transform.SetAsLastSibling();
		}
	}

	private void OnEntrustBtnSelected()
	{
		if (m_entrustBtnSelectable != null)
		{
			m_entrustBtnSelectable.transform.SetAsLastSibling();
		}
	}

	private void OnShopBtnClick()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(44))
		{
			UIManager.Open("PageShopUI");
		}
	}

	private void OnEntrustBtnClick()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(173))
		{
			UIManager.Open("pageDungeonEntrustEntrance");
		}
	}
}
