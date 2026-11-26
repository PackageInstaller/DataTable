using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageProduct_Quick")]
public class PageProductQuick : Page, ICheckable
{
	protected const string ON_CLICK_CLOSE = "onClick_close";

	protected const string ALPHA_IMG_DESC_WORK = "alpha_img_desc_work";

	protected const string ALPHA_IMG_DESC_SLEEP = "alpha_img_desc_sleep";

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected CanvasGroupBinderWrapFloat m_alphaImgDescWork;

	protected CanvasGroupBinderWrapFloat m_alphaImgDescSleep;

	protected const string RECT_MODULE_PRODUCT = "rect_moduleProduct";

	protected const string LIST_PRODUCT_QUEUE = "list_productQueue";

	protected const string GRID_PRODUCT = "grid_product";

	protected const string ANIM_IMG_DESC = "anim_img_desc";

	protected const string PRODUCE_TARGET_LIST = "produceTargetList";

	protected const string UMI_WORK_CANVAS_GROUP = "umiWorkCanvasGroup";

	protected RectTransform m_rectModuleProduct;

	protected LList m_listProductQueue;

	protected LGridView m_gridProduct;

	protected Animation m_animImgDesc;

	protected LGridView m_produceTargetList;

	protected CanvasGroup m_umiWorkCanvasGroup;

	private static readonly string NavArea_ProductList = "AreaProductList";

	private static readonly string NavArea_ProductInfo = "AreaProductInfo";

	private static readonly string NavArea_ProductQueue = "AreaProductQueue";

	private static readonly string NavArea_WishList = "AreaWishList";

	private const int ColumnNum = 5;

	private const int MinLineNum = 5;

	private const int QueueSlotCount = 4;

	private const string AnimProductCommonInfoChange1 = "anim_product_commoninfo_change1";

	private const string AnimProductQuickDescTowork = "anim_product_quick_desc_towork";

	private const string AnimProductQuickDescTosleep = "anim_product_quick_desc_tosleep";

	private const string AnimProductQueueNormalIn = "anim_product_queue_normal_in";

	private const string SoundSfxParchmentSwitch = "Play_SFX_System_UI_General_Parchment_Switch_L2";

	private const string SoundQuickProductProduct = "Play_System_QuickProduct_Product";

	private const string SoundStopQuickProduct = "Stop_System_QuickProduct_Product";

	private ModuleProductInfoNormal m_moduleProductInfo;

	private List<CellProductQueue> m_queueCellList = new List<CellProductQueue>();

	private TableComponent<CellProduceTarget> m_tableProduceTarget;

	private Dictionary<int, CellProduceTarget> m_produceTargetCellDict = new Dictionary<int, CellProduceTarget>();

	private TableComponent<CellProductQueue> m_tableQueueCells;

	private int m_selectProduct;

	private int m_oldSelectProductId;

	private bool m_isJourneyJump;

	private bool m_isHide;

	private List<ProductConfigData> m_dataList;

	private List<CellProductQueue.ProductQueueCellData> m_oldInsertArrayList;

	private int m_selectItemOnClickTimerId;

	private bool m_firstInit = true;

