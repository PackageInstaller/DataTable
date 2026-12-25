using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.Comp.Base.ClimbTower;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanEventTreasureStoreUIController : UIControllerBase
{
	private GameObjectPool<XuanYuanEventTreasureStoreItemUIController> m_itemPool;

	private XuanYuanEventTreasureExchangeUICtroller m_itemExchange;

	private int m_towerId;

	private int m_eventId;

	private bool m_isGearScrollingSoundPlaying;

	private float m_fgrigTimeScroll;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./PlayerCurrency/ValueGroup/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currency14Icon;

	[AutoBind("./PlayerCurrency/ValueGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currency14Value;

	[AutoBind("./PlayerCurrency/ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_currency14TipBtn;

	[AutoBind("./Detail/Bg/WheelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_tweenAnimator;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemParent;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/ShopItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item;

	public event Action<int> EventOnBuyTreasure;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool = new GameObjectPool<XuanYuanEventTreasureStoreItemUIController>();
		m_itemPool.Setup(m_item, m_itemParent);
		m_item.SetActiveSafely(p2: false);
		if (m_scrollRect != null)
		{
			m_scrollRect.onValueChanged.AddListener((Vector2 p1) =>
			{
				EnableWheel(p1: true, m_scrollRect.velocity.y);
				m_fgrigTimeScroll = 0.2f;
			});
		}
		EnableWheel(p1: false);
		UIUtility.SetItemIcon(m_currency14Icon, 14, ItemType.ItemType_Currency);
		m_currency14TipBtn.OnClick.AddListener(OnCurrencyTipBtnClick);
	}

	public void UpdateItems(int p1, int p2, List<int> p3)
	{
		m_towerId = p1;
		m_eventId = p2;
		m_itemPool.Deactive();
		m_itemParent.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
		int num = p3?.Count ?? 0;
		bool p4 = false;
		for (int i = 0; i < num; i++)
		{
			XuanYuanEventTreasureStoreItemUIController xuanYuanEventTreasureStoreItemUIController = m_itemPool.Allocate(out p4);
			if (p4)
			{
				xuanYuanEventTreasureStoreItemUIController.SetButtonClickListener("m_itemBtn", OnItemClick);
			}
			xuanYuanEventTreasureStoreItemUIController.UpdateItem(p1, p2, p3.get_Item(i));
		}
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024GpD(m_towerId) : null);
		if (climbTowerGame != null)
		{
			m_currency14Value.text = climbTowerGame.GetGameCurrencyCount(CurrencyType.CurrencyType_ClimbTowerCoin).ToString();
		}
	}

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private void OnItemClick(UIControllerBase p1)
	{
		XuanYuanEventTreasureStoreItemUIController xuanYuanEventTreasureStoreItemUIController = p1 as XuanYuanEventTreasureStoreItemUIController;
		if (!XuanYuanSwordTowerEvents.IsTreasureSeldout(xuanYuanEventTreasureStoreItemUIController.m_towerId, xuanYuanEventTreasureStoreItemUIController.m_eventId, xuanYuanEventTreasureStoreItemUIController.m_treasureId))
		{
			GetExchangeCtroller().Show(m_towerId, m_eventId, xuanYuanEventTreasureStoreItemUIController.m_treasureId);
		}
	}

	private void OnItemBuyClick(UIControllerBase p1)
	{
		XuanYuanEventTreasureExchangeUICtroller xuanYuanEventTreasureExchangeUICtroller = p1 as XuanYuanEventTreasureExchangeUICtroller;
		xuanYuanEventTreasureExchangeUICtroller.m_stateCtrl.SetToUIStateExtra("Close");
		if (EventOnBuyTreasure != null)
		{
			EventOnBuyTreasure(xuanYuanEventTreasureExchangeUICtroller.m_treasureId);
		}
	}

	private void OnCurrencyTipBtnClick()
	{
		CommonItemIconUIController.ShowDefaultItemClickDesc(ItemType.ItemType_Currency, 14, m_currency14TipBtn.gameObject);
	}

	private void OnItemBuyCloseBtnClick(UIControllerBase p1)
	{
		(p1 as XuanYuanEventTreasureExchangeUICtroller).m_stateCtrl.SetToUIStateExtra("Close");
	}

	private XuanYuanEventTreasureExchangeUICtroller GetExchangeCtroller()
	{
		if (null == m_itemExchange)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/StoreWindowUIPrefab.prefab"));
			m_itemExchange = GameObjectUtility.AddControllerToGameObject<XuanYuanEventTreasureExchangeUICtroller>(gameObject);
			m_itemExchange.SetButtonClickListener("m_buyBtn", OnItemBuyClick);
			m_itemExchange.SetButtonClickListener("m_backButton", OnItemBuyCloseBtnClick);
			gameObject.transform.SetParent(transform, worldPositionStays: false);
		}
		return m_itemExchange;
	}

	private void Update()
	{
		UpdateWheel();
	}

	private void UpdateWheel()
	{
		if (m_tweenAnimator != null && m_fgrigTimeScroll > 0f)
		{
			m_fgrigTimeScroll -= Time.deltaTime;
			if (m_fgrigTimeScroll < 0f)
			{
				EnableWheel(p1: false);
			}
		}
	}

	private void EnableWheel(bool p1, float p2 = 0f)
	{
		if (m_tweenAnimator == null)
		{
			return;
		}
		if (!p1)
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
		float num = Mathf.Clamp(p2 / 800f, -3f, 3f);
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
}
