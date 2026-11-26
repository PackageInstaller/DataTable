using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using Protocal.ProtoID;
using XLua;

namespace Lens.Gameplay.Home;

public class HomeModule_Wish : BaseHomeModule
{
	public struct ProductMaterial(List<int> materialConfig, int group = 0)
	{
		public int type = materialConfig.get_Item(0);

		public int id = materialConfig.get_Item(1);

		public int num = materialConfig.get_Item(2);

		public int group = group;
	}

	public class WishItem
	{
		public uint uid;

		public uint productId;

		public bool trace;

		public uint count;

		public uint[] selects;

		public int itemId;

		public LangString name;

		public string icon;

		public int rarity;

		public bool success;

		public string luaName;

		public List<ProductMaterial> material;

		public bool IsFoodType
		{
			get
			{
				TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData((int)productId);
				if (data != null)
				{
					List<int> list = data.group;
					if (list != null && (list.Contains(9) || list.Contains(24) || list.Contains(14)))
					{
						return true;
					}
				}
				return false;
			}
		}

		public string GetName()
		{
			if (string.IsNullOrEmpty(luaName))
			{
				return name?.value ?? string.Empty;
			}
			return luaName;
		}

		private void RefreshMaterial()
		{
			TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData((int)productId);
			if (data == null)
			{
				return;
			}
			if (material != null)
			{
				material.Clear();
			}
			else
			{
				material = new List<ProductMaterial>();
			}
			if (IsFoodType)
			{
				int configIdByProductId = TDProductsMultiQualityTable.GetConfigIdByProductId((int)productId);
				if (configIdByProductId > 0)
				{
					List<List<int>> allNeedMaterial = TDProductsMultiQualityTable.GetAllNeedMaterial(configIdByProductId);
					if (allNeedMaterial != null)
					{
						if (selects == null)
						{
							selects = new uint[allNeedMaterial.Count];
						}
						for (int i = 0; i < allNeedMaterial.Count; i++)
						{
							int num = allNeedMaterial.get_Item(i).get_Item(0);
							int num2 = allNeedMaterial.get_Item(i).get_Item(1);
							int num3 = (int)((selects.Length > i) ? selects[i] : 0);
							TDFoodMaterialGroup data2 = TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetData(num);
							if (!(data2 != null))
							{
								continue;
							}
							if (num3 > 0 && data2.includeItems.TryGetValue(num3, out var _))
							{
								material.Add(new ProductMaterial
								{
									id = num3,
									num = num2,
									type = 3,
									group = num
								});
								continue;
							}
							using Dictionary<int, int>.Enumerator enumerator = data2.includeItems.GetEnumerator();
							if (enumerator.MoveNext())
							{
								KeyValuePair<int, int> current = enumerator.Current;
								material.Add(new ProductMaterial
								{
									id = current.Key,
									num = num2,
									type = 3,
									group = ((data2.includeItems.Count > 1) ? num : 0)
								});
								selects[i] = (uint)current.Key;
							}
						}
						return;
					}
				}
			}
			List<List<int>> retList = new List<List<int>>();
			data.material.ToListList(ref retList);
			for (int j = 0; j < retList.Count; j++)
			{
				material.Add(new ProductMaterial(retList.get_Item(j)));
			}
			List<int> materialSelect = data.materialSelect;
			if (selects == null || selects.Length != materialSelect.Count)
			{
				selects = new uint[materialSelect.Count];
			}
			for (int k = 0; k < materialSelect.Count; k++)
			{
				int num4 = materialSelect.get_Item(k);
				TDProductsMaterialGroup value2 = default;
				if (value2 == null)
				{
					List<TDProductsMaterialGroup> materialGroupsByGroupID = TDProductsMaterialGroupTable.GetMaterialGroupsByGroupID(num4);
					if (materialGroupsByGroupID.Count == 0)
					{
						MJLog.LogError("ProductsMaterialGroup Not Found! product_id:{0},group_id{1}", productId, num4, ELogModule.Home);
						continue;
					}
					foreach (TDProductsMaterialGroup item in materialGroupsByGroupID)
					{
						if (item.id == selects[k])
						{
							value2 = item;
						}
					}
					if (value2 == null)
					{
						value2 = materialGroupsByGroupID.get_Item(0);
					}
				}
				List<int> resultList = new List<int>();
				value2.material.ToListInt(ref resultList);
				material.Add(new ProductMaterial(resultList)
				{
					group = num4
				});
			}
		}

