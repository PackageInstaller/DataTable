using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class moduleFurnitureList : UIModule, IGamepadModuleGift
{
	public class moduleFurnitureListParams : UIOptions
	{
		public int itemType;

		public int itemSubType;

		public override void OnReset()
		{
			base.OnReset();
			itemType = 0;
			itemSubType = 0;
		}
	}

	private const string FURNITURE_LIST = "furnitureList";

	private const string ON_CLICK_GIVE = "onClickGive";

	private const string GO_EMPTY = "go_empty";

	private const string GO_CONTENT = "go_content";

	private const string GO_HAS_GIVE = "go_hasGive";

	private const string GO_GO_GET = "go_goGet";

	private const string GO_GO_GIVE = "go_goGive";

	private const string ON_CLICK_BUY = "onClickBuy";

	private const string TXT_GET = "txt_get";

	private LTableViewBinderWrapTable m_furnitureList;

	private LButtonBinderWrap<UnityAction> m_onClickGive;

	private GameObjectBinderWrapBool m_goEmpty;

	private GameObjectBinderWrapBool m_goContent;

	private GameObjectBinderWrapBool m_goHasGive;

	private GameObjectBinderWrapBool m_goGoGet;

	private GameObjectBinderWrapBool m_goGoGive;

	private LButtonBinderWrap<UnityAction> m_onClickBuy;

	private LTextMeshProUGUIBinderWrap<string> m_txtGet;

	private UnityAction<GameObject, int, bool, CellFurnitureItem> m_furnitureList_CellFurnitureItem_action;

	private TableComponent<CellFurnitureItem> m_furnitureListCellFurnitureItemTable;

	private const string DEFAULT_QUALITY_ICON = "UI/Page/HeroGift/tex_hero_gift_bg_03.png";

	private static readonly Dictionary<int, string> qualityMap = new Dictionary<int, string>
	{
		{ 2, "UI/Page/HeroGift/tex_hero_gift_bg_03.png" },
		{ 3, "UI/Page/HeroGift/tex_hero_gift_bg_02.png" },
		{ 4, "UI/Page/HeroGift/tex_hero_gift_bg_01.png" }
	};

	private int m_heroConfigId;

	private ulong m_heroGuid;

	private int m_selIndex = -1;

	private List<CellFurnitureItemParam> m_dataList;

	private int m_curShopId = 210000;

	private void AddfurnitureListAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellFurnitureItem")
		{
			CellFurnitureItem cellFurnitureItem = m_furnitureListCellFurnitureItemTable.Spawn(go, index);
			m_furnitureList_CellFurnitureItem_action?.Invoke(go, index, isAn, cellFurnitureItem);
			cellFurnitureItem.Refresh(m_dataList.get_Item(index), index);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_furnitureList = new LTableViewBinderWrapTable("furnitureList", bind);
		m_onClickGive = new LButtonBinderWrap<UnityAction>("onClickGive", bind);
		m_goEmpty = new GameObjectBinderWrapBool("go_empty", bind);
		m_goContent = new GameObjectBinderWrapBool("go_content", bind);
		m_goHasGive = new GameObjectBinderWrapBool("go_hasGive", bind);
		m_goGoGet = new GameObjectBinderWrapBool("go_goGet", bind);
		m_goGoGive = new GameObjectBinderWrapBool("go_goGive", bind);
		m_onClickBuy = new LButtonBinderWrap<UnityAction>("onClickBuy", bind);
		m_txtGet = new LTextMeshProUGUIBinderWrap<string>("txt_get", bind);
		m_furnitureListCellFurnitureItemTable = AddComponent<TableComponent<CellFurnitureItem>>();
		m_furnitureList.SetOnAddAction(AddfurnitureListAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_furnitureList.Dispose();
	}

	public override void Created()
	{
		m_txtGet.Value = TDWordsTable.GetData("ui_gift_go_get").words.value;
		m_onClickBuy.Add = onClickBuy;
		m_onClickGive.Add = onClickGive;
		LTableView value = m_furnitureList.Value;
		value.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(value.refreshCellsFinish, new RefreshCellsFinish(onCellsFinish));
	}

	public override void Destroy()
	{
		LTableView value = m_furnitureList.Value;
		value.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(value.refreshCellsFinish, new RefreshCellsFinish(onCellsFinish));
		base.Destroy();
	}

	public void refreshUI(int heroConfigId)
	{
		m_selIndex = -1;
		m_heroConfigId = heroConfigId;
		m_goHasGive.Value = false;
		m_goGoGet.Value = false;
		m_goGoGive.Value = false;
		HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(m_heroConfigId);
		if (heroByConfigId == null)
		{
			m_heroGuid = 0uL;
			m_dataList = new List<CellFurnitureItemParam>(0);
			m_goEmpty.Value = true;
			m_goContent.Value = false;
			m_furnitureList.Count = 0;
			return;
		}
		m_heroGuid = heroByConfigId.guid;
		List<int> heroRealFurnitureIdList = TDHomeDormFurnitureTable.GetHeroRealFurnitureIdList(m_heroConfigId);
		m_dataList = new List<CellFurnitureItemParam>(heroRealFurnitureIdList?.Count ?? 0);
		if (heroRealFurnitureIdList != null && heroRealFurnitureIdList.Count != 0)
		{
			for (int i = 0; i < heroRealFurnitureIdList.Count; i++)
			{
				int num = heroRealFurnitureIdList.get_Item(i);
				ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(3, num);
				int num2 = 1;
				if (heroByConfigId.furnitures != null && heroByConfigId.furnitures.Contains(num))
				{
					num2 = 0;
				}
				else if (AzurWorld.BagMgr.getItemNumByItemId(num) > 0)
				{
					num2 = 2;
				}
				string value = TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(num).name.value;
				string qualityIcon = "UI/Page/HeroGift/tex_hero_gift_bg_03.png";
				if (itemConfig != null && qualityMap.TryGetValue(itemConfig.quality, out var value2))
				{
					qualityIcon = value2;
				}
				m_dataList.Add(new CellFurnitureItemParam
				{
					itemType = 3,
					itemId = num,
					name = value,
					itemNum = ((num2 == 2) ? 1 : 0),
					furnitureState = num2,
					qualityIcon = qualityIcon,
					reddotKey = $"GiftFurniture_{m_heroGuid}_{num}",
					clickCallBack = ClickItemCallBack
				});
			}
		}
		if (m_dataList.Count > 1)
		{
			m_dataList.Sort((CellFurnitureItemParam a, CellFurnitureItemParam b) =>
			{
				TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(a.itemId);
				TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(b.itemId);
				int num3 = -a.furnitureState.CompareTo(b.furnitureState);
				if (num3 != 0)
				{
					return num3;
				}
				num3 = -data.rarity.CompareTo(data2.rarity);
				if (num3 != 0)
				{
					return num3;
				}
				num3 = -TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(a.itemId).type.CompareTo(TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(b.itemId).type);
				return (num3 != 0) ? num3 : a.itemId.CompareTo(b.itemId);
			});
		}
		m_goEmpty.Value = m_dataList == null || m_dataList.Count == 0;
		m_goContent.Value = !m_goEmpty.Value;
		m_furnitureList.Count = ((m_dataList != null) ? m_dataList.Count : 0);
	}

	public void ClickItemCallBack(int index)
	{
		if ((!InputManager.IsEnableGamePad || index != m_selIndex) && m_dataList != null && index >= 0 && index < m_dataList.Count)
		{
			CellFurnitureItemParam cellFurnitureItemParam = m_dataList.get_Item(index);
			if (cellFurnitureItemParam.furnitureState == 2)
			{
				m_goHasGive.Value = false;
				m_goGoGet.Value = false;
				m_goGoGive.Value = true;
			}
			else if (cellFurnitureItemParam.furnitureState == 0)
			{
				m_goHasGive.Value = true;
				m_goGoGet.Value = false;
				m_goGoGive.Value = false;
			}
			else
			{
				m_goHasGive.Value = false;
				m_goGoGet.Value = true;
				m_goGoGive.Value = false;
			}
			if (m_selIndex >= 0)
			{
				m_furnitureListCellFurnitureItemTable.GetCellByIndex(m_selIndex).setSel(bSel: false);
			}
			m_furnitureListCellFurnitureItemTable.GetCellByIndex(index).setSel(bSel: true);
			m_selIndex = index;
		}
	}

	public void onClickBuy()
	{
		m_goHasGive.Value = false;
		m_goGoGet.Value = false;
		m_goGoGive.Value = false;
		if (m_selIndex >= 0)
		{
			m_furnitureListCellFurnitureItemTable.GetCellByIndex(m_selIndex).setSel(bSel: false);
		}
		int shopId = 701;
		StoreManager.GetStore<ShopStore>().ReqGetPurchaseShopGoodsList(shopId, () =>
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.Set("shopID", shopId);
			UIManager.Open<PageHomeFurnitureShop>(luaOptions);
		});
	}

	public void onClickGive()
	{
		m_goHasGive.Value = false;
		m_goGoGet.Value = false;
		m_goGoGive.Value = false;
		CSSendHeroGift cSSendHeroGift = ProtoFactory.Get<CSSendHeroGift>();
		cSSendHeroGift.heroId = (uint)m_heroConfigId;
		cSSendHeroGift.num = 1u;
		cSSendHeroGift.itemId = (uint)m_dataList.get_Item(m_selIndex).itemId;
		cSSendHeroGift.itemType = (uint)TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_dataList.get_Item(m_selIndex).itemId).type;
		AzurWorld.giftMgr.reqSendgift(cSSendHeroGift);
	}

	public int GetSelectIndex()
	{
		return m_selIndex;
	}

	private void onCellsFinish()
	{
		if (navigationBinding != null)
		{
			navigationBinding.enabled = true;
		}
	}
}
