using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiJarUIController : UIControllerBase
{
	public Action<int> ActionOnSlotClick;

	public Action<long, GameObject> ActionOnCricketClick;

	private const int InvalidSlotIndex = -1;

	private const string ItemPoolName = "item";

	private const string StateShow = "Show";

	private const string StateNormal = "Normal";

	private const string StateNormalSell = "NormalSell";

	private const string StateBattleSave = "BattleSave";

	private const string StateGray = "Gray";

	private const int CommonCricketSlotCount = 3;

	private int m_entryId;

	private int m_activeSlot;

	private long m_detailCricketUid;

	private int m_sellPrice;

	private int m_currencyCount;

	private int m_cricketJarCapacity;

	private TaiWuXiShuaiJarPanelState m_panelStateValue;

	private TaiWuXiShuaiJarDetailUIController m_detailCtrl;

	private readonly HashSet<long> m_sellCricketUids = new HashSet<long>();

	private readonly List<TaiWuXiShuaiCricketInfo> m_crickets = new List<TaiWuXiShuaiCricketInfo>();

	private readonly List<TaiWuXiShuaiCricketInfo> m_commonCrickets = new List<TaiWuXiShuaiCricketInfo>();

	private readonly List<TaiWuXiShuaiJarItemUIController> m_itemCtrls = new List<TaiWuXiShuaiJarItemUIController>();

	private readonly List<TaiWuXiShuaiJarSlotUIController> m_slotCtrls = new List<TaiWuXiShuaiJarSlotUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootState;

	[AutoBind("./PanelState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./SaleDetailRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailRoot;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_itemTemplate;

	[AutoBind("./Root/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Root/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Root/BottomGroup/SellButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sellButton;

	[AutoBind("./Root/BottomGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelButton;

	[AutoBind("./Root/BottomGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	[AutoBind("./Root/BottomGroup/ValueNum/Num", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_valueText;

	[AutoBind("./Root/BottomGroup/HaveNum", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_totalNum;

	[AutoBind("./PlayerCurrency/Energy/Bg", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_currencyButton;

	[AutoBind("./PlayerCurrency/Energy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currencyText;

	[AutoBind("./PlayerCurrency/Energy/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyIcon;

	[AutoBind("./Root/LeftGroup/SaveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_saveButton;

	[AutoBind("./Root/LeftGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleSaveExitButton;

	[AutoBind("./Root/LeftGroup/SaveButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_saveButtonState;

	[AutoBind("./Root/LeftGroup/Top", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_topSlotRoot;

	[AutoBind("./Root/LeftGroup/Middle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_middleSlotRoot;

	[AutoBind("./Root/LeftGroup/Bottom", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bottomSlotRoot;

	public TaiWuXiShuaiJarDetailUIController DetailCtrl => m_detailCtrl;

	public void Show(int p1, TaiWuXiShuaiJarPanelState p2, IReadOnlyList<TaiWuXiShuaiCricketInfo> p3, IReadOnlyList<TaiWuXiShuaiCricketInfo> p4, int p5, long p6, IReadOnlyCollection<long> p7, int p8)
	{
		m_entryId = p1;
		m_panelStateValue = p2;
		m_activeSlot = p5;
		m_detailCricketUid = p6;
		m_sellPrice = p8;
		m_currencyCount = TaiWuXiShuaiViewDataUtility.GetCurrencyCount(p1);
		m_cricketJarCapacity = GetCricketJarCapacity(p1);
		ResetList(m_crickets, p3);
		ResetList(m_commonCrickets, p4);
		ResetSellUids(p7);
		RefreshSaveButtonState();
		SetPanelState(p2);
		RefreshSlots();
		RefreshScrollItems(p1: false);
		RefreshCurrency(p1);
		RefreshBottom();
	}

	public void ShowDetail(TaiWuXiShuaiCricketInfo p1, GameObject p2)
	{
		m_detailCtrl?.Show(m_entryId, p1, p2);
	}

	public void RefreshDetail(TaiWuXiShuaiCricketInfo p1)
	{
		m_detailCtrl?.Refresh(m_entryId, p1);
	}

	public void HideDetail()
	{
		m_detailCtrl?.Hide();
	}

	public override void Clear()
	{
		ClearItemPool();
		ClearSlots();
		ClearDetail();
		ClearViewCache();
		ActionOnSlotClick = null;
		ActionOnCricketClick = null;
		base.Clear();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitDetail();
		InitSlots();
		InitItemPool();
		SetRootState("Show");
	}

	private void InitDetail()
	{
		if (!(m_detailRoot == null))
		{
			m_detailCtrl = m_detailRoot.GetComponent<TaiWuXiShuaiJarDetailUIController>();
			if (m_detailCtrl == null)
			{
				m_detailCtrl = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiJarDetailUIController>(m_detailRoot);
			}
		}
	}

	private void InitSlots()
	{
		m_slotCtrls.Clear();
		AddSlotCtrl(0, m_topSlotRoot);
		AddSlotCtrl(1, m_middleSlotRoot);
		AddSlotCtrl(2, m_bottomSlotRoot);
	}

	private void AddSlotCtrl(int p1, GameObject p2)
	{
		if (!(p2 == null))
		{
			TaiWuXiShuaiJarSlotUIController taiWuXiShuaiJarSlotUIController = p2.GetComponent<TaiWuXiShuaiJarSlotUIController>();
			if (taiWuXiShuaiJarSlotUIController == null)
			{
				taiWuXiShuaiJarSlotUIController = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiJarSlotUIController>(p2);
			}
			if (!(taiWuXiShuaiJarSlotUIController == null))
			{
				taiWuXiShuaiJarSlotUIController.SetSlotIndex(p1);
				taiWuXiShuaiJarSlotUIController.ActionOnClick = OnSlotClick;
				m_slotCtrls.Add(taiWuXiShuaiJarSlotUIController);
			}
		}
	}

	private void InitItemPool()
	{
		if (!(m_easyObjectPool == null))
		{
			m_easyObjectPool.EventOnPoolObjectCreated -= OnPoolObjectCreated;
			m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
			m_easyObjectPool.CreatePools();
			if (m_itemTemplate != null)
			{
				m_itemTemplate.SetActiveSafely(p2: false);
			}
		}
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!(p1 != "item") && !(p2 == null))
		{
			TaiWuXiShuaiJarItemUIController taiWuXiShuaiJarItemUIController = p2.GetComponent<TaiWuXiShuaiJarItemUIController>();
			if (taiWuXiShuaiJarItemUIController == null)
			{
				taiWuXiShuaiJarItemUIController = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiJarItemUIController>(p2);
			}
			if (!(taiWuXiShuaiJarItemUIController == null))
			{
				taiWuXiShuaiJarItemUIController.Init(taiWuXiShuaiJarItemUIController, p2: false);
				TaiWuXiShuaiJarItemUIController taiWuXiShuaiJarItemUIController2 = taiWuXiShuaiJarItemUIController;
				taiWuXiShuaiJarItemUIController2.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Remove(taiWuXiShuaiJarItemUIController2.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
				TaiWuXiShuaiJarItemUIController taiWuXiShuaiJarItemUIController3 = taiWuXiShuaiJarItemUIController;
				taiWuXiShuaiJarItemUIController3.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(taiWuXiShuaiJarItemUIController3.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
				taiWuXiShuaiJarItemUIController.ActionOnClick = OnCricketItemClick;
				m_itemCtrls.Add(taiWuXiShuaiJarItemUIController);
			}
		}
	}

	private void OnItemNeedFill(UIControllerBase p1)
	{
		TaiWuXiShuaiJarItemUIController taiWuXiShuaiJarItemUIController = p1 as TaiWuXiShuaiJarItemUIController;
		if (!(taiWuXiShuaiJarItemUIController == null))
		{
			int itemIndex = taiWuXiShuaiJarItemUIController.ItemIndex;
			if (itemIndex < 0 || itemIndex >= m_crickets.Count)
			{
				taiWuXiShuaiJarItemUIController.UpdateView(null, -1, p3: false);
				return;
			}
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = m_crickets.get_Item(itemIndex);
			bool p2 = IsCricketSelected(taiWuXiShuaiCricketInfo);
			taiWuXiShuaiJarItemUIController.UpdateView(taiWuXiShuaiCricketInfo, FindCommonSlot(taiWuXiShuaiCricketInfo.CricketUid), p2);
		}
	}

	private void RefreshScrollItems(bool p1)
	{
		if (!(m_scrollRect == null))
		{
			m_scrollRect.totalCount = m_crickets.Count;
			if (m_crickets.Count <= 0)
			{
				m_scrollRect.RefillCells();
				return;
			}
			int p2 = ((!p1) ? Mathf.Clamp(m_scrollRect.StartItemIndex, 0, m_crickets.Count - 1) : 0);
			m_scrollRect.RefillCells(p2, p1);
		}
	}

	private void RefreshSlots()
	{
		for (int i = 0; i < m_slotCtrls.Count; i++)
		{
			TaiWuXiShuaiJarSlotUIController taiWuXiShuaiJarSlotUIController = m_slotCtrls.get_Item(i);
			if (!(taiWuXiShuaiJarSlotUIController == null))
			{
				TaiWuXiShuaiCricketInfo p = ((i < m_commonCrickets.Count) ? m_commonCrickets.get_Item(i) : null);
				bool p2 = m_panelStateValue == TaiWuXiShuaiJarPanelState.BattleSave && i == m_activeSlot;
				taiWuXiShuaiJarSlotUIController.Refresh(m_panelStateValue, p, p2);
			}
		}
	}

	private void RefreshBottom()
	{
		bool flag = m_panelStateValue == TaiWuXiShuaiJarPanelState.NormalSell;
		m_valueText.SetTextSafely(flag ? m_sellPrice.ToString() : m_currencyCount.ToString());
		m_totalNum.SetTextSafely($"{m_crickets.Count}/{m_cricketJarCapacity}");
	}

	private void RefreshSaveButtonState()
	{
		SetState(m_saveButtonState, IsCommonCricketsFilled() ? "Normal" : "Gray");
	}

	private bool IsCommonCricketsFilled()
	{
		if (m_commonCrickets.Count < 3)
		{
			return false;
		}
		for (int i = 0; i < 3; i++)
		{
			if (m_commonCrickets.get_Item(i) == null)
			{
				return false;
			}
		}
		return true;
	}

	private void RefreshCurrency(int p1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			if (m_currencyText != null)
			{
				m_currencyText.text = "0";
			}
			if (m_currencyIcon != null)
			{
				m_currencyIcon.sprite = null;
			}
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTaiWuXiShuaiEntryInfo.CurrencyItemId);
		if (m_currencyText != null)
		{
			m_currencyText.text = m_currencyCount.ToString();
		}
		if (m_currencyIcon != null)
		{
			m_currencyIcon.sprite = ((configDataItemInfo == null) ? null : AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		}
	}

	private static int GetCricketJarCapacity(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1)?.CricketJarCapacity ?? 0;
	}

	private bool IsCricketSelected(TaiWuXiShuaiCricketInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		switch (m_panelStateValue)
		{
		case TaiWuXiShuaiJarPanelState.Normal:
			if (m_detailCricketUid > 0)
			{
				return p1.CricketUid == m_detailCricketUid;
			}
			return false;
		case TaiWuXiShuaiJarPanelState.NormalSell:
			return m_sellCricketUids.Contains(p1.CricketUid);
		case TaiWuXiShuaiJarPanelState.BattleSave:
		{
			if (m_activeSlot < 0 || m_activeSlot >= m_commonCrickets.Count)
			{
				return false;
			}
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = m_commonCrickets.get_Item(m_activeSlot);
			if (taiWuXiShuaiCricketInfo != null)
			{
				return taiWuXiShuaiCricketInfo.CricketUid == p1.CricketUid;
			}
			return false;
		}
		default:
			return false;
		}
	}

	private int FindCommonSlot(long p1)
	{
		if (p1 <= 0)
		{
			return -1;
		}
		for (int i = 0; i < m_commonCrickets.Count; i++)
		{
			if (m_commonCrickets.get_Item(i) != null && m_commonCrickets.get_Item(i).CricketUid == p1)
			{
				return i;
			}
		}
		return -1;
	}

	private void OnCricketItemClick(long p1, GameObject p2)
	{
		ActionOnCricketClick?.Invoke(p1, p2);
	}

	private void OnSlotClick(int p1)
	{
		ActionOnSlotClick?.Invoke(p1);
	}

	private void SetPanelState(TaiWuXiShuaiJarPanelState p1)
	{
		SetState(m_panelState, GetPanelStateName(p1));
	}

	private void SetRootState(string p1)
	{
		SetState(m_rootState, p1);
	}

	private static void SetState(CommonUIStateController p1, string p2)
	{
		if (!(p1 == null) && !string.IsNullOrEmpty(p2) && p1.GetUIStateDescByName(p2) != null)
		{
			p1.SetToUIStateExtra(p2);
		}
	}

	private static string GetPanelStateName(TaiWuXiShuaiJarPanelState p1)
	{
		return p1 switch
		{
			TaiWuXiShuaiJarPanelState.NormalSell => "NormalSell", 
			TaiWuXiShuaiJarPanelState.BattleSave => "BattleSave", 
			_ => "Normal", 
		};
	}

	private static void ResetList<T>(List<T> p1, IReadOnlyList<T> p2)
	{
		p1.Clear();
		if (p2 != null)
		{
			for (int i = 0; i < p2.Count; i++)
			{
				p1.Add(p2.get_Item(i));
			}
		}
	}

	private void ResetSellUids(IReadOnlyCollection<long> p1)
	{
		m_sellCricketUids.Clear();
		if (p1 == null)
		{
			return;
		}
		foreach (long item in p1)
		{
			m_sellCricketUids.Add(item);
		}
	}

	private void ClearItemPool()
	{
		foreach (TaiWuXiShuaiJarItemUIController itemCtrl in m_itemCtrls)
		{
			if (!(itemCtrl == null))
			{
				itemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Remove(itemCtrl.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
				itemCtrl.ActionOnClick = null;
			}
		}
		if (m_easyObjectPool != null)
		{
			m_easyObjectPool.EventOnPoolObjectCreated -= OnPoolObjectCreated;
		}
		m_itemCtrls.Clear();
	}

	private void ClearSlots()
	{
		foreach (TaiWuXiShuaiJarSlotUIController slotCtrl in m_slotCtrls)
		{
			if (!(slotCtrl == null))
			{
				slotCtrl.ActionOnClick = null;
				slotCtrl.Clear();
			}
		}
		m_slotCtrls.Clear();
	}

	private void ClearDetail()
	{
		if (!(m_detailCtrl == null))
		{
			m_detailCtrl.Clear();
			m_detailCtrl = null;
		}
	}

	private void ClearViewCache()
	{
		m_crickets.Clear();
		m_commonCrickets.Clear();
		m_sellCricketUids.Clear();
		m_entryId = 0;
		m_panelStateValue = TaiWuXiShuaiJarPanelState.Normal;
		m_activeSlot = 0;
		m_detailCricketUid = 0L;
		m_sellPrice = 0;
		m_currencyCount = 0;
		m_cricketJarCapacity = 0;
	}
}
