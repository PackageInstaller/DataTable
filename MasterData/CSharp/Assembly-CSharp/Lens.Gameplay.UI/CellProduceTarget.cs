using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Utility;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Product;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellProduceTarget : UIModule, IProduceTargetCell
{
	protected const string EMPTY_ACTIVE = "emptyActive";

	protected const string CONTENT_ACTIVE = "contentActive";

	protected const string COMMON_ICON_ACTIVE = "commonIconActive";

	protected const string BUILDING_ICON_ACTIVE = "buildingIconActive";

	protected const string ITEM_NAME = "itemName";

	protected const string SELECT_ICON_ACTIVE = "selectIconActive";

	protected const string LOCK_ICON_ACTIVE = "lockIconActive";

	protected const string PET_NEEDED_ICON_ACTIVE = "petNeededIconActive";

	protected const string ICON_BG = "iconBg";

	protected const string LIMIT_COUNT_ACTIVE = "limitCountActive";

	protected const string LIMIT_TEXT = "limitText";

	protected const string UNLOCK_TEXT = "unlockText";

	protected const string ICON_FOOD_TYPE = "icon_foodType";

	protected const string ITEM_NAME_ACTIVE = "itemNameActive";

	protected const string ACTIVE_ICON_HAS_GET = "active_iconHasGet";

	protected const string TEXT_HAS_GET = "text_hasGet";

	protected const string ACTIVE_TASK_NODE = "active_taskNode";

	protected const string IMG_TASK_TYPE = "img_taskType";

	protected const string ACTIVE_ICON_HAS_WISH = "active_iconHasWish";

	protected const string IMG_JOURNEY_TARGET = "img_journeyTarget";

	protected const string ACTIVE_JOURNEY_TARGET = "active_journeyTarget";

	protected const string BTN_CLICK = "btn_click";

	protected const string BUILDING_ICON = "buildingIcon";

	protected const string COMMON_ICON = "commonIcon";

	protected const string IMG_UP = "img_up";

	protected GameObjectBinderWrapBool m_emptyActive;

	protected GameObjectBinderWrapBool m_contentActive;

	protected GameObjectBinderWrapBool m_commonIconActive;

	protected GameObjectBinderWrapBool m_buildingIconActive;

	protected LTextMeshProUGUIBinderWrap<string> m_itemName;

	protected GameObjectBinderWrapBool m_selectIconActive;

	protected GameObjectBinderWrapBool m_lockIconActive;

	protected GameObjectBinderWrapBool m_petNeededIconActive;

	protected LImageBinderWrap<string> m_iconBg;

	protected GameObjectBinderWrapBool m_limitCountActive;

	protected LTextMeshProUGUIBinderWrap<string> m_limitText;

	protected LTextMeshProUGUIBinderWrap<string> m_unlockText;

	protected LImageBinderWrap<string> m_iconFoodType;

	protected GameObjectBinderWrapBool m_itemNameActive;

	protected GameObjectBinderWrapBool m_activeIconHasGet;

	protected LTextMeshProUGUIBinderWrap<string> m_textHasGet;

	protected GameObjectBinderWrapBool m_activeTaskNode;

	protected LImageBinderWrap<string> m_imgTaskType;

	protected GameObjectBinderWrapBool m_activeIconHasWish;

	protected LImageBinderWrap<string> m_imgJourneyTarget;

	protected GameObjectBinderWrapBool m_activeJourneyTarget;

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	protected LImageBinderWrap<string> m_buildingIcon;

	protected LImageBinderWrap<string> m_commonIcon;

	protected GameObjectBinderWrapBool m_imgUp;

	protected const string STAR_LIST = "starList";

	protected const string ANIM = "anim";

	protected const string DARKEN_SAFE = "darkenSafe";

	protected const string REDDOT_NEW_RECT = "reddotNewRect";

	protected const string SELECT_ICON = "selectIcon";

	protected const string CONTENT_CANVAS_GROUP = "contentCanvasGroup";

	protected const string BUILDING_ICON_IMAGE = "buildingIconImage";

	protected const string COMMON_ICON_IMAGE = "commonIconImage";

	protected LList m_starList;

	protected Animation m_anim;

	protected UIDarkenSafeHelper m_darkenSafe;

	protected RectTransform m_reddotNewRect;

	protected RectTransform m_selectIcon;

	protected CanvasGroup m_contentCanvasGroup;

	protected LImage m_buildingIconImage;

	protected LImage m_commonIconImage;

	private const string QUALITY_BG_PATH = "UI/Atlas/HomeProductBuilding/tex_homebuilding_bg_raritysqrtd_{0}.png";

	private const string FOOD_TYPE_TAG_PATH = "UI/Atlas/FoodType/tex_icon_foodtype_tag_0{0}.png";

	private static readonly Color GrayColor = new Color(129f / 255f, 145f / 255f, 159f / 255f, 0.6f);

	private static readonly Color NormalBuildingIconColor = new Color(1f, 1f, 1f, 0.85f);

	private static readonly Color NormalCommonIconColor = new Color(1f, 1f, 1f, 0.75f);

	private ProductConfigData m_data;

	private bool m_playCellRefreshAnim;

	public Action<CellProduceTarget, ProductConfigData> OnClickSelect;

	public Action<int, bool> OnClickSelectId;

	public Action OnChildDirtyCallback;

	private Action m_callback;

	private int setRedDotAlphaToZeroTimerId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_starList = bind.GetComponent<LList>("starList");
		m_anim = bind.GetComponent<Animation>("anim");
		m_darkenSafe = bind.GetComponent<UIDarkenSafeHelper>("darkenSafe");
		m_reddotNewRect = bind.GetComponent<RectTransform>("reddotNewRect");
		m_selectIcon = bind.GetComponent<RectTransform>("selectIcon");
		m_contentCanvasGroup = bind.GetComponent<CanvasGroup>("contentCanvasGroup");
		m_buildingIconImage = bind.GetComponent<LImage>("buildingIconImage");
		m_commonIconImage = bind.GetComponent<LImage>("commonIconImage");
		m_emptyActive = new GameObjectBinderWrapBool("emptyActive", bind);
		m_contentActive = new GameObjectBinderWrapBool("contentActive", bind);
		m_commonIconActive = new GameObjectBinderWrapBool("commonIconActive", bind);
		m_buildingIconActive = new GameObjectBinderWrapBool("buildingIconActive", bind);
		m_itemName = new LTextMeshProUGUIBinderWrap<string>("itemName", bind);
		m_selectIconActive = new GameObjectBinderWrapBool("selectIconActive", bind);
		m_lockIconActive = new GameObjectBinderWrapBool("lockIconActive", bind);
		m_petNeededIconActive = new GameObjectBinderWrapBool("petNeededIconActive", bind);
		m_iconBg = new LImageBinderWrap<string>("iconBg", bind);
		m_limitCountActive = new GameObjectBinderWrapBool("limitCountActive", bind);
		m_limitText = new LTextMeshProUGUIBinderWrap<string>("limitText", bind);
		m_unlockText = new LTextMeshProUGUIBinderWrap<string>("unlockText", bind);
		m_iconFoodType = new LImageBinderWrap<string>("icon_foodType", bind);
		m_itemNameActive = new GameObjectBinderWrapBool("itemNameActive", bind);
		m_activeIconHasGet = new GameObjectBinderWrapBool("active_iconHasGet", bind);
		m_textHasGet = new LTextMeshProUGUIBinderWrap<string>("text_hasGet", bind);
		m_activeTaskNode = new GameObjectBinderWrapBool("active_taskNode", bind);
		m_imgTaskType = new LImageBinderWrap<string>("img_taskType", bind);
		m_activeIconHasWish = new GameObjectBinderWrapBool("active_iconHasWish", bind);
		m_imgJourneyTarget = new LImageBinderWrap<string>("img_journeyTarget", bind);
		m_activeJourneyTarget = new GameObjectBinderWrapBool("active_journeyTarget", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_buildingIcon = new LImageBinderWrap<string>("buildingIcon", bind);
		m_commonIcon = new LImageBinderWrap<string>("commonIcon", bind);
		m_imgUp = new GameObjectBinderWrapBool("img_up", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = OnBtnClick;
		LList starList = m_starList;
		starList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(starList.onAddHandler, new Action<GameObject, int, bool>(OnStarItemAdd));
		m_emptyActive.Value = true;
		m_contentActive.Value = false;
		m_commonIconActive.Value = true;
		m_buildingIconActive.Value = false;
		m_itemName.Value = "";
		m_itemNameActive.Value = true;
		m_selectIconActive.Value = false;
		m_lockIconActive.Value = false;
		m_petNeededIconActive.Value = false;
		m_limitCountActive.Value = false;
		m_limitText.Value = "";
		m_unlockText.Value = "";
		m_iconFoodType.Value = "";
		m_activeIconHasGet.Value = false;
		m_activeIconHasWish.Value = false;
		m_activeTaskNode.Value = false;
		m_activeJourneyTarget.Value = false;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
		if (m_data != null && !m_emptyActive.Value)
		{
			PlayShowAnimation();
		}
	}

	public override void OnClose()
	{
		UnRegisterEvents();
		m_callback = null;
		base.OnClose();
	}

	public void SetData(ProductConfigData data, bool playCellRefreshAnim = false, Action callback = null)
	{
		m_data = data;
		m_playCellRefreshAnim = playCellRefreshAnim;
		m_callback = callback;
		RefreshCell();
	}

	public void RefreshCell()
	{
		if (m_data == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(m_data.ItemName))
		{
			m_itemName.Value = m_data.ItemName;
		}
		string iconBg = "UI/Atlas/HomeProductBuilding/tex_homebuilding_bg_raritysqrtd_none";
		bool limitCountActive = false;
		bool activeIconHasGet = false;
		bool itemNameActive = false;
		string iconFoodType = "";
		if (m_data.IsFood)
		{
			m_contentActive.Value = true;
			m_emptyActive.Value = false;
			RefreshFoodBranch(ref iconBg, ref itemNameActive, ref iconFoodType);
			RefreshRedDotShowState();
		}
		else if (m_data.ItemData.itemType != 0 || m_data.ItemData.itemId != 0)
		{
			m_contentActive.Value = true;
			m_emptyActive.Value = true;
			bool flag = m_data.ItemData.itemType == 13;
			m_commonIconActive.Value = !flag;
			m_buildingIconActive.Value = flag;
			switch (m_data.ItemData.itemType)
			{
			case 13:
				RefreshHomeBuildingType(ref limitCountActive, ref itemNameActive);
				break;
			case 25:
				RefreshMountSaddleType(ref iconBg, ref limitCountActive, ref activeIconHasGet, ref itemNameActive);
				break;
			default:
				RefreshCommonType(ref iconBg, ref itemNameActive);
				break;
			}
			RefreshRedDotShowState();
		}
		else
		{
			m_contentActive.Value = false;
			m_emptyActive.Value = true;
		}
		if (m_playCellRefreshAnim)
		{
			PlayShowAnimation();
			m_playCellRefreshAnim = false;
		}
		m_iconBg.Value = iconBg;
		m_limitCountActive.Value = !m_data.IsLock & limitCountActive;
		m_activeIconHasGet.Value = activeIconHasGet;
		m_itemNameActive.Value = itemNameActive;
		m_iconFoodType.Value = iconFoodType;
		SetGrayEffect(m_data.IsGray && !m_data.IsLock);
		m_lockIconActive.Value = m_data.IsLock;
		m_unlockText.Value = "";
		RefreshWish();
	}

	public void RefreshWish()
	{
		if (m_data != null)
		{
			m_activeIconHasWish.Value = IsHasWish() && !m_activeIconHasGet.Value;
		}
	}

	public void SetSelected(bool selected)
	{
		if (bind != null)
		{
			m_selectIconActive.Value = selected;
		}
	}

	public void RefreshTraceTaskNode(int traceTaskId)
	{
		if (bind == null)
		{
			return;
		}
		if (traceTaskId != 0)
		{
			m_activeTaskNode.Value = true;
			TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(traceTaskId);
			if (data.id != 0)
			{
				TDTaskType data2 = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(data.tabType);
				m_imgTaskType.Value = data2.mapIcon.GetValueOrDefault(0);
			}
			if (m_reddotNewRect != null)
			{
				m_reddotNewRect.gameObject.SetActive(value: false);
			}
		}
		else
		{
			m_activeTaskNode.Value = false;
		}
	}

	public void HideTraceTaskNode()
	{
		if (bind != null)
		{
			m_activeTaskNode.Value = false;
		}
	}

	public bool CheckNeedShowTraceTask(int traceProductId)
	{
		if (m_data == null)
		{
			return false;
		}
		if (m_data.ProductId != 0 && m_data.ProductId == traceProductId)
		{
			return true;
		}
		if (m_data.ProductIdList != null)
		{
			for (int i = 0; i < m_data.ProductIdList.Count; i++)
			{
				if (m_data.ProductIdList.get_Item(i) == traceProductId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void RefreshJourneyTarget(int jumpId)
	{
		if (m_data != null)
		{
			bool value = m_data.Id == jumpId;
			m_activeJourneyTarget.Value = value;
		}
	}

	public void MarkNewRedDotAsRead()
	{
		if (m_data == null)
		{
			return;
		}
		bool flag = false;
		if (!m_data.IsFood && m_data.ProductId != 0)
		{
			int productId = m_data.ProductId;
			string productionNewDotDef = GetProductionNewDotDef(productId.ToString());
			if (!LuaShitManager.L_ReddotManager.DoFunc<string, bool>("haveNew", productionNewDotDef))
			{
				LuaShitManager.L_ReddotManager.DoAction("markNew", productionNewDotDef);
				flag = true;
			}
		}
		else if (m_data.IsFood && m_data.Id != 0)
		{
			string key = $"foodGroup_{m_data.Id}";
			string productionNewDotDef2 = GetProductionNewDotDef(key);
			if (!LuaShitManager.L_ReddotManager.DoFunc<string, bool>("haveNew", productionNewDotDef2))
			{
				LuaShitManager.L_ReddotManager.DoAction("markNew", productionNewDotDef2);
				flag = true;
			}
		}
		if (flag)
		{
			RefreshRedDotShowState();
		}
	}

	public void RefreshRedDotShowState()
	{
		if (bind != null && !(m_reddotNewRect == null) && m_data != null)
		{
			bool flag = false;
			bool value = m_activeTaskNode.Value;
			if (m_data.IsFood)
			{
				string key = $"foodGroup_{m_data.Id}";
				string productionNewDotDef = GetProductionNewDotDef(key);
				flag = !LuaShitManager.L_ReddotManager.DoFunc<string, bool>("haveNew", productionNewDotDef) && !value;
			}
			else if (m_data.ItemData.itemType != 0 || m_data.ItemData.itemId != 0)
			{
				int productId = m_data.ProductId;
				string productionNewDotDef2 = GetProductionNewDotDef(productId.ToString());
				flag = !LuaShitManager.L_ReddotManager.DoFunc<string, bool>("haveNew", productionNewDotDef2) && !value;
			}
			m_reddotNewRect.gameObject.SetActive(flag);
			m_imgUp.Value = !flag && m_data.PriceChangePercent > 0;
		}
	}

	public void SetRedDotAlphaToZero(float deltaTime)
	{
		if (setRedDotAlphaToZeroTimerId != 0)
		{
			StopSetRedDotAlphaToZeroTimer();
		}
		LRendererGroupController lRendererGroupController = m_reddotNewRect.GetComponentInChildren<LRendererGroupController>();
		if (lRendererGroupController == null)
		{
			return;
		}
		if (deltaTime == 0f)
		{
			lRendererGroupController.alphaValue = 0f;
			return;
		}
		int repeatTimes = 0;
		int maxRepeatTimes = (int)math.ceil(deltaTime / 0.01f);
		float deltaAlpha = 1f / (float)maxRepeatTimes;
		setRedDotAlphaToZeroTimerId = TimerMgr.instance.Repeat((float _) =>
		{
			if (lRendererGroupController == null || lRendererGroupController.alphaValue == 0f)
			{
				StopSetRedDotAlphaToZeroTimer();
			}
			else
			{
				lRendererGroupController.alphaValue -= deltaAlpha;
				repeatTimes++;
				if (repeatTimes >= maxRepeatTimes)
				{
					StopSetRedDotAlphaToZeroTimer();
				}
			}
		}, 0.01f);
	}

	private void StopSetRedDotAlphaToZeroTimer()
	{
		TimerMgr.instance.Stop(setRedDotAlphaToZeroTimerId);
		setRedDotAlphaToZeroTimerId = 0;
	}

	public void SetRedDotAlphaToOne()
	{
		if (setRedDotAlphaToZeroTimerId != 0)
		{
			StopSetRedDotAlphaToZeroTimer();
		}
		LRendererGroupController componentInChildren = m_reddotNewRect.GetComponentInChildren<LRendererGroupController>();
		if (!(componentInChildren == null))
		{
			componentInChildren.alphaValue = 1f;
		}
	}

	public void RefreshGrayState()
	{
		if (m_data == null || m_data.Id == 0)
		{
			return;
		}
		bool productGrayState = StoreManager.GetStore<HomeStore>().ProductModule.GetProductGrayState(m_data);
		bool flag = productGrayState | m_data.IsLock;
		if (m_data.IsGray != flag)
		{
			if (OnChildDirtyCallback != null)
			{
				OnChildDirtyCallback();
				return;
			}
			m_data.IsGray = flag;
			SetGrayEffect(productGrayState && !m_data.IsLock);
		}
	}

	public int GetId()
	{
		return m_data?.Id ?? 0;
	}

	private void OnBtnClick()
	{
		OnClickSelect?.Invoke(this, m_data);
		OnClickSelectId?.Invoke(m_data.Id, m_data.IsFood);
		m_callback?.Invoke();
	}

	private void OnStarItemAdd(GameObject go, int index, bool showAnim)
	{
	}

	private void SetStars(int num)
	{
		if (bind != null)
		{
			m_starList.totalCount = num;
			m_starList.ReloadData();
		}
	}

	private void RegisterEvents()
	{
		LuaShitManager.L_MountStore.DoAction<string, Action>("listenCallFunc", "syncMountSaddleData", OnSyncMountSaddleData);
	}

	private void UnRegisterEvents()
	{
		LuaShitManager.L_MountStore.DoAction<string, Action>("unListenCallFunc", "syncMountSaddleData", OnSyncMountSaddleData);
	}

	private void OnSyncMountSaddleData()
	{
		if (m_data != null && m_data.Id != 0 && m_data.ItemData.itemType == 25)
		{
			RefreshGrayState();
		}
	}

	private void PlayShowAnimation()
	{
		m_anim?.Play("anim_productTarget_show");
	}

	private void RefreshFoodBranch(ref string iconBg, ref bool itemNameActive, ref string iconFoodType)
	{
		int id = m_data.Id;
		int defaultProductId = TDProductsMultiQualityTable.GetDefaultProductId(id);
		if (defaultProductId == 0)
		{
			return;
		}
		int commonItemIdByProductId = TDProductsMultiQualityTable.GetCommonItemIdByProductId(defaultProductId);
		if (commonItemIdByProductId != 0)
		{
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(commonItemIdByProductId);
			m_commonIcon.Value = data.icon.GetValueOrDefault(0);
			m_commonIconActive.Value = true;
			m_buildingIconActive.Value = false;
			TDFood data2 = TDBaseTable<TDFoodTable, TDFood, int>.GetData(commonItemIdByProductId);
			if (data2.id > 0 && data2.foodType != 0)
			{
				iconFoodType = $"UI/Atlas/FoodType/tex_icon_foodtype_tag_0{data2.foodType}.png";
			}
			itemNameActive = true;
			TDProductsMultiQuality data3 = TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetData(id);
			if (data3 != null)
			{
				m_itemName.Value = data3.name.value;
			}
			if (data.id > 0)
			{
				iconBg = $"UI/Atlas/HomeProductBuilding/tex_homebuilding_bg_raritysqrtd_{data.rarity}.png";
				SetStars(AzurWorld.ItemMgr.GetItemShowStarNum(3, commonItemIdByProductId));
			}
		}
	}

	private void RefreshHomeBuildingType(ref bool limitCountActive, ref bool itemNameActive)
	{
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(m_data.ItemData.itemType, m_data.ItemData.itemId);
		m_buildingIcon.Value = itemConfig.icon;
		int groupId = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(m_data.ItemData.itemId).groupId;
		int curMaxCanBuildNumByBuildingGroupId = TDHomeBuildingNumTable.GetCurMaxCanBuildNumByBuildingGroupId(groupId);
		int curNumByBuildingGroupId = StoreManager.GetStore<HomeStore>().ProductModule.GetCurNumByBuildingGroupId(groupId);
		itemNameActive = true;
		if (curMaxCanBuildNumByBuildingGroupId > 0)
		{
			limitCountActive = true;
			m_limitText.Value = $"{curNumByBuildingGroupId}/{curMaxCanBuildNumByBuildingGroupId}";
		}
		else
		{
			limitCountActive = false;
		}
		SetStars(0);
	}

	private void RefreshMountSaddleType(ref string iconBg, ref bool limitCountActive, ref bool activeIconHasGet, ref bool itemNameActive)
	{
		RefreshCommonType(ref iconBg, ref itemNameActive);
		bool flag = (activeIconHasGet = AzurWorld.mountMgr.GetIdMountSaddleUnlock((uint)m_data.ItemData.itemId));
		limitCountActive = true;
		m_limitText.Value = $"{(flag ? 1 : 0)}/1";
		itemNameActive = true;
	}

	private void RefreshCommonType(ref string iconBg, ref bool itemNameActive)
	{
		itemNameActive = true;
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(m_data.ItemData.itemType, m_data.ItemData.itemId);
		m_commonIcon.Value = itemConfig.icon;
		iconBg = $"UI/Atlas/HomeProductBuilding/tex_homebuilding_bg_raritysqrtd_{itemConfig.quality}.png";
		SetStars(AzurWorld.ItemMgr.GetItemShowStarNum(m_data.ItemData.itemType, m_data.ItemData.itemId));
	}

	private void SetGrayEffect(bool isGray)
	{
		if (isGray)
		{
			if (m_buildingIconImage != null)
			{
				m_buildingIconImage.color = GrayColor;
			}
			if (m_commonIconImage != null)
			{
				m_commonIconImage.color = GrayColor;
			}
		}
		else
		{
			if (m_buildingIconImage != null)
			{
				m_buildingIconImage.color = NormalBuildingIconColor;
			}
			if (m_commonIconImage != null)
			{
				m_commonIconImage.color = NormalCommonIconColor;
			}
		}
	}

	private bool IsHasWish()
	{
		if (m_data == null)
		{
			return false;
		}
		HomeModule_Wish wishModule = AzurWorld.HomeMgr.WishModule;
		if (m_data.ProductId != 0)
		{
			return wishModule.GetProductCount(m_data.ProductId) > 0;
		}
		if (m_data.ProductIdList != null)
		{
			for (int i = 0; i < m_data.ProductIdList.Count; i++)
			{
				if (wishModule.GetProductCount(m_data.ProductIdList.get_Item(i)) > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static int GetFirstFoodIdByFoodGroupId(int foodGroupId)
	{
		int defaultProductId = TDProductsMultiQualityTable.GetDefaultProductId(foodGroupId);
		if (defaultProductId == 0)
		{
			return 0;
		}
		return TDProductsMultiQualityTable.GetCommonItemIdByProductId(defaultProductId);
	}

	private string GetProductionNewDotDef(string key)
	{
		return "ProductionNew_" + key;
	}
}
