using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CommonActivityStoreUIController : UIControllerBase, IStore
{
	private StoreId m_storeId;

	private bool m_isGearScrollingSoundPlaying;

	private float m_fgrigTimeScroll;

	private StoreNPC m_NPC = new StoreNPC();

	private List<CommonStoreGoldWareItem> m_itemList = new List<CommonStoreGoldWareItem>();

	private List<StoreCurrencySlot> m_currencySlotList = new List<StoreCurrencySlot>();

	private GameObjectPool<CommonStoreGoldWareItem> m_storeItemPool = new GameObjectPool<CommonStoreGoldWareItem>();

	private const string m_activityTitleName = "Activity";

	private const string m_diTingTitleName = "DiTing";

	private const string m_dustOfTimeTitleName = "ShiZhiChen";

	public Action ActionOnExchangeFragmentBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Panel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateController;

	[AutoBind("./PlayerCurrency/Material1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currencySlot1;

	[AutoBind("./PlayerCurrency/Material2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currencySlot2;

	[AutoBind("./Panel/Shop/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_storeItemListRoot;

	[AutoBind("./Panel/Shop/ItemListScrollView/Viewport/Content/ShopItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_storeItemPrefab;

	[AutoBind("./Panel/Shop/ItemListScrollView/Viewport/Content/NewShopItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_storeItemPrefab4TwoCurrency;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Panel/Shop/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_itemListContent;

	[AutoBind("./Panel/Shop/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Panel/Shop/BGImages/WheelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_tweenAnimator;

	[AutoBind("./DialogGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateDlg;

	[AutoBind("./DialogGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDlgContent;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_npcRoot;

	[AutoBind("./Char/CharBtn", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btnChr;

	[AutoBind("./Title", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_storeTitleUICtl;

	[AutoBind("./ExchangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_exchangeBtn;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public event Action<StoreGoldWareItem> EventOnStoreItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencySlotList.Clear();
		m_currencySlotList.Add(GameObjectUtility.AddControllerToGameObject<StoreCurrencySlot>(m_currencySlot1));
		m_currencySlotList.Add(GameObjectUtility.AddControllerToGameObject<StoreCurrencySlot>(m_currencySlot2));
		if (m_scrollRect != null)
		{
			m_scrollRect.onValueChanged.AddListener(delegate
			{
				EnableWheel(_1: true, m_scrollRect.velocity.y);
				m_fgrigTimeScroll = 0.2f;
			});
		}
		EnableWheel(false);
		m_uiStateDlg.SetToUIStateExtra("Close", true);
		m_NPC.m_uiStateDlg = m_uiStateDlg;
		m_NPC.m_txtDlgContent = m_txtDlgContent;
		m_NPC.Create(m_npcRoot.transform, StoreId.StoreId_FuTuTa);
		SetButtonClickListener("m_btnChr", OnNpcClick);
		m_exchangeBtn.AddClickListener(OnExchangeBtnClick);
	}

	public void Init(bool _1 = false)
	{
		GameObject gameObject = (_1 ? m_storeItemPrefab4TwoCurrency : m_storeItemPrefab);
		m_storeItemPool.Setup(gameObject, m_storeItemListRoot);
	}

	public void UpdateWheel()
	{
		if (m_tweenAnimator != null && m_fgrigTimeScroll > 0f)
		{
			m_fgrigTimeScroll -= Time.deltaTime;
			if (m_fgrigTimeScroll < 0f)
			{
				EnableWheel(false);
			}
		}
	}

	public bool IsItemListNeedRefresh()
	{
		foreach (CommonStoreGoldWareItem item in m_itemList)
		{
			GoldWareItemData data = item.m_data;
			if (PlayerContext.GetCurrServerTime() > data.refreshTime)
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateItemRefreshTime()
	{
		foreach (CommonStoreGoldWareItem item in m_itemList)
		{
			GoldWareItemData data = item.m_data;
			if (data.sellout && data.showrefresh)
			{
				TimeSpan timeSpan = data.refreshTime - PlayerContext.GetCurrServerTime();
				if (timeSpan.Days <= 0)
				{
					string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GoodStartSale);
					item.m_txtComingsoon.text = string.Format(format, UIUtility.TimeSpanToStringDay2(timeSpan));
				}
			}
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		if (_1)
		{
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_panelStateController, "Shop", false, true));
		}
		return null;
	}

	public void UpdateNPC()
	{
		m_NPC.Update();
	}

	public void PlaySpVoice()
	{
		m_NPC.PlaySpVoice();
	}

	public void UpdatePanel(StoreId _1, List<GoldWareItemData> _1, List<int> _1)
	{
		m_storeId = _1;
		UpdateTitle();
		UpdateStoreItemList(_1);
		UpdateCurrencyPanel(_1);
	}

	public void ResetItemListPos()
	{
		m_NPC.Reset();
		m_NPC.UpdateNPCPerformatceInfo(this);
		if (!(m_itemListContent == null))
		{
			Vector2 anchoredPosition = m_itemListContent.anchoredPosition;
			anchoredPosition.y = 0f;
			m_itemListContent.anchoredPosition = anchoredPosition;
		}
	}

	private void UpdateTitle()
	{
		switch (m_storeId)
		{
		case StoreId.StoreId_FuTuTa:
			m_storeTitleUICtl.SetToUIStateExtra("Activity", false, false);
			break;
		case StoreId.StoreId_DustOfTime:
			m_storeTitleUICtl.SetToUIStateExtra("ShiZhiChen", false, false);
			break;
		default:
			m_storeTitleUICtl.SetToUIStateExtra("DiTing", false, false);
			break;
		}
	}

	private void UpdateStoreItemList(List<GoldWareItemData> _1)
	{
		m_storeItemPool.Deactive();
		m_itemList.Clear();
		foreach (GoldWareItemData item in _1)
		{
			CommonStoreGoldWareItem commonStoreGoldWareItem = m_storeItemPool.Allocate(out var _2);
			commonStoreGoldWareItem.FillItem(item);
			if (_2)
			{
				commonStoreGoldWareItem.BuyOperation = (Action<StoreGoldWareItem>)Delegate.Combine(commonStoreGoldWareItem.BuyOperation, new Action<StoreGoldWareItem>(OnStoreItemClick));
				m_itemList.Add(commonStoreGoldWareItem);
			}
		}
	}

	public void UpdateCurrencyPanel(List<int> _1)
	{
		for (int i = 0; i < m_currencySlotList.Count; i++)
		{
			if (i >= _1.Count)
			{
				m_currencySlotList.get_Item(i).SetActiveSafely(_1: false);
				continue;
			}
			m_currencySlotList.get_Item(i).SetActiveSafely(_1: true);
			m_currencySlotList.get_Item(i).ShowItem(_1.get_Item(i));
		}
	}

	private void EnableWheel(bool _1, float _1 = 0f)
	{
		if (m_tweenAnimator == null)
		{
			return;
		}
		if (!_1)
		{
			m_tweenAnimator.StopPlayback();
			m_tweenAnimator.enabled = false;
			AudioPlayUtility.Stop3DSound("", m_tweenAnimator.gameObject, 300);
			m_isGearScrollingSoundPlaying = false;
			AudioPlayUtility.SetRTPC("RTPC_StoreGearScrollSpeed", 0f, m_tweenAnimator.gameObject);
			return;
		}
		m_tweenAnimator.enabled = true;
		m_tweenAnimator.StartPlayback();
		float num = Mathf.Clamp(_1 / 800f, -3f, 3f);
		m_tweenAnimator.speed = num;
		if ((double)Mathf.Abs(num) < 0.1)
		{
			if (m_isGearScrollingSoundPlaying)
			{
				AudioPlayUtility.SetRTPC("RTPC_StoreGearScrollSpeed", Mathf.Abs(num), m_tweenAnimator.gameObject);
				AudioPlayUtility.Stop3DSound("", m_tweenAnimator.gameObject, 300);
				m_isGearScrollingSoundPlaying = false;
			}
		}
		else
		{
			if (!m_isGearScrollingSoundPlaying)
			{
				AudioPlayUtility.Play3DSound("UI_Jiaoyi_GearWheel_Scroll", m_tweenAnimator.gameObject);
				m_isGearScrollingSoundPlaying = true;
			}
			AudioPlayUtility.SetRTPC("RTPC_StoreGearScrollSpeed", Mathf.Abs(num), m_tweenAnimator.gameObject);
		}
	}

	private void OnStoreItemClick(StoreGoldWareItem _1)
	{
		if (EventOnStoreItemClick != null)
		{
			EventOnStoreItemClick(_1);
		}
	}

	private void OnNpcClick(UIControllerBase _1)
	{
		m_NPC.NPCClick();
	}

	private void OnExchangeBtnClick()
	{
		ActionOnExchangeFragmentBtnClick?.Invoke();
	}

	public bool HasValidGoods(int _1, ref string _1)
	{
		for (int i = 0; i < m_itemList.Count; i++)
		{
			CommonStoreGoldWareItem commonStoreGoldWareItem = m_itemList.get_Item(i);
			if (commonStoreGoldWareItem.m_data.storeitemId == _1)
			{
				if (commonStoreGoldWareItem.m_data.sellout || commonStoreGoldWareItem.m_data.lockedType != StoreItemUnlockType.StoreItemUnlockType_None)
				{
					return false;
				}
				_1 = commonStoreGoldWareItem.m_txtName.text;
				return true;
			}
		}
		return false;
	}

	public StoreId GetStoreID()
	{
		return m_storeId;
	}

	public int GoodsCount()
	{
		return m_itemList.Count;
	}
}
