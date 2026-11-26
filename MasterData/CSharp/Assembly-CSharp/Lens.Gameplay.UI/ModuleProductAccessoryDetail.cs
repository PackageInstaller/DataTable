using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleProductAccessoryDetail : UIModule
{
	protected const string LIST_DIFFICULTY = "list_difficulty";

	protected const string TXT_NAME = "txt_name";

	protected const string ACTIVE_LOCK = "active_lock";

	protected const string BTN_GOTO = "btn_goto";

	protected const string TXT_LOCK_DESC = "txt_lock_desc";

	protected const string ACTIVE_UNLOCK = "active_unlock";

	protected const string IMG_ACCESSORY_ICON = "img_accessory_icon";

	protected const string TXT_GET = "txt_get";

	protected const string BTN_SELECT = "btn_select";

	protected const string TXT_SELECT_BTN = "txt_select_btn";

	protected const string GRID_REWARD_ACCESSORY = "grid_reward_accessory";

	protected const string ACTIVE_COST = "active_cost";

	protected const string LIST_MATERIAL_COST = "list_material_cost";

	protected const string LIST_LOCATE_COST = "list_locate_cost";

	protected const string TXT_TIME = "txt_time";

	protected const string BTN_PRODUCT = "btn_product";

	protected const string ACTIVE_BTN_SELECT = "active_btn_select";

	protected const string GO_DIFFICULTY = "go_Difficulty";

	protected const string ACTIVE_UN_SEL = "active_unSel";

	protected const string ACTIVE_SEL = "active_sel";

	protected const string GRID_REWARD_S = "grid_rewardS";

	protected const string IMG_LOCATE_ITEM_ICON = "img_locate_item_icon";

	protected const string BTN_SWITCH = "btn_switch";

	protected const string IMG_LOCATE_QUALITY_DECO = "img_locate_quality_deco";

	protected const string TXT_LOCATE_ITEM_NAME = "txt_locate_item_name";

	protected const string BTN_CLOSE = "btn_close";

	protected const string ACTIVE_MATERIAL_COST = "active_material_cost";

	protected const string LIST_RANDOM_COST = "list_random_cost";

	protected const string ACTIVE_MATERIAL_SYNTHESIS = "active_material_synthesis";

	protected const string ACTIVE_MATERIAL_LOCATE = "active_material_locate";

	protected const string IMG_QUALITY = "img_Quality";

	protected const string TXT_PREVIEW_TXT = "txt_previewTxt";

	protected const string COLOR_PREVIEW_TXT = "color_previewTxt";

	protected const string ON_CLICK_PREV_DIFFICULTY = "onClickPrevDifficulty";

	protected const string ON_CLICK_NEXT_DIFFICULTY = "onClickNextDifficulty";

	protected LListBinderModuleWrap<CellProductAccessoryDifficulty> m_listDifficulty;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_activeLock;

	protected LButtonBinderWrap<UnityAction> m_btnGoto;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLockDesc;

	protected GameObjectBinderWrapBool m_activeUnlock;

	protected LImageBinderWrap<string> m_imgAccessoryIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtGet;

	protected LButtonBinderWrap<UnityAction> m_btnSelect;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectBtn;

	protected LGridViewBinderModuleWrap<CellProductAccessoryItem> m_gridRewardAccessory;

	protected GameObjectBinderWrapBool m_activeCost;

	protected LListBinderModuleWrap<CellProductAccessoryItem> m_listMaterialCost;

	protected LListBinderModuleWrap<CellProductAccessoryItem> m_listLocateCost;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected LButtonBinderWrap<UnityAction> m_btnProduct;

	protected GameObjectBinderWrapBool m_activeBtnSelect;

	protected GameObjectBinderWrapBool m_goDifficulty;

	protected GameObjectBinderWrapBool m_activeUnSel;

	protected GameObjectBinderWrapBool m_activeSel;

	protected LGridViewBinderModuleWrap<CellProductAccessoryItem> m_gridRewardS;

	protected LImageBinderWrap<string> m_imgLocateItemIcon;

	protected LDragButtonBinderWrap<UnityAction> m_btnSwitch;

	protected LImageBinderWrap<string> m_imgLocateQualityDeco;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLocateItemName;

	protected LDragButtonBinderWrap<UnityAction> m_btnClose;

	protected GameObjectBinderWrapBool m_activeMaterialCost;

	protected LListBinderModuleWrap<CellProductAccessoryItem> m_listRandomCost;

	protected GameObjectBinderWrapBool m_activeMaterialSynthesis;

	protected GameObjectBinderWrapBool m_activeMaterialLocate;

	protected LImageBinderWrapColor m_imgQuality;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPreviewTxt;

	protected LTextMeshProUGUIBinderWrapColor m_colorPreviewTxt;

	protected LButtonBinderWrap<UnityAction> m_onClickPrevDifficulty;

	protected LButtonBinderWrap<UnityAction> m_onClickNextDifficulty;

	protected const string LOCATE_QUALITY_STATUS_CTRL = "locateQualityStatusCtrl";

	protected const string MODULE_SELECT_NUM_GREY_NEW_TRANS = "moduleSelectNumGreyNew_trans";

	protected const string ANIM = "anim";

	protected LStatusCtrl m_locateQualityStatusCtrl;

	protected RectTransform m_moduleSelectNumGreyNewTrans;

	protected Animation m_anim;

	private List<(int difficulty, bool isUnlock)> m_difficultyList = new List<(int, bool)>();

	private List<(RewardData cost, int group)> m_materialCostList = new List<(RewardData, int)>();

	private List<RewardData> m_locateCostList = new List<RewardData>();

	private List<RewardData> m_randomRewardList = new List<RewardData>();

	private int m_difficulty = 1;

	private int m_dungeonOptionId;

	private int m_productNum = 1;

	private int m_locateItemId;

	private int m_locateItemType;

	private int m_heroId;

	private int m_buildingId;

	private int m_buildingGuid;

	private TDAccessoryProduct m_tdAccessoryProduct;

	private ModuleSelectNum m_moduleSelectNum;

	private int m_productionQueueNum = 4;

	private ulong m_previewPetGuid;

	protected TimerComponent m_timer;

	private Dictionary<int, int> m_materialSelect;

	private int onceCheckTimerId;

	private double lastRefreshTime;

	private static readonly string[] QualityDecoPaths = new string[5] { "UI/Texture/ComQuality/tex_combg_quality_big_gary.png", "UI/Texture/ComQuality/tex_combg_quality_big_green.png", "UI/Texture/ComQuality/tex_combg_quality_big_blue.png", "UI/Texture/ComQuality/tex_combg_quality_big_purple.png", "UI/Texture/ComQuality/tex_combg_quality_big_gold.png" };

	private const string NAV_AREA_REWARD_LIST = "AreaRewardList";

	private const string NAV_AREA_MATERIAL_LIST = "AreaMaterialList";

	private const string NAV_AREA_REWARD_LIST_S = "AreaRewardListS";

	private const string NAV_AREA_MATERIAL_LIST_SYNTHESIS = "AreaMaterialListSynthesis";

	private const string NAV_AREA_MATERIAL_LIST_LOCATE = "AreaMaterialListLocate";

	public override void BindComponent()
	{
		base.BindComponent();
		m_locateQualityStatusCtrl = bind.GetComponent<LStatusCtrl>("locateQualityStatusCtrl");
		m_moduleSelectNumGreyNewTrans = bind.GetComponent<RectTransform>("moduleSelectNumGreyNew_trans");
		m_anim = bind.GetComponent<Animation>("anim");
		m_listDifficulty = new LListBinderModuleWrap<CellProductAccessoryDifficulty>("list_difficulty", bind, this);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_btnGoto = new LButtonBinderWrap<UnityAction>("btn_goto", bind);
		m_txtLockDesc = new LTextMeshProUGUIBinderWrap<string>("txt_lock_desc", bind);
		m_activeUnlock = new GameObjectBinderWrapBool("active_unlock", bind);
		m_imgAccessoryIcon = new LImageBinderWrap<string>("img_accessory_icon", bind);
		m_txtGet = new LTextMeshProUGUIBinderWrap<string>("txt_get", bind);
		m_btnSelect = new LButtonBinderWrap<UnityAction>("btn_select", bind);
		m_txtSelectBtn = new LTextMeshProUGUIBinderWrap<string>("txt_select_btn", bind);
		m_gridRewardAccessory = new LGridViewBinderModuleWrap<CellProductAccessoryItem>("grid_reward_accessory", bind, this);
		m_activeCost = new GameObjectBinderWrapBool("active_cost", bind);
		m_listMaterialCost = new LListBinderModuleWrap<CellProductAccessoryItem>("list_material_cost", bind, this);
		m_listLocateCost = new LListBinderModuleWrap<CellProductAccessoryItem>("list_locate_cost", bind, this);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_btnProduct = new LButtonBinderWrap<UnityAction>("btn_product", bind);
		m_activeBtnSelect = new GameObjectBinderWrapBool("active_btn_select", bind);
		m_goDifficulty = new GameObjectBinderWrapBool("go_Difficulty", bind);
		m_activeUnSel = new GameObjectBinderWrapBool("active_unSel", bind);
		m_activeSel = new GameObjectBinderWrapBool("active_sel", bind);
		m_gridRewardS = new LGridViewBinderModuleWrap<CellProductAccessoryItem>("grid_rewardS", bind, this);
		m_imgLocateItemIcon = new LImageBinderWrap<string>("img_locate_item_icon", bind);
		m_btnSwitch = new LDragButtonBinderWrap<UnityAction>("btn_switch", bind);
		m_imgLocateQualityDeco = new LImageBinderWrap<string>("img_locate_quality_deco", bind);
		m_txtLocateItemName = new LTextMeshProUGUIBinderWrap<string>("txt_locate_item_name", bind);
		m_btnClose = new LDragButtonBinderWrap<UnityAction>("btn_close", bind);
		m_activeMaterialCost = new GameObjectBinderWrapBool("active_material_cost", bind);
		m_listRandomCost = new LListBinderModuleWrap<CellProductAccessoryItem>("list_random_cost", bind, this);
		m_activeMaterialSynthesis = new GameObjectBinderWrapBool("active_material_synthesis", bind);
		m_activeMaterialLocate = new GameObjectBinderWrapBool("active_material_locate", bind);
		m_imgQuality = new LImageBinderWrapColor("img_Quality", bind);
		m_txtPreviewTxt = new LTextMeshProUGUIBinderWrap<string>("txt_previewTxt", bind);
		m_colorPreviewTxt = new LTextMeshProUGUIBinderWrapColor("color_previewTxt", bind);
		m_onClickPrevDifficulty = new LButtonBinderWrap<UnityAction>("onClickPrevDifficulty", bind);
		m_onClickNextDifficulty = new LButtonBinderWrap<UnityAction>("onClickNextDifficulty", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listDifficulty.Dispose();
		m_gridRewardAccessory.Dispose();
		m_listMaterialCost.Dispose();
		m_listLocateCost.Dispose();
		m_gridRewardS.Dispose();
		m_listRandomCost.Dispose();
	}

	public override void Created()
	{
		m_listDifficulty.SetOnAddAction(OnCellTransformAddDifficulty);
		m_listMaterialCost.SetOnAddAction(OnCellTransformAddMaterialCost);
		m_listLocateCost.SetOnAddAction(OnCellTransformAddLocateCost);
		m_listRandomCost.SetOnAddAction(OnCellTransformAddRandomCost);
		m_gridRewardAccessory.SetOnAddAction(OnCellTransformAddRewardAccessory);
		m_gridRewardS.SetOnAddAction(OnCellTransformAddRewardS);
		m_btnProduct.Add = OnClickProductAccessory;
		m_btnGoto.Add = OnClickGotoDungeon;
		m_btnSelect.Add = OnClickSelectLocate;
		m_btnClose.Add = OnClickLocateClose;
		m_btnSwitch.Add = OnClickSelectLocate;
		m_onClickPrevDifficulty.Add = OnClickPrevDifficulty;
		m_onClickNextDifficulty.Add = OnClickNextDifficulty;
		m_moduleSelectNum = AddModule<ModuleSelectNum, GameObject>(this, m_moduleSelectNumGreyNewTrans.gameObject);
		m_timer = AddComponent<TimerComponent>();
		OnAddListener();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer?.ClearTimer();
		OnRemoveListener();
		if (onceCheckTimerId != 0)
		{
			TimerMgr.instance.Stop(onceCheckTimerId);
			onceCheckTimerId = 0;
		}
		lastRefreshTime = 0.0;
	}

	private void OnAddListener()
	{
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeProductAccessoryHero, OnHomeProductAccessoryHero);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeBuildSingleSync, OnHomeBuildSingleSync);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, onEventRefreshBag);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
	}

	private void OnRemoveListener()
	{
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeProductAccessoryHero, OnHomeProductAccessoryHero);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildSingleSync, OnHomeBuildSingleSync);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, onEventRefreshBag);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
	}

	private void OnPlayerAttributesChanged(EPlayerEvent id, VarList args)
	{
		CheckUpdateMaxNum();
		RefreshCost();
	}

	public void onEventRefreshBag(EBagEvent events, VarList varList)
	{
		RefreshCost();
		AddOnceCheckMaxNum();
	}

	public void SetPreviewTxtColor(Color color)
	{
		m_colorPreviewTxt.Value = color;
	}

	private void RefreshCost()
	{
		RefreshMaterialCostList();
		RefreshLocateCostList();
	}

	private void AddOnceCheckMaxNum()
	{
		if (onceCheckTimerId != 0)
		{
			return;
		}
		double curTime = TimeUtility.NowServer;
		double num = curTime - lastRefreshTime;
		num = ((num < 0.0) ? 0.0 : num);
		if (num < 0.5)
		{
			onceCheckTimerId = TimerMgr.instance.Once((float delta) =>
			{
				onceCheckTimerId = 0;
				lastRefreshTime = curTime;
				CheckUpdateMaxNum();
			}, (float)(0.5 - num));
		}
		else
		{
			lastRefreshTime = curTime;
			CheckUpdateMaxNum();
		}
	}

	private void CheckUpdateMaxNum()
	{
		if (m_moduleSelectNum != null)
		{
			int maxNum = GetMaxNum();
			int num = ((m_productNum > maxNum) ? maxNum : m_productNum);
			m_moduleSelectNum?.initModule(OnNumChanged, null, maxNum, 1, num);
			if (num != m_productNum)
			{
				OnNumChanged(num);
			}
		}
	}

	private void OnHomeBuildSingleSync(EHomeStoreEvent eHomeStoreEvent, VarList varList)
	{
		if (varList != null && (int)varList.GetLong(0) == m_buildingGuid)
		{
			CheckUpdateMaxNum();
			RefreshTime();
			RefreshCost();
		}
	}

	private void OnHomeProductAccessoryHero(EHomeStoreEvent eHomeStoreEvent, VarList varList)
	{
		int heroId = varList.GetInt(0);
		m_heroId = heroId;
		RefreshAccessoryItemListRecommend();
	}

	private void InitModuleSelectNum()
	{
		m_productNum = 1;
		m_moduleSelectNum?.initModule(OnNumChanged, null, GetMaxNum());
	}

	private int GetMaxNum()
	{
		if (m_tdAccessoryProduct == null)
		{
			return 1;
		}
		List<RewardData> costList = DataUtil.ParseRewardConfig(m_tdAccessoryProduct.material);
		int num = GetProductNumByCost(costList);
		if (m_materialSelect != null && m_materialSelect.Count > 0)
		{
			foreach (KeyValuePair<int, int> item in m_materialSelect)
			{
				RewardData firstRewardData = RewardUtil.GetFirstRewardData(TDBaseTable<TDProductsMaterialGroupTable, TDProductsMaterialGroup, int>.GetData(item.Value, showErrorTips: false).material);
				num = Mathf.Min(num, GetProductNumByCost(new List<RewardData> { firstRewardData }));
			}
		}
		if (m_locateItemId > 0)
		{
			costList = DataUtil.ParseRewardConfig(m_tdAccessoryProduct.locateCost);
			num = Mathf.Min(num, GetProductNumByCost(costList));
		}
		int remainMaxQueueNum = GetRemainMaxQueueNum();
		return Mathf.Max(1, Mathf.Min(remainMaxQueueNum, num));
	}

	private int GetRemainMaxQueueNum()
	{
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData((uint)m_buildingGuid);
		if (buildData == null)
		{
			return m_productionQueueNum;
		}
		if (buildData.products != null)
		{
			return Mathf.Max(0, m_productionQueueNum - buildData.products.Count);
		}
		return m_productionQueueNum;
	}

	private int GetProductNumByCost(List<RewardData> costList)
	{
		int num = 0;
		if (costList != null && costList.Count > 0)
		{
			int num2 = 0;
			int num3 = 0;
			bool flag = false;
			foreach (RewardData cost in costList)
			{
				num2 = GetCostItemNum(cost);
				if (num2 > 0)
				{
					num3 = AzurWorld.ItemMgr.GetItemNum(cost.itemType, cost.itemId);
					if (!flag)
					{
						num = (int)Mathf.Floor(num3 / num2);
						flag = true;
					}
					else
					{
						num = Mathf.Min(num, (int)Mathf.Floor(num3 / num2));
					}
				}
			}
		}
		return num;
	}

	private void OnNumChanged(int num)
	{
		m_productNum = num;
		RefreshTime();
		RefreshCost();
	}

	private void OnClickProductAccessory()
	{
		TDAccessoryProduct tDAccessoryProduct = TDAccessoryProductTable.GetTDAccessoryProduct(m_dungeonOptionId, m_difficulty);
		if (tDAccessoryProduct == null)
		{
			return;
		}
		uint id = (uint)tDAccessoryProduct.id;
		if (!LuaShitManager.L_ProductManager.DoFunc<uint, bool>("checkProduceQueueAvaliable", (uint)m_buildingGuid))
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("ui_product_lack_produce_queue");
			return;
		}
		bool flag = false;
		List<RewardData> costList = DataUtil.ParseRewardConfig(m_tdAccessoryProduct.material);
		flag = GetProductNumByCost(costList) >= m_productNum;
		if (flag && m_locateItemId > 0)
		{
			costList = DataUtil.ParseRewardConfig(m_tdAccessoryProduct.locateCost);
			flag = GetProductNumByCost(costList) >= m_productNum;
		}
		if (flag && m_materialSelect != null && m_materialSelect.Count > 0)
		{
			foreach (KeyValuePair<int, int> item in m_materialSelect)
			{
				RewardData firstRewardData = RewardUtil.GetFirstRewardData(TDBaseTable<TDProductsMaterialGroupTable, TDProductsMaterialGroup, int>.GetData(item.Value, showErrorTips: false).material);
				flag = GetProductNumByCost(new List<RewardData> { firstRewardData }) >= m_productNum;
			}
		}
		if (!flag)
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("ui_product_lack_material");
			return;
		}
		uint[] selectMaterials = GetSelectMaterials();
		StoreManager.GetStore<HomeStore>().accessoryModule.ReqProductOrnamentStart((uint)m_buildingGuid, id, (uint)m_locateItemId, selectMaterials, (uint)m_productNum);
	}

	private uint[] GetSelectMaterials()
	{
		List<int> materialSelect = m_tdAccessoryProduct.materialSelect;
		if (materialSelect == null || materialSelect.Count == 0)
		{
			return null;
		}
		if (m_materialSelect != null && m_materialSelect.Count > 0)
		{
			uint[] array = new uint[m_materialSelect.Count];
			int num = 0;
			{
				foreach (KeyValuePair<int, int> item in m_materialSelect)
				{
					array[num] = (uint)item.Value;
					num++;
				}
				return array;
			}
		}
		uint[] array2 = new uint[materialSelect.Count];
		for (int i = 0; i < materialSelect.Count; i++)
		{
			List<TDProductsMaterialGroup> materialGroupsByGroupID = TDProductsMaterialGroupTable.GetMaterialGroupsByGroupID(materialSelect.get_Item(i));
			if (materialGroupsByGroupID != null && materialGroupsByGroupID.Count > 0)
			{
				array2[i] = (uint)materialGroupsByGroupID.get_Item(0).id;
			}
		}
		return array2;
	}

	private void OnClickGotoDungeon()
	{
		if (!(m_tdAccessoryProduct == null) && m_tdAccessoryProduct.dungeonId > 0 && AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(1734))
		{
			TDDungeonMaterial data = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(m_tdAccessoryProduct.dungeonId);
			if (!(data == null))
			{
				PageDungeonMaterialParam pageDungeonMaterialParam = ClassManager.Get<PageDungeonMaterialParam>();
				pageDungeonMaterialParam.OnReset();
				pageDungeonMaterialParam.dungeonMaterialTagId = 3;
				pageDungeonMaterialParam.dungeonMaterialTypeId = data.type;
				pageDungeonMaterialParam.dungeonMaterialId = data.id;
				pageDungeonMaterialParam.toMaxUnlockTarget = true;
				PageDungeonEntrustEntranceParam pageDungeonEntrustEntranceParam = ClassManager.Get<PageDungeonEntrustEntranceParam>();
				pageDungeonEntrustEntranceParam.OnReset();
				pageDungeonEntrustEntranceParam.EntrustType = EDungeonEntrustEntranceType.DailyEntrust;
				pageDungeonEntrustEntranceParam.jumpOptions = pageDungeonMaterialParam;
				UIManager.Open<PageDungeonEntrustEntrance>(pageDungeonEntrustEntranceParam);
			}
		}
	}

	private void OnClickSelectLocate()
	{
		ProductAccessorySelectOptions productAccessorySelectOptions = ClassManager.Get<ProductAccessorySelectOptions>();
		productAccessorySelectOptions.dungeonOptionId = m_dungeonOptionId;
		productAccessorySelectOptions.difficulty = m_difficulty;
		productAccessorySelectOptions.productNum = m_productNum;
		productAccessorySelectOptions.lastSelectItemId = m_locateItemId;
		productAccessorySelectOptions.lastSelectItemType = m_locateItemType;
		productAccessorySelectOptions.heroId = m_heroId;
		productAccessorySelectOptions.onSelectedCallback = (int itemId, int itemType) =>
		{
			SetLocateItemId(itemId, itemType);
		};
		UIManager.Open<PageProductAccessorySelect>(productAccessorySelectOptions);
	}

	private void OnClickLocateClose()
	{
		SetLocateItemId(0, 0);
	}

	private void OnCellTransformAddDifficulty(GameObject go, int index, bool isNew, CellProductAccessoryDifficulty cell)
	{
		if (index >= 0 && index < m_difficultyList.Count)
		{
			(int, bool) tuple = m_difficultyList.get_Item(index);
			int item = tuple.Item1;
			bool item2 = tuple.Item2;
			bool isLastIndex = index == m_difficultyList.Count - 1;
			cell.SetCellData(item, item2, item == m_difficulty, isLastIndex);
			cell.OnClickCallback = OnClickSelectDifficuly;
		}
	}

	private void OnCellTransformAddMaterialCost(GameObject go, int index, bool isNew, CellProductAccessoryItem cell)
	{
		_OnAddCellMaterialCost(go, index, isNew, cell);
	}

	private void OnCellTransformAddRandomCost(GameObject go, int index, bool isNew, CellProductAccessoryItem cell)
	{
		_OnAddCellMaterialCost(go, index, isNew, cell);
	}

	private void _OnAddCellMaterialCost(GameObject go, int index, bool isNew, CellProductAccessoryItem cell)
	{
		if (index >= 0 && index < m_materialCostList.Count)
		{
			(RewardData, int) tuple = m_materialCostList.get_Item(index);
			RewardData item = tuple.Item1;
			int groupId = tuple.Item2;
			CellIconCircle.CellIconCircleParams cellIconCircleParams = new CellIconCircle.CellIconCircleParams();
			cellIconCircleParams.itemId = item.itemId;
			cellIconCircleParams.itemType = item.itemType;
			cellIconCircleParams.itemNum = GetProductCostItemNum(item);
			cellIconCircleParams.itemReduceNum = AzurWorld.ItemMgr.GetItemNum(item.itemType, item.itemId);
			cell.SetGeneralContent(cellIconCircleParams);
			cell.SetClickCallback((int itemId, int itemType) =>
			{
				OnClickCostMatetial(itemId, itemType, groupId);
			});
			cell.SetBtnTransActive(groupId > 0);
		}
	}

	private void OnCellTransformAddLocateCost(GameObject go, int index, bool isNew, CellProductAccessoryItem cell)
	{
		if (index >= 0 && index < m_locateCostList.Count)
		{
			RewardData data = m_locateCostList.get_Item(index);
			CellIconCircle.CellIconCircleParams cellIconCircleParams = new CellIconCircle.CellIconCircleParams();
			cellIconCircleParams.itemId = data.itemId;
			cellIconCircleParams.itemType = data.itemType;
			cellIconCircleParams.itemNum = GetProductCostItemNum(data);
			cellIconCircleParams.itemReduceNum = AzurWorld.ItemMgr.GetItemNum(data.itemType, data.itemId);
			cell.SetGeneralContent(cellIconCircleParams);
			cell.SetClickCallback((int itemId, int itemType) =>
			{
				OnClickCostMatetial(itemId, itemType);
			});
			cell.SetBtnTransActive(isBtnTransActive: false);
		}
	}

	private void OnClickCostMatetial(int itemId, int itemType, int groupId = 0)
	{
		if (groupId > 0)
		{
			OpenSelectMaterial(itemId, itemType, groupId);
		}
		else
		{
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", itemType, itemId);
		}
	}

	private void OpenSelectMaterial(int itemId, int itemType, int groupId)
	{
		if (groupId <= 0)
		{
			return;
		}
		List<TDProductsMaterialGroup> materialGroupsByGroupID = TDProductsMaterialGroupTable.GetMaterialGroupsByGroupID(groupId);
		List<MaterialGroupItem> list = new List<MaterialGroupItem>();
		int val = 0;
		for (int i = 0; i < materialGroupsByGroupID.Count; i++)
		{
			RewardData firstRewardData = RewardUtil.GetFirstRewardData(materialGroupsByGroupID.get_Item(i).material);
			list.Add(new MaterialGroupItem
			{
				itemType = firstRewardData.itemType,
				itemId = firstRewardData.itemId,
				itemNum = GetCostItemNum(firstRewardData)
			});
			if (firstRewardData.itemId == itemId)
			{
				val = i + 1;
			}
		}
		val = Math.Max(1, val);
		PageCookSelectMaterialOptions pageCookSelectMaterialOptions = ClassManager.Get<PageCookSelectMaterialOptions>();
		pageCookSelectMaterialOptions.groupData = list;
		pageCookSelectMaterialOptions.selectNum = m_productNum;
		pageCookSelectMaterialOptions.select = val;
		pageCookSelectMaterialOptions.callback = (int selectIndex) =>
		{
			int num = Math.Max(0, selectIndex - 1);
			List<TDProductsMaterialGroup> materialGroupsByGroupID2 = TDProductsMaterialGroupTable.GetMaterialGroupsByGroupID(groupId);
			if (materialGroupsByGroupID2 != null && num < materialGroupsByGroupID2.Count)
			{
				int id = materialGroupsByGroupID2.get_Item(num).id;
				if (m_materialSelect.ContainsKey(groupId))
				{
					m_materialSelect.set_Item(groupId, id);
				}
				else
				{
					m_materialSelect.Add(groupId, id);
				}
				InitModuleSelectNum();
				RefreshCost();
			}
		};
		UIManager.Open("pageCookSelectMaterial", pageCookSelectMaterialOptions);
	}

	private int GetProductCostItemNum(RewardData data)
	{
		return m_productNum * GetCostItemNum(data);
	}

	private int GetCostItemNum(RewardData data)
	{
		int technologyBuffValuedOfItemId = StoreManager.GetStore<HomeStore>().accessoryModule.GetTechnologyBuffValuedOfItemId(data.itemId);
		float num = (float)(data.itemNum * technologyBuffValuedOfItemId) / 10000f;
		int num2 = ((num > 1f) ? Mathf.FloorToInt(num) : Mathf.CeilToInt(num));
		return Mathf.Max(0, data.itemNum - num2);
	}

	private void OnCellTransformAddRewardAccessory(GameObject go, int index, bool isNew, CellProductAccessoryItem cell)
	{
		if (index >= 0 && index < m_randomRewardList.Count)
		{
			RewardData data = m_randomRewardList.get_Item(index);
			cell.SetCellData(data, m_locateItemId, CheckRecommend(data.itemId, data.itemType), OnClickItemSelected);
		}
	}

	private void OnCellTransformAddRewardS(GameObject go, int index, bool isNew, CellProductAccessoryItem cell)
	{
		if (index >= 0 && index < m_randomRewardList.Count)
		{
			RewardData data = m_randomRewardList.get_Item(index);
			cell.SetCellData(data, m_locateItemId, CheckRecommend(data.itemId, data.itemType), OnClickItemSelected);
		}
	}

	private void OnClickItemSelected(int itemId, int itemType)
	{
		if (itemId <= 0)
		{
			return;
		}
		switch (itemType)
		{
		case 15:
			ShowAccessoryInfoTip(itemId);
			break;
		case 33:
		{
			TDAccessoryCustomed data = TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetData(itemId);
			if (data != null)
			{
				ShowAccessoryInfoTip(data.accessoryId);
			}
			break;
		}
		}
	}

	private void ShowAccessoryInfoTip(int itemId)
	{
		UIManager.Open("pageAccessoryInfoTipLarge", new PageAccessoryInfoTipLargeParams
		{
			itemId = itemId,
			scrollToAccess = false
		});
	}

	private bool CheckRecommend(int itemId, int itemType)
	{
		switch (itemType)
		{
		case 15:
			return TDAccessoryProductTable.CheckHeroAccessoryRecommend(m_heroId, itemId);
		case 33:
		{
			TDAccessoryCustomed data = TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetData(itemId);
			return TDAccessoryProductTable.CheckHeroAccessoryRecommend(m_heroId, data.accessoryId);
		}
		default:
			return false;
		}
	}

	private void RefreshDifficultyList()
	{
		m_difficultyList.Clear();
		Dictionary<int, TDAccessoryProduct> dungeonDifficultyDict = TDAccessoryProductTable.GetDungeonDifficultyDict(m_dungeonOptionId);
		if (dungeonDifficultyDict != null)
		{
			foreach (KeyValuePair<int, TDAccessoryProduct> item in dungeonDifficultyDict)
			{
				m_difficultyList.Add((item.Key, TDAccessoryProductTable.CheckUnlockDungeonDifficulty(m_dungeonOptionId, item.Key)));
			}
		}
		m_listDifficulty.Count = m_difficultyList.Count;
	}

	private void RefreshMaterialCostList()
	{
		m_listRandomCost.Count = 0;
		m_listMaterialCost.Count = 0;
		m_materialCostList.Clear();
		if (m_tdAccessoryProduct != null)
		{
			if (m_materialSelect != null && m_materialSelect.Count > 0)
			{
				foreach (KeyValuePair<int, int> item in m_materialSelect)
				{
					RewardData firstRewardData = RewardUtil.GetFirstRewardData(TDBaseTable<TDProductsMaterialGroupTable, TDProductsMaterialGroup, int>.GetData(item.Value, showErrorTips: false).material);
					m_materialCostList.Add((firstRewardData, item.Key));
				}
			}
			List<RewardData> list = DataUtil.ParseRewardConfig(m_tdAccessoryProduct.material);
			if (list != null && list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					m_materialCostList.Add((list.get_Item(i), 0));
				}
			}
		}
		int count = m_materialCostList.Count;
		m_listRandomCost.Count = count;
		m_listMaterialCost.Count = count;
	}

	private void RefreshLocateCostList()
	{
		m_locateCostList.Clear();
		if (m_tdAccessoryProduct != null)
		{
			List<RewardData> list = DataUtil.ParseRewardConfig(m_tdAccessoryProduct.locateCost);
			if (list != null && list.Count > 0)
			{
				m_locateCostList = list;
			}
		}
		m_listLocateCost.Count = m_locateCostList.Count;
	}

	private void OnClickSelectDifficuly(int difficulty)
	{
		if (difficulty != m_difficulty)
		{
			m_locateItemId = 0;
			m_locateItemType = 0;
			m_productNum = 1;
			SetSelectDifficulty(difficulty);
			RefreshDifficultyListSelectState();
		}
	}

	private void RefreshDifficultyListSelectState()
	{
		foreach (CellProductAccessoryDifficulty item in m_listDifficulty.ModuleTable)
		{
			item.SetSelected(m_difficulty == item.GetDifficulty());
		}
	}

	private void RefreshModule(bool isDungeonOption = false)
	{
		if (bind != null)
		{
			RefreshBaseInfo(isDungeonOption);
			RefreshDifficultyList();
			RefreshMaterialCostList();
			RefreshLocateCostList();
			RefreshGetAccessoryItemList();
		}
	}

	private void RefreshBaseInfo(bool isDungeonOption = false)
	{
		string value = string.Empty;
		string[] pic = m_tdAccessoryProduct.pic;
		if (pic != null && pic.Length > 1 && !string.IsNullOrEmpty(m_tdAccessoryProduct.pic[1]))
		{
			value = m_tdAccessoryProduct.pic[1];
		}
		m_imgAccessoryIcon.Value = value;
		m_txtName.Value = m_tdAccessoryProduct.name.ToString();
		InitModuleSelectNum();
		if (TDAccessoryProductTable.CheckUnlockDungeonDifficulty(m_dungeonOptionId, m_difficulty))
		{
			RefreshUnLockState();
			RefreshTime();
		}
		else
		{
			RefreshLockState();
		}
		RefreshLocateItemState(isDungeonOption);
	}

	private void RefreshGetAccessoryItemList()
	{
		m_randomRewardList.Clear();
		if (m_tdAccessoryProduct != null)
		{
			List<RewardData> dropRewardList = m_tdAccessoryProduct.DropRewardList;
			if (dropRewardList != null && dropRewardList.Count > 0)
			{
				foreach (RewardData item in dropRewardList)
				{
					if (item.itemType == 15 || item.itemType == 33)
					{
						m_randomRewardList.Add(item);
					}
				}
			}
		}
		m_randomRewardList.Sort((RewardData a, RewardData b) =>
		{
			TDAccessory tDAccessory = TDAccessoryProduct.GetTDAccessory(a);
			TDAccessory tDAccessory2 = TDAccessoryProduct.GetTDAccessory(b);
			if (tDAccessory.rarity != tDAccessory2.rarity)
			{
				return tDAccessory2.rarity.CompareTo(tDAccessory.rarity);
			}
			return (tDAccessory.setId != tDAccessory2.setId) ? tDAccessory2.setId.CompareTo(tDAccessory.setId) : b.itemId.CompareTo(a.itemId);
		});
		RefreshAccessoryGrid();
	}

	private void RefreshAccessoryGrid()
	{
		if (bind != null)
		{
			int count = m_randomRewardList.Count;
			m_gridRewardAccessory.Count = count;
			m_gridRewardS.Count = count;
		}
	}

	private void SetSelectDifficulty(int difficulty)
	{
		m_difficulty = difficulty;
		UpdateTDAccessoryProduct();
		RefreshBaseInfo();
		RefreshMaterialCostList();
		RefreshLocateCostList();
		RefreshGetAccessoryItemList();
	}

	private void SetLocateItemId(int itemId, int itemType)
	{
		m_locateItemId = itemId;
		m_locateItemType = itemType;
		RefreshLocateItemState();
		RefreshAccessoryGrid();
		CheckUpdateMaxNum();
	}

	private void RefreshLocateItemState(bool isDungeonOption = false)
	{
		if (bind == null)
		{
			return;
		}
		bool flag = false;
		if (m_locateItemId > 0)
		{
			m_activeSel.Value = true;
			m_activeMaterialCost.Value = false;
			m_activeMaterialSynthesis.Value = true;
			m_activeMaterialLocate.Value = true;
			if (!isDungeonOption)
			{
				flag = true;
				SwitchToSelAnim();
			}
			else
			{
				m_activeUnSel.Value = false;
				RefreshGamepadNavigationOnLocateItemStateChange();
			}
			RefreshLocateItemUI();
		}
		else
		{
			m_activeUnSel.Value = true;
			m_activeMaterialCost.Value = true;
			m_activeMaterialSynthesis.Value = false;
			m_activeMaterialLocate.Value = false;
			flag = m_activeSel.Value;
			if (flag && !isDungeonOption)
			{
				SwitchToUnSelAnim();
			}
			else
			{
				SwitchToUnSelAnimComplete();
				m_activeSel.Value = false;
				RefreshGamepadNavigationOnLocateItemStateChange();
			}
		}
		if (!flag && !isDungeonOption)
		{
			m_anim.Stop();
			m_anim.Play("anim_go_ProductAccessoryDetail_invariant");
		}
	}

	private void SwitchToSelAnim()
	{
		m_anim.Stop();
		m_anim.Play("anim_ProductAccessoryDetail_Sel");
		m_timer.RemoveTimer("Timer_ProductAccessoryDetail_Sel");
		m_timer.AddTimerOnce("Timer_ProductAccessoryDetail_Sel", (float delta) =>
		{
			if (bind != null)
			{
				m_activeUnSel.Value = false;
				RefreshGamepadNavigationOnLocateItemStateChange();
			}
		}, 0.3f);
	}

	private void SwitchToUnSelAnim()
	{
		m_anim.Stop();
		m_anim.Play("anim_go_ProductAccessoryDetail_UnSel");
		m_timer.RemoveTimer("Timer_ProductAccessoryDetail_UnSel");
		m_timer.AddTimerOnce("Timer_ProductAccessoryDetail_UnSel", (float data) =>
		{
			if (bind != null)
			{
				m_activeSel.Value = false;
				RefreshGamepadNavigationOnLocateItemStateChange();
			}
		}, 0.3f);
	}

	private void SwitchToUnSelAnimComplete()
	{
		AnimationState animationState = m_anim.get_Item("anim_go_ProductAccessoryDetail_UnSel");
		if (!(animationState == null))
		{
			m_anim.Play("anim_go_ProductAccessoryDetail_UnSel");
			animationState.time = animationState.length;
			m_anim.Sample();
		}
	}

	private void RefreshLocateItemUI()
	{
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(m_locateItemType, m_locateItemId);
		int quality = itemConfig.quality;
		m_imgLocateItemIcon.Value = itemConfig.icon;
		int index = Math.Max(0, 4 - quality);
		m_locateQualityStatusCtrl.ChangeStatus(index);
		string value = string.Empty;
		if (quality >= 0 && quality < QualityDecoPaths.Length)
		{
			value = QualityDecoPaths[quality];
		}
		m_imgLocateQualityDeco.Value = value;
		m_txtLocateItemName.Value = itemConfig.name;
	}

	private void RefreshAccessoryItemListLocate()
	{
		foreach (CellProductAccessoryItem item in m_gridRewardAccessory.ModuleTable)
		{
			item.SetLocateState(m_locateItemId);
		}
		foreach (CellProductAccessoryItem item2 in m_gridRewardS.ModuleTable)
		{
			item2.SetLocateState(m_locateItemId);
		}
	}

	private void RefreshAccessoryItemListRecommend()
	{
		if (bind == null)
		{
			return;
		}
		foreach (CellProductAccessoryItem item in m_gridRewardAccessory.ModuleTable)
		{
			bool recommend = CheckRecommend(item.GetItemId(), item.GetItemType());
			item.SetRecommend(recommend);
		}
		foreach (CellProductAccessoryItem item2 in m_gridRewardS.ModuleTable)
		{
			bool recommend2 = CheckRecommend(item2.GetItemId(), item2.GetItemType());
			item2.SetRecommend(recommend2);
		}
	}

	private void RefreshLockState()
	{
		if (bind != null)
		{
			_ = m_tdAccessoryProduct.dungeonId;
			string value = m_tdAccessoryProduct.name.value;
			string arg = DataConst.Number2Roma.get_Item(m_tdAccessoryProduct.difficulty);
			m_activeLock.Value = true;
			m_activeUnlock.Value = false;
			m_txtLockDesc.Value = string.Format(TDWordsTable.GetValue("ui_notice_accessory_product_dungeon_condition"), value, arg);
			m_activeBtnSelect.Value = false;
		}
	}

	private void RefreshUnLockState()
	{
		if (bind != null)
		{
			m_activeLock.Value = false;
			m_activeUnlock.Value = true;
			m_activeBtnSelect.Value = true;
		}
	}

	public void RefreshPreviewPetGuid(int buildGuid, ulong previewPetGuid)
	{
		m_buildingGuid = buildGuid;
		m_previewPetGuid = previewPetGuid;
		RefreshTime();
	}

	public void SetModuleData(int buildingGuid, int buildingId)
	{
		m_buildingGuid = buildingGuid;
		m_buildingId = buildingId;
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData((uint)buildingGuid);
		if (buildData != null)
		{
			m_productionQueueNum = HomeUtil.GetMaxproduceQueueNum((int)buildData.buildId);
		}
		else if (m_buildingId > 0)
		{
			m_productionQueueNum = HomeUtil.GetMaxproduceQueueNum(m_buildingId);
		}
	}

	public void SetDungeonOption(int dungeonOptionId, int difficulty = 1)
	{
		m_dungeonOptionId = dungeonOptionId;
		m_difficulty = difficulty;
		m_locateItemId = 0;
		m_productNum = 1;
		UpdateTDAccessoryProduct();
		RefreshModule(isDungeonOption: true);
	}

	private void UpdateTDAccessoryProduct()
	{
		m_tdAccessoryProduct = TDAccessoryProductTable.GetTDAccessoryProduct(m_dungeonOptionId, m_difficulty);
		InitDefaultMaterialSelect();
	}

	private void InitDefaultMaterialSelect()
	{
		m_materialSelect = new Dictionary<int, int>();
		List<int> materialSelect = m_tdAccessoryProduct.materialSelect;
		if (materialSelect == null || materialSelect.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < materialSelect.Count; i++)
		{
			List<TDProductsMaterialGroup> materialGroupsByGroupID = TDProductsMaterialGroupTable.GetMaterialGroupsByGroupID(materialSelect.get_Item(i));
			if (materialGroupsByGroupID == null || materialGroupsByGroupID.Count <= 0 || m_materialSelect.ContainsKey(materialSelect.get_Item(i)))
			{
				continue;
			}
			int id = materialGroupsByGroupID.get_Item(0).id;
			for (int j = 0; j < materialGroupsByGroupID.Count; j++)
			{
				RewardData firstRewardData = RewardUtil.GetFirstRewardData(materialGroupsByGroupID.get_Item(j).material);
				if (GetProductNumByCost(new List<RewardData> { firstRewardData }) > 0)
				{
					id = materialGroupsByGroupID.get_Item(j).id;
					break;
				}
			}
			m_materialSelect.Add(materialSelect.get_Item(i), id);
		}
	}

	private void RefreshTime()
	{
		int num = m_tdAccessoryProduct.time * 60;
		int num2 = ((m_previewPetGuid == 0) ? StoreManager.GetStore<HomeStore>().ProductModule.GetProduceOnceTime((uint)m_buildingGuid, m_tdAccessoryProduct.id, isProduct: true) : StoreManager.GetStore<HomeStore>().ProductModule.GetProduceOnceTimeWithPetGuid((uint)m_buildingGuid, m_tdAccessoryProduct.id, isProduct: true, m_previewPetGuid));
		m_txtTime.Value = TimeUtility.SecondToString(num2 * m_productNum, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData((uint)m_buildingGuid);
		if (m_previewPetGuid != 0 || (buildData != null && buildData.petGuid != 0))
		{
			string text = TimeUtility.SecondToString(num * m_productNum, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
			m_txtPreviewTxt.Value = "<#afafaf><s><size=14>" + text + "</size></s></color>";
		}
		else
		{
			m_txtPreviewTxt.Value = "";
		}
	}

	private int GetCurrentDifficultyIndex()
	{
		for (int i = 0; i < m_difficultyList.Count; i++)
		{
			if (m_difficulty == m_difficultyList.get_Item(i).Item1)
			{
				return i;
			}
		}
		return -1;
	}

	private void OnClickPrevDifficulty()
	{
		if (m_difficultyList.Count > 1)
		{
			int currentDifficultyIndex = GetCurrentDifficultyIndex();
			if (currentDifficultyIndex >= 0)
			{
				int index = (currentDifficultyIndex + m_difficultyList.Count - 1) % m_difficultyList.Count;
				OnClickSelectDifficuly(m_difficultyList.get_Item(index).Item1);
			}
		}
	}

	private void OnClickNextDifficulty()
	{
		if (m_difficultyList.Count > 1)
		{
			int currentDifficultyIndex = GetCurrentDifficultyIndex();
			if (currentDifficultyIndex >= 0)
			{
				int index = (currentDifficultyIndex + 1) % m_difficultyList.Count;
				OnClickSelectDifficuly(m_difficultyList.get_Item(index).Item1);
			}
		}
	}

	private void RefreshGamepadNavigationOnLocateItemStateChange()
	{
		if (inputActionBinding == null || navigationBinding == null)
		{
			return;
		}
		string moduleName = inputActionBinding.m_ModuleName;
		if (m_activeSel.Value && !m_activeUnSel.Value)
		{
			if (UIPageAreaStateMachine.instance.IsCurrentAreaByModule(moduleName, "AreaRewardList"))
			{
				UIPageAreaStateMachine.instance.RequireSwitchAreaByModule(moduleName, "AreaRewardListS", isReplace: true, 1);
			}
			else if (UIPageAreaStateMachine.instance.IsCurrentAreaByModule(moduleName, "AreaMaterialList"))
			{
				UIPageAreaStateMachine.instance.RequireSwitchAreaByModule(moduleName, "AreaMaterialListSynthesis", isReplace: true);
			}
		}
		else if (m_activeUnSel.Value && !m_activeSel.Value)
		{
			if (UIPageAreaStateMachine.instance.IsCurrentAreaByModule(moduleName, "AreaRewardListS"))
			{
				UIPageAreaStateMachine.instance.RequireSwitchAreaByModule(moduleName, "AreaRewardList", isReplace: true);
			}
			else if (UIPageAreaStateMachine.instance.IsCurrentAreaByModule(moduleName, "AreaMaterialListSynthesis") || UIPageAreaStateMachine.instance.IsCurrentAreaByModule(moduleName, "AreaMaterialListLocate"))
			{
				UIPageAreaStateMachine.instance.RequireSwitchAreaByModule(moduleName, "AreaMaterialList", isReplace: true);
			}
		}
	}
}
