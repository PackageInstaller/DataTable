using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleShopDormEntry : UIModule
{
	protected const string BTN_CLICK = "btn_click";

	protected const string IMG_HERO_ICON = "img_hero_icon";

	protected const string IMG_BG = "img_bg";

	protected const string IMG_NAME = "img_name";

	protected const string ACTIVE_DORM_HERO = "active_dorm_hero";

	protected const string TXT_SHOP_NAME = "txt_shop_name";

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	protected LImageBinderWrap<string> m_imgHeroIcon;

	protected LImageBinderWrap<string> m_imgBg;

	protected LImageBinderWrap<string> m_imgName;

	protected GameObjectBinderWrapBool m_activeDormHero;

	protected LTextMeshProUGUIBinderWrap<string> m_txtShopName;

	protected const string REDDOT_TRAN = "reddotTran";

	protected const string ANIM = "anim";

	protected const string STATE_CTRL = "stateCtrl";

	protected RectTransform m_reddotTran;

	protected Animation m_anim;

	protected LUIStateController m_stateCtrl;

	private const int m_shopId = 701;

	private const float m_remainTime = 3f;

	private const string m_newReddotKey = "ShopDromEntry_New_Goods";

	private List<int> m_displayGoods = new List<int>();

	private TimerComponent m_timer;

	private int m_displayIndex;

	private int m_displayCount;

	private bool m_isUnlock = true;

	private bool m_isLoopDisplayHeroDorm = true;

	private bool m_isShow;

	private bool m_isReqGetData;

	private int m_stateCtrlIndex = -1;

	private ShopStore m_shopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotTran = bind.GetComponent<RectTransform>("reddotTran");
		m_anim = bind.GetComponent<Animation>("anim");
		m_stateCtrl = bind.GetComponent<LUIStateController>("stateCtrl");
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_imgHeroIcon = new LImageBinderWrap<string>("img_hero_icon", bind);
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_imgName = new LImageBinderWrap<string>("img_name", bind);
		m_activeDormHero = new GameObjectBinderWrapBool("active_dorm_hero", bind);
		m_txtShopName = new LTextMeshProUGUIBinderWrap<string>("txt_shop_name", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_btnClick.Add = OnBtnClick;
		RefreshModule();
		RegisterReddot();
		if (m_displayCount == 0)
		{
			m_isReqGetData = true;
			m_shopStore.ReqGetPurchaseShopGoodsList(701);
		}
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.ScGetGoodsList, OnScGetGoodsList);
	}

	public override void OnClose()
	{
		base.OnClose();
		RemoveRedDots();
		m_timer?.ClearTimer();
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.ScGetGoodsList, OnScGetGoodsList);
	}

	private void OnScGetGoodsList(EShopEvent id, VarList args)
	{
		if (args != null && args.GetInt(0) == 701)
		{
			RefreshDisplayGoods();
			if (m_isShow && m_displayIndex == 0 && m_isReqGetData)
			{
				EnterShow();
			}
			m_isReqGetData = false;
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		m_isShow = true;
		EnterShow();
		AzurWorld.RedDotMgr.RefreshRedDot("ShopDromEntry_New_Goods");
	}

	public override void OnHide()
	{
		base.OnHide();
		m_isShow = false;
	}

	private void EnterShow()
	{
		RefreshFirstDisplayHeroDorm();
		m_anim.Stop();
		m_anim.Play("anim_dormbtn_show");
		if (m_displayCount > 0 && m_displayIndex < m_displayCount && m_isUnlock)
		{
			m_activeDormHero.Value = true;
			AutoNextDisplayHeroDorm();
		}
	}

	private void OnBtnClick()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(4411))
		{
			LuaShitManager.L_HeroVoiceManager.DoAction("stopHeroVoice");
			m_shopStore.ReqGetPurchaseShopGoodsList(701, () =>
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.Set("shopID", 701);
				UIManager.Open<PageHomeFurnitureShop>(luaOptions);
			});
		}
	}

	private void RegisterReddot()
	{
		AzurWorld.RedDotMgr.RegistRedDot("ShopDromEntry_New_Goods", CheckRedDotNew, isRefresh: true);
		AzurWorld.RedDotMgr.BindRedDotRenderer("ShopDromEntry_New_Goods", new RedDotRenderConfig(m_reddotTran.gameObject));
	}

	private void RemoveRedDots()
	{
		AzurWorld.RedDotMgr.UnBindRedDotRenderer("ShopDromEntry_New_Goods");
	}

	public bool CheckRedDotNew(RedDotNode node)
	{
		foreach (int displayGood in m_displayGoods)
		{
			if (CheckGoodsRedDotNew(displayGood))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckGoodsRedDotNew(int goodsId)
	{
		if (TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId, showErrorTips: false).redDots <= 0)
		{
			return false;
		}
		if (!m_shopStore.GetGoodsHaveAnyStockNum(701, goodsId))
		{
			return false;
		}
		return m_shopStore.GetReddotStatus(goodsId);
	}

	private void RefreshDisplayGoods()
	{
		List<int> shopPurchaseGoodsList = m_shopStore.GetShopPurchaseGoodsList(701);
		m_displayGoods.Clear();
		if (shopPurchaseGoodsList != null && shopPurchaseGoodsList.Count > 0)
		{
			foreach (int item in shopPurchaseGoodsList)
			{
				m_displayGoods.Add(item);
			}
		}
		m_displayCount = m_displayGoods.Count;
	}

	private void RefreshModule()
	{
		RefreshDisplayGoods();
		RefreshFirstDisplayHeroDorm();
		m_isUnlock = AzurWorld.IntegrateMgr.SystemUnlockModule.Check(4411);
		m_activeDormHero.Value = false;
		m_txtShopName.Value = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(4411).name.value;
		SetActive(m_isUnlock);
	}

	private void RefreshFirstDisplayHeroDorm()
	{
		if (m_displayGoods.Count != 0 && m_displayIndex < m_displayGoods.Count)
		{
			int goodsId = m_displayGoods.get_Item(m_displayIndex);
			RefreshDisplayHeroDormInfo(goodsId);
		}
	}

	private void AutoNextDisplayHeroDorm()
	{
		m_timer.AddTimerOnce("OnTimerChangeDisplayHeroDorm", OnTimerChangeDisplayHeroDorm, 3f);
	}

	private void HideDisplayHeroDorm()
	{
		if (bind != null)
		{
			m_anim.Stop();
			m_anim.Play("anim_dormbtn_hide");
			m_timer.AddTimerOnce("onTimerHideDisplayHeroDorm", OnTimerHideDisplayHeroDorm, 0.8f);
		}
	}

	private void OnTimerHideDisplayHeroDorm(float dt = 0f)
	{
		if (bind != null)
		{
			m_activeDormHero.Value = false;
		}
	}

	private void OnTimerChangeDisplayHeroDorm(float dt = 0f)
	{
		m_displayIndex++;
		if (m_isLoopDisplayHeroDorm && m_displayIndex >= m_displayCount)
		{
			m_displayIndex = 0;
		}
		if (m_displayCount == 0 || m_displayIndex >= m_displayCount || !TryDisplayHeroDorm(m_displayIndex))
		{
			OnEndAutoDisplayHeroDorm();
		}
	}

	private void OnEndAutoDisplayHeroDorm()
	{
		if (bind != null)
		{
			m_timer.RemoveTimer("onTimerHideDisplayHeroDorm");
			HideDisplayHeroDorm();
		}
	}

	private bool TryDisplayHeroDorm(int index)
	{
		if (index < 0 || index >= m_displayGoods.Count)
		{
			return false;
		}
		int goodsId = m_displayGoods.get_Item(index);
		DisplayHeroDorm(goodsId);
		return true;
	}

	private void DisplayHeroDorm(int goodsId)
	{
		m_activeDormHero.Value = true;
		m_anim.Stop();
		m_anim.Play("anim_dormbtn_change");
		m_timer.RemoveTimer("OnTimerRefeshDisplayHeroDormInfo");
		m_timer.AddTimerOnce("OnTimerRefeshDisplayHeroDormInfo", (float dt) =>
		{
			RefreshDisplayHeroDormInfo(goodsId);
		}, 0.165f);
		AutoNextDisplayHeroDorm();
	}

	private void RefreshDisplayHeroDormInfo(int goodsId)
	{
		string[] enterbgpic = TDMallShopHostelTable.GetEnterbgpic(goodsId);
		if (enterbgpic != null && enterbgpic.Length >= 3)
		{
			int num = ((goodsId == 70103) ? 1 : 0);
			if (num != m_stateCtrlIndex)
			{
				m_stateCtrl.ChangeStatus(num);
				m_stateCtrlIndex = num;
			}
			m_imgBg.Value = enterbgpic[0];
			m_imgHeroIcon.Value = enterbgpic[1];
			m_imgName.Value = enterbgpic[2];
		}
	}
}