	private HomeStore store => StoreManager.GetStore<HomeStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectModuleProduct = bind.GetComponent<RectTransform>("rect_moduleProduct");
		m_listProductQueue = bind.GetComponent<LList>("list_productQueue");
		m_gridProduct = bind.GetComponent<LGridView>("grid_product");
		m_animImgDesc = bind.GetComponent<Animation>("anim_img_desc");
		m_produceTargetList = bind.GetComponent<LGridView>("produceTargetList");
		m_umiWorkCanvasGroup = bind.GetComponent<CanvasGroup>("umiWorkCanvasGroup");
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_alphaImgDescWork = new CanvasGroupBinderWrapFloat("alpha_img_desc_work", bind);
		m_alphaImgDescSleep = new CanvasGroupBinderWrapFloat("alpha_img_desc_sleep", bind);
	}

	public override void Created()
	{
		m_moduleProductInfo = AddModule<ModuleProductInfoNormal, GameObject>(this, m_rectModuleProduct.gameObject);
		m_tableProduceTarget = AddComponent<TableComponent<CellProduceTarget>>();
		LGridView produceTargetList = m_produceTargetList;
		produceTargetList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(produceTargetList.cellOnUseDelegate, new CellOnUseDelegate(OnProduceTargetCellUse));
		LGridView produceTargetList2 = m_produceTargetList;
		produceTargetList2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(produceTargetList2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnProduceTargetCellUnuse));
		m_tableQueueCells = AddComponent<TableComponent<CellProductQueue>>();
		LList listProductQueue = m_listProductQueue;
		listProductQueue.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listProductQueue.onAddHandler, new Action<GameObject, int, bool>(OnList_AddQueueCell));
		m_onClickClose.Add = OnClickClose;
		m_moduleProductInfo.SetRefreshBuildCellCallback(OnRefreshBuildCell);
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return false;
		}
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(164))
		{
			return false;
		}
		return true;
	}

	public override void OnPreOpen()
	{
		RefreshView();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
		HandleJump(options);
	}

	public override void OnClose()
	{
		base.OnClose();
		UnRegisterEvents();
		m_selectProduct = 0;
		m_oldSelectProductId = 0;
		if (m_selectItemOnClickTimerId != 0)
		{
			TimerMgr.instance.Stop(m_selectItemOnClickTimerId);
		}
		m_selectItemOnClickTimerId = 0;
		GameAudioManager.PlaySound("Stop_System_QuickProduct_Product");
	}

	public override void OnShow()
	{
		if (!m_isHide)
		{
			return;
		}
		for (int i = 0; i < m_queueCellList.Count; i++)
		{
			CellProductQueue cellProductQueue = m_queueCellList.get_Item(i);
			if (cellProductQueue != null && cellProductQueue.GetCurrentMode() == ProductQueueCellMode.NONE)
			{
				cellProductQueue.PlayTabModeAnim(ProductQueueCellMode.NONE);
			}
		}
		foreach (CellProduceTarget item in m_tableProduceTarget)
		{
			item.SetRedDotAlphaToOne();
		}
		m_isHide = false;
	}

	public override void OnHide()
	{
		m_isHide = true;
		if (m_queueCellList.Count > 0 && m_queueCellList.get_Item(0) != null)
		{
			m_queueCellList.get_Item(0).HideFinishFX();
		}
		foreach (CellProduceTarget item in m_tableProduceTarget)
		{
			item.SetRedDotAlphaToZero(0.25f);
		}
	}

	private void RefreshView()
	{
		store.ProductModule.OnShowAllFastProductRewards(isForce: true);
		OnRefreshList();
		RefreshProductQueue();
	}

	private void HandleJump(UIOptions options)
	{
		if (!(options is LuaUIOptions { table: not null } luaUIOptions))
		{
			return;
		}
		LuaTable luaTable = luaUIOptions.table.Get<LuaTable>("jumpParams");
		if (luaTable == null || luaTable.Length < 1)
		{
			return;
		}
		int num = luaTable.Get<int>(1);
		m_isJourneyJump = false;
		if (luaTable.Length >= 2 && luaTable.Get<string>(2) == "journey")
		{
			m_isJourneyJump = true;
			SelectItemOnClick(num);
			foreach (CellProduceTarget item in m_tableProduceTarget)
			{
				item?.RefreshJourneyTarget(num);
			}
		}
		luaTable.Dispose();
	}

	private void OnRefreshList(bool onlyRefresh = false)
	{
		m_dataList = new List<ProductConfigData>();
		bool flag = false;
		List<QuickProductConfigData> quickProductDataList = store.ProductModule.GetQuickProductDataList();
		if (quickProductDataList == null)
		{
			return;
		}
		for (int i = 0; i < quickProductDataList.Count; i++)
		{
			QuickProductConfigData quickProductConfigData = quickProductDataList.get_Item(i);
			int productId = quickProductConfigData.ProductId;
			bool isGray = quickProductConfigData.IsGray;
			bool isLock = quickProductConfigData.IsLock;
			int maxCount = quickProductConfigData.MaxCount;
			int num = store.ProductModule.OnGetAllFastProductCount(productId);
			TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId);
			bool flag2 = true;
			if (maxCount > 0)
			{
				flag2 = num < maxCount;
			}
			if (flag2)
			{
				int itemType = 0;
				int num2 = 0;
				List<RewardData> list = DataUtil.ParseRewardConfig(data.rewardId);
				if (list != null && list.Count > 0)
				{
					itemType = list.get_Item(0).itemType;
					num2 = list.get_Item(0).itemId;
				}
				ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(itemType, num2);
				ProductConfigData item = new ProductConfigData
				{
					Id = productId,
					ProductId = productId,
					IsFood = false,
					ItemData = new RewardData
					{
						itemType = itemType,
						itemId = num2
					},
					IsGray = isGray,
					IsLock = isLock,
					ItemName = itemConfig.name
				};
				if (productId == m_selectProduct)
				{
					flag = true;
				}
				m_dataList.Add(item);
			}
		}
		int count = m_dataList.Count;
		int num3 = Math.Max((int)Math.Ceiling((float)count / 5f), 5) * 5 - count;
		for (int j = 0; j < num3; j++)
		{
			m_dataList.Add(new ProductConfigData());
		}
		m_produceTargetList.totalCount = m_dataList.Count;
		m_produceTargetList.ReloadData();
		if (!onlyRefresh)
		{
			if (!flag)
			{
				m_selectProduct = 0;
			}
			if (m_selectProduct == 0 && m_dataList.Count > 0 && m_dataList.get_Item(0).ProductId != 0)
			{
				SelectItemOnClick(m_dataList.get_Item(0).ProductId);
			}
			else if (m_selectProduct != 0)
			{
				SelectItemOnClick(m_selectProduct);
			}
		}
	}

	private void OnProduceTargetCellUse(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellProduceTarget cellProduceTarget = m_tableProduceTarget.Spawn(cell.gameObject, id);
		if (m_dataList != null && id >= 0 && id < m_dataList.Count)
		{
			ProductConfigData productConfigData = m_dataList.get_Item(id);
			cellProduceTarget.SetData(productConfigData);
			cellProduceTarget.SetSelected(productConfigData.ProductId != 0 && productConfigData.ProductId == m_selectProduct);
			cellProduceTarget.OnClickSelect = OnProduceTargetClickSelect;
			cellProduceTarget.OnClickSelectId = OnProduceTargetClickSelectId;
			m_produceTargetList.SetTableComponent(bAdd: true, id, cellProduceTarget);
			m_produceTargetCellDict.set_Item(id, cellProduceTarget);
		}
	}

	private void OnProduceTargetCellUnuse(LTableViewCell cell)
	{
		int id = cell.id;
		if (m_produceTargetCellDict.TryGetValue(id, out var _))
		{
			m_tableProduceTarget.Despawn(id);
			m_produceTargetCellDict.Remove(id);
		}
	}

	private void OnList_AddQueueCell(GameObject go, int index, bool isAnim)
	{
		CellProductQueue cellProductQueue = m_tableQueueCells.Spawn(go, index);
		cellProductQueue.OnEmpty = OnProductQueueCellEmpty;
		cellProductQueue.GetCellProductQueueList = GetCellProductQueueList;
		m_listProductQueue.SetTableComponent(bAdd: true, index, cellProductQueue);
		while (m_queueCellList.Count <= index)
		{
			m_queueCellList.Add(null);
		}
		m_queueCellList.set_Item(index, cellProductQueue);
	}

	private void OnProduceTargetClickSelect(CellProduceTarget cell, ProductConfigData data)
	{
		cell.MarkNewRedDotAsRead();
	}

	private void OnProduceTargetClickSelectId(int id, bool isFood)
	{
		SelectItemOnClick(id);
	}

	private void SelectItemOnClick(int productId)
	{
		if (productId == 0)
		{
			return;
		}
		GameAudioManager.PlaySound("Play_SFX_System_UI_General_Parchment_Switch_L2");
		if (m_selectProduct != productId)
		{
			Animation animationComponent = m_moduleProductInfo.GetAnimationComponent();
			if (animationComponent != null)
			{
				if (animationComponent.isPlaying)
				{
					animationComponent.Stop();
				}
				animationComponent.Play("anim_product_commoninfo_change1");
			}
			if (m_selectItemOnClickTimerId != 0)
			{
				TimerMgr.instance.Stop(m_selectItemOnClickTimerId);
			}
			m_selectItemOnClickTimerId = TimerMgr.instance.Once((float _) =>
			{
				m_selectItemOnClickTimerId = 0;
				DoSelectItemOnClick(productId);
			}, 0.066f);
		}
		else
		{
			DoSelectItemOnClick(productId);
		}
	}

	private void DoSelectItemOnClick(int productId)
	{
		m_selectProduct = productId;
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId);
		if (data.id <= 0)
		{
			return;
		}
		foreach (CellProduceTarget item in m_tableProduceTarget)
		{
			item?.SetSelected(item.GetId() == m_selectProduct);
		}
		if (m_oldSelectProductId != m_selectProduct)
		{
			int num = ((data.group != null && data.group.Count > 0) ? data.group.get_Item(0) : 0);
			switch (store.ProductModule.OnGetHomeBuildFunctionType((HomeBuildGroupType)num))
			{
			case HomeBuildFunctionType.PRODUCT:
				m_moduleProductInfo.SetSingleQualityProduct(0, productId, num);
				break;
			case HomeBuildFunctionType.EQUIP:
				m_moduleProductInfo.SetSingleQualityProduct(0, productId, data.tabId);
				break;
			}
			m_oldSelectProductId = m_selectProduct;
			m_moduleProductInfo.RefreshBottomShortCut();
		}
	}

	private bool HasItemInQueue()
	{
		if (m_oldInsertArrayList != null)
		{
			foreach (CellProductQueue.ProductQueueCellData oldInsertArray in m_oldInsertArrayList)
			{
				if (!oldInsertArray.IsEmpty)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void RefreshProductQueue()
	{
		if (bind == null)
		{
			return;
		}
		List<uint> list = new List<uint>();
		HomeStoreProductData homeStoreProductData = StoreManager.GetStore<HomeStore>().GetHomeStoreProductData();
		Dictionary<int, FastProductData> dictionary = homeStoreProductData?.GetProductGuid2FastProductDataDic();
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, FastProductData> item2 in dictionary)
			{
				FastProductData value = item2.Value;
				if (value != null && value.ProductGuid != 0)
				{
					if (value.StartTime != 0 && list.Count >= 1)
					{
						list.Insert(0, value.ProductGuid);
					}
					else
					{
						list.Add(value.ProductGuid);
					}
				}
			}
		}
		list.Sort();
		List<CellProductQueue.ProductQueueCellData> list2 = new List<CellProductQueue.ProductQueueCellData>();
		for (int i = 0; i < 4; i++)
		{
			uint index = ((i < list.Count) ? list.get_Item(i) : 0u);
			FastProductData fastProductData = homeStoreProductData?.GetFastProductDataByIndex((int)index);
			CellProductQueue.ProductQueueCellData item = new CellProductQueue.ProductQueueCellData
			{
				IsUnlock = true,
				FastData = fastProductData,
				IsEmpty = (fastProductData == null || fastProductData.ProductId == 0),
				IsFastQueue = true
			};
			list2.Add(item);
		}
		bool flag = false;
		if (m_oldInsertArrayList != null && m_oldInsertArrayList.Count > 0 && list2.Count > 0)
		{
			CellProductQueue.ProductQueueCellData productQueueCellData = m_oldInsertArrayList.get_Item(0);
			CellProductQueue.ProductQueueCellData productQueueCellData2 = list2.get_Item(0);
			flag = (!productQueueCellData.IsEmpty && productQueueCellData2.IsEmpty) || (productQueueCellData.FastData != null && productQueueCellData2.FastData != null && productQueueCellData.FastData.TotalCount != productQueueCellData2.FastData.TotalCount) || (productQueueCellData.FastData != null && productQueueCellData2.FastData != null && productQueueCellData.FastData.ProductGuid != productQueueCellData2.FastData.ProductGuid);
		}
		if (m_firstInit)
		{
			m_queueCellList.Clear();
			m_listProductQueue.totalCount = 4;
			m_listProductQueue.ReloadData();
			m_firstInit = false;
		}
		for (int j = 0; j < m_queueCellList.Count && j < list2.Count; j++)
		{
			if ((j == 0) & flag)
			{
				m_queueCellList.get_Item(j).PlayAnimProductQueueCompleteOfFastProduct();
			}
			m_queueCellList.get_Item(j).SetData(list2.get_Item(j));
		}
		bool flag2 = false;
		if (m_oldInsertArrayList != null)
		{
			for (int k = 0; k < m_oldInsertArrayList.Count; k++)
			{
				if (!m_oldInsertArrayList.get_Item(k).IsEmpty)
				{
					flag2 = true;
					break;
				}
			}
		}
		bool flag3 = false;
		for (int l = 0; l < list2.Count; l++)
		{
			if (!list2.get_Item(l).IsEmpty)
			{
				flag3 = true;
				break;
			}
		}
		if ((((m_umiWorkCanvasGroup != null) ? m_umiWorkCanvasGroup.alpha : 0f) < 1f) & flag3)
		{
			GameAudioManager.PlaySound("Play_System_QuickProduct_Product");
		}
		m_alphaImgDescWork.Value = (flag3 ? 1f : 0f);
		m_alphaImgDescSleep.Value = (flag3 ? 0f : 1f);
		if (!flag2 & flag3)
		{
			m_animImgDesc?.Play("anim_product_quick_desc_towork");
		}
		else if (flag2 && !flag3)
		{
			m_animImgDesc?.Play("anim_product_quick_desc_tosleep");
		}
		m_oldInsertArrayList = list2;
		if (!HasItemInQueue() && UIPageAreaStateMachine.instance.IsCurrentArea(name, NavArea_ProductQueue))
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, NavArea_ProductList, isReplace: false, -1, -1, isPop: true, ignoreSwitchCheck: true, popTargetArea: false);
		}
	}

	private List<CellProductQueue> GetCellProductQueueList()
	{
		return m_queueCellList;
	}

	private void OnProductQueueCellEmpty(CellProductQueue cell)
	{
		if (cell != null && cell.IsNavigationSelected() && HasItemInQueue() && UIPageAreaStateMachine.instance.IsCurrentArea(name, NavArea_ProductQueue) && navigationBinding != null)
		{
			navigationBinding.ResetCurrentArea();
		}
	}

	private void OnEventMessageRefreshFastProduct()
	{
		RefreshProductQueue();
		store.ProductModule.OnShowAllFastProductRewards(isForce: true);
	}

	private void OnEventMessageRefreshBag()
	{
		OnRefreshList(onlyRefresh: true);
	}

	private void OnRefreshBagData(EBagEvent events, VarList varList)
	{
		OnRefreshList(onlyRefresh: true);
	}

	private void OnRefreshCollectionToolData(ECollectionToolStoreEvent events, VarList varList)
	{
		OnRefreshList(onlyRefresh: true);
	}

	private void RegisterEvents()
	{
		LuaShitManager.L_ProductStore.DoStoreListenCallFunc("productStore_refreshFastProduct", OnEventMessageRefreshFastProduct);
		LuaShitManager.L_HomeStore.DoStoreListenCallFunc("refreshBuildingBag", OnEventMessageRefreshBag);
		LuaShitManager.L_HomeStore.DoStoreListenCallFunc("syncRefreshWishLists", OnRefreshWish);
		LuaShitManager.L_ProductStore.DoStoreListenCallFunc("productStore_quickProductStart_Cb", OnRefreshListFromProductStartCancelEvent);
		LuaShitManager.L_ProductStore.DoStoreListenCallFunc("productStore_quickProductCancel_Cb", OnRefreshListFromProductStartCancelEvent);
		LuaShitManager.L_ProductStore.DoStoreListenCallFunc("productStore_refreshMaxLimitProductFormulaInfo", OnRefreshListFromEvent);
		EventAdapter<EBagEvent>.instance.Listen(EBagEvent.BagChange, OnRefreshBagData);
		EventAdapter<ECollectionToolStoreEvent>.instance.Listen(ECollectionToolStoreEvent.DataUpdate, OnRefreshCollectionToolData);
	}

	private void UnRegisterEvents()
	{
		LuaShitManager.L_ProductStore.DoStoreUnListenCallFunc("productStore_refreshFastProduct", OnEventMessageRefreshFastProduct);
		LuaShitManager.L_HomeStore.DoStoreUnListenCallFunc("refreshBuildingBag", OnEventMessageRefreshBag);
		LuaShitManager.L_HomeStore.DoStoreUnListenCallFunc("syncRefreshWishLists", OnRefreshWish);
		LuaShitManager.L_ProductStore.DoStoreUnListenCallFunc("productStore_quickProductStart_Cb", OnRefreshListFromProductStartCancelEvent);
		LuaShitManager.L_ProductStore.DoStoreUnListenCallFunc("productStore_quickProductCancel_Cb", OnRefreshListFromProductStartCancelEvent);
		LuaShitManager.L_ProductStore.DoStoreUnListenCallFunc("productStore_refreshMaxLimitProductFormulaInfo", OnRefreshListFromEvent);
		EventAdapter<EBagEvent>.instance.Cancel(EBagEvent.BagChange, OnRefreshBagData);
		EventAdapter<ECollectionToolStoreEvent>.instance.Cancel(ECollectionToolStoreEvent.DataUpdate, OnRefreshCollectionToolData);
	}

	private void OnRefreshListFromEvent()
	{
		OnRefreshList();
	}

	private void OnRefreshListFromProductStartCancelEvent()
	{
		OnRefreshListFromEvent();
		if (!UIPageAreaStateMachine.instance.IsCurrentArea(name, NavArea_ProductList))
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, NavArea_ProductList, isReplace: true);
		}
	}

	private void OnRefreshWish()
	{
		foreach (CellProduceTarget item in m_tableProduceTarget)
		{
			item?.RefreshWish();
		}
	}

	private void OnRefreshBuildCell(int productId)
	{
		foreach (CellProduceTarget item in m_tableProduceTarget)
		{
			if (item != null && item.GetId() == productId)
			{
				item.RefreshGrayState();
			}
		}
	}

	public override GameObject FindTargetCellItem(int guideSerializeId, int guideParam)
	{
		if (guideSerializeId == 4)
		{
			if (m_dataList == null)
			{
				return null;
			}
			int num = -1;
			for (int i = 0; i < m_dataList.Count; i++)
			{
				if (m_dataList.get_Item(i).ProductId != 0 && m_dataList.get_Item(i).ProductId == guideParam)
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				return null;
			}
			if (m_tableProduceTarget.TryGetCell(num, out var cell))
			{
				Transform transform = cell.gameObject.transform.Find("AnimRoot/content");
				if (!(transform != null))
				{
					return null;
				}
				return transform.gameObject;
			}
		}
		return null;
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}
}