		public void MergeFrom(HomeMaterialWishlist wishData)
		{
			uid = wishData.uid;
			trace = wishData.trace;
			count = wishData.count;
			selects = wishData.selects;
			if (productId != wishData.productId)
			{
				productId = wishData.productId;
				name = null;
				icon = string.Empty;
				rarity = 0;
				luaName = null;
				TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData((int)productId);
				if (!(data != null))
				{
					return;
				}
				List<int> resultList = new List<int>();
				data.rewardId.ToListInt(ref resultList);
				if (resultList.get_Item(0) == 13)
				{
					TDHomeBuilding data2 = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(resultList.get_Item(1));
					if (data2 != null)
					{
						TDHomeObject data3 = TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetData(data2.objId);
						if (data3 != null)
						{
							icon = ((data3.objIcon.Length != 0) ? data3.objIcon[0] : string.Empty);
						}
						itemId = data2.id;
						name = data2.name;
						rarity = 0;
					}
				}
				else
				{
					LuaTable luaTable = LuaShitManager.L_ItemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", resultList.get_Item(0), resultList.get_Item(1));
					itemId = resultList.get_Item(1);
					luaName = luaTable.Get<string>("name");
					icon = luaTable.Get<string>("icon");
					rarity = luaTable.Get<int>("quality");
				}
				RefreshMaterial();
			}
			else
			{
				RefreshMaterial();
			}
		}

		public HomeMaterialWishlist Output()
		{
			HomeMaterialWishlist homeMaterialWishlist = ProtoFactory.Get<HomeMaterialWishlist>();
			homeMaterialWishlist.uid = uid;
			homeMaterialWishlist.productId = productId;
			homeMaterialWishlist.trace = trace;
			homeMaterialWishlist.count = count;
			homeMaterialWishlist.selects = selects;
			return homeMaterialWishlist;
		}

		public bool IsSuccess()
		{
			for (int i = 0; i < material.Count; i++)
			{
				int itemNum = AzurWorld.ItemMgr.GetItemNum(material.get_Item(i).type, material.get_Item(i).id);
				uint num = (uint)material.get_Item(i).num * count;
				if ((uint)itemNum < num)
				{
					return false;
				}
			}
			return true;
		}
	}

	public const int TYPE_HOME_BUILDING = 13;

	private readonly Dictionary<uint, WishItem> wishLookup = new Dictionary<uint, WishItem>();

	private readonly List<uint> wishOrder = new List<uint>();

	private List<WishItem> _wishList;

	private bool _currentWishTrace;

	protected override string MODULE_NAME => "Wish";

	public List<WishItem> WishList
	{
		get
		{
			if (_wishList == null)
			{
				RebuildOrderIfEmpty();
				List<WishItem> list = new List<WishItem>(wishOrder.Count);
				for (int i = 0; i < wishOrder.Count; i++)
				{
					uint key = wishOrder.get_Item(i);
					if (wishLookup.TryGetValue(key, out var value))
					{
						list.Add(value);
					}
				}
				if (list.Count < wishLookup.Count)
				{
					foreach (KeyValuePair<uint, WishItem> item in wishLookup)
					{
						if (!wishOrder.Contains(item.Key))
						{
							wishOrder.Insert(0, item.Key);
							list.Insert(0, item.Value);
						}
					}
				}
				_wishList = list;
			}
			return _wishList;
		}
	}

