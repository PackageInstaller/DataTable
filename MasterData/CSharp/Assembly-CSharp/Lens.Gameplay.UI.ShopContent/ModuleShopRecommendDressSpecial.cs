using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopRecommendDressSpecial : MoudleShopRecommendBase
{
	protected enum ContentType
	{
		EMPTY,
		SINGLE,
		DOUBLE
	}

	protected const string MODULE_SHOP_TAG = "module_shop_tag";

	protected const string ACTIVE_SHOP_TAG = "active_shop_tag";

	protected const string ACTIVE_SINGLE_GOODS = "active_single_goods";

	protected const string ACTIVE_DOUBLE_GOODS = "active_double_goods";

	protected const string MODULE_SINGLE_GOODS = "module_single_goods";

	protected const string MODULE_DOUBLE_GOODS = "module_double_goods";

	protected const string ACTIVE_EMPTY = "active_empty";

	protected UIBindingBinderWrap<ShopTagItem> m_moduleShopTag;

	protected GameObjectBinderWrapBool m_activeShopTag;

	protected GameObjectBinderWrapBool m_activeSingleGoods;

	protected GameObjectBinderWrapBool m_activeDoubleGoods;

	protected UIBindingBinderWrap<ModuleShopRecommendSingleGoods> m_moduleSingleGoods;

	protected UIBindingBinderWrap<ModuleShopRecommendDoubleGoods> m_moduleDoubleGoods;

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected const string ANIM = "anim";

	protected Animation m_anim;

	private int m_shopId;

	protected ContentType m_contentType;

	private List<int> m_goodsIds;

	protected DataConst.ResType m_resType = DataConst.ResType.petSkin;

	private List<AnimationState> m_animations = new List<AnimationState>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_moduleShopTag = new UIBindingBinderWrap<ShopTagItem>("module_shop_tag", bind, this);
		m_activeShopTag = new GameObjectBinderWrapBool("active_shop_tag", bind);
		m_activeSingleGoods = new GameObjectBinderWrapBool("active_single_goods", bind);
		m_activeDoubleGoods = new GameObjectBinderWrapBool("active_double_goods", bind);
		m_moduleSingleGoods = new UIBindingBinderWrap<ModuleShopRecommendSingleGoods>("module_single_goods", bind, this);
		m_moduleDoubleGoods = new UIBindingBinderWrap<ModuleShopRecommendDoubleGoods>("module_double_goods", bind, this);
		m_activeEmpty = new GameObjectBinderWrapBool("active_empty", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleShopTag.Dispose();
		m_moduleSingleGoods.Dispose();
		m_moduleDoubleGoods.Dispose();
	}

	public override void Created()
	{
	}

	public override void OnHide()
	{
		base.OnHide();
		SetToAnimationEnding(m_anim);
	}

	public override void OnInitModule()
	{
		base.OnInitModule();
		InitShopData();
	}

	public override void RefreshModule()
	{
		base.RefreshModule();
		RefreshSpecialTips(m_moduleShopTag, m_tdShopRecommend.specialTips);
		RefreshContentType();
		m_animations.Clear();
		foreach (AnimationState item in m_anim)
		{
			m_animations.Add(item);
		}
		if (m_animations.get_Item(0) != null)
		{
			m_anim.Stop();
			m_anim.Play(m_animations.get_Item(0).name);
		}
	}

	protected void RefreshContentType()
	{
		m_activeSingleGoods.Value = m_contentType == ContentType.SINGLE;
		m_activeDoubleGoods.Value = m_contentType == ContentType.DOUBLE;
		m_activeEmpty.Value = m_contentType == ContentType.EMPTY;
		if (m_contentType == ContentType.SINGLE)
		{
			m_moduleSingleGoods.Value.SetModuleData(m_recommendId, m_shopId, m_goodsIds.get_Item(0), m_resType);
		}
		else if (m_contentType == ContentType.DOUBLE)
		{
			m_moduleDoubleGoods.Value.SetModuleData(m_recommendId, m_shopId, m_goodsIds, m_resType);
		}
	}

	protected virtual void InitShopData()
	{
		List<List<int>> goodsParam = m_tdShopRecommend.goodsParam;
		m_goodsIds = new List<int>();
		if (goodsParam != null && goodsParam.Count > 0)
		{
			foreach (List<int> item in goodsParam)
			{
				if (item.Count >= 3)
				{
					m_goodsIds.Add(item.get_Item(1));
					m_shopId = item.get_Item(2);
				}
			}
		}
		switch (m_goodsIds.Count)
		{
		case 0:
			m_contentType = ContentType.EMPTY;
			break;
		case 1:
			m_contentType = ContentType.SINGLE;
			break;
		default:
			m_contentType = ContentType.DOUBLE;
			break;
		}
	}

	protected override void OnEventBuyGoodsSuccess(int shopId, int goodsId)
	{
		if (m_shopId == shopId)
		{
			if (m_contentType == ContentType.SINGLE)
			{
				m_moduleSingleGoods.Value.OnBuyGoodsSuccess(shopId, goodsId);
			}
			else if (m_contentType == ContentType.DOUBLE)
			{
				m_moduleDoubleGoods.Value.OnBuyGoodsSuccess(shopId, goodsId);
			}
		}
	}

	public override void SetTimeTxt(string txt)
	{
		if (bind != null)
		{
			if (m_contentType == ContentType.SINGLE)
			{
				m_moduleSingleGoods.Value.SetTimeTxt(txt);
			}
			else if (m_contentType == ContentType.DOUBLE)
			{
				m_moduleDoubleGoods.Value.SetTimeTxt(txt);
			}
		}
	}

	protected override void OnHideDateTime()
	{
		base.OnHideDateTime();
		if (m_contentType == ContentType.SINGLE)
		{
			m_moduleSingleGoods.Value.SetTimeActive(active: false);
		}
		else if (m_contentType == ContentType.DOUBLE)
		{
			m_moduleDoubleGoods.Value.SetTimeActive(active: false);
		}
	}

	protected override void OnShowDateTime()
	{
		base.OnShowDateTime();
		if (m_contentType == ContentType.SINGLE)
		{
			m_moduleSingleGoods.Value.SetTimeActive(active: true);
		}
		else if (m_contentType == ContentType.DOUBLE)
		{
			m_moduleDoubleGoods.Value.SetTimeActive(active: true);
		}
	}
}
