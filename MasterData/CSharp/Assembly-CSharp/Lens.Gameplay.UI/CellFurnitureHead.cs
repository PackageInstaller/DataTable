using System;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellFurnitureHead : UIModule
{
	protected const string TXT_OWN = "txt_own";

	protected const string GO_SOLD_OUT = "go_soldOut";

	protected const string BTN_CLICK = "btnClick";

	protected const string ACTIVE_REDOT_NEW = "active_redot_new";

	protected LTextMeshProUGUIBinderWrap<string> m_txtOwn;

	protected GameObjectBinderWrapBool m_goSoldOut;

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	protected GameObjectBinderWrapBool m_activeRedotNew;

	protected const string HEAD_ITEM = "headItem";

	protected RectTransform m_headItem;

	public Action<int> OnClickCallback;

	private CellHeroHeadItemCircle cellHeroHeadItemCircle;

	private int m_heroId;

	private bool m_isSoldOut;

	private int m_goodsId;

	private bool m_isSelected;

	private ShopStore m_shopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_headItem = bind.GetComponent<RectTransform>("headItem");
		m_txtOwn = new LTextMeshProUGUIBinderWrap<string>("txt_own", bind);
		m_goSoldOut = new GameObjectBinderWrapBool("go_soldOut", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btnClick", bind);
		m_activeRedotNew = new GameObjectBinderWrapBool("active_redot_new", bind);
	}

	public override void Created()
	{
		cellHeroHeadItemCircle = AddModule<CellHeroHeadItemCircle, GameObject>(this, m_headItem.gameObject);
		m_btnClick.Add = onClickCell;
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		if (bind != null)
		{
			if (options is CellFurnitureHeadParams cellFurnitureHeadParams)
			{
				m_heroId = cellFurnitureHeadParams.id;
				m_isSoldOut = cellFurnitureHeadParams.isSoldOut;
				m_goodsId = cellFurnitureHeadParams.goodsId;
				m_isSelected = cellFurnitureHeadParams.isSelected;
			}
			Refresh();
		}
	}

	private void onClickCell()
	{
		if (OnClickCallback != null && options is CellFurnitureHeadParams cellFurnitureHeadParams)
		{
			OnClickCallback(cellFurnitureHeadParams.id);
			if (m_activeRedotNew.Value)
			{
				m_activeRedotNew.Value = false;
				m_shopStore.TryCleanReddotByClick(m_goodsId);
				AzurWorld.RedDotMgr.MarkDirty("ShopDormGoodsNew");
			}
		}
	}

	private void Refresh()
	{
		LuaTable scriptObject = cellHeroHeadItemCircle.scriptObject;
		HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(m_heroId);
		if (heroByConfigId != null)
		{
			scriptObject.DoAction("setIsPhotoHead", t1: true);
			scriptObject.DoAction("setHeroGUID", heroByConfigId.guid);
		}
		else
		{
			scriptObject.DoAction("setHeroConfigID", m_heroId);
		}
		SetSoldOut(m_isSoldOut);
		SetSelected(m_isSelected);
		RefreshRedDot();
	}

	private void RefreshRedDot()
	{
		if (m_goodsId > 0)
		{
			bool flag = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId, showErrorTips: false).redDots > 0 && m_shopStore.GetReddotStatus(m_goodsId);
			m_activeRedotNew.Value = flag && !m_isSelected && !m_isSoldOut;
			if (flag && (m_isSoldOut || m_isSelected))
			{
				m_shopStore.TryCleanReddotByClick(m_goodsId);
				AzurWorld.RedDotMgr.MarkDirty("ShopDormGoodsNew");
			}
		}
	}

	public void SetSelected(bool isSelected)
	{
		m_isSelected = isSelected;
		LuaTable scriptObject = cellHeroHeadItemCircle.scriptObject;
		scriptObject.DoAction("setSelected", isSelected, LuaCallMode.Self);
		scriptObject.DoAction("refreshSelState", isSelected, LuaCallMode.Self);
	}

	public int GetHeroId()
	{
		return m_heroId;
	}

	public override void OnClose()
	{
		base.OnClose();
		OnClickCallback = null;
	}

	public void SetSoldOut(bool isSoldOut)
	{
		if (bind != null)
		{
			m_isSoldOut = isSoldOut;
			m_goSoldOut.Value = isSoldOut;
		}
	}
}