	protected override void OnRegisterEvents()
	{
		base.OnRegisterEvents();
		OnListenNetMsg(CSProtoIDType.CSProtoHomeSync, OnHomeSync);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESyncBagInfo, OnSyncBagInfo);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.AccessoryPartChange, onEventRefreshAccessoryList);
		UIManager.RegisterEvent(EUIStatus.Closed, onUIClose);
	}

	protected override void OnUnregisterEvents()
	{
		base.OnUnregisterEvents();
		OnCancelNetMsg(CSProtoIDType.CSProtoHomeSync, OnHomeSync);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESyncBagInfo, OnSyncBagInfo);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.AccessoryPartChange, onEventRefreshAccessoryList);
		UIManager.UnregisterEvent(EUIStatus.Closed, onUIClose);
	}

	protected override void OnInitialize()
	{
		base.OnInitialize();
		_currentWishTrace = false;
	}

	private void onUIClose(EUIStatus status, VarList varList)
	{
		if (varList.GetString(0).Equals("loading", StringComparison.Ordinal))
		{
			CheckWishLookupSuccess();
		}
	}

	private void onEventRefreshAccessoryList(EBagEvent events, VarList varList)
	{
		CheckWishLookupSuccess();
	}

	private void OnHomeSync(int errorCode, object msgData)
	{
		if (errorCode != 0 || !(msgData is SCHomeSync sCHomeSync))
		{
			return;
		}
		if (sCHomeSync.wishlists != null)
		{
			foreach (HomeMaterialWishlist wishlist in sCHomeSync.wishlists)
			{
				if (TDBaseTable<TDProductsTable, TDProducts, int>.GetData((int)wishlist.productId) == null)
				{
					MJLog.LogError("Wishlist item is not valid! id: {0}", wishlist.productId, ELogModule.Home);
					continue;
				}
				if (wishLookup.TryGetValue(wishlist.uid, out var value))
				{
					value.MergeFrom(wishlist);
					wishLookup.set_Item(wishlist.uid, value);
					continue;
				}
				value = new WishItem();
				value.MergeFrom(wishlist);
				value.success = value.IsSuccess();
				wishLookup.set_Item(wishlist.uid, value);
				AddToOrderTop(wishlist.uid);
			}
		}
		if (sCHomeSync.delWishlists != null)
		{
			uint[] delWishlists = sCHomeSync.delWishlists;
			foreach (uint num in delWishlists)
			{
				wishLookup.Remove(num);
				RemoveFromOrder(num);
			}
		}
		_wishList = null;
		OnDispatchEvent(EHomeEvents.WishListChange);
	}

	private void OnSyncBagInfo(EPlayerEvent id, VarList args)
	{
		CheckWishLookupSuccess();
	}

	private void OnPlayerAttributesChanged(EPlayerEvent id, VarList args)
	{
		CheckWishLookupSuccess();
	}

	private void CheckWishLookupSuccess()
	{
		if (UIManager.IsPageShowed("pagePlatformLogin") || UIManager.IsPageShowed("loading"))
		{
			return;
		}
		foreach (KeyValuePair<uint, WishItem> item in wishLookup)
		{
			WishItem value = item.Value;
			bool success = value.success;
			value.success = value.IsSuccess();
			if (!success && value.success && value.trace && !GameFlow.inLoading)
			{
				string data = TDWordsTable.Get("home_wishlist_finish", value.GetName() ?? string.Empty, value.count);
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", data);
			}
		}
		bool flag = TryGetCurTraceItem(out var _);
		if (_currentWishTrace != flag)
		{
			_currentWishTrace = flag;
			VarList varList = VarList.Get();
			varList.AddInt(3);
			varList.AddBool(flag);
			EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.ChangeTaskHud, varList);
		}
	}

	public void AddWishlist(int product_id, uint count, uint[] selects = null)
	{
		HomeMaterialWishlist homeMaterialWishlist = ProtoFactory.Get<HomeMaterialWishlist>();
		homeMaterialWishlist.uid = (uint)product_id;
		homeMaterialWishlist.productId = (uint)product_id;
		homeMaterialWishlist.trace = false;
		if (TryGetCurTraceItem(out var wishItem))
		{
			homeMaterialWishlist.trace = wishItem.uid == homeMaterialWishlist.uid;
		}
		homeMaterialWishlist.count = count;
		if (wishLookup.TryGetValue(homeMaterialWishlist.uid, out var value))
		{
			if (Enumerable.SequenceEqual(value.selects, selects))
			{
				homeMaterialWishlist.count += value.count;
			}
			RemoveWishlist(homeMaterialWishlist.uid);
		}
		homeMaterialWishlist.selects = selects;
		NetManager.SendMessage(CSProtoIDType.CSProtoAddHomeMaterialWishList, homeMaterialWishlist);
	}

	public void UpdateWishlist(HomeMaterialWishlist wishData)
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoAddHomeMaterialWishList, wishData);
	}

	public void RemoveWishlist(uint uid)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = uid;
		NetManager.SendMessage(CSProtoIDType.CSProtoDelHomeMaterialWishList, cSUint);
	}

	public void TraceWishItem(uint uid)
	{
		foreach (KeyValuePair<uint, WishItem> item in wishLookup)
		{
			if (item.Value.trace)
			{
				UntraceWishItem(item.Key);
			}
		}
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = uid;
		NetManager.SendMessage(CSProtoIDType.CSProtoTraceHomeMaterialWishList, cSUint);
	}

	public void UntraceWishItem(uint uid)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = uid;
		NetManager.SendMessage(CSProtoIDType.CSProtoUnTraceHomeMaterialWishList, cSUint);
	}

	public void SetWishSelect(uint uid, int group_id, uint select_id)
	{
		if (!wishLookup.TryGetValue(uid, out var value))
		{
			return;
		}
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData((int)value.productId);
		int num = 0;
		List<int> list;
		if (value.IsFoodType)
		{
			list = new List<int>();
			num = TDProductsMultiQualityTable.GetConfigIdByProductId((int)value.productId);
			if (num > 0)
			{
				List<List<int>> allNeedMaterial = TDProductsMultiQualityTable.GetAllNeedMaterial(num);
				if (allNeedMaterial != null)
				{
					for (int i = 0; i < allNeedMaterial.Count; i++)
					{
						int item = allNeedMaterial.get_Item(i).get_Item(0);
						list.Add(item);
					}
				}
			}
		}
		else
		{
			list = data.materialSelect;
		}
		if (value.selects == null)
		{
			value.selects = new uint[list.Count];
		}
		else if (value.selects.Length != list.Count)
		{
			uint[] array = new uint[list.Count];
			int num2 = Math.Min(value.selects.Length, list.Count);
			for (int j = 0; j < num2; j++)
			{
				array[j] = value.selects[j];
			}
			value.selects = array;
		}
		for (int k = 0; k < list.Count; k++)
		{
			if (list.get_Item(k) == group_id)
			{
				value.selects[k] = select_id;
			}
		}
		if (value.IsFoodType && num > 0)
		{
			int num3 = TDProductsMultiQualityTable.CalculateProductIdFromSelects(num, value.selects);
			if (num3 > 0 && num3 != (int)value.productId)
			{
				uint count = value.count;
				uint[] selects = (uint[])value.selects.Clone();
				RemoveWishlist(uid);
				AddWishlist(num3, count, selects);
				return;
			}
		}
		UpdateWishlist(value.Output());
	}

	public bool TryGetWishItem(uint uid, out WishItem wishItem)
	{
		if (wishLookup.TryGetValue(uid, out wishItem))
		{
			return true;
		}
		return false;
	}

	public bool TryGetCurTraceItem(out WishItem wishItem)
	{
		wishItem = null;
		foreach (KeyValuePair<uint, WishItem> item in wishLookup)
		{
			if (item.Value.trace)
			{
				wishItem = item.Value;
				return true;
			}
		}
		return false;
	}

	public int GetProductCount(int product_id)
	{
		int num = 0;
		foreach (KeyValuePair<uint, WishItem> item in wishLookup)
		{
			if (item.Value.productId == product_id)
			{
				num += (int)item.Value.count;
			}
		}
		return num;
	}

	private void AddToOrderTop(uint uid)
	{
		int num = wishOrder.IndexOf(uid);
		if (num != 0)
		{
			if (num > 0)
			{
				wishOrder.RemoveAt(num);
			}
			wishOrder.Insert(0, uid);
		}
	}

	private void RemoveFromOrder(uint uid)
	{
		int num = wishOrder.IndexOf(uid);
		if (num >= 0)
		{
			wishOrder.RemoveAt(num);
		}
	}

	private void RebuildOrderIfEmpty()
	{
		if (wishOrder.Count > 0 || wishLookup.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, WishItem> item in wishLookup)
		{
			wishOrder.Add(item.Key);
		}
	}

	public bool IsReachLimitNum()
	{
		int num = TDGameExtend.intVal(TDGameTable.GetData("HOME_WISHLIST_LIMIT"));
		return WishList.Count >= num;
	}
}
