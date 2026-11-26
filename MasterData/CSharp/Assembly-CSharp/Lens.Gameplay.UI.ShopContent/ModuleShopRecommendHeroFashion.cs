using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopRecommendHeroFashion : MoudleShopRecommendBase
{
	protected const string IMG_ICON = "img_icon";

	protected const string LIST_REWARD = "list_reward";

	protected const string AVTIVE_BTN_GOTO = "avtive_btn_goto";

	protected const string BTN_GOTO = "btn_goto";

	protected const string TXT_FASHION_NAME = "txt_fashion_name";

	protected const string ACTIVE_LIMIT_TIME = "active_limit_time";

	protected const string TXT_TIME = "txt_time";

	protected const string MODULE_SHOP_TAG = "module_shop_tag";

	protected const string ACTIVE_SHOP_TAG = "active_shop_tag";

	protected const string MODULE_GOODS_COST_INFO = "module_goods_cost_info";

	protected const string TXT_BTN_NAME = "txt_btn_name";

	protected const string ACTIVE_ARROW = "active_arrow";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LListBinderModuleWrap<CellShopRecommendReward> m_listReward;

	protected GameObjectBinderWrapBool m_avtiveBtnGoto;

	protected LButtonBinderWrap<UnityAction> m_btnGoto;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFashionName;

	protected GameObjectBinderWrapBool m_activeLimitTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected UIBindingBinderWrap<ShopTagItem> m_moduleShopTag;

	protected GameObjectBinderWrapBool m_activeShopTag;

	protected UIBindingBinderWrap<CellShopRecommendGoodsCostInfo> m_moduleGoodsCostInfo;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtnName;

	protected GameObjectBinderWrapBool m_activeArrow;

	protected const string ANIM = "anim";

	protected Animation m_anim;

	private List<RewardData> m_showRewardList = new List<RewardData>();

	private int m_goodsId;

	private int m_shopId;

	private List<AnimationState> m_animations = new List<AnimationState>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_listReward = new LListBinderModuleWrap<CellShopRecommendReward>("list_reward", bind, this);
		m_avtiveBtnGoto = new GameObjectBinderWrapBool("avtive_btn_goto", bind);
		m_btnGoto = new LButtonBinderWrap<UnityAction>("btn_goto", bind);
		m_txtFashionName = new LTextMeshProUGUIBinderWrap<string>("txt_fashion_name", bind);
		m_activeLimitTime = new GameObjectBinderWrapBool("active_limit_time", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_moduleShopTag = new UIBindingBinderWrap<ShopTagItem>("module_shop_tag", bind, this);
		m_activeShopTag = new GameObjectBinderWrapBool("active_shop_tag", bind);
		m_moduleGoodsCostInfo = new UIBindingBinderWrap<CellShopRecommendGoodsCostInfo>("module_goods_cost_info", bind, this);
		m_txtBtnName = new LTextMeshProUGUIBinderWrap<string>("txt_btn_name", bind);
		m_activeArrow = new GameObjectBinderWrapBool("active_arrow", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listReward.Dispose();
		m_moduleShopTag.Dispose();
		m_moduleGoodsCostInfo.Dispose();
	}

	public override void Created()
	{
		m_btnGoto.Add = OnBtnClickGoto;
		m_listReward.SetOnAddAction(OnCellTransformAddRewardItem);
	}

	public override void OnClose()
	{
		m_listReward.Count = 0;
		base.OnClose();
	}

	public override void OnHide()
	{
		base.OnHide();
		SetToAnimationEnding(m_anim);
	}

	public override void RefreshModule()
	{
		List<List<int>> goodsParam = m_tdShopRecommend.goodsParam;
		if (goodsParam != null && goodsParam.Count > 0)
		{
			List<int> list = goodsParam.get_Item(0);
			if (list.Count > 2)
			{
				m_goodsId = list.get_Item(1);
				m_shopId = list.get_Item(2);
			}
		}
		m_animations.Clear();
		foreach (AnimationState item in m_anim)
		{
			m_animations.Add(item);
		}
		RefreshBuyState();
		m_moduleGoodsCostInfo.Value.SetCellData(m_goodsId);
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId);
		if (data != null && data.originalPriceGoodsId > 0)
		{
			ulong goodsEndtime = m_shopStore.GetGoodsEndtime(m_goodsId);
			if (goodsEndtime == 0L)
			{
				RefreshSpecialTips(m_moduleShopTag, m_tdShopRecommend.specialTips);
			}
			else
			{
				string timeLimit = TimeUtility.LeftCountdownShow(goodsEndtime, TimeUtility.LeftCountdownShowType.LEFT_DAYS_CEIL);
				RefreshSpecialTips(m_moduleShopTag, m_tdShopRecommend.specialTips, timeLimit);
			}
		}
		else
		{
			RefreshSpecialTips(m_moduleShopTag, m_tdShopRecommend.specialTips);
		}
		RefreshRewardList();
		RefreshHeroClothInfo();
	}

	protected override void OnEventBuyGoodsSuccess(int shopId, int goodsId)
	{
		if (m_shopId == shopId && m_goodsId == goodsId)
		{
			m_timer?.AddTimerOnce("RefreshSoldOutStatusTimer", (float deltaTime) =>
			{
				RefreshBuyState();
			}, 0.1f);
		}
	}

	private void RefreshBuyState()
	{
		if (bind != null)
		{
			bool flag = m_shopStore.GetGoodsStatus(m_shopId, m_goodsId) == 2;
			m_avtiveBtnGoto.Value = true;
			m_txtBtnName.Value = GetBtnStatusStr(flag);
			m_activeArrow.Value = !flag;
		}
	}

	private void RefreshRewardList()
	{
		m_showRewardList.Clear();
		List<List<int>> param = m_tdShopRecommend.param;
		if (param != null && param.Count > 0)
		{
			foreach (List<int> item2 in param)
			{
				RewardData item = new RewardData
				{
					itemType = item2.get_Item(0),
					itemId = item2.get_Item(1),
					itemNum = item2.get_Item(2)
				};
				m_showRewardList.Add(item);
			}
		}
		m_listReward.Count = m_showRewardList.Count;
	}

	private RewardData GetHeroClothRewardData()
	{
		foreach (RewardData showReward in m_showRewardList)
		{
			if (showReward.itemType == 39)
			{
				return showReward;
			}
		}
		return default;
	}

	private void RefreshHeroClothInfo()
	{
		RewardData heroClothRewardData = GetHeroClothRewardData();
		string text = string.Empty;
		string text2 = string.Empty;
		if (heroClothRewardData.itemId > 0)
		{
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(heroClothRewardData.itemId);
			text = TDBaseTable<TDHeroTable, TDHero, int>.GetData(data.hero).name.value;
			text2 = data.name.value;
		}
		m_txtFashionName.Value = text + "•" + text2;
	}

	private void OnCellTransformAddRewardItem(GameObject go, int index, bool isNew, CellShopRecommendReward item)
	{
		if (index >= 0 && index <= m_showRewardList.Count)
		{
			RewardData cellData = m_showRewardList.get_Item(index);
			item.SetCellData(cellData);
		}
	}

	private void OnBtnClickGoto()
	{
		if (m_shopId <= 0 || m_goodsId <= 0 || !m_shopStore.IsShopRecommendSystemOpen())
		{
			return;
		}
		foreach (AnimationState animation in m_animations)
		{
			if (m_anim.IsPlaying(animation.name))
			{
				return;
			}
		}
		if (!m_shopStore.IsGoodsStillOnline(m_goodsId))
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_goods_01"));
			return;
		}
		m_shopStore.OpenMallStoreByGoodsIdThenBuy(m_goodsId);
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
		if (m_shopStore.IsFirstEnterRecommendGoodsToday(m_goodsId))
		{
			m_anim.Stop();
			PlayAnimationByIndex(0);
		}
		else
		{
			m_anim.Stop();
			PlayAnimationByIndex(1);
		}
		AudioManager.Play("Play_SFX_System_UI_Shop_Tab_Switch_L1");
	}

	public void PlayAnimationByIndex(int index)
	{
		if (index >= 0 && index < m_animations.Count)
		{
			m_anim.Play(m_animations.get_Item(index).name);
		}
	}
}
