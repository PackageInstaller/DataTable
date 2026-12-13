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

	public void Show(int _1, TaiWuXiShuaiJarPanelState _1, IReadOnlyList<TaiWuXiShuaiCricketInfo> _1, IReadOnlyList<TaiWuXiShuaiCricketInfo> _1, int _1, long _1, IReadOnlyCollection<long> _1, int _1)
	{
		m_entryId = _1;
		m_panelStateValue = _1;
		m_activeSlot = _1;
		m_detailCricketUid = _1;
		m_sellPrice = _1;
		m_currencyCount = TaiWuXiShuaiViewDataUtility.GetCurrencyCount(_1);
		m_cricketJarCapacity = GetCricketJarCapacity(_1);
		ResetList(m_crickets, _1);
		ResetList(m_commonCrickets, _1);
		ResetSellUids(_1);
		RefreshSaveButtonState();
		SetPanelState(_1);
		RefreshSlots();
		RefreshScrollItems(_1: false);
		RefreshCurrency(_1);
		RefreshBottom();
	}

	public void ShowDetail(TaiWuXiShuaiCricketInfo _1, GameObject _1)
	{
		m_detailCtrl?.Show(m_entryId, _1, _1);
	}

	public void RefreshDetail(TaiWuXiShuaiCricketInfo _1)
	{
		m_detailCtrl?.Refresh(m_entryId, _1);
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

	private void AddSlotCtrl(int _1, GameObject _1)
	{
		if (!(_1 == null))
		{
			TaiWuXiShuaiJarSlotUIController taiWuXiShuaiJarSlotUIController = _1.GetComponent<TaiWuXiShuaiJarSlotUIController>();
			if (taiWuXiShuaiJarSlotUIController == null)
			{
				taiWuXiShuaiJarSlotUIController = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiJarSlotUIController>(_1);
			}
			if (!(taiWuXiShuaiJarSlotUIController == null))
			{
				taiWuXiShuaiJarSlotUIController.SetSlotIndex(_1);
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
				m_itemTemplate.SetActiveSafely(_1: false);
			}
		}
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!(_1 != "item") && !(_1 == null))
		{
			TaiWuXiShuaiJarItemUIController taiWuXiShuaiJarItemUIController = _1.GetComponent<TaiWuXiShuaiJarItemUIController>();
			if (taiWuXiShuaiJarItemUIController == null)
			{
				taiWuXiShuaiJarItemUIController = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiJarItemUIController>(_1);
			}
			if (!(taiWuXiShuaiJarItemUIController == null))
			{
				taiWuXiShuaiJarItemUIController.Init(taiWuXiShuaiJarItemUIController, _1: false);
				TaiWuXiShuaiJarItemUIController taiWuXiShuaiJarItemUIController2 = taiWuXiShuaiJarItemUIController;
				taiWuXiShuaiJarItemUIController2.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Remove(taiWuXiShuaiJarItemUIController2.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
				TaiWuXiShuaiJarItemUIController taiWuXiShuaiJarItemUIController3 = taiWuXiShuaiJarItemUIController;
				taiWuXiShuaiJarItemUIController3.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(taiWuXiShuaiJarItemUIController3.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
				taiWuXiShuaiJarItemUIController.ActionOnClick = OnCricketItemClick;
				m_itemCtrls.Add(taiWuXiShuaiJarItemUIController);
			}
		}
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		TaiWuXiShuaiJarItemUIController taiWuXiShuaiJarItemUIController = _1 as TaiWuXiShuaiJarItemUIController;
		if (!(taiWuXiShuaiJarItemUIController == null))
		{
			int itemIndex = taiWuXiShuaiJarItemUIController.ItemIndex;
			if (itemIndex < 0 || itemIndex >= m_crickets.Count)
			{
				taiWuXiShuaiJarItemUIController.UpdateView(null, -1, _1: false);
				return;
			}
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = m_crickets.get_Item(itemIndex);
			bool flag = IsCricketSelected(taiWuXiShuaiCricketInfo);
			taiWuXiShuaiJarItemUIController.UpdateView(taiWuXiShuaiCricketInfo, FindCommonSlot(taiWuXiShuaiCricketInfo.CricketUid), flag);
		}
	}

	private void RefreshScrollItems(bool _1)
	{
		if (!(m_scrollRect == null))
		{
			m_scrollRect.totalCount = m_crickets.Count;
			if (m_crickets.Count <= 0)
			{
				m_scrollRect.RefillCells();
				return;
			}
			int num = ((!_1) ? Mathf.Clamp(m_scrollRect.StartItemIndex, 0, m_crickets.Count - 1) : 0);
			m_scrollRect.RefillCells(num, _1);
		}
	}

	private void RefreshSlots()
	{
		for (int i = 0; i < m_slotCtrls.Count; i++)
		{
			TaiWuXiShuaiJarSlotUIController taiWuXiShuaiJarSlotUIController = m_slotCtrls.get_Item(i);
			if (!(taiWuXiShuaiJarSlotUIController == null))
			{
				TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = ((i < m_commonCrickets.Count) ? m_commonCrickets.get_Item(i) : null);
				bool flag = m_panelStateValue == TaiWuXiShuaiJarPanelState.BattleSave && i == m_activeSlot;
				taiWuXiShuaiJarSlotUIController.Refresh(m_panelStateValue, taiWuXiShuaiCricketInfo, flag);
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

	private void RefreshCurrency(int _1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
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

	private static int GetCricketJarCapacity(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1)?.CricketJarCapacity ?? 0;
	}

	private bool IsCricketSelected(TaiWuXiShuaiCricketInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		switch (m_panelStateValue)
		{
		case TaiWuXiShuaiJarPanelState.Normal:
			if (m_detailCricketUid > 0)
			{
				return _1.CricketUid == m_detailCricketUid;
			}
			return false;
		case TaiWuXiShuaiJarPanelState.NormalSell:
			return m_sellCricketUids.Contains(_1.CricketUid);
		case TaiWuXiShuaiJarPanelState.BattleSave:
		{
			if (m_activeSlot < 0 || m_activeSlot >= m_commonCrickets.Count)
			{
				return false;
			}
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = m_commonCrickets.get_Item(m_activeSlot);
			if (taiWuXiShuaiCricketInfo != null)
			{
				return taiWuXiShuaiCricketInfo.CricketUid == _1.CricketUid;
			}
			return false;
		}
		default:
			return false;
		}
	}

	private int FindCommonSlot(long _1)
	{
		if (_1 <= 0)
		{
			return -1;
		}
		for (int i = 0; i < m_commonCrickets.Count; i++)
		{
			if (m_commonCrickets.get_Item(i) != null && m_commonCrickets.get_Item(i).CricketUid == _1)
			{
				return i;
			}
		}
		return -1;
	}

	private void OnCricketItemClick(long _1, GameObject _1)
	{
		ActionOnCricketClick?.Invoke(_1, _1);
	}

	private void OnSlotClick(int _1)
	{
		ActionOnSlotClick?.Invoke(_1);
	}

	private void SetPanelState(TaiWuXiShuaiJarPanelState _1)
	{
		SetState(m_panelState, GetPanelStateName(_1));
	}

	private void SetRootState(string _1)
	{
		SetState(m_rootState, _1);
	}

	private static void SetState(CommonUIStateController _1, string _1)
	{
		if (!(_1 == null) && !string.IsNullOrEmpty(_1) && _1.GetUIStateDescByName(_1) != null)
		{
			_1.SetToUIStateExtra(_1);
		}
	}

	private static string GetPanelStateName(TaiWuXiShuaiJarPanelState _1)
	{
		return _1 switch
		{
			TaiWuXiShuaiJarPanelState.NormalSell => "NormalSell", 
			TaiWuXiShuaiJarPanelState.BattleSave => "BattleSave", 
			_ => "Normal", 
		};
	}

	private static void ResetList<T>(List<T> _1, IReadOnlyList<T> _1)
	{
		_1.Clear();
		if (_1 != null)
		{
			for (int i = 0; i < _1.Count; i++)
			{
				_1.Add(_1.get_Item(i));
			}
		}
	}

	private void ResetSellUids(IReadOnlyCollection<long> _1)
	{
		m_sellCricketUids.Clear();
		if (_1 == null)
		{
			return;
		}
		foreach (long item in _1)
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
