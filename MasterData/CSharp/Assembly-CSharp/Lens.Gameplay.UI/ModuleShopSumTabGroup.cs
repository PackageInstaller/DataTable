using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.Utility;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleShopSumTabGroup : UIModule
{
	protected const string ACTIVE_ARROW = "active_arrow";

	protected const string ON_SCROLL_VALUE_CHANGE = "onScrollValueChange";

	protected const string IMG_TAB_BG = "img_tabBg";

	protected const string ACTIVE_REDDOT = "active_reddot";

	protected const string RECT_TAB_VIEWPORT = "rect_tabViewport";

	protected const string RECT_TAB_CONTENT = "rect_tabContent";

	protected GameObjectBinderWrapBool m_activeArrow;

	protected LScrollViewBinderWrap<UnityAction<Vector2>> m_onScrollValueChange;

	protected LImageBinderWrap<string> m_imgTabBg;

	protected GameObjectBinderWrapBool m_activeReddot;

	protected RectTransform m_rectTabViewport;

	protected RectTransform m_rectTabContent;

	protected const string L_SUM_SCROLL_VIEW = "lSumScrollView";

	protected const string L_LIST_SUM_TAB = "lList_sumTab";

	protected const string L_TAB_GROUP = "lTabGroup";

	protected const string ARROW_ANIM = "arrow_anim";

	protected LScrollView m_lSumScrollView;

	protected LList m_lListSumTab;

	protected LTabGroup m_lTabGroup;

	protected Animator m_arrowAnim;

	protected bool m_isInitSelect;

	private TableComponent<ShopSumTabGroupItem> m_tableComponent;

	protected List<int> m_sumTabDataList = new List<int>();

	protected Action<int> m_onSumTabSelected;

	private int m_defaultSelectIndex;

	private int m_refreshTabTimer;

	public float m_tab_arrowShow_max = 0.9f;

	private int m_timerId = -1;

	protected readonly int MIN_ARROW_NUM = 4;

	private readonly float ARROW_ANIM_TIME = 0.5f;

	private readonly int TAB_LENGTH = 408;

	public int CurrentSelectedSumTabId
	{
		get
		{
			if (!(m_lTabGroup != null))
			{
				return -1;
			}
			return m_lTabGroup.SelectedId;
		}
	}

	protected ShopStore mShopStore => StoreManager.GetStore<ShopStore>();

	public static event Action OnSetDataComplete;

	public override void BindComponent()
	{
		base.BindComponent();
		m_lSumScrollView = bind.GetComponent<LScrollView>("lSumScrollView");
		m_lListSumTab = bind.GetComponent<LList>("lList_sumTab") ?? gameObject.GetComponentInChildren<LList>();
		m_lTabGroup = bind.GetComponent<LTabGroup>("lTabGroup") ?? gameObject.GetComponentInChildren<LTabGroup>();
		m_arrowAnim = bind.GetComponent<Animator>("arrow_anim");
		m_activeArrow = new GameObjectBinderWrapBool("active_arrow", bind);
		m_activeReddot = new GameObjectBinderWrapBool("active_reddot", bind);
		m_onScrollValueChange = new LScrollViewBinderWrap<UnityAction<Vector2>>("onScrollValueChange", bind);
		m_imgTabBg = new LImageBinderWrap<string>("img_tabBg", bind);
		m_rectTabViewport = bind.GetComponent<RectTransform>("rect_tabViewport");
		m_rectTabContent = bind.GetComponent<RectTransform>("rect_tabContent");
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		if (m_lListSumTab != null)
		{
			LList lListSumTab = m_lListSumTab;
			lListSumTab.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lListSumTab.onAddHandler, new Action<GameObject, int, bool>(OnAddSumTabCell));
		}
		if (m_lTabGroup != null)
		{
			m_lTabGroup.onSelectTabId?.RemoveAllListeners();
		}
		UnBindAllMainTabReddotForArrowReddot();
	}

	protected virtual void BindAllMainTabReddotForArrowReddot()
	{
		for (int i = 0; i < m_sumTabDataList.Count; i++)
		{
			int shopId = m_sumTabDataList.get_Item(i);
			string sumTabReddotKey = mShopStore.GetSumTabReddotKey(shopId);
			AzurWorld.RedDotMgr.BindRedDotAction(sumTabReddotKey, OnSumTabRedDotStatusChanged);
		}
	}

	protected virtual void UnBindAllMainTabReddotForArrowReddot()
	{
		for (int i = 0; i < m_sumTabDataList.Count; i++)
		{
			int shopId = m_sumTabDataList.get_Item(i);
			string sumTabReddotKey = mShopStore.GetSumTabReddotKey(shopId);
			AzurWorld.RedDotMgr.UnBindRedDotAction(sumTabReddotKey, OnSumTabRedDotStatusChanged);
		}
	}

	protected void OnSumTabRedDotStatusChanged(bool state)
	{
		CheckReddotStatus();
	}

	public override void Created()
	{
		if (m_lTabGroup == null || m_lListSumTab == null)
		{
			MJLog.LogError("ModuleShopSumTabGroup: 未找到 LTabGroup 或 LList，请检查预制体 UIBinding 配置 (lTabGroup, lList_sumTab)", ELogModule.UIMgr);
			return;
		}
		m_activeReddot.Value = false;
		m_lTabGroup.onSelectTabId.AddListener(OnSumTabSelected);
		m_tableComponent = AddComponent<TableComponent<ShopSumTabGroupItem>>();
		LList lListSumTab = m_lListSumTab;
		lListSumTab.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lListSumTab.onAddHandler, new Action<GameObject, int, bool>(OnAddSumTabCell));
		m_onScrollValueChange.Add = OnScrollValueChange;
		string stringVal = TDMallGameTable.GetData(ResolutionUtility.CheckSuperWidthScreen() ? "MALL_SHOP_TAB_SCREEN_02" : "MALL_SHOP_TAB_SCREEN_01").stringVal;
		m_imgTabBg.Value = stringVal;
	}

	public override void Destroy()
	{
		base.Destroy();
		m_onScrollValueChange.Remove = OnScrollValueChange;
		StopCountdown();
	}

	public void SetData(int shopGroupId, List<int> sumTabIds, Action<int> onSumTabSelected = null, int defaultSelectIndex = 0, int defaultSelectSumTabId = -1)
	{
		m_isInitSelect = true;
		m_sumTabDataList.Clear();
		if (sumTabIds != null)
		{
			m_sumTabDataList.AddRange(sumTabIds);
		}
		m_onSumTabSelected = onSumTabSelected;
		StopCountdown();
		m_activeArrow.Value = m_sumTabDataList.Count >= MIN_ARROW_NUM;
		m_tab_arrowShow_max = GetTabListLastArrowPercent();
		CheckReddotStatus();
		bool flag = m_sumTabDataList.Count > 0;
		gameObject.SetActive(flag);
		if (m_lListSumTab == null)
		{
			return;
		}
		m_lListSumTab.totalCount = m_sumTabDataList.Count;
		m_lListSumTab.ReloadData();
		BindAllMainTabReddotForArrowReddot();
		if (!flag)
		{
			return;
		}
		if (defaultSelectSumTabId >= 0)
		{
			int num = m_sumTabDataList.IndexOf(defaultSelectSumTabId);
			m_defaultSelectIndex = ((num >= 0) ? num : 0);
		}
		else
		{
			m_defaultSelectIndex = ((defaultSelectIndex >= 0) ? Mathf.Clamp(defaultSelectIndex, 0, m_sumTabDataList.Count - 1) : 0);
		}
		CheckInitdefaultSelectIndex(shopGroupId);
		if (!(m_lTabGroup != null))
		{
			return;
		}
		int defaultId = m_sumTabDataList.get_Item(m_defaultSelectIndex);
		if (m_refreshTabTimer != 0)
		{
			TimerMgr.instance.Stop(m_refreshTabTimer);
		}
		m_refreshTabTimer = TimerMgr.instance.Once((float _) =>
		{
			m_lTabGroup.SelectItemById(defaultId);
			foreach (KeyValuePair<GameObject, ShopSumTabGroupItem> cell in m_tableComponent.GetCells())
			{
				if (cell.Value.SumTabId == defaultId)
				{
					m_lSumScrollView.ScrollTo(cell.Key.transform as RectTransform);
				}
			}
			m_refreshTabTimer = 0;
			OnSetDataComplete?.Invoke();
		}, 0.02f);
	}

	protected virtual void CheckInitdefaultSelectIndex(int shopGroupId)
	{
		m_defaultSelectIndex = mShopStore.CheckAndGetFirstCanEnterShopInMainTab(shopGroupId, m_sumTabDataList, m_defaultSelectIndex);
	}

	public void SetSelectSumTabId(int sumTabId)
	{
		m_lTabGroup?.SelectItemById(sumTabId);
	}

	protected virtual void OnAddSumTabCell(GameObject go, int index, bool isAnim)
	{
		ShopSumTabGroupItem shopSumTabGroupItem = m_tableComponent.Spawn(go, index);
		shopSumTabGroupItem.SetTabGroup(m_lTabGroup);
		if (index < m_sumTabDataList.Count)
		{
			shopSumTabGroupItem.InitData(m_sumTabDataList.get_Item(index));
		}
		m_lListSumTab.SetTableComponent(bAdd: true, index, shopSumTabGroupItem);
	}

	protected virtual void OnSumTabSelected(int sumTabId)
	{
		if (!m_isInitSelect)
		{
			AudioManager.Play("Play_SFX_System_UI_MonthlyPass_Tab_Click");
		}
		m_isInitSelect = false;
		int num = 0;
		if (mShopStore.IsShopMall(sumTabId))
		{
			num = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(sumTabId, showErrorTips: false).systemUnLockId;
		}
		else
		{
			TDShop data = TDBaseTable<TDShopTable, TDShop, int>.GetData(sumTabId, showErrorTips: false);
			num = mShopStore.GetEffectiveSystemUnlockId(data.systemUnLockId);
		}
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(num))
		{
			RefreshAllCellsSelectState(sumTabId);
			m_onSumTabSelected?.Invoke(sumTabId);
			mShopStore.ChangeSubTabId(sumTabId);
		}
	}

	protected void RefreshAllCellsSelectState(int sumTabId)
	{
		if (!(m_lListSumTab == null))
		{
			for (int i = 0; i < m_lListSumTab.totalCount; i++)
			{
				ShopSumTabGroupItem obj = m_lListSumTab.GetCSharpItemById(i) as ShopSumTabGroupItem;
				obj?.RefreshSelectState(forceUpdate: true);
				obj?.RefreshChosen(sumTabId);
			}
		}
	}

	public void OnScrollValueChange(Vector2 pos)
	{
		if (m_arrowAnim == null || m_sumTabDataList.Count < MIN_ARROW_NUM || Mathf.Approximately(pos.x, 1f))
		{
			return;
		}
		if (m_activeArrow.Value)
		{
			CheckReddotStatus();
		}
		if (pos.x > m_tab_arrowShow_max && m_activeArrow.Value && m_timerId < 0)
		{
			m_arrowAnim.SetLayerWeight(1, 0f);
			m_arrowAnim.Play("Arrow_out", 0, 0f);
			m_timerId = TimerMgr.instance.Once((float detalTime) =>
			{
				m_activeArrow.Value = false;
				m_activeReddot.Value = false;
				m_timerId = -1;
			}, ARROW_ANIM_TIME);
		}
		if (pos.x < m_tab_arrowShow_max && !m_activeArrow.Value)
		{
			m_activeArrow.Value = true;
			m_arrowAnim.SetLayerWeight(1, 1f);
			m_arrowAnim.Play("Arrow_loop", 1, 0f);
		}
	}

	private void StopCountdown()
	{
		if (m_timerId >= 0)
		{
			TimerMgr.instance.Stop(m_timerId);
			m_timerId = -1;
		}
	}

	protected virtual void CheckReddotStatus()
	{
		if (m_sumTabDataList.Count < MIN_ARROW_NUM)
		{
			m_activeReddot.Value = false;
			return;
		}
		for (int i = math.max(MIN_ARROW_NUM, GetLastVisibleTab()) - 1; i < m_sumTabDataList.Count; i++)
		{
			int shopId = m_sumTabDataList.get_Item(i);
			string sumTabReddotKey = mShopStore.GetSumTabReddotKey(shopId);
			if (AzurWorld.RedDotMgr.GetRedDotState(sumTabReddotKey))
			{
				m_activeReddot.Value = true;
				return;
			}
		}
		m_activeReddot.Value = false;
	}

	public int GetLastVisibleTab()
	{
		float num = 0f;
		float num2 = 0f;
		int count = m_sumTabDataList.Count;
		if (m_rectTabContent == null || m_rectTabViewport == null || count <= 0)
		{
			return 0;
		}
		float num3 = (float)TAB_LENGTH + num;
		return Mathf.Clamp(Mathf.CeilToInt((math.abs(m_rectTabContent.anchoredPosition.x) + m_rectTabViewport.rect.width - num2 - 0.001f) / num3), 0, count);
	}

	public float GetTabListLastArrowPercent()
	{
		int count = m_sumTabDataList.Count;
		return (float)((double)count - 0.5) / (float)count;
	}
}
