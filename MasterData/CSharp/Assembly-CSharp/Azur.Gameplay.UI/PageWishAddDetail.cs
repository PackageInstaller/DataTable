using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.UI;

[CSPage("pageWishAddDetail")]
public class PageWishAddDetail : Page, ICheckable, IModuleEventSystem<EModuleCommonTipEvent>, IUISystem
{
	private const string ITEM_WISH = "Item_Wish";

	private const string LIST_NEED = "List_Need";

	private const string MODULE_SELECT_NUM = "Module_SelectNum";

	private GameObjectBinderWrap<string> m_itemWish;

	private GameObjectBinderWrap<string> m_moduleSelectNum;

	private const string MODULE_COMMON_TIP = "moduleCommonTip";

	private RectTransform m_moduleCommonTip;

	private ModuleSelectNum moduleSelectNum;

	private TableComponent<CellIconBag> tableCellIcon;

	private int product_id;

	private bool isMutiQua;

	private uint[] selects;

	private List<int> item;

	private List<List<int>> materials;

	private List<int> materialSelect;

	private ModuleCommonTip moduleCommonTip;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonTip = bind.GetComponent<RectTransform>("moduleCommonTip");
		m_itemWish = new GameObjectBinderWrap<string>("Item_Wish", bind);
		m_moduleSelectNum = new GameObjectBinderWrap<string>("Module_SelectNum", bind);
	}

	public override void Created()
	{
		tableCellIcon = AddComponent<TableComponent<CellIconBag>>();
		moduleSelectNum = AddModule<ModuleSelectNum, GameObject>(this, bind.Get<GameObject>("Module_SelectNum"));
		moduleCommonTip = AddModule<ModuleCommonTip, GameObject>(this, m_moduleCommonTip.gameObject);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		moduleCommonTip.InitModule();
		bind.Get<LList>("List_Need").onAddHandler = OnAddNeedItem;
		item = new List<int>();
		materials = new List<List<int>>();
		if (options is PageWishAddDetailOptions csOptions)
		{
			ParseCsOptions(csOptions);
		}
		else if (options is LuaUIOptions option)
		{
			ParseLuaOptions(option);
		}
		bind.Get<LList>("List_Need").totalCount = materials.Count;
		moduleSelectNum.OnRefresh = Refresh;
		moduleSelectNum.Num = 1;
		moduleSelectNum.MaxNum = CalculateMaxCount();
		Refresh();
	}

	private void ParseCsOptions(PageWishAddDetailOptions csOptions)
	{
		product_id = csOptions.productId;
		isMutiQua = csOptions.isMutiQua;
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(product_id);
		List<int> list = new List<int>();
		if (csOptions.selects != null)
		{
			foreach (int item in csOptions.selects.Keys.OrderBy((int k) => k))
			{
				list.Add(Math.Max(0, csOptions.selects.get_Item(item) - 1));
			}
		}
		if (csOptions.materials != null && csOptions.materials.Count > 0)
		{
			foreach (List<int> material in csOptions.materials)
			{
				materials.Add(new List<int>(material));
			}
			if (data != null)
			{
				data.rewardId.ToListInt(ref this.item);
			}
		}
		else if (data != null)
		{
			data.material.ToListList(ref materials);
			data.rewardId.ToListInt(ref this.item);
			if (data.materialSelect == null)
			{
				selects = null;
			}
			else
			{
				materialSelect = data.materialSelect;
				selects = new uint[materialSelect.Count];
				int count = list.Count;
				for (int num = 0; num < materialSelect.Count; num++)
				{
					List<TDProductsMaterialGroup> materialGroupsByGroupID = TDProductsMaterialGroupTable.GetMaterialGroupsByGroupID(materialSelect.get_Item(num));
					if (materialGroupsByGroupID.Count > 0)
					{
						int num2 = 0;
						if (num < count)
						{
							num2 = list.get_Item(num);
						}
						if (num2 < materialGroupsByGroupID.Count)
						{
							selects[num] = (uint)materialGroupsByGroupID.get_Item(num2).id;
							List<int> resultList = new List<int>();
							materialGroupsByGroupID.get_Item(num2).material.ToListInt(ref resultList);
							materials.Insert(0, resultList);
						}
					}
				}
			}
		}
		if (!isMutiQua)
		{
			return;
		}
		selects = new uint[list.Count];
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			selects[num3] = (uint)list.get_Item(num3);
		}
		int configIdByProductId = TDProductsMultiQualityTable.GetConfigIdByProductId(product_id);
		List<List<int>> list2 = ((configIdByProductId > 0) ? TDProductsMultiQualityTable.GetAllNeedMaterial(configIdByProductId) : null);
		if (list2 == null)
		{
			return;
		}
		for (int num4 = 0; num4 < selects.Length; num4++)
		{
			int num5 = (int)selects[num4];
			if (num4 < list2.Count)
			{
				List<KeyValuePair<int, int>> list3 = TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetData(list2.get_Item(num4).get_Item(0)).includeItems.ToList();
				if (num5 < list3.Count)
				{
					selects[num4] = (uint)list3.get_Item(num5).Key;
				}
			}
		}
	}

	private void ParseLuaOptions(LuaUIOptions option)
	{
		product_id = option.table.Get<string, int>("product_id");
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(product_id);
		LuaTable luaTable = option.table.Get<string, LuaTable>("materials");
		LuaTable luaTable2 = option.table.Get<string, LuaTable>("selects");
		isMutiQua = option.table.Get<string, bool>("isMutiQua");
		List<int> _selects = new List<int>();
		if (luaTable2 != null)
		{
			int index = 0;
			luaTable2.ForEach((int i, int j) =>
			{
				index = Math.Max(0, j - 1);
				_selects.Add(index);
			});
		}
		if (luaTable != null)
		{
			luaTable.ForEach((int num4, LuaTable luaTable3) =>
			{
				List<int> list3 = new List<int>
				{
					luaTable3.Get<int>("item_type"),
					luaTable3.Get<int>("item_id"),
					luaTable3.Get<int>("item_num")
				};
				materials.Insert(0, list3);
			});
			if (data != null)
			{
				data.rewardId.ToListInt(ref item);
			}
		}
		else if (data != null)
		{
			data.material.ToListList(ref materials);
			data.rewardId.ToListInt(ref item);
			if (data.materialSelect == null)
			{
				selects = null;
			}
			else
			{
				materialSelect = data.materialSelect;
				selects = new uint[materialSelect.Count];
				int count = _selects.Count;
				for (int num = 0; num < materialSelect.Count; num++)
				{
					List<TDProductsMaterialGroup> materialGroupsByGroupID = TDProductsMaterialGroupTable.GetMaterialGroupsByGroupID(materialSelect.get_Item(num));
					if (materialGroupsByGroupID.Count > 0)
					{
						int num2 = 0;
						if (num < count)
						{
							num2 = _selects.get_Item(num);
						}
						if (num2 < materialGroupsByGroupID.Count)
						{
							selects[num] = (uint)materialGroupsByGroupID.get_Item(num2).id;
							List<int> resultList = new List<int>();
							materialGroupsByGroupID.get_Item(num2).material.ToListInt(ref resultList);
							materials.Insert(0, resultList);
						}
					}
				}
			}
		}
		if (isMutiQua)
		{
			selects = new uint[luaTable2.Length];
			int index2 = 0;
			luaTable2.ForEach((int i, int j) =>
			{
				index2 = Math.Max(0, j - 1);
				selects[Math.Max(0, i - 1)] = (uint)index2;
			});
			int configIdByProductId = TDProductsMultiQualityTable.GetConfigIdByProductId(product_id);
			List<List<int>> list = ((configIdByProductId > 0) ? TDProductsMultiQualityTable.GetAllNeedMaterial(configIdByProductId) : null);
			if (list != null)
			{
				for (int num3 = 0; num3 < selects.Length; num3++)
				{
					index2 = (int)selects[num3];
					if (num3 < list.Count)
					{
						List<KeyValuePair<int, int>> list2 = TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetData(list.get_Item(num3).get_Item(0)).includeItems.ToList();
						if (index2 < list2.Count)
						{
							selects[num3] = (uint)list2.get_Item(index2).Key;
						}
					}
				}
			}
			materials.Reverse();
		}
		moduleSelectNum.OnRefresh = Refresh;
		moduleSelectNum.Num = 1;
		moduleSelectNum.MaxNum = CalculateMaxCount();
		moduleSelectNum.OnRefresh = Refresh;
		moduleSelectNum.Num = 1;
		moduleSelectNum.MaxNum = CalculateMaxCount();
		Refresh();
	}

	public bool Check(UIOptions options)
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(1504))
		{
			return false;
		}
		if (options is PageWishAddDetailOptions pageWishAddDetailOptions)
		{
			if (pageWishAddDetailOptions.productId <= 0)
			{
				return false;
			}
			product_id = pageWishAddDetailOptions.productId;
			if (CalculateMaxCount() > 0)
			{
				return true;
			}
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("home_wishlist_reachlimit"));
			return false;
		}
		if (options is LuaUIOptions luaUIOptions)
		{
			if (luaUIOptions.table.ContainsKey("product_id"))
			{
				product_id = luaUIOptions.table.Get<string, int>("product_id");
				if (CalculateMaxCount() > 0)
				{
					return true;
				}
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("home_wishlist_reachlimit"));
				return false;
			}
			return false;
		}
		return false;
	}

	private void ClosePage()
	{
		UIManager.Close<PageWishAddDetail>();
	}

	private void Confirm()
	{
		AzurWorld.HomeMgr.WishModule.AddWishlist(product_id, (uint)moduleSelectNum.Num, selects);
		AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("home_wishlist_addsuccess"));
		UIManager.Close<PageWishAddDetail>();
	}

	private void OnAddNeedItem(GameObject go, int index, bool _)
	{
		if (index < 0 || index >= materials.Count)
		{
			return;
		}
		CellIconBag cellIconBag = tableCellIcon.Spawn(go, index);
		List<int> list = materials.get_Item(index);
		if (selects != null && index < selects.Length)
		{
			if (!isMutiQua)
			{
				cellIconBag.SetGeneralContent(list.get_Item(0), list.get_Item(1), moduleSelectNum.Num * list.get_Item(2), () =>
				{
					OnMaterialSelect(index);
				});
				return;
			}
			int configIdByProductId = TDProductsMultiQualityTable.GetConfigIdByProductId(product_id);
			List<List<int>> list2 = ((configIdByProductId > 0) ? TDProductsMultiQualityTable.GetAllNeedMaterial(configIdByProductId) : null);
			if (list2 != null && list2.Count > index)
			{
				TDFoodMaterialGroup data = TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetData(list2.get_Item(index).get_Item(0));
				if (data != null && data.includeItems.Count > 1)
				{
					cellIconBag.SetGeneralContent(list.get_Item(0), list.get_Item(1), moduleSelectNum.Num * list.get_Item(2), () =>
					{
						OnFoodSelect(index);
					});
					return;
				}
			}
		}
		cellIconBag.SetGeneralContent(list.get_Item(0), list.get_Item(1), moduleSelectNum.Num * list.get_Item(2));
	}

	private void Refresh()
	{
		if (!tableCellIcon.TryGetCell(-1, out var cell))
		{
			cell = tableCellIcon.Spawn(bind.Get<GameObject>("Item_Wish"));
		}
		cell.SetGeneralContent(item.get_Item(0), item.get_Item(1), moduleSelectNum.Num * item.get_Item(2));
		bind.Get<LList>("List_Need").ReloadData();
	}

	private void OnMaterialSelect(int index)
	{
		int materialGroupId = TDBaseTable<TDProductsMaterialGroupTable, TDProductsMaterialGroup, int>.GetData((int)selects[index]).materialGroupId;
		List<TDProductsMaterialGroup> materialGroupList = TDProductsMaterialGroupTable.GetMaterialGroupsByGroupID(materialGroupId);
		List<MaterialGroupItem> list = new List<MaterialGroupItem>();
		int num = 1;
		List<int> list2 = new List<int>();
		for (int i = 0; i < materialGroupList.Count; i++)
		{
			materialGroupList.get_Item(i).material.ToListInt(list2);
			list.Add(new MaterialGroupItem
			{
				itemType = list2.get_Item(0),
				itemId = list2.get_Item(1),
				itemNum = list2.get_Item(2)
			});
			if (list2.get_Item(1) == selects[index])
			{
				num = i + 1;
			}
		}
		PageCookSelectMaterialOptions pageCookSelectMaterialOptions = ClassManager.Get<PageCookSelectMaterialOptions>();
		pageCookSelectMaterialOptions.groupData = list;
		pageCookSelectMaterialOptions.select = num;
		pageCookSelectMaterialOptions.selectNum = moduleSelectNum.Num;
		pageCookSelectMaterialOptions.callback = (int indexSelect) =>
		{
			int index2 = indexSelect - 1;
			selects[index] = (uint)materialGroupList.get_Item(index2).id;
			materialGroupList.get_Item(index2).material.ToListInt(materials.get_Item(index));
			bind.Get<LList>("List_Need").ReloadData();
		};
		UIManager.Open("pageCookSelectMaterial", pageCookSelectMaterialOptions);
	}

	private void OnFoodSelect(int index)
	{
		int configId = TDProductsMultiQualityTable.GetConfigIdByProductId(product_id);
		List<List<int>> list = ((configId > 0) ? TDProductsMultiQualityTable.GetAllNeedMaterial(configId) : null);
		if (list == null || index >= list.Count)
		{
			return;
		}
		int key = list.get_Item(index).get_Item(0);
		List<KeyValuePair<int, int>> matPairs = TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetData(key).includeItems.ToList();
		List<MaterialGroupItem> list2 = new List<MaterialGroupItem>();
		int num = 1;
		for (int i = 0; i < matPairs.Count; i++)
		{
			list2.Add(new MaterialGroupItem
			{
				itemType = 3,
				itemId = matPairs.get_Item(i).Key,
				itemNum = matPairs.get_Item(i).Value
			});
			if (matPairs.get_Item(i).Key == selects[index])
			{
				num = i + 1;
			}
		}
		PageCookSelectMaterialOptions pageCookSelectMaterialOptions = ClassManager.Get<PageCookSelectMaterialOptions>();
		pageCookSelectMaterialOptions.groupData = list2;
		pageCookSelectMaterialOptions.select = num;
		pageCookSelectMaterialOptions.selectNum = moduleSelectNum.Num;
		pageCookSelectMaterialOptions.callback = (int indexSelect) =>
		{
			int index2 = indexSelect - 1;
			int key2 = matPairs.get_Item(index2).Key;
			selects[index] = (uint)key2;
			materials.get_Item(index).set_Item(1, key2);
			int num2 = TDProductsMultiQualityTable.CalculateProductIdFromSelects(configId, selects);
			if (num2 > 0 && num2 != product_id)
			{
				product_id = num2;
				TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(product_id);
				item.Clear();
				data.rewardId.ToListInt(ref item);
				moduleSelectNum.MaxNum = CalculateMaxCount();
			}
			Refresh();
		};
		UIManager.Open("pageCookSelectMaterial", pageCookSelectMaterialOptions);
	}

	private int CalculateMaxCount()
	{
		bool flag = AzurWorld.HomeMgr.WishModule.IsReachLimitNum();
		if (!AzurWorld.HomeMgr.WishModule.TryGetWishItem((uint)product_id, out var _) & flag)
		{
			return 0;
		}
		int num = 0;
		List<HomeModule_Wish.WishItem> wishList = AzurWorld.HomeMgr.WishModule.WishList;
		for (int i = 0; i < wishList.Count; i++)
		{
			if (wishList.get_Item(i).productId == product_id)
			{
				num += (int)wishList.get_Item(i).count;
			}
		}
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(product_id);
		if (data != null)
		{
			return data.wishlistLimit - num;
		}
		return 0;
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args)
	{
		switch (eventId)
		{
		case EModuleCommonTipEvent.ClickConfirm:
			Confirm();
			break;
		case EModuleCommonTipEvent.ClickCancel:
			ClosePage();
			break;
		case EModuleCommonTipEvent.ClickClose:
			ClosePage();
			break;
		case EModuleCommonTipEvent.ClickBg:
			break;
		}
	}
}
