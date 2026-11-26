using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Shop;
using MJUnionSDK;
using UnityEngine;
using UnityEngine.Events;

namespace Gameplay.UI.Page.Shop.ShopContent.GoodsCell;

public class GoodsCell_Diamond : GoodsCellBase
{
	private const string SHOP_TAG = "shopTag";

	private const string ACTIVE_EMPTY = "active_empty";

	private const string ACTIVE_ROOT = "active_root";

	private const string ACTIVE_CELL_TAG = "active_cellShopTag";

	protected const string GOODS_CELL = "goodsCell";

	protected const string ACTIVE_PREFABBOX = "active_prefabBox";

	protected const string PREFAB_BOX = "prefabBox";

	protected const string POS_CELLSHOPTAG = "pos_cellShopTag";

	protected const string IMG_BUYICON = "img_buyicon";

	protected const string PREFAB_BOX_START_ANIM = "prefabBox_startAnim";

	protected const string PREFAB_BOX_ANIM = "prefabBox_anim";

	protected const string BTN_HOVER_IN = "btn_hoverIn";

	protected const string BTN_HOVER_OUT = "btn_hoverOut";

	protected const string RECT_PREFAB_BOX = "rect_prefabBox";

	protected const string TXT_NAME_GIFT = "txt_nameGift";

	protected const string TXT_DESC_GIFT = "txt_descGift";

	protected const string POS_SPINE = "pos_spine";

	private UIBindingBinderWrap<ShopTagItem> m_shopTag;

	private GameObjectBinderWrapBool m_activeEmpty;

	private GameObjectBinderWrapBool m_activeRoot;

	private GameObjectBinderWrapBool m_activeCellTag;

	protected RectTransformBinderWrapVector2 m_goodsCell;

	protected GameObjectBinderWrapBool m_activePrefabBox;

	protected LPaintingScalerBinderWrap<string> m_prefabBox;

	protected RectTransformBinderWrapVector2 m_shopTagPos;

	protected LImageBinderWrap<string> m_imgBuyIcon;

	protected LPaintingScalerBinderWrap<string> m_prefabBoxStartAnim;

	protected LPaintingScalerBinderWrap<string> m_prefabBoxAnim;

	protected LButtonBinderWrap<UnityAction> m_onBtnHoverIn;

	protected LButtonBinderWrap<UnityAction> m_onBtnHoverOut;

	protected RectTransform m_rectPrefabBox;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameGift;

	private LTextMeshProUGUIBinderWrap<string> m_txtDescGift;

	protected RectTransformBinderWrapVector2 m_spinePos;

	protected const string CTRL_GIFT_STATUS = "ctrl_giftStatus";

	protected LUIStateController m_ctrlGiftStatus;

	public int m_shopId;

	private ShopTagItem shopTagModule;

	private MJSDKProductInfo m_sdkProductInfo;

	private TDMallRechargeDiamond m_diamondCfg;

	private bool m_isFirstRecharge = true;

	private bool m_isSpineInit;

	private double m_lastClickTime;

	public readonly List<Vector2> ROOT_POSITION = new List<Vector2>
	{
		new Vector2(15f, -17f),
		new Vector2(-6f, -70f),
		new Vector2(-32f, -19f),
		new Vector2(14f, -28f),
		new Vector2(-9f, -81f),
		new Vector2(-32f, -28f)
	};

	public readonly List<Vector2> SPINE_POSITION = new List<Vector2>
	{
		new Vector2(-9f, -79f),
		new Vector2(-18f, -87f),
		new Vector2(-13f, -84f),
		new Vector2(12f, -68f),
		new Vector2(-24f, -70f),
		new Vector2(-11f, -80f)
	};

	public readonly List<Vector2> TAG_POSITION = new List<Vector2>
	{
		new Vector2(50f, -10f),
		new Vector2(61f, -7f),
		new Vector2(58f, 1f),
		new Vector2(61f, 35f),
		new Vector2(62f, 31f),
		new Vector2(58f, 35f)
	};

	private bool m_canHover = true;

	private int m_countdownTimerId = -1;

	private readonly int CHANGE_ANIM_TIME = 8;

