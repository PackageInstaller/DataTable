using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleProductInfoDescNormal : UIModule
{
	protected const string TXT_ITEM_DESC = "txt_itemDesc";

	protected const string ACTIVE_ITEM_DESC = "active_itemDesc";

	protected const string ACTIVE_TOP_ITEM_DESC = "active_topItemDesc";

	protected const string TXT_TOP_ITEM_DESC = "txt_topItemDesc";

	protected const string ACTIVE_TOP_ITEM_DESC_HERO = "active_topItemDescHero";

	protected const string TXT_TOP_ITEM_DESC_HERO = "txt_topItemDescHero";

	protected const string ACTIVE_BOTTOM_ITEM_DESC = "active_bottomItemDesc";

	protected const string TXT_BOTTOM_ITEM_DESC = "txt_bottomItemDesc";

	protected const string TXT_LONG_DESC = "txt_longDesc";

	protected const string TXT_LONG_NUM = "txt_longNum";

	protected const string ACTIVE_LONG_NUM = "active_longNum";

	protected const string RECT_LONG_DESC = "rect_longDesc";

	protected const string TXT_LIMIT_DESC = "txt_limitDesc";

	protected const string ACTIVE_DESC_LAYOUT = "active_descLayout";

	protected const string ACTIVE_MODULE_NUM = "active_moduleNum";

	protected const string ACTIVE_MODULE_SELECT_NUM = "active_moduleSelectNum";

	protected const string ACTIVE_MODULE_SELECT_NUM_MOBILE = "active_moduleSelectNumMobile";

	protected LTextMeshProUGUIBinderWrap<string> m_txtItemDesc;

	protected GameObjectBinderWrapBool m_activeItemDesc;

	protected GameObjectBinderWrapBool m_activeTopItemDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTopItemDesc;

	protected GameObjectBinderWrapBool m_activeTopItemDescHero;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTopItemDescHero;

	protected GameObjectBinderWrapBool m_activeBottomItemDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBottomItemDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLongDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLongNum;

	protected GameObjectBinderWrapBool m_activeLongNum;

	protected RectTransformBinderWrapVector2 m_rectLongDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLimitDesc;

	protected GameObjectBinderWrapBool m_activeDescLayout;

	protected GameObjectBinderWrapBool m_activeModuleNum;

	protected GameObjectBinderWrapBool m_activeModuleSelectNum;

	protected GameObjectBinderWrapBool m_activeModuleSelectNumMobile;

	protected const string TEXT_SHORT_DES_BUTTOM = "text_shortDes_buttom";

	protected const string RECT_MODULE_SELECT_NUM_MOBILE = "rect_moduleSelectNumMobile";

	protected const string RECT_MODULE_SELECT_NUM = "rect_moduleSelectNum";

	protected const string RECT_ITEM_DES_PART = "rect_itemDesPart";

	protected LTextMeshProUGUI m_textShortDesButtom;

	protected RectTransform m_rectModuleSelectNumMobile;

	protected RectTransform m_rectModuleSelectNum;

	protected RectTransform m_rectItemDesPart;

	private int m_productId;

	private int m_selectNum = 1;

	private bool m_needInitSelectNum = true;

	private int m_lastProductId;

	private int m_buildingGuid;

	private ulong m_previewPetGuid;

	private bool m_isProduct;

	private int? m_parentId;

	private int? m_jumpId;

	private int? m_needNum;

	private bool m_isMobile;

	private int m_refreshTimerId;

	public Func<int> GetMaxCanDoFunc;

	public Action<int> SetSelectNumAction;

	public Action<bool> OnShowFoodItemDesc;

	public Func<bool> IsNormalDescTypeFunc;

	private ModuleSelectNum m_moduleNum;

	private ModuleSelectNum m_moduleNumMobile;

	public Action<int> OnRefreshCostInfoForFastProduct;

	public Action<int, int, bool> OnRefreshCostInfoForBuildingProduct;

	public Action<bool, bool> OnRefreshMountSaddleBtnState;

	private HomeStore store => StoreManager.GetStore<HomeStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_textShortDesButtom = bind.GetComponent<LTextMeshProUGUI>("text_shortDes_buttom");
		m_rectModuleSelectNumMobile = bind.GetComponent<RectTransform>("rect_moduleSelectNumMobile");
		m_rectModuleSelectNum = bind.GetComponent<RectTransform>("rect_moduleSelectNum");
		m_rectItemDesPart = bind.GetComponent<RectTransform>("rect_itemDesPart");
		m_txtItemDesc = new LTextMeshProUGUIBinderWrap<string>("txt_itemDesc", bind);
		m_activeItemDesc = new GameObjectBinderWrapBool("active_itemDesc", bind);
		m_activeTopItemDesc = new GameObjectBinderWrapBool("active_topItemDesc", bind);
		m_txtTopItemDesc = new LTextMeshProUGUIBinderWrap<string>("txt_topItemDesc", bind);
		m_activeTopItemDescHero = new GameObjectBinderWrapBool("active_topItemDescHero", bind);
		m_txtTopItemDescHero = new LTextMeshProUGUIBinderWrap<string>("txt_topItemDescHero", bind);
		m_activeBottomItemDesc = new GameObjectBinderWrapBool("active_bottomItemDesc", bind);
		m_txtBottomItemDesc = new LTextMeshProUGUIBinderWrap<string>("txt_bottomItemDesc", bind);
		m_txtLongDesc = new LTextMeshProUGUIBinderWrap<string>("txt_longDesc", bind);
		m_txtLongNum = new LTextMeshProUGUIBinderWrap<string>("txt_longNum", bind);
		m_activeLongNum = new GameObjectBinderWrapBool("active_longNum", bind);
		m_rectLongDesc = new RectTransformBinderWrapVector2("rect_longDesc", bind);
		m_txtLimitDesc = new LTextMeshProUGUIBinderWrap<string>("txt_limitDesc", bind);
		m_activeDescLayout = new GameObjectBinderWrapBool("active_descLayout", bind);
		m_activeModuleNum = new GameObjectBinderWrapBool("active_moduleNum", bind);
		m_activeModuleSelectNum = new GameObjectBinderWrapBool("active_moduleSelectNum", bind);
		m_activeModuleSelectNumMobile = new GameObjectBinderWrapBool("active_moduleSelectNumMobile", bind);
	}

	public override void Created()
	{
		m_moduleNum = AddModuleMulti<ModuleSelectNum, GameObject>(this, m_rectModuleSelectNum.gameObject);
		m_moduleNumMobile = AddModuleMulti<ModuleSelectNum, GameObject>(this, m_rectModuleSelectNumMobile.gameObject);
	}

	public override void OnOpen()
	{
		m_needInitSelectNum = true;
		m_isMobile = AppConfigManager.IsMobilePlatformForUI;
		m_activeModuleSelectNum.Value = !m_isMobile;
		m_activeModuleSelectNumMobile.Value = m_isMobile;
		LuaShitManager.L_ProductStore.DoStoreListenCallFunc("productStore_refreshHomeProduct", OnRefreshSelectNum);
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshPet, OnRefreshPet);
	}

	public override void OnClose()
	{
		if (m_refreshTimerId != 0)
		{
			TimerMgr.instance.Stop(m_refreshTimerId);
		}
		m_refreshTimerId = 0;
		LuaShitManager.L_ProductStore.DoStoreUnListenCallFunc("productStore_refreshHomeProduct", OnRefreshSelectNum);
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshPet, OnRefreshPet);
	}

	public void SetData(int productId, int buildingGuid, bool isProduct, ulong previewPetGuid, int? parentId = null, int? jumpId = null)
	{
		if (productId != m_productId)
		{
			m_selectNum = 1;
			m_needInitSelectNum = true;
		}
		m_lastProductId = m_productId;
		m_productId = productId;
		m_buildingGuid = buildingGuid;
		m_isProduct = isProduct;
		m_previewPetGuid = previewPetGuid;
		m_parentId = parentId;
		m_jumpId = jumpId;
		RefreshUI();
	}

	public void RefreshUI()
	{
		if (m_productId <= 0)
		{
			return;
		}
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(m_productId);
		if (data.id <= 0)
		{
			return;
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(data.rewardId);
		if (list == null || list.Count == 0)
		{
			return;
		}
		int itemType = list.get_Item(0).itemType;
		int itemId = list.get_Item(0).itemId;
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(itemType, itemId);
		TDCommonItem commonItemTpl = default;
		if (itemType == 3)
		{
			commonItemTpl = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
		}
		m_activeItemDesc.Value = false;
		m_activeTopItemDesc.Value = false;
		m_activeTopItemDescHero.Value = false;
		m_activeBottomItemDesc.Value = false;
		m_activeLongNum.Value = false;
		if (commonItemTpl.id != 0 && !string.IsNullOrEmpty(commonItemTpl.desc.value))
		{
			m_txtItemDesc.Value = commonItemTpl.desc.value;
			m_activeItemDesc.Value = true;
		}
		OnShowFoodItemDesc?.Invoke(obj: false);
		m_rectItemDesPart.sizeDelta = new Vector2(m_rectItemDesPart.sizeDelta.x, 384f);
		switch ((DataConst.ResType)itemType)
		{
		case DataConst.ResType.homeBuilding:
			m_txtLongDesc.Value = itemConfig.desc;
			break;
		case DataConst.ResType.collectionTool:
		{
			TDCollectionTool data3 = TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetData(itemId);
			m_txtLongDesc.Value = data3.specialDesc.value;
			break;
		}
		case DataConst.ResType.mountSaddle:
			RefreshMountSaddleBranch(itemId, itemConfig);
			break;
		case DataConst.ResType.accessory:
		case DataConst.ResType.customAccessory:
			m_txtLongDesc.Value = itemConfig.desc;
			break;
		case DataConst.ResType.currency:
		{
			TDCurrency data2 = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(itemId);
			if (data2.id != 0)
			{
				m_txtItemDesc.Value = data2.desc.value;
				m_activeItemDesc.Value = true;
				m_txtLongDesc.Value = data2.specialDesc.value;
			}
			break;
		}
		case DataConst.ResType.commonItem:
			RefreshCommonItemBranch(itemId, itemConfig, commonItemTpl);
			break;
		default:
			MJLog.LogError("moduleProductInfoDesc: 未支持处理的类型{0} id:{1}", itemType, itemId, ELogModule.Home);
			m_txtLongDesc.Value = itemConfig.desc;
			break;
		}
		m_rectLongDesc.Value = Vector2.zero;
		InitSelectNum();
	}

	public void InitSelectNum()
	{
		if (m_productId <= 0)
		{
			return;
		}
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(m_productId);
		if (data.id <= 0)
		{
			return;
		}
		int numberLimit = data.numberLimit;
		bool flag = true;
		string unlockCondition = TDProductsTable.GetUnlockCondition(data);
		if (!string.IsNullOrEmpty(unlockCondition))
		{
			flag = LuaShitManager.ConditionManager.DoFunc<string, bool>("singleIsComplete", unlockCondition);
		}
		m_activeModuleNum.Value = (numberLimit > 1) & flag;
		if (m_selectNum > numberLimit)
		{
			m_selectNum = numberLimit;
		}
		int? jumpId = m_jumpId;
		if (jumpId.HasValue && jumpId.GetValueOrDefault() > 0)
		{
			jumpId = m_parentId;
			if (jumpId.HasValue && jumpId.GetValueOrDefault() == 0)
			{
				m_needInitSelectNum = true;
				List<RewardData> list = DataUtil.ParseRewardConfig(data.rewardId);
				if (list != null && list.Count > 0)
				{
					bool flag2 = m_jumpId.HasValue && list.get_Item(0).itemId == m_jumpId.Value;
					m_activeLongNum.Value = flag2;
					if (flag2)
					{
						List<RewardData> list2 = DataUtil.ParseRewardConfig(TDBaseTable<TDProductsTable, TDProducts, int>.GetData(m_parentId.Value).material);
						int num = 0;
						int num2 = 0;
						bool flag3 = false;
						if (list2 != null)
						{
							foreach (RewardData item in list2)
							{
								if (item.itemId == list.get_Item(0).itemId)
								{
									num = AzurWorld.ItemMgr.GetItemNum(list.get_Item(0).itemType, list.get_Item(0).itemId);
									num2 = item.itemNum;
									flag3 = true;
									break;
								}
							}
						}
						if (flag3)
						{
							m_needNum = num2;
							m_selectNum = ((num >= num2) ? 1 : (num2 - num));
						}
						else
						{
							m_selectNum = 1;
						}
					}
				}
				m_jumpId = 0;
				m_parentId = 0;
			}
		}
		RefreshCostInfo();
		if (m_activeModuleNum.Value)
		{
			int num3 = Math.Min((GetMaxCanDoFunc == null) ? 1 : GetMaxCanDoFunc(), numberLimit);
			bool isHadMax = false;
			int canProductMaxNum = 0;
			StoreManager.GetStore<HomeStore>().ProductModule?.GetIsExistMaxProductLimitById(m_productId, excludeQueue: true, out isHadMax, out canProductMaxNum);
			if (isHadMax)
			{
				num3 = ((canProductMaxNum > num3) ? num3 : ((canProductMaxNum <= 0) ? 1 : canProductMaxNum));
			}
			ModuleSelectNum moduleSelectNum = (m_isMobile ? m_moduleNumMobile : m_moduleNum);
			if (moduleSelectNum != null)
			{
				if (m_needInitSelectNum)
				{
					moduleSelectNum.initModule(OnNumChangeCallback, null, Math.Max(1, num3), 1, m_selectNum);
					m_needInitSelectNum = false;
				}
				else
				{
					moduleSelectNum.RefreshRange(Math.Max(1, num3));
				}
			}
			List<UIInputActionBinding.BindAreaConfig> list3 = moduleSelectNum?.inputActionBinding?.m_BindingAreaConfigs;
			if (list3 != null)
			{
				for (int i = 0; i < list3.Count; i++)
				{
					list3.get_Item(i)?.Init();
				}
			}
		}
		SetNeedNumBySelect();
	}

	private void OnNumChangeCallback(int num)
	{
		m_selectNum = num;
		RefreshCostInfo();
	}

	public void RefreshCostInfo()
	{
		if (m_productId > 0)
		{
			int intVal = TDGameTable.GetData("HOME_PROCESS_PRODUCT_TIME").intVal;
			float val = store.ProductModule.GetFastProduceOnceTime(m_productId);
			val = Math.Max(val, intVal);
			float num = (float)Math.Ceiling(val * (float)m_selectNum);
			if (m_buildingGuid == 0)
			{
				RefreshCostInfoForFastProduct((int)num);
				SetSelectNumAction?.Invoke(m_selectNum);
				return;
			}
			SetSelectNumAction?.Invoke(m_selectNum);
			float val2 = ((m_previewPetGuid == 0L) ? ((float)store.ProductModule.GetProduceOnceTime((uint)m_buildingGuid, m_productId, m_isProduct)) : ((float)store.ProductModule.GetProduceOnceTimeWithPetGuid((uint)m_buildingGuid, m_productId, m_isProduct, m_previewPetGuid)));
			val2 = Math.Max(val2, intVal);
			float num2 = (float)Math.Ceiling(val2 * (float)m_selectNum);
			RefreshCostInfoForBuildingProduct((int)num, (int)num2, Math.Abs(val2 - val) < 0.001f);
			SetNeedNumBySelect();
		}
	}

	public void RefreshPreviewPetGuid(int buildGuid, ulong previewPetGuid)
	{
		if (m_buildingGuid == buildGuid)
		{
			m_previewPetGuid = previewPetGuid;
			RefreshCostInfo();
		}
	}

	public int GetProductId()
	{
		return m_productId;
	}

	public int GetSelectNum()
	{
		return m_selectNum;
	}

	public bool IsSelectNumActive()
	{
		return m_activeModuleNum.Value;
	}

	private void OnRefreshPet(EPetStoreEvent eventId, VarList var)
	{
		OnRefreshSelectNum();
		RefreshCostInfo();
	}

	private void OnRefreshSelectNum()
	{
		if (IsNormalDescTypeFunc == null || IsNormalDescTypeFunc())
		{
			if (m_refreshTimerId != 0)
			{
				TimerMgr.instance.Stop(m_refreshTimerId);
			}
			m_refreshTimerId = TimerMgr.instance.Once((float _) =>
			{
				m_refreshTimerId = 0;
				InitSelectNum();
			}, 0.1f);
		}
	}

	private void RefreshMountSaddleBranch(int itemId, ItemManager.ItemConfigData itemConfig)
	{
		TDMountSaddle data = TDBaseTable<TDMountSaddleTable, TDMountSaddle, int>.GetData(itemId);
		m_txtLongDesc.Value = data.specialDesc.value;
		bool flag = false;
		flag = ((m_buildingGuid != 0) ? HomeUtil.CheckProductInQueue(m_productId, useRewardId: true) : store.ProductModule.OnHadInFastProduct(m_productId));
		bool idMountSaddleUnlock = AzurWorld.mountMgr.GetIdMountSaddleUnlock((uint)itemId);
		RefreshMountSaddleBtnState(flag, idMountSaddleUnlock);
	}

	private void RefreshCommonItemBranch(int itemId, ItemManager.ItemConfigData itemConfig, TDCommonItem commonItemTpl)
	{
		bool flag = commonItemTpl.type == 355;
		m_activeTopItemDesc.Value = flag;
		m_activeTopItemDescHero.Value = false;
		m_activeBottomItemDesc.Value = flag;
		if (flag)
		{
			m_activeItemDesc.Value = false;
			TDFood data = TDBaseTable<TDFoodTable, TDFood, int>.GetData(itemId);
			int satietyScore = data.satietyScore;
			int charge = data.charge;
			m_txtTopItemDesc.Value = TDWordsTable.GetValue("ui_pet_food_desc") + satietyScore;
			m_txtTopItemDescHero.Value = TDWordsTable.GetValue("ui_hero_food_desc") + charge;
			if (string.IsNullOrEmpty(itemConfig.desc))
			{
				m_activeBottomItemDesc.Value = false;
			}
			else
			{
				m_activeBottomItemDesc.Value = true;
				m_txtBottomItemDesc.Value = itemConfig.desc;
				m_textShortDesButtom.RecalculateLayoutHeightByRenderedBounds();
			}
			OnShowFoodItemDesc?.Invoke(obj: true);
			m_rectItemDesPart.sizeDelta = new Vector2(m_rectItemDesPart.sizeDelta.x, 406f);
		}
		if (commonItemTpl.id != 0)
		{
			m_txtLongDesc.Value = commonItemTpl.specialDesc.value;
		}
		else
		{
			m_txtLongDesc.Value = "";
		}
	}

	private void SetNeedNumBySelect()
	{
		if (!m_parentId.HasValue || m_parentId.Value == 0)
		{
			return;
		}
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(m_productId);
		if (data.id <= 0)
		{
			return;
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(data.rewardId);
		if (list == null || list.Count == 0)
		{
			return;
		}
		RewardData rewardData = list.get_Item(0);
		int num = LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", 3, rewardData.itemId);
		if (rewardData.itemType == 3 && m_needNum.HasValue)
		{
			int value = m_needNum.Value;
			if (num < value)
			{
				m_txtLongNum.Value = TDWordsTable.GetValue("residual_code_moduleproductinfodesc_normal_01") + num + "</color>/" + value;
			}
			else
			{
				m_txtLongNum.Value = TDWordsTable.GetValue("residual_code_moduleproductinfodesc_normal_02") + num + "</color>/" + value;
			}
		}
	}

	private void RefreshCostInfoForFastProduct(int allCostNormalTime)
	{
		OnRefreshCostInfoForFastProduct?.Invoke(allCostNormalTime);
	}

	private void RefreshCostInfoForBuildingProduct(int allCostNormalTime, int allCostTime, bool isSameTime)
	{
		OnRefreshCostInfoForBuildingProduct?.Invoke(allCostNormalTime, allCostTime, isSameTime);
	}

	private void RefreshMountSaddleBtnState(bool isInProduction, bool isHas)
	{
		OnRefreshMountSaddleBtnState?.Invoke(isInProduction, isHas);
	}
}
