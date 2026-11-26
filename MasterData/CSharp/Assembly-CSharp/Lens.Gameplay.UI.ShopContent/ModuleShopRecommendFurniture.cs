using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopRecommendFurniture : MoudleShopRecommendBase
{
	protected const string BTN_GOTO = "btn_goto";

	protected const string ACTIVE_SOLD_OUT = "active_sold_out";

	protected const string ACTIVE_GOTO = "active_goto";

	protected const string IMG_BG = "img_bg";

	protected const string TXT_TIME = "txt_time";

	protected const string BTN_SOLD_OUT = "btn_soldOut";

	protected const string MODULE_SHOP_TAG = "module_shop_tag";

	protected const string ACTIVE_SPECIAL_TIPS = "active_specialTips";

	protected const string ACTIVE_LIMIT_TIME = "active_limit_time";

	protected const string TXT_HERO_NAME = "txt_hero_name";

	protected const string TXT_SHOP_NAME = "txt_shop_name";

	protected const string ACTIVE_HEAD = "active_head";

	protected const string CELL_HEAD = "cell_head";

	protected const string ACTIVE_HEAD_FRAME = "active_head_frame";

	protected const string CELL_HEAD_FRAME = "cell_head_frame";

	protected const string ACTIVE_DORM = "active_dorm";

	protected const string CELL_DORM = "cell_dorm";

	protected const string ACTIVE_CLOTH = "active_cloth";

	protected const string CELL_CLOTH = "cell_cloth";

	protected const string MODULE_GOODS_COST_INFO = "module_goods_cost_info";

	protected const string IMG_CARD_HERO = "img_card_hero";

	protected const string IMG_CARD_FRAME = "img_card_frame";

	protected const string IMG_HERO = "img_hero";

	protected const string TXT_TITLE_COLOR = "txt_title_color";

	protected const string IMG_CHAR_FX = "img_char_fx";

	protected LButtonBinderWrap<UnityAction> m_btnGoto;

	protected GameObjectBinderWrapBool m_activeSoldOut;

	protected GameObjectBinderWrapBool m_activeGoto;

	protected LImageBinderWrap<string> m_imgBg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected GameObjectBinderWrapBool m_btnSoldOut;

	protected UIBindingBinderWrap<ShopTagItem> m_moduleShopTag;

	protected GameObjectBinderWrapBool m_activeSpecialTips;

	protected GameObjectBinderWrapBool m_activeLimitTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtHeroName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtShopName;

	protected GameObjectBinderWrapBool m_activeHead;

	protected UIBindingBinderWrap<CellShopRecommendFurniture> m_cellHead;

	protected GameObjectBinderWrapBool m_activeHeadFrame;

	protected UIBindingBinderWrap<CellShopRecommendFurniture> m_cellHeadFrame;

	protected GameObjectBinderWrapBool m_activeDorm;

	protected UIBindingBinderWrap<CellShopRecommendFurniture> m_cellDorm;

	protected GameObjectBinderWrapBool m_activeCloth;

	protected UIBindingBinderWrap<CellShopRecommendFurniture> m_cellCloth;

	protected UIBindingBinderWrap<CellShopRecommendGoodsCostInfo> m_moduleGoodsCostInfo;

	protected LImageBinderWrap<string> m_imgCardHero;

	protected LImageBinderWrap<string> m_imgCardFrame;

	protected LImageBinderWrap<string> m_imgHero;

	protected LTextMeshProUGUIBinderWrapColor m_txtTitleColor;

	protected LImageBinderWrap<string> m_imgCharFx;

	protected const string STATUS_CTRL = "statusCtrl";

	protected const string RECT_COST = "rect_cost";

	protected const string ANIM = "anim";

	protected const string BG_GRADIENT = "bg_gradient";

	protected const string LINE1_GRADIENT = "line1_gradient";

	protected const string CHAR_GRADIENT = "char_gradient";

	protected LUIStateController m_statusCtrl;

	protected RectTransform m_rectCost;

	protected Animation m_anim;

	protected LUIGradient m_bgGradient;

	protected LUIGradient m_line1Gradient;

	protected LUIGradient m_charGradient;

	private readonly Dictionary<int, int> m_statusCtrMap = new Dictionary<int, int>
	{
		[70101] = 0,
		[70102] = 1,
		[70103] = 2
	};

	private List<RewardData> m_showRewardList = new List<RewardData>();

	private int m_shopId;

	private bool m_isSoldOut;

	private int m_goodsId;

	private int m_goodsType;

	private readonly Dictionary<int, List<(float location, Color color)>> m_bgGradientMap = new Dictionary<int, List<(float, Color)>>
	{
		[70101] = new List<(float, Color)>
		{
			(0.25f, UColor.HEXtoColor("F7F7F7")),
			(0.6f, UColor.HEXtoColor("8A9D99")),
			(0.88f, UColor.HEXtoColor("4B6861"))
		},
		[70102] = new List<(float, Color)>
		{
			(0.25f, UColor.HEXtoColor("F7F7F7")),
			(0.6f, UColor.HEXtoColor("D0B6CF")),
			(0.88f, UColor.HEXtoColor("774773"))
		},
		[70103] = new List<(float, Color)>
		{
			(0.25f, UColor.HEXtoColor("F7F7F7")),
			(0.6f, UColor.HEXtoColor("C8A3A3")),
			(0.88f, UColor.HEXtoColor("87302C"))
		}
	};

	private readonly Dictionary<int, List<(float location, Color color)>> m_line1GradientMap = new Dictionary<int, List<(float, Color)>>
	{
		[70101] = new List<(float, Color)>
		{
			(0f, UColor.HEXtoColor("4B6861")),
			(1f, UColor.HEXtoColor("97B2A6"))
		},
		[70102] = new List<(float, Color)>
		{
			(0f, UColor.HEXtoColor("7F3D7A")),
			(1f, UColor.HEXtoColor("EAB0E1"))
		},
		[70103] = new List<(float, Color)>
		{
			(0f, UColor.HEXtoColor("6B262D")),
			(1f, UColor.HEXtoColor("B29797"))
		}
	};

	private readonly Dictionary<int, List<(float location, Color color)>> m_charGradientMap = new Dictionary<int, List<(float, Color)>>
	{
		[70101] = new List<(float, Color)>
		{
			(0f, UColor.HEXtoColor("93E2A3")),
			(1f, UColor.HEXtoColor("FFFFFF"))
		},
		[70102] = new List<(float, Color)>
		{
			(0f, UColor.HEXtoColor("E093E2")),
			(1f, UColor.HEXtoColor("FFFFFF"))
		},
		[70103] = new List<(float, Color)>
		{
			(0f, UColor.HEXtoColor("E29793")),
			(1f, UColor.HEXtoColor("FFFFFF"))
		}
	};

	public override void BindComponent()
	{
		base.BindComponent();
		m_statusCtrl = bind.GetComponent<LUIStateController>("statusCtrl");
		m_rectCost = bind.GetComponent<RectTransform>("rect_cost");
		m_anim = bind.GetComponent<Animation>("anim");
		m_bgGradient = bind.GetComponent<LUIGradient>("bg_gradient");
		m_line1Gradient = bind.GetComponent<LUIGradient>("line1_gradient");
		m_charGradient = bind.GetComponent<LUIGradient>("char_gradient");
		m_btnGoto = new LButtonBinderWrap<UnityAction>("btn_goto", bind);
		m_activeSoldOut = new GameObjectBinderWrapBool("active_sold_out", bind);
		m_activeGoto = new GameObjectBinderWrapBool("active_goto", bind);
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_btnSoldOut = new GameObjectBinderWrapBool("btn_soldOut", bind);
		m_moduleShopTag = new UIBindingBinderWrap<ShopTagItem>("module_shop_tag", bind, this);
		m_activeSpecialTips = new GameObjectBinderWrapBool("active_specialTips", bind);
		m_activeLimitTime = new GameObjectBinderWrapBool("active_limit_time", bind);
		m_txtHeroName = new LTextMeshProUGUIBinderWrap<string>("txt_hero_name", bind);
		m_txtShopName = new LTextMeshProUGUIBinderWrap<string>("txt_shop_name", bind);
		m_activeHead = new GameObjectBinderWrapBool("active_head", bind);
		m_cellHead = new UIBindingBinderWrap<CellShopRecommendFurniture>("cell_head", bind, this);
		m_activeHeadFrame = new GameObjectBinderWrapBool("active_head_frame", bind);
		m_cellHeadFrame = new UIBindingBinderWrap<CellShopRecommendFurniture>("cell_head_frame", bind, this);
		m_activeDorm = new GameObjectBinderWrapBool("active_dorm", bind);
		m_cellDorm = new UIBindingBinderWrap<CellShopRecommendFurniture>("cell_dorm", bind, this);
		m_activeCloth = new GameObjectBinderWrapBool("active_cloth", bind);
		m_cellCloth = new UIBindingBinderWrap<CellShopRecommendFurniture>("cell_cloth", bind, this);
		m_moduleGoodsCostInfo = new UIBindingBinderWrap<CellShopRecommendGoodsCostInfo>("module_goods_cost_info", bind, this);
		m_imgCardHero = new LImageBinderWrap<string>("img_card_hero", bind);
		m_imgCardFrame = new LImageBinderWrap<string>("img_card_frame", bind);
		m_imgHero = new LImageBinderWrap<string>("img_hero", bind);
		m_txtTitleColor = new LTextMeshProUGUIBinderWrapColor("txt_title_color", bind);
		m_imgCharFx = new LImageBinderWrap<string>("img_char_fx", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleShopTag.Dispose();
		m_cellHead.Dispose();
		m_cellHeadFrame.Dispose();
		m_cellDorm.Dispose();
		m_cellCloth.Dispose();
		m_moduleGoodsCostInfo.Dispose();
	}

	public override void Created()
	{
		m_btnGoto.Add = OnBtnClickGoto;
	}

	public override void OnHide()
	{
		base.OnHide();
		SetToAnimationEnding(m_anim);
	}

	protected override void OnEventBuyGoodsSuccess(int shopId, int goodsId)
	{
		if (shopId == m_shopId && goodsId == m_goodsId)
		{
			m_timer?.AddTimerOnce("RefreshSoldOutStatusTimer", (float deltaTime) =>
			{
				UpdateSoldOutStatus();
				RefreshSoldOut();
			}, 0.1f);
		}
	}

	public override void RefreshModule()
	{
		List<List<int>> goodsParam = m_tdShopRecommend.goodsParam;
		if (goodsParam != null && goodsParam.Count > 0)
		{
			List<int> list = goodsParam.get_Item(0);
			m_goodsType = list.get_Item(0);
			m_goodsId = list.get_Item(1);
			m_shopId = list.get_Item(2);
		}
		m_txtShopName.Value = m_tdShopRecommend.name.ToString();
		m_moduleGoodsCostInfo.Value.SetCellData(m_goodsId);
		RefreshRewardContent();
		UpdateSoldOutStatus();
		RefreshSpecialTips(m_moduleShopTag, m_tdShopRecommend.specialTips);
		RefreshSoldOut();
		RefreshDynamicPic();
		if (m_statusCtrMap.TryGetValue(m_goodsId, out var value))
		{
			m_statusCtrl.ChangeStatus(value);
		}
		else
		{
			m_statusCtrl.ChangeStatus(0);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectCost);
		RefreshGradient();
	}

	private void RefreshDynamicPic()
	{
		string[] pic = m_tdShopRecommend.pic;
		if (pic != null && pic.Length != 0)
		{
			int num = pic.Length;
			m_imgBg.Value = ((num > 0) ? pic[0] : string.Empty);
			m_imgHero.Value = ((num > 1) ? pic[1] : string.Empty);
			m_imgCardFrame.Value = ((num > 2) ? pic[2] : string.Empty);
			m_imgCardHero.Value = ((num > 3) ? pic[3] : string.Empty);
			m_imgCharFx.Value = ((num > 1) ? pic[1] : string.Empty);
		}
	}

	private void RefreshRewardContent()
	{
		m_activeHead.Value = false;
		m_activeHeadFrame.Value = false;
		m_activeCloth.Value = false;
		m_activeDorm.Value = false;
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId, showErrorTips: false);
		foreach (RewardData item in data.GetRewardDataListByItemType(26))
		{
			TDPlayercardDress data2 = TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetData(item.itemId);
			if (data2 != null)
			{
				switch (data2.type)
				{
				case 101:
					m_cellHead.Value.SetCellData(item);
					m_activeHead.Value = true;
					break;
				case 102:
					m_cellHeadFrame.Value.SetCellData(item);
					m_activeHeadFrame.Value = true;
					break;
				}
			}
		}
		RewardData rewardDataByItemType = data.GetRewardDataByItemType(40);
		if (rewardDataByItemType.itemId > 0)
		{
			m_activeDorm.Value = true;
			m_cellDorm.Value.SetCellData(rewardDataByItemType);
		}
		RewardData rewardDataByItemType2 = data.GetRewardDataByItemType(3);
		if (rewardDataByItemType2.itemId > 0)
		{
			m_activeCloth.Value = true;
			m_cellCloth.Value.SetCellData(rewardDataByItemType2);
		}
		RefreshDisplayHeroName(rewardDataByItemType);
	}

	private void RefreshDisplayHeroName(RewardData data)
	{
		string value = string.Empty;
		if (data.itemId > 0)
		{
			TDHomeDormItem data2 = TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetData(data.itemId, showErrorTips: false);
			if (data2 != null)
			{
				TDHero data3 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(data2.heroId);
				if (data3 != null)
				{
					value = data3.name.ToString();
				}
			}
		}
		m_txtHeroName.Value = value;
	}

	private void UpdateSoldOutStatus()
	{
		int goodsStatus = m_shopStore.GetGoodsStatus(m_shopId, m_goodsId);
		m_isSoldOut = goodsStatus == 2;
	}

	private void RefreshSoldOut()
	{
		if (bind != null)
		{
			m_activeGoto.Value = !m_isSoldOut;
			m_activeSoldOut.Value = m_isSoldOut;
		}
	}

	private void OnBtnClickGoto()
	{
		JumpToFurnitureShop();
	}

	private void JumpToFurnitureShop()
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(4411) || !m_shopStore.IsShopRecommendSystemOpen() || m_anim.IsPlaying("anim_shop_furniture_in_short") || m_anim.IsPlaying("anim_shop_furniture_in") || m_goodsId <= 0)
		{
			return;
		}
		if (!m_shopStore.IsGoodsStillOnline(m_goodsId))
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_goods_01"));
			return;
		}
		StoreManager.GetStore<ShopStore>().ReqGetPurchaseShopGoodsList(m_shopId, () =>
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.Set("shopID", m_shopId);
			luaOptions.Set("goodsId", m_goodsId);
			UIManager.Open<PageHomeFurnitureShop>(luaOptions);
		});
		TriggerJumpClickStaticPoint();
	}

	public override void SetTimeTxt(string txt)
	{
		if (bind != null)
		{
			m_txtTime.Value = txt;
		}
	}

	protected override void OnHideDateTime()
	{
		base.OnHideDateTime();
		m_activeLimitTime.Value = false;
	}

	protected override void OnShowDateTime()
	{
		base.OnShowDateTime();
		m_activeLimitTime.Value = true;
	}

	public override void OnSumTabChanged(int sumTabId)
	{
		base.OnSumTabChanged(sumTabId);
		AudioManager.Play("Play_SFX_System_UI_Shop_Tab_Switch_L1");
		if (m_shopStore.IsFirstEnterRecommendGoodsToday(m_goodsId))
		{
			m_anim.Stop();
			m_anim.Play("anim_shop_furniture_in");
		}
		else
		{
			m_anim.Stop();
			m_anim.Play("anim_shop_furniture_in_short");
		}
	}

	private void RefreshGradient()
	{
		TrySetGradient();
	}

	private void TrySetGradient()
	{
		if (m_bgGradientMap.TryGetValue(m_goodsId, out List<(float, Color)> value))
		{
			_SetGradient(m_bgGradient, value);
		}
		if (m_line1GradientMap.TryGetValue(m_goodsId, out List<(float, Color)> value2))
		{
			_SetGradient(m_line1Gradient, value2);
		}
		if (m_charGradientMap.TryGetValue(m_goodsId, out List<(float, Color)> value3))
		{
			_SetGradient(m_charGradient, value3);
		}
	}

	private void _SetGradient(LUIGradient gradientComp, List<(float location, Color color)> locations)
	{
		if (locations != null && locations.Count != 0)
		{
			Gradient gradient = new Gradient();
			GradientColorKey[] array = new GradientColorKey[locations.Count];
			for (int i = 0; i < locations.Count; i++)
			{
				var (time, color) = locations.get_Item(i);
				array[i].time = time;
				array[i].color = color;
			}
			gradient.colorKeys = array;
			gradientComp.LinearGradient = gradient;
		}
	}
}