	private ShopStore mShopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_shopTag = new UIBindingBinderWrap<ShopTagItem>("shopTag", bind, this);
		m_activeEmpty = new GameObjectBinderWrapBool("active_empty", bind);
		m_activeRoot = new GameObjectBinderWrapBool("active_root", bind);
		m_activeCellTag = new GameObjectBinderWrapBool("active_cellShopTag", bind);
		m_goodsCell = new RectTransformBinderWrapVector2("goodsCell", bind);
		m_activePrefabBox = new GameObjectBinderWrapBool("active_prefabBox", bind);
		m_prefabBox = new LPaintingScalerBinderWrap<string>("prefabBox", bind);
		m_shopTagPos = new RectTransformBinderWrapVector2("pos_cellShopTag", bind);
		m_imgBuyIcon = new LImageBinderWrap<string>("img_buyicon", bind);
		m_prefabBoxStartAnim = new LPaintingScalerBinderWrap<string>("prefabBox_startAnim", bind);
		m_prefabBoxAnim = new LPaintingScalerBinderWrap<string>("prefabBox_anim", bind);
		m_onBtnHoverIn = new LButtonBinderWrap<UnityAction>("btn_hoverIn", bind);
		m_onBtnHoverOut = new LButtonBinderWrap<UnityAction>("btn_hoverOut", bind);
		m_rectPrefabBox = bind.GetComponent<RectTransform>("rect_prefabBox");
		m_txtNameGift = new LTextMeshProUGUIBinderWrap<string>("txt_nameGift", bind);
		m_txtDescGift = new LTextMeshProUGUIBinderWrap<string>("txt_descGift", bind);
		m_ctrlGiftStatus = bind.GetComponent<LUIStateController>("ctrl_giftStatus");
		m_spinePos = new RectTransformBinderWrapVector2("pos_spine", bind);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyRechargeDiamondGoodsSuccess, OnBuyRechargeDiamondSuccess);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.GetNoneMallSDKInfo, OnGetNoneMallSDKInfo);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.EnterShopMove, PlayEnterAnim);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyRechargeDiamondGoodsSuccess, OnBuyRechargeDiamondSuccess);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.GetNoneMallSDKInfo, OnGetNoneMallSDKInfo);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.EnterShopMove, PlayEnterAnim);
		m_shopTag.Dispose();
	}

	public override void Created()
	{
		shopTagModule = m_shopTag.Value;
		m_activeCellTag.Value = true;
		m_onBtnHoverIn.Add = OnBtnHoverIn;
		m_onBtnHoverOut.Add = OnBtnHoverOut;
		if (m_ctrlGiftStatus != null)
		{
			m_ctrlGiftStatus.Bind(bind);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_onBtnHoverIn.Remove = OnBtnHoverIn;
		m_onBtnHoverOut.Remove = OnBtnHoverOut;
		StopCountdown();
	}

	public void SetData(int purchaseSDKId, int shopId, int index)
	{
		m_shopId = shopId;
		m_activeRoot.Value = purchaseSDKId != -1;
		m_activeEmpty.Value = purchaseSDKId == -1;
		TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(901);
		m_imgBuyIcon.Value = data.icon[0];
		m_goodsCell.Value = ROOT_POSITION.get_Item(index);
		m_shopTagPos.Value = TAG_POSITION.get_Item(index);
		m_spinePos.Value = SPINE_POSITION.get_Item(index);
		if (purchaseSDKId != -1)
		{
			m_isFirstRecharge = mShopStore.GetIsRechargeDiamondItemFirstCharge(purchaseSDKId);
			m_diamondCfg = TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetData(purchaseSDKId, showErrorTips: false);
			m_sdkProductInfo = mShopStore.GetNonMallGoodsSDKProductInfo(m_diamondCfg.purchaseSdkID);
			string diamondGoodsName = GetDiamondGoodsName();
			string text = m_sdkProductInfo?.priceDisplay ?? TDWordsTable.GetValue("ui_mallshop_not_sdk_btntext");
			if (Application.isEditor && text == string.Empty)
			{
				text = $"￥{TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetData(purchaseSDKId).GetRepeatPurchaseTiedDiamondNum() / 10}";
			}
			string itemIcon = ((m_diamondCfg.icon != null && m_diamondCfg.icon.Length != 0) ? m_diamondCfg.icon[0] : string.Empty);
			SetDisplay(itemIcon, diamondGoodsName, text, null);
			RefreshTagStatus();
			RefreshGiftDesc();
			if (!m_isSpineInit)
			{
				RefreshSpine();
			}
		}
	}

	public string GetDiamondGoodsName()
	{
		int rechargeDiamondNum = m_diamondCfg.rechargeDiamondNum;
		string text = string.Format(arg0: (!m_isFirstRecharge) ? (rechargeDiamondNum + m_diamondCfg.rechargeBonus) : (rechargeDiamondNum + m_diamondCfg.firstRechargeBonus), format: TDWordsTable.GetValue("ui_pageShop_recharge4"));
		m_txtNameGift.Value = text;
		OnRefreshGoodsName(text);
		return text;
	}

	public void RefreshGiftDesc()
	{
		int num = 0;
		num = ((!m_isFirstRecharge) ? m_diamondCfg.rechargeBonus : m_diamondCfg.firstRechargeBonus);
		if (num > 0)
		{
			m_ctrlGiftStatus.ChangeStatus(1);
			FormatLangString formatLangString = FormatLangString.Get(TDWordsTable.GetData("ui_pageShop_recharge1").words, m_diamondCfg.rechargeDiamondNum, num);
			m_txtDescGift.Value = formatLangString.Value;
		}
		else
		{
			m_ctrlGiftStatus.ChangeStatus(0);
		}
	}

	public void RefreshTagStatus()
	{
		m_activeCellTag.Value = true;
		if (m_isFirstRecharge)
		{
			if (m_diamondCfg.firstspecialTips.Count > 0)
			{
				shopTagModule.SetDiamondGiftTag(0);
			}
			else
			{
				m_activeCellTag.Value = false;
			}
		}
		else if (m_diamondCfg.specialTips.Count > 0)
		{
			shopTagModule.SetDiamondGiftTag(1);
		}
		else
		{
			m_activeCellTag.Value = false;
		}
	}

	public void RefreshSpine()
	{
		string[] iconSpine = m_diamondCfg.iconSpine;
		bool flag = iconSpine != null && iconSpine.Length > 0;
		m_goItem.Value = !flag;
		m_activePrefabBox.Value = flag;
		if (flag)
		{
			m_prefabBox.Value = m_diamondCfg.iconSpine.SafeGetData(0);
			m_prefabBoxStartAnim.Value = "Normal";
		}
		m_isSpineInit = true;
	}

	public void ChangeFXActive(bool isShow)
	{
		if (m_rectPrefabBox.childCount <= 0 || !(m_rectPrefabBox.GetChild(0) != null))
		{
			return;
		}
		for (int i = 0; i < m_rectPrefabBox.GetChild(0).childCount; i++)
		{
			if (m_rectPrefabBox.GetChild(0).GetChild(i).name == "FX")
			{
				m_rectPrefabBox.GetChild(0).GetChild(i).SetActive(isShow);
			}
		}
	}

	protected override void OnItemClicked()
	{
		double nowServer = TimeUtility.NowServer;
		if (!(nowServer < m_lastClickTime))
		{
			m_lastClickTime = nowServer + 3.0;
			mShopStore.BuyNoneMallPurchaseGoods(m_diamondCfg.purchaseSdkID, m_diamondCfg.goodsName.value);
			mShopStore.ClickMallGiftStaticPoint(m_diamondCfg.purchaseSdkID);
			mShopStore.RechargeClickStaticPointBySDKId(m_diamondCfg.purchaseSdkID);
		}
	}

	public void OnBuyRechargeDiamondSuccess(EShopEvent id, VarList args)
	{
		if (args.GetInt(0) == m_diamondCfg.purchaseSdkID)
		{
			m_isFirstRecharge = false;
			RefreshTagStatus();
			RefreshGiftDesc();
			GetDiamondGoodsName();
		}
	}

	public void OnGetNoneMallSDKInfo(EShopEvent id, VarList args)
	{
		int num = args.GetInt(0);
		if (m_diamondCfg.purchaseSdkID == num)
		{
			m_sdkProductInfo = mShopStore.GetNonMallGoodsSDKProductInfo(m_diamondCfg.purchaseSdkID);
			string cost = m_sdkProductInfo?.priceDisplay ?? TDWordsTable.GetValue("ui_mallshop_not_sdk_btntext");
			RefreshCostDisplayFromPurchaseSDK(cost);
		}
	}

	public void ChangeAnim(string animName)
	{
		m_prefabBoxAnim.Value = animName;
	}

	private void PlayEnterAnim(EShopEvent id, VarList args)
	{
		m_canHover = false;
		TimerMgr.instance.Once((float _) =>
		{
			m_canHover = true;
		}, 2f);
	}

	public void OnBtnHoverIn()
	{
		if (m_canHover)
		{
			ChangeFXActive(isShow: true);
			ChangeAnim("HL_FadeIN");
			AudioManager.Play(m_diamondCfg.hoverAudio);
			StopCountdown();
			m_countdownTimerId = TimerMgr.instance.Repeat((float _) =>
			{
				ChangeAnim("HL_Loop");
			}, CHANGE_ANIM_TIME);
		}
	}

	public void OnBtnHoverOut()
	{
		if (m_canHover)
		{
			StopCountdown();
			ChangeFXActive(isShow: false);
			ChangeAnim("Normal");
		}
	}

	private void StopCountdown()
	{
		if (m_countdownTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_countdownTimerId);
			m_countdownTimerId = -1;
		}
	}
}
