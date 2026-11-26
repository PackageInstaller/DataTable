using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Manager.Reward;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleProductFormulaNormalNew : UIModule
{
	private enum ProductInfoDescType
	{
		None,
		Normal,
		Accessory,
		Egg
	}

	private struct GroupItemData
	{
		public int itemType;

		public int itemId;

		public int itemNum;

		public int tableId;

		public int materialGroupId;
	}

	protected const string TXT_ENV_NAME = "txt_envName";

	protected const string TXT_NAME = "txt_name";

	protected const string IMG_QUALITY = "img_quality";

	protected const string IMG_ICON = "img_icon";

	protected const string IMG_ICON_FILTER = "img_iconFilter";

	protected const string LIST_MATERIALS = "list_materials";

	protected const string ACTIVE_HERO_ICON = "active_heroIcon";

	protected const string ACTIVE_AUTO_SELECT_MATERIAL_OF_MULTI_QUA_PRODUCT = "active_autoSelectMaterialOfMultiQuaProduct";

	protected const string TXT_AUTO_SELECT_MATERIAL_OF_MULTI_QUA_PRODUCT = "txt_autoSelectMaterialOfMultiQuaProduct";

	protected const string TXT_COUNT = "txt_count";

	protected const string ACTIVE_FOOD_STAR_UPGRADE = "active_food_starUpgrade";

	protected const string TXT_FOOD_STAR_UPGRADE = "txt_food_starUpgrade";

	protected const string BTN_PET_EGG_TIP = "btn_petEggTip";

	protected const string ACTIVE_BTN_PET_EGG_TIP = "active_btn_petEggTip";

	protected const string ACTIVE_PRICE = "active_price";

	protected const string TXT_PRICE = "txt_price";

	protected const string ON_CLICK_AUTO_SELECT_MATERIAL_OF_MULTI_QUA_PRODUCT = "onClick_autoSelectMaterialOfMultiQuaProduct";

	protected LTextMeshProUGUIBinderWrap<string> m_txtEnvName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LImageBinderWrap<string> m_imgQuality;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LImageBinderWrap<string> m_imgIconFilter;

	protected LListBinderModuleWrap<CellProduceMaterial> m_listMaterials;

	protected GameObjectBinderWrapBool m_activeHeroIcon;

	protected GameObjectBinderWrapBool m_activeAutoSelectMaterialOfMultiQuaProduct;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAutoSelectMaterialOfMultiQuaProduct;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCount;

	protected GameObjectBinderWrapBool m_activeFoodStarUpgrade;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFoodStarUpgrade;

	protected LButtonBinderWrap<UnityAction> m_btnPetEggTip;

	protected GameObjectBinderWrapBool m_activeBtnPetEggTip;

	protected GameObjectBinderWrapBool m_activePrice;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPrice;

	protected LButtonBinderWrap<UnityAction> m_onClickAutoSelectMaterialOfMultiQuaProduct;

	protected const string LIST_STAR = "list_star";

	protected const string IMG_HERO_ICON = "img_heroIcon";

	protected const string NODE_MATERIALS = "node_materials";

	protected LList m_listStar;

	protected LImage m_imgHeroIcon;

	protected RectTransform m_nodeMaterials;

	private const string QualityBgPath = "UI/Atlas/BSCommon/tex_homecommontip_bg_quality_{0}.png";

	private const int MaterialSlotCount = 4;

	private Action<int> m_onChangeMultiQuaProductId;

	private Action m_onInitSelectNum;

	private bool m_isMultiQuality;

	private ProductInfoDescType m_productInfoDescType;

	private uint m_buildingGuid;

	private int m_id;

	private int m_fromBuildId;

	private int m_selectNum = 1;

	private int m_itemType;

	private int m_itemId;

	private ulong m_heroId;

	private int m_foodGroupId;

	private int m_multiProductId;

	private bool m_isFoodAutoReverse;

	private int m_multiSelectNum = 1;

	private bool m_hasMultiData;

	private uint m_eggGuid;

	private int m_eggConfigId;

	private string m_eggType;

	private bool m_hasEggData;

	private List<CellProduceMaterial.ProductMaterialCellData> m_materialDataList = new List<CellProduceMaterial.ProductMaterialCellData>(4);

	private Dictionary<int, List<GroupItemData>> m_groupDataCache = new Dictionary<int, List<GroupItemData>>();

	private HomeStoreModule_Product m_productModule => StoreManager.GetStore<HomeStore>().ProductModule;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listStar = bind.GetComponent<LList>("list_star");
		m_imgHeroIcon = bind.GetComponent<LImage>("img_heroIcon");
		m_nodeMaterials = bind.GetComponent<RectTransform>("node_materials");
		m_txtEnvName = new LTextMeshProUGUIBinderWrap<string>("txt_envName", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_imgQuality = new LImageBinderWrap<string>("img_quality", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_imgIconFilter = new LImageBinderWrap<string>("img_iconFilter", bind);
		m_listMaterials = new LListBinderModuleWrap<CellProduceMaterial>("list_materials", bind, this);
		m_activeHeroIcon = new GameObjectBinderWrapBool("active_heroIcon", bind);
		m_activeAutoSelectMaterialOfMultiQuaProduct = new GameObjectBinderWrapBool("active_autoSelectMaterialOfMultiQuaProduct", bind);
		m_txtAutoSelectMaterialOfMultiQuaProduct = new LTextMeshProUGUIBinderWrap<string>("txt_autoSelectMaterialOfMultiQuaProduct", bind);
		m_txtCount = new LTextMeshProUGUIBinderWrap<string>("txt_count", bind);
		m_activeFoodStarUpgrade = new GameObjectBinderWrapBool("active_food_starUpgrade", bind);
		m_txtFoodStarUpgrade = new LTextMeshProUGUIBinderWrap<string>("txt_food_starUpgrade", bind);
		m_btnPetEggTip = new LButtonBinderWrap<UnityAction>("btn_petEggTip", bind);
		m_activeBtnPetEggTip = new GameObjectBinderWrapBool("active_btn_petEggTip", bind);
		m_activePrice = new GameObjectBinderWrapBool("active_price", bind);
		m_txtPrice = new LTextMeshProUGUIBinderWrap<string>("txt_price", bind);
		m_onClickAutoSelectMaterialOfMultiQuaProduct = new LButtonBinderWrap<UnityAction>("onClick_autoSelectMaterialOfMultiQuaProduct", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listMaterials.Dispose();
	}

	public override void Created()
	{
		m_listMaterials.SetOnAddAction(OnMaterialCellAdd);
		m_onClickAutoSelectMaterialOfMultiQuaProduct.Add = OnClickAutoSelectMaterialOfMultiQuaProduct;
		m_btnPetEggTip.Add = OnClickBtnPetEggTip;
		m_txtEnvName.Value = "";
		m_txtName.Value = "";
		m_txtCount.Value = "";
		m_imgQuality.Value = "";
		m_imgIcon.Value = "";
		m_imgIconFilter.Value = "";
		m_activeHeroIcon.Value = false;
		m_activeAutoSelectMaterialOfMultiQuaProduct.Value = false;
		m_txtAutoSelectMaterialOfMultiQuaProduct.Value = TDWordsTable.GetValue("ui_moduleProduct_02");
		m_activeFoodStarUpgrade.Value = false;
		m_txtFoodStarUpgrade.Value = "";
		m_activeBtnPetEggTip.Value = false;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_isMultiQuality = false;
		m_productInfoDescType = ProductInfoDescType.None;
		m_selectNum = 1;
		RefreshView();
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, OnBagChange);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.AccessoryPartChange, OnAccessoryPartChange);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttrChange);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeProductSync, OnHomeProductSync);
	}

	public override void OnClose()
	{
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, OnBagChange);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.AccessoryPartChange, OnAccessoryPartChange);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttrChange);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeProductSync, OnHomeProductSync);
		LuaShitManager.PhotoManager.DoAction("clearPhotoEntity", (object)this, LuaCallMode.Self);
		base.OnClose();
	}

	private void OnBagChange(EBagEvent eventType, VarList varList)
	{
		RefreshMaterial();
		if (m_itemType != 0 && m_itemId != 0)
		{
			RefreshHasCount(m_itemType, m_itemId);
		}
	}

	private void OnAccessoryPartChange(EBagEvent eventType, VarList varList)
	{
		if (m_itemType != 0 && m_itemId != 0)
		{
			RefreshHasCount(m_itemType, m_itemId);
		}
	}

	private void OnPlayerAttrChange(EPlayerEvent id, VarList args)
	{
		RefreshMaterial();
	}

	private void OnHomeProductSync(EHomeStoreEvent eventType, VarList varList)
	{
		RefreshView();
	}

	private void OnClickAutoSelectMaterialOfMultiQuaProduct()
	{
		RefreshAutoSelectMaterialOfMultiQuaProduct();
		RefreshAutoSelectMultiQuaProductMaterialBtnText();
	}

	public void SetParentCallbacks(Action<int> onChangeMultiQuaProductId, Action onInitSelectNum)
	{
		m_onChangeMultiQuaProductId = onChangeMultiQuaProductId;
		m_onInitSelectNum = onInitSelectNum;
	}

	public void SetProduct(int buildingGuid, int id, int buildType, int fromBuildId)
	{
		m_isMultiQuality = false;
		m_productInfoDescType = ProductInfoDescType.Normal;
		m_hasMultiData = false;
		m_buildingGuid = (uint)buildingGuid;
		m_id = id;
		m_fromBuildId = fromBuildId;
		m_selectNum = 1;
		EnsureViewIndexCache(m_id, 1);
		RefreshView();
	}

	private void RefreshSingleQuaProductView()
	{
		if (bind != null && m_id != 0)
		{
			TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(m_id);
			int tabId = data.tabId;
			List<RewardData> list = DataUtil.ParseRewardConfig(data.rewardId);
			if (list != null && list.Count != 0)
			{
				RewardData rewardData = list.get_Item(0);
				InitItemInfo(rewardData.itemType, rewardData.itemId, tabId);
				RefreshMaterial();
				RefreshPrice(m_id);
				m_activeAutoSelectMaterialOfMultiQuaProduct.Value = false;
			}
		}
	}

	private void InitItemInfo(int itemType, int itemId, int tabId)
	{
		m_itemType = itemType;
		m_itemId = itemId;
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(itemType, itemId);
		if (m_buildingGuid != 0)
		{
			TDCommonTab data = TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetData(tabId);
			if (data.id > 0)
			{
				m_txtEnvName.Value = TDWordsTable.Get("ui_home_product_info_type_title", data.productBuild.value);
			}
			else
			{
				TDHomeBuildingGroup data2 = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)StoreManager.GetStore<HomeStore>().GetBuildData(m_buildingGuid).buildId).groupId);
				m_txtEnvName.Value = TDWordsTable.Get("ui_home_product_info_type_title", data2.produceTypeTitle.value);
			}
		}
		else
		{
			m_txtEnvName.Value = TDWordsTable.GetValue("ui_moduleProductFormulaCookNew");
		}
		m_txtName.Value = TrimItemName(itemConfig.name);
		RefreshHasCount(itemType, itemId);
		TDCommonItem data3 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
		m_imgIconFilter.Value = ((data3.id > 0) ? SafeFilterIcon(data3) : "");
		m_imgIcon.Value = itemConfig.icon;
		m_imgQuality.Value = $"UI/Atlas/BSCommon/tex_homecommontip_bg_quality_{itemConfig.quality}.png";
		int itemShowStarNum = AzurWorld.ItemMgr.GetItemShowStarNum(itemType, itemId);
		SetStars(itemShowStarNum);
	}

	private void RefreshHasCount(int itemType, int itemId)
	{
		int itemNum = AzurWorld.ItemMgr.GetItemNum(itemType, itemId);
		m_txtCount.Value = TDWordsTable.Get("ui_home_product_info_owned_count", itemNum);
	}

	private void RefreshSingleQuaProductMaterial()
	{
		if (m_id == 0)
		{
			return;
		}
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(m_id);
		if (data.id > 0)
		{
			List<RewardData> fixedMaterialList = DataUtil.ParseRewardConfig(data.material);
			List<int> materialSelect = data.materialSelect;
			ResetMaterialSlots();
			int index = 0;
			if (BuildAccessorySlot(fixedMaterialList))
			{
				index = 1;
			}
			BuildSelectableGroupSlots(materialSelect, ref index);
			BuildFixedNonAccessorySlots(fixedMaterialList, ref index);
			RefreshHeroIconByAccessory();
			CommitMaterialList();
		}
	}

	private bool BuildAccessorySlot(List<RewardData> fixedMaterialList)
	{
		if (fixedMaterialList == null)
		{
			return false;
		}
		for (int i = 0; i < fixedMaterialList.Count; i++)
		{
			RewardData rewardData = fixedMaterialList.get_Item(i);
			if (rewardData.itemType != 15)
			{
				continue;
			}
			bool flag = false;
			int accessorySelectedUid = GetAccessorySelectedUid(m_id);
			if (accessorySelectedUid != 0)
			{
				if (AzurWorld.AccessoryMgr.getAccessory(accessorySelectedUid) != null)
				{
					flag = true;
				}
				else
				{
					SetAccessorySelectedUid(m_id, 0);
				}
			}
			int accItemId = rewardData.itemId;
			m_materialDataList.set_Item(0, new CellProduceMaterial.ProductMaterialCellData
			{
				SingleNum = 1,
				NeedNum = 1,
				HadNum = (flag ? 1 : 0),
				ItemType = rewardData.itemType,
				ParentId = m_id,
				FromBuildId = m_fromBuildId,
				Guid = m_buildingGuid,
				ItemId = accItemId,
				ChangeCallback = () =>
				{
					OnClickSelectAccessory(accItemId);
				}
			});
			return true;
		}
		return false;
	}

	private void BuildSelectableGroupSlots(List<int> materialSelectList, ref int index)
	{
		if (materialSelectList == null)
		{
			return;
		}
		for (int i = 0; i < materialSelectList.Count; i++)
		{
			index++;
			if (index > 4)
			{
				break;
			}
			int num = index;
			EnsureViewIndexCache(m_id, 1);
			List<GroupItemData> list = BuildGroupData(materialSelectList.get_Item(i));
			int num2 = GetViewIndexCache(m_id, num);
			if (num2 < 1 || num2 > list.Count)
			{
				SetViewIndexCache(m_id, num, 1);
				num2 = 1;
			}
			if (list.Count != 0)
			{
				GroupItemData groupItemData = list.get_Item(num2 - 1);
				int capturedViewIndex = num;
				List<GroupItemData> capturedGroup = list;
				m_materialDataList.set_Item(num - 1, new CellProduceMaterial.ProductMaterialCellData
				{
					SingleNum = groupItemData.itemNum,
					NeedNum = groupItemData.itemNum * m_selectNum,
					HadNum = AzurWorld.ItemMgr.GetItemNum(groupItemData.itemType, groupItemData.itemId),
					ItemType = groupItemData.itemType,
					ItemId = groupItemData.itemId,
					ParentId = m_id,
					FromBuildId = m_fromBuildId,
					Guid = m_buildingGuid,
					ChangeCallback = () =>
					{
						OpenSelectMaterial(capturedGroup, m_id, capturedViewIndex);
					}
				});
			}
		}
	}

	private void BuildFixedNonAccessorySlots(List<RewardData> fixedMaterialList, ref int index)
	{
		if (fixedMaterialList == null)
		{
			return;
		}
		for (int i = 0; i < fixedMaterialList.Count; i++)
		{
			RewardData rewardData = fixedMaterialList.get_Item(i);
			if (rewardData.itemType != 15)
			{
				index++;
				if (index > 4)
				{
					break;
				}
				m_materialDataList.set_Item(index - 1, new CellProduceMaterial.ProductMaterialCellData
				{
					SingleNum = rewardData.itemNum,
					NeedNum = rewardData.itemNum * m_selectNum,
					HadNum = AzurWorld.ItemMgr.GetItemNum(rewardData.itemType, rewardData.itemId),
					ItemType = rewardData.itemType,
					ItemId = rewardData.itemId,
					ParentId = m_id,
					FromBuildId = m_fromBuildId,
					Guid = m_buildingGuid
				});
			}
		}
	}

	private void RefreshHeroIconByAccessory()
	{
		int accessorySelectedUid = GetAccessorySelectedUid(m_id);
		m_heroId = 0uL;
		if (accessorySelectedUid != 0)
		{
			AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(accessorySelectedUid);
			if (accessory != null)
			{
				m_heroId = accessory.wearHero;
			}
		}
		m_activeHeroIcon.Value = m_heroId != 0;
		if (m_heroId == 0L)
		{
			return;
		}
		HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_heroId);
		if (hero != null)
		{
			ItemManager.ItemConfigData heroItem = AzurWorld.ItemMgr.getHeroItem(hero.configId);
			if (heroItem != null)
			{
				m_imgHeroIcon.LoadSprite(heroItem.icon);
			}
			ulong defaultHeroGuid = AzurWorld.heroMgr.GetDefaultHeroGuid();
			if (m_heroId == defaultHeroGuid)
			{
				string playerModHeadImgName = GameUtil.GetPlayerModHeadImgName();
				LuaShitManager.PhotoManager.DoAction("newOrBindPhotoEntity", (object)this, (object)m_imgHeroIcon, playerModHeadImgName, LuaCallMode.Self);
			}
			else
			{
				LuaShitManager.PhotoManager.DoAction("clearPhotoEntity", (object)this, LuaCallMode.Self);
			}
		}
	}

	public int GetSelectedGuid()
	{
		return GetAccessorySelectedUid(m_id);
	}

	public ulong GetSelectedHeroId()
	{
		return m_heroId;
	}

	public uint[] GetSelectMaterialTableIdList()
	{
		List<int> materialSelect = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(m_id).materialSelect;
		if (materialSelect == null || materialSelect.Count == 0)
		{
			return Array.Empty<uint>();
		}
		List<uint> list = new List<uint>(materialSelect.Count);
		for (int i = 0; i < materialSelect.Count; i++)
		{
			int viewIndexCache = GetViewIndexCache(m_id, i + 1);
			List<GroupItemData> list2 = BuildGroupData(materialSelect.get_Item(i));
			if (viewIndexCache >= 1 && viewIndexCache <= list2.Count)
			{
				list.Add((uint)list2.get_Item(viewIndexCache - 1).tableId);
			}
		}
		return list.ToArray();
	}

	private int GetSingleQualityProductMaxCanDo()
	{
		int num = int.MaxValue;
		foreach (CellProduceMaterial item in m_listMaterials.ModuleTable)
		{
			if (item != null && item.ItemId > 0)
			{
				int singleNum = item.SingleNum;
				int hadNum = item.HadNum;
				if (singleNum > 0)
				{
					num = Mathf.Min(num, Mathf.FloorToInt((float)hadNum / (float)singleNum));
				}
			}
		}
		if (m_itemType == 13)
		{
			int groupId = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(m_itemId).groupId;
			int buildingLimitCount = m_productModule.GetBuildingLimitCount(groupId, out var hasLimitCount);
			if (hasLimitCount)
			{
				int curNumByBuildingGroupId = m_productModule.GetCurNumByBuildingGroupId(groupId);
				int b = buildingLimitCount - curNumByBuildingGroupId;
				return Mathf.Min(num, b);
			}
		}
		return num;
	}

	public void SetFoodGroup(int groupId)
	{
		m_isMultiQuality = true;
		m_productInfoDescType = ProductInfoDescType.Normal;
		m_id = 0;
		m_fromBuildId = 0;
		if (!m_hasMultiData)
		{
			m_hasMultiData = true;
			m_foodGroupId = 0;
			m_isFoodAutoReverse = false;
			m_multiSelectNum = 1;
		}
		if (m_foodGroupId != groupId)
		{
			int foodGroupId = m_foodGroupId;
			m_foodGroupId = groupId;
			if (foodGroupId != m_foodGroupId)
			{
				m_isFoodAutoReverse = false;
				m_multiSelectNum = 1;
			}
			RefreshAutoSelectMaterialOfMultiQualityProduct(isOnClickAutoSelect: false);
		}
	}

	private void RefreshAutoSelectMaterialOfMultiQualityProduct(bool isOnClickAutoSelect)
	{
		if (m_foodGroupId != 0)
		{
			int foodGroupId = m_foodGroupId;
			EnsureViewIndexCache(foodGroupId, 0);
			List<List<int>> allNeedMaterial = TDProductsMultiQualityTable.GetAllNeedMaterial(foodGroupId);
			for (int i = 1; i <= 4; i++)
			{
				if (allNeedMaterial == null || i > allNeedMaterial.Count)
				{
					continue;
				}
				List<int> list = allNeedMaterial.get_Item(i - 1);
				if (list != null && list.Count >= 2)
				{
					int groupId = list.get_Item(0);
					int num = list.get_Item(1);
					Dictionary<int, int> groupItemIds = TDFoodMaterialGroupTable.GetGroupItemIds(groupId);
					int viewIndexCache = GetViewIndexCache(foodGroupId, i);
					if (isOnClickAutoSelect || viewIndexCache < 1 || !groupItemIds.ContainsKey(viewIndexCache) || AzurWorld.ItemMgr.GetItemNum(3, groupItemIds.get_Item(viewIndexCache)) < num)
					{
						SetViewIndexCache(foodGroupId, i, PickRarity(groupItemIds, num, m_isFoodAutoReverse));
					}
				}
			}
		}
		InitMultiQuaProduct();
	}

	private int PickRarity(Dictionary<int, int> itemIds, int needNum, bool reverse)
	{
		int count = itemIds.Count;
		for (int i = 0; i < count; i++)
		{
			int num = (reverse ? (count - i) : (i + 1));
			if (itemIds.TryGetValue(num, out var value) && AzurWorld.ItemMgr.GetItemNum(3, value) > needNum)
			{
				return num;
			}
		}
		return 1;
	}

	private void InitMultiQuaProduct()
	{
		int foodGroupId = m_foodGroupId;
		int[] viewIndexCacheArray = GetViewIndexCacheArray(foodGroupId, 4);
		FoodGradeResult foodGradeResult = m_productModule.CalculateFoodGrade(foodGroupId, viewIndexCacheArray);
		int num = TDProductsMultiQualityTable.GetProductIdByGrade(foodGroupId, foodGradeResult.BaseGrade);
		if (num == 0)
		{
			num = TDProductsMultiQualityTable.GetDefaultProductId(foodGroupId);
		}
		m_multiProductId = num;
		m_onChangeMultiQuaProductId?.Invoke(m_multiProductId);
		UpdateFoodStarUpgradeInfo(bShowInfo: true, foodGradeResult.Fraction);
	}

	public Dictionary<int, int> GetSelectFoodInfo(out int groupId)
	{
		groupId = m_foodGroupId;
		ViewIndexCacheRoot().TryGetValue(groupId, out var value);
		return value;
	}

	private void RefreshMultiQuaProductView()
	{
		if (bind != null && m_multiProductId != 0)
		{
			List<RewardData> list = DataUtil.ParseRewardConfig(TDBaseTable<TDProductsTable, TDProducts, int>.GetData(m_multiProductId).rewardId);
			if (list != null && list.Count != 0)
			{
				RewardData rewardData = list.get_Item(0);
				RefreshMultiQuaProductInfo(rewardData.itemType, rewardData.itemId);
				RefreshMaterial();
				RefreshAutoSelectMultiQuaProductMaterialBtnText();
				RefreshPrice(m_multiProductId);
			}
		}
	}

	private void RefreshMultiQuaProductMaterial()
	{
		if (m_multiProductId == 0)
		{
			return;
		}
		int configId = m_foodGroupId;
		ResetMaterialSlots();
		List<List<int>> allNeedMaterial = TDProductsMultiQualityTable.GetAllNeedMaterial(configId);
		if (allNeedMaterial != null)
		{
			for (int i = 0; i < allNeedMaterial.Count && i < 4; i++)
			{
				List<int> list = allNeedMaterial.get_Item(i);
				if (list == null || list.Count < 2)
				{
					continue;
				}
				int materialGroupId = list.get_Item(0);
				int num = list.get_Item(1);
				int viewIndexCache = GetViewIndexCache(configId, i + 1);
				int itemId = TDFoodMaterialGroupTable.GetItemId(materialGroupId, viewIndexCache);
				Dictionary<int, int> groupItemIds = TDFoodMaterialGroupTable.GetGroupItemIds(materialGroupId);
				int capturedIndex = i + 1;
				Action changeCallback = null;
				if (groupItemIds != null && groupItemIds.Count > 1)
				{
					changeCallback = () =>
					{
						OpenCookSelectMaterial(materialGroupId, configId, capturedIndex);
					};
				}
				m_materialDataList.set_Item(i, new CellProduceMaterial.ProductMaterialCellData
				{
					HadNum = AzurWorld.ItemMgr.GetItemNum(3, itemId),
					NeedNum = num * m_multiSelectNum,
					ItemType = 3,
					ItemId = itemId,
					ChangeCallback = changeCallback
				});
			}
		}
		CommitMaterialList();
	}

	private void RefreshMultiQuaProductInfo(int itemType, int itemId)
	{
		m_itemType = itemType;
		m_itemId = itemId;
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(itemType, itemId);
		m_txtEnvName.Value = TDWordsTable.GetValue("ui_moduleProductFormulaCookNew");
		m_txtName.Value = TrimItemNameSingle(itemConfig.name);
		RefreshHasCount(itemType, itemId);
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
		m_imgIconFilter.Value = ((data.id > 0) ? SafeFilterIcon(data) : "");
		m_imgIcon.Value = itemConfig.icon;
		m_imgQuality.Value = $"UI/Atlas/BSCommon/tex_homecommontip_bg_quality_{itemConfig.quality}.png";
		int itemShowStarNum = AzurWorld.ItemMgr.GetItemShowStarNum(itemType, itemId);
		SetStars(itemShowStarNum);
	}

	public void RefreshAutoSelectMaterialOfMultiQuaProduct()
	{
		m_isFoodAutoReverse = !m_isFoodAutoReverse;
		RefreshAutoSelectMaterialOfMultiQualityProduct(isOnClickAutoSelect: true);
	}

	private void RefreshAutoSelectMultiQuaProductMaterialBtnText()
	{
		m_activeAutoSelectMaterialOfMultiQuaProduct.Value = true;
		m_txtAutoSelectMaterialOfMultiQuaProduct.Value = (m_isFoodAutoReverse ? TDWordsTable.GetValue("ui_moduleProduct_02") : TDWordsTable.GetValue("ui_moduleProduct_01"));
	}

	private int GetMultiQualityProductMaxCanDo()
	{
		return TDProductsMultiQualityTable.GetCanDoMaxNum(m_foodGroupId, GetViewIndexCacheArray(m_foodGroupId, 4));
	}

	public void SetEggGuid(int eggGuid)
	{
		m_isMultiQuality = false;
		m_productInfoDescType = ProductInfoDescType.Egg;
		m_hasEggData = true;
		m_eggGuid = (uint)eggGuid;
		if (RewardManagerLuaBridge.GetPetEggItem(m_eggGuid) is LuaTable luaTable)
		{
			m_eggType = luaTable.Get<string>("type");
			m_eggConfigId = luaTable.Get<int>("configId");
			luaTable.Dispose();
		}
		RefreshEggInfoView();
	}

	private void RefreshEggInfoView()
	{
		if (m_hasEggData && m_eggGuid != 0)
		{
			m_activeAutoSelectMaterialOfMultiQuaProduct.Value = false;
			m_nodeMaterials.ActiveTrans(isActive: false);
			m_txtEnvName.Value = TDWordsTable.GetValue("ui_modulePetHatchEggInfoNew_01");
			m_txtName.Value = m_eggType;
			m_imgQuality.Value = $"UI/Atlas/BSCommon/tex_homecommontip_bg_quality_{0}.png";
			TDPetEgg tpl = TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData(m_eggConfigId);
			m_imgIcon.Value = TDPetEggTable.GetEggImgIcon(in tpl);
			int itemShowStarNum = AzurWorld.ItemMgr.GetItemShowStarNum(14, m_eggConfigId);
			SetStars(itemShowStarNum);
			m_activeBtnPetEggTip.Value = true;
			m_activePrice.Value = false;
		}
	}

	private void OnClickBtnPetEggTip()
	{
		if (m_eggConfigId != 0)
		{
			UIManager.Open<PagePetEggInfoTip>(new PagePetEggInfoTipOption
			{
				petEggId = m_eggConfigId
			});
		}
	}

	private void RefreshView()
	{
		if (m_productInfoDescType == ProductInfoDescType.Normal || m_productInfoDescType == ProductInfoDescType.Accessory)
		{
			if (m_isMultiQuality)
			{
				RefreshMultiQuaProductView();
				return;
			}
			RefreshSingleQuaProductView();
			UpdateFoodStarUpgradeInfo(bShowInfo: false, 0f);
		}
		else
		{
			RefreshEggInfoView();
			UpdateFoodStarUpgradeInfo(bShowInfo: false, 0f);
		}
	}

	private void RefreshMaterial()
	{
		if (m_productInfoDescType == ProductInfoDescType.Egg)
		{
			m_nodeMaterials.ActiveTrans(isActive: false);
			return;
		}
		m_nodeMaterials.ActiveTrans(isActive: true);
		if (m_isMultiQuality)
		{
			RefreshMultiQuaProductMaterial();
		}
		else
		{
			RefreshSingleQuaProductMaterial();
		}
	}

	private void CommitMaterialList()
	{
		for (int i = 0; i < m_materialDataList.Count; i++)
		{
			if (m_materialDataList.get_Item(i) == null)
			{
				m_materialDataList.set_Item(i, new CellProduceMaterial.ProductMaterialCellData
				{
					ItemId = -1
				});
			}
		}
		m_listMaterials.Count = m_materialDataList.Count;
	}

	private void OnMaterialCellAdd(GameObject go, int index, bool isReload, CellProduceMaterial cell)
	{
		ApplyMaterialCell(cell, index);
	}

	private void ApplyMaterialCell(CellProduceMaterial cell, int index)
	{
		if (cell != null && index >= 0 && index < m_materialDataList.Count)
		{
			CellProduceMaterial.ProductMaterialCellData productMaterialCellData = m_materialDataList.get_Item(index);
			cell.SetData(productMaterialCellData);
			if (productMaterialCellData.ItemType == 15)
			{
				cell.RefreshCellAnchorPosAccessory();
			}
			else
			{
				cell.RefreshCellAnchorPos(index + 1);
			}
		}
	}

	public bool CheckItemSatisfy()
	{
		foreach (CellProduceMaterial item in m_listMaterials.ModuleTable)
		{
			if (item != null && !item.IsSatisfy())
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_product_lack_material"));
				return false;
			}
		}
		return true;
	}

	public void SetSelectNum(int num)
	{
		if (m_isMultiQuality)
		{
			m_multiSelectNum = num;
		}
		else
		{
			m_selectNum = num;
		}
		RefreshView();
	}

	private void SetStars(int num)
	{
		if (bind != null)
		{
			m_listStar.totalCount = num;
			m_listStar.ReloadData();
		}
	}

	public int GetMaxCanDo()
	{
		if (!m_isMultiQuality)
		{
			return GetSingleQualityProductMaxCanDo();
		}
		return GetMultiQualityProductMaxCanDo();
	}

	private void UpdateFoodStarUpgradeInfo(bool bShowInfo, float upgradeFraction)
	{
		m_activeFoodStarUpgrade.Value = bShowInfo;
		if (bShowInfo)
		{
			IReadOnlyList<int> readOnlyList = TDGameTable.GetData("HOME_FOOD_GRADE_RARE").listVal;
			if (readOnlyList == null)
			{
				readOnlyList = new List<int>();
			}
			float num = ((readOnlyList.Count > 0) ? ((float)readOnlyList.get_Item(0) / 100f) : 0f);
			float num2 = ((readOnlyList.Count > 1) ? ((float)readOnlyList.get_Item(1) / 100f) : 0f);
			string text;
			if (upgradeFraction <= 1E-05f)
			{
				text = GameUtil.FillColor(TDWordsTable.GetValue("ui_page_products_probability_0"), "#8f8779");
			}
			else if (upgradeFraction < num)
			{
				text = GameUtil.FillColor(TDWordsTable.GetValue("ui_page_products_probability_1"), "#50b388");
			}
			else
			{
				text = ((!(upgradeFraction < num2)) ? GameUtil.FillColor(TDWordsTable.GetValue("ui_page_products_probability_3"), "#ef903d") : GameUtil.FillColor(TDWordsTable.GetValue("ui_page_products_probability_2"), "#21a6d7"));
			}
			m_txtFoodStarUpgrade.Value = TDWordsTable.GetValue("ui_page_products_probability") + text;
		}
	}

	private void RefreshPrice(int productId)
	{
		int priceAndStateByProductId = StoreManager.GetStore<HomeStore>().ExchangeModule.GetPriceAndStateByProductId(productId, out var _);
		m_activePrice.Value = priceAndStateByProductId > 0;
		if (priceAndStateByProductId > 0)
		{
			m_txtPrice.Value = StringTool.Format(TDWordsTable.GetValue("home_price_ui"), priceAndStateByProductId);
		}
	}

	private List<GroupItemData> BuildGroupData(int materialGroupId)
	{
		if (m_groupDataCache.TryGetValue(materialGroupId, out var value))
		{
			return value;
		}
		List<TDProductsMaterialGroup> materialGroupsByGroupID = TDProductsMaterialGroupTable.GetMaterialGroupsByGroupID(materialGroupId);
		List<GroupItemData> list = new List<GroupItemData>(materialGroupsByGroupID?.Count ?? 0);
		if (materialGroupsByGroupID != null)
		{
			for (int i = 0; i < materialGroupsByGroupID.Count; i++)
			{
				TDProductsMaterialGroup tDProductsMaterialGroup = materialGroupsByGroupID.get_Item(i);
				List<RewardData> list2 = DataUtil.ParseRewardConfig(tDProductsMaterialGroup.material);
				if (list2 != null && list2.Count != 0)
				{
					RewardData rewardData = list2.get_Item(0);
					list.Add(new GroupItemData
					{
						itemType = rewardData.itemType,
						itemId = rewardData.itemId,
						itemNum = rewardData.itemNum,
						tableId = tDProductsMaterialGroup.id,
						materialGroupId = tDProductsMaterialGroup.materialGroupId
					});
				}
			}
		}
		m_groupDataCache.set_Item(materialGroupId, list);
		return list;
	}

	private void ResetMaterialSlots()
	{
		m_materialDataList.Clear();
		for (int i = 0; i < 4; i++)
		{
			m_materialDataList.Add(null);
		}
	}

	private string TrimItemName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return name;
		}
		Match match = Regex.Match(name, " [A-Za-z]+.[0-9]+");
		if (match.Success)
		{
			return name.Replace(match.Value, "");
		}
		Match match2 = Regex.Match(name, "[A-Za-z]+.[0-9]+");
		if (match2.Success)
		{
			return name.Replace(match2.Value, "");
		}
		return name;
	}

	private string TrimItemNameSingle(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return name;
		}
		Match match = Regex.Match(name, " [A-Za-z]+.[0-9]+");
		if (!match.Success)
		{
			return name;
		}
		return name.Replace(match.Value, "");
	}

	private string SafeFilterIcon(TDCommonItem tpl)
	{
		if (tpl.filterIcon != null && tpl.filterIcon.Length != 0)
		{
			return tpl.filterIcon[0] ?? "";
		}
		return "";
	}

	private void OnClickSelectAccessory(int accessoryId)
	{
		List<int> accessoryGuidsById = AzurWorld.AccessoryMgr.getAccessoryGuidsById((uint)accessoryId);
		if (accessoryGuidsById != null && accessoryGuidsById.Count > 0)
		{
			int accessorySelectedUid = GetAccessorySelectedUid(m_id);
			LuaUIOptions luaUIOptions = ClassManager.Get<LuaUIOptions>();
			luaUIOptions.table = LuaManager.GetLuaEnv().NewTable();
			luaUIOptions.table.Set("id", accessoryId);
			luaUIOptions.table.Set("select", accessorySelectedUid);
			luaUIOptions.table.Set<string, Action<int>>("callback", (int guid) =>
			{
				SetAccessorySelectedUid(m_id, guid);
				RefreshMaterial();
			});
			UIManager.Open("pageAccessorySelect", luaUIOptions);
		}
		else
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("notice_moduleProductFormulaNormalNew");
		}
	}

	private void OpenSelectMaterial(List<GroupItemData> groupData, int tempId, int viewIndex)
	{
		List<MaterialGroupItem> list = new List<MaterialGroupItem>();
		foreach (GroupItemData groupDatum in groupData)
		{
			MaterialGroupItem materialGroupItem = new MaterialGroupItem();
			materialGroupItem.itemId = groupDatum.itemId;
			materialGroupItem.itemType = groupDatum.itemType;
			materialGroupItem.itemNum = groupDatum.itemNum;
			list.Add(materialGroupItem);
		}
		PageCookSelectMaterialOptions pageCookSelectMaterialOptions = ClassManager.Get<PageCookSelectMaterialOptions>();
		pageCookSelectMaterialOptions.groupData = list;
		pageCookSelectMaterialOptions.selectNum = m_selectNum;
		pageCookSelectMaterialOptions.select = GetViewIndexCache(tempId, viewIndex);
		pageCookSelectMaterialOptions.callback = (int selectIndex) =>
		{
			SetViewIndexCache(tempId, viewIndex, selectIndex);
			RefreshMaterial();
			m_onInitSelectNum?.Invoke();
		};
		UIManager.Open("pageCookSelectMaterial", pageCookSelectMaterialOptions);
	}

	private void OpenCookSelectMaterial(int materialGroupId, int configId, int index)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("parentPageGuid", m_buildingGuid);
		int defaultProductId = TDProductsMultiQualityTable.GetDefaultProductId(configId);
		luaTable.Set("parentId", defaultProductId);
		luaTable.Set("fromBuildId", m_fromBuildId);
		PageCookSelectMaterialOptions pageCookSelectMaterialOptions = ClassManager.Get<PageCookSelectMaterialOptions>();
		pageCookSelectMaterialOptions.groupId = materialGroupId;
		pageCookSelectMaterialOptions.select = GetViewIndexCache(configId, index);
		pageCookSelectMaterialOptions.parentTab = luaTable;
		pageCookSelectMaterialOptions.callback = (int selectIndex) =>
		{
			SetViewIndexCache(configId, index, selectIndex);
			InitMultiQuaProduct();
		};
		UIManager.Open("pageCookSelectMaterial", pageCookSelectMaterialOptions);
	}

	private Dictionary<int, Dictionary<int, int>> ViewIndexCacheRoot()
	{
		return m_productModule.GetCacheViewIndex2GroupDataIndex();
	}

	private int GetViewIndexCache(int id, int viewIndex)
	{
		int value = 0;
		if (ViewIndexCacheRoot().TryGetValue(id, out var value2))
		{
			value2.TryGetValue(viewIndex, out value);
		}
		return value;
	}

	private void SetViewIndexCache(int id, int viewIndex, int value)
	{
		m_productModule.SetCacheViewIndex2GroupDataIndex(id, viewIndex, value);
	}

	private void EnsureViewIndexCache(int id, int defaultVal)
	{
		Dictionary<int, Dictionary<int, int>> dictionary = ViewIndexCacheRoot();
		if (!dictionary.ContainsKey(id))
		{
			Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
			for (int i = 1; i <= 4; i++)
			{
				dictionary2.set_Item(i, defaultVal);
			}
			dictionary.set_Item(id, dictionary2);
		}
	}

	private int[] GetViewIndexCacheArray(int id, int count)
	{
		int[] array = new int[count];
		if (ViewIndexCacheRoot().TryGetValue(id, out var value))
		{
			for (int i = 0; i < count; i++)
			{
				value.TryGetValue(i + 1, out array[i]);
			}
		}
		return array;
	}

	private int GetAccessorySelectedUid(int id)
	{
		return (int)m_productModule.GetCacheAccessorySelectedUid(id);
	}

	private void SetAccessorySelectedUid(int id, int uid)
	{
		m_productModule.SetCacheAccessorySelectedUid(id, (uint)uid);
	}
}
