using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Utility;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Product;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellProduceTarget_Card : UIModule, IProduceTargetCell
{
	protected const string EMPTY_ACTIVE = "emptyActive";

	protected const string CONTENT_ACTIVE = "contentActive";

	protected const string ITEM_NAME = "itemName";

	protected const string SELECT_ICON_ACTIVE = "selectIconActive";

	protected const string LOCK_ICON_ACTIVE = "lockIconActive";

	protected const string ICON_BG = "iconBg";

	protected const string LIMIT_COUNT_ACTIVE = "limitCountActive";

	protected const string LIMIT_TEXT = "limitText";

	protected const string ACTIVE_TASK_NODE = "active_taskNode";

	protected const string IMG_TASK_TYPE = "img_taskType";

	protected const string COLOR_TASK_TYPE_IMG = "color_taskTypeImg";

	protected const string UNLOCK_TEXT = "unlockText";

	protected const string PET_NEEDED_ICON_ACTIVE = "petNeededIconActive";

	protected const string ICON_FOOD_TYPE = "icon_foodType";

	protected const string ACTIVE_ICON_HAS_GET = "active_iconHasGet";

	protected const string TEXT_HAS_GET = "text_hasGet";

	protected const string IMG_ICON = "img_icon";

	protected const string COLOR_DESC_IMG = "color_descImg";

	protected const string ACTIVE_ICON_HAS_WISH = "active_iconHasWish";

	protected const string ACTIVE_UNPRODUCIBLE_MASK = "active_unproducibleMask";

	protected const string IMG_JOURNEY_TARGET = "img_journeyTarget";

	protected const string ACTIVE_JOURNEY_TARGET = "active_journeyTarget";

	protected const string IMG_UP = "img_up";

	protected const string ON_CLICK_SELECT = "onClick_select";

	protected GameObjectBinderWrapBool m_emptyActive;

	protected GameObjectBinderWrapBool m_contentActive;

	protected LTextMeshProUGUIBinderWrap<string> m_itemName;

	protected GameObjectBinderWrapBool m_selectIconActive;

	protected GameObjectBinderWrapBool m_lockIconActive;

	protected LImageBinderWrap<string> m_iconBg;

	protected LToggleBinderWrapBool m_limitCountActive;

	protected LTextMeshProUGUIBinderWrap<string> m_limitText;

	protected GameObjectBinderWrapBool m_activeTaskNode;

	protected LImageBinderWrap<string> m_imgTaskType;

	protected LImageBinderWrapColor m_colorTaskTypeImg;

	protected LTextMeshProUGUIBinderWrap<string> m_unlockText;

	protected GameObjectBinderWrapBool m_petNeededIconActive;

	protected LImageBinderWrap<string> m_iconFoodType;

	protected GameObjectBinderWrapBool m_activeIconHasGet;

	protected LTextMeshProUGUIBinderWrap<string> m_textHasGet;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LImageBinderWrapColor m_colorDescImg;

	protected GameObjectBinderWrapBool m_activeIconHasWish;

	protected GameObjectBinderWrapBool m_activeUnproducibleMask;

	protected GameObjectBinderWrapBool m_imgJourneyTarget;

	protected GameObjectBinderWrapBool m_activeJourneyTarget;

	protected GameObjectBinderWrapBool m_imgUp;

	protected LButtonBinderWrap<UnityAction> m_onClickSelect;

	protected const string ANIM = "anim";

	protected const string REDDOT_NEW = "reddotNew";

	protected const string DARKEN_SAFE = "darkenSafe";

	protected const string CONTENT_CANVAS_GROUP = "contentCanvasGroup";

	protected const string IMG_ICON_IMAGE = "imgIconImage";

	protected const string STAR_LIST = "starList";

	protected Animation m_anim;

	protected RectTransform m_reddotNew;

	protected UIDarkenSafeHelper m_darkenSafe;

	protected CanvasGroup m_contentCanvasGroup;

	protected LImage m_imgIconImage;

	protected LList m_starList;

	private const string QUALITY_BG_PATH = "UI/Atlas/BSCommon/tex_homecommontip_bg_quality_{0}.png";

	private const string FOOD_TYPE_TAG_PATH = "UI/Atlas/FoodType/tex_icon_foodtype_tag_0{0}.png";

	private const string FoodGroupPrefix = "foodGroup_";

	private static readonly Color GrayIconColor = new Color(129f / 255f, 145f / 255f, 159f / 255f, 0.6f);

	private static readonly Dictionary<int, string> DescImgColorMap = new Dictionary<int, string>
	{
		[0] = "#b8b5acb2",
		[1] = "#5bc493b2",
		[2] = "#78a8d3b2",
		[3] = "#8886c3b2",
		[4] = "#e9b549b2"
	};

	private ProductConfigData m_data;

	private bool m_playCellRefreshAnim;

	private int m_quality;

	public Action<CellProduceTarget_Card, ProductConfigData> OnClickSelect;

	public Action<int, bool> OnClickSelectId;

	public Action OnChildDirtyCallback;

	private Action m_callback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_reddotNew = bind.GetComponent<RectTransform>("reddotNew");
		m_darkenSafe = bind.GetComponent<UIDarkenSafeHelper>("darkenSafe");
		m_contentCanvasGroup = bind.GetComponent<CanvasGroup>("contentCanvasGroup");
		m_imgIconImage = bind.GetComponent<LImage>("imgIconImage");
		m_starList = bind.GetComponent<LList>("starList");
		m_emptyActive = new GameObjectBinderWrapBool("emptyActive", bind);
		m_contentActive = new GameObjectBinderWrapBool("contentActive", bind);
		m_itemName = new LTextMeshProUGUIBinderWrap<string>("itemName", bind);
		m_selectIconActive = new GameObjectBinderWrapBool("selectIconActive", bind);
		m_lockIconActive = new GameObjectBinderWrapBool("lockIconActive", bind);
		m_iconBg = new LImageBinderWrap<string>("iconBg", bind);
		m_limitCountActive = new LToggleBinderWrapBool("limitCountActive", bind);
		m_limitText = new LTextMeshProUGUIBinderWrap<string>("limitText", bind);
		m_activeTaskNode = new GameObjectBinderWrapBool("active_taskNode", bind);
		m_imgTaskType = new LImageBinderWrap<string>("img_taskType", bind);
		m_colorTaskTypeImg = new LImageBinderWrapColor("color_taskTypeImg", bind);
		m_unlockText = new LTextMeshProUGUIBinderWrap<string>("unlockText", bind);
		m_petNeededIconActive = new GameObjectBinderWrapBool("petNeededIconActive", bind);
		m_iconFoodType = new LImageBinderWrap<string>("icon_foodType", bind);
		m_activeIconHasGet = new GameObjectBinderWrapBool("active_iconHasGet", bind);
		m_textHasGet = new LTextMeshProUGUIBinderWrap<string>("text_hasGet", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_colorDescImg = new LImageBinderWrapColor("color_descImg", bind);
		m_activeIconHasWish = new GameObjectBinderWrapBool("active_iconHasWish", bind);
		m_activeUnproducibleMask = new GameObjectBinderWrapBool("active_unproducibleMask", bind);
		m_imgJourneyTarget = new GameObjectBinderWrapBool("img_journeyTarget", bind);
		m_activeJourneyTarget = new GameObjectBinderWrapBool("active_journeyTarget", bind);
		m_imgUp = new GameObjectBinderWrapBool("img_up", bind);
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClick_select", bind);
	}

	public override void Created()
	{
		m_onClickSelect.Add = OnBtnClick;
		LList starList = m_starList;
		starList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(starList.onAddHandler, new Action<GameObject, int, bool>(OnStarItemAdd));
		m_emptyActive.Value = true;
		m_contentActive.Value = false;
		m_imgIcon.Value = "";
		m_itemName.Value = "";
		m_selectIconActive.Value = false;
		m_lockIconActive.Value = false;
		m_petNeededIconActive.Value = false;
		m_limitCountActive.Value = false;
		m_limitText.Value = "";
		m_unlockText.Value = "";
		m_iconFoodType.Value = "";
		m_activeIconHasGet.Value = false;
		m_activeIconHasWish.Value = false;
		m_textHasGet.Value = "";
		m_activeTaskNode.Value = false;
		m_activeUnproducibleMask.Value = false;
		m_activeJourneyTarget.Value = false;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, OnBagChange);
	}

	public override void OnClose()
	{
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, OnBagChange);
		m_onClickSelect.Remove = OnBtnClick;
		m_callback = null;
		base.OnClose();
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

	private void OnBagChange(EBagEvent id, VarList varList)
	{
		RefreshGrayState();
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
		if (m_data != null)
		{
			m_quality = 0;
			m_limitCountActive.Value = false;
			m_activeIconHasGet.Value = false;
			m_activeIconHasWish.Value = false;
			bool flag = m_data.ItemData.itemType != 0 || m_data.ItemData.itemId != 0;
			if (m_data.IsFood)
			{
				m_contentActive.Value = true;
				m_emptyActive.Value = false;
				RefreshFoodBranch();
				RefreshRedDotShowState();
			}
			else if (flag)
			{
				m_contentActive.Value = true;
				m_emptyActive.Value = false;
				RefreshItemDataBranch();
				RefreshRedDotShowState();
			}
			else
			{
				m_contentActive.Value = false;
				m_emptyActive.Value = true;
			}
			SetGrayEffect(m_data.IsGray && !m_data.IsLock);
			m_lockIconActive.Value = m_data.IsLock;
			m_iconBg.Value = $"UI/Atlas/BSCommon/tex_homecommontip_bg_quality_{m_quality}.png";
			m_colorDescImg.Value = GetDescColor(m_quality);
			m_activeIconHasWish.Value = IsHasWish();
			if (m_playCellRefreshAnim)
			{
				PlayShowAnimation();
				m_playCellRefreshAnim = false;
			}
		}
	}

	public void RefreshWish()
	{
		if (m_data != null)
		{
			m_activeIconHasWish.Value = IsHasWish();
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
			if (m_reddotNew != null)
			{
				m_reddotNew.gameObject.SetActive(value: false);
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
			string productionNewDotDef = GetProductionNewDotDef(m_data.ProductId.ToString());
			if (!AzurWorld.RedDotMgr.HaveNew(productionNewDotDef))
			{
				AzurWorld.RedDotMgr.MarkNew(productionNewDotDef);
				flag = true;
			}
		}
		else if (m_data.IsFood && m_data.Id != 0)
		{
			string key = string.Format("{0}{1}", "foodGroup_", m_data.Id);
			string productionNewDotDef2 = GetProductionNewDotDef(key);
			if (!AzurWorld.RedDotMgr.HaveNew(productionNewDotDef2))
			{
				AzurWorld.RedDotMgr.MarkNew(productionNewDotDef2);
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
		if (bind != null && !(m_reddotNew == null) && m_data != null)
		{
			bool flag = false;
			bool value = m_activeTaskNode.Value;
			if (m_data.IsFood)
			{
				string key = string.Format("{0}{1}", "foodGroup_", m_data.Id);
				string productionNewDotDef = GetProductionNewDotDef(key);
				flag = !AzurWorld.RedDotMgr.HaveNew(productionNewDotDef) && !value;
			}
			else if (m_data.ItemData.itemType != 0 || m_data.ItemData.itemId != 0)
			{
				int productId = m_data.ProductId;
				string productionNewDotDef2 = GetProductionNewDotDef(productId.ToString());
				flag = !AzurWorld.RedDotMgr.HaveNew(productionNewDotDef2) && !value;
			}
			m_reddotNew.gameObject.SetActive(flag);
			m_imgUp.Value = !flag && m_data.PriceChangePercent > 0;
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
			m_lockIconActive.Value = m_data.IsLock;
		}
	}

	public int GetId()
	{
		return m_data?.Id ?? 0;
	}

	private void SetStars(int num)
	{
		if (bind != null)
		{
			m_starList.totalCount = num;
			m_starList.ReloadData();
		}
	}

	private void PlayShowAnimation()
	{
		m_anim?.Play("anim_productTarget_show");
	}

	private void RefreshFoodBranch()
	{
		int id = m_data.Id;
		int defaultProductId = TDProductsMultiQualityTable.GetDefaultProductId(id);
		if (defaultProductId == 0)
		{
			return;
		}
		int commonItemIdByProductId = TDProductsMultiQualityTable.GetCommonItemIdByProductId(defaultProductId);
		if (commonItemIdByProductId == 0)
		{
			return;
		}
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(commonItemIdByProductId);
		m_imgIcon.Value = data.icon.GetValueOrDefault(0);
		TDFood data2 = TDBaseTable<TDFoodTable, TDFood, int>.GetData(commonItemIdByProductId);
		if (data2.id > 0 && data2.foodType != 0)
		{
			m_iconFoodType.Value = $"UI/Atlas/FoodType/tex_icon_foodtype_tag_0{data2.foodType}.png";
		}
		else
		{
			m_iconFoodType.Value = "";
		}
		if (!string.IsNullOrEmpty(m_data.ItemName))
		{
			m_itemName.Value = m_data.ItemName;
		}
		else
		{
			TDProductsMultiQuality data3 = TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetData(id);
			if (data3 != null)
			{
				m_itemName.Value = data3.name.value;
			}
		}
		if (data.id > 0)
		{
			m_quality = data.rarity;
			SetStars(AzurWorld.ItemMgr.GetItemShowStarNum(3, commonItemIdByProductId));
		}
		else
		{
			SetStars(0);
		}
	}

	private void RefreshItemDataBranch()
	{
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(m_data.ItemData.itemType, m_data.ItemData.itemId);
		if (itemConfig != null)
		{
			m_itemName.Value = StripNameSuffix(itemConfig.name);
			if (m_data.ItemData.itemType == 13)
			{
				m_imgIcon.Value = itemConfig.icon;
				RefreshHomeBuildingType();
			}
			else if (m_data.ItemData.itemType == 25)
			{
				SetCommonIcon(itemConfig.icon, itemConfig.quality);
				RefreshMountSaddleType();
			}
			else
			{
				SetCommonIcon(itemConfig.icon, itemConfig.quality);
			}
		}
	}

	private void RefreshHomeBuildingType()
	{
		int groupId = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(m_data.ItemData.itemId).groupId;
		int curMaxCanBuildNumByBuildingGroupId = TDHomeBuildingNumTable.GetCurMaxCanBuildNumByBuildingGroupId(groupId);
		int buildCountByGroupId = StoreManager.GetStore<HomeStore>().GetBuildCountByGroupId(groupId);
		if (curMaxCanBuildNumByBuildingGroupId > 0)
		{
			m_limitCountActive.Value = true;
			m_limitText.Value = $"{buildCountByGroupId}/{curMaxCanBuildNumByBuildingGroupId}";
		}
		SetStars(0);
	}

	private void RefreshMountSaddleType()
	{
		bool idMountSaddleUnlock = AzurWorld.mountMgr.GetIdMountSaddleUnlock((uint)m_data.ItemData.itemId);
		m_activeIconHasGet.Value = idMountSaddleUnlock;
		m_limitCountActive.Value = true;
		m_limitText.Value = $"{(idMountSaddleUnlock ? 1 : 0)}/1";
	}

	private void SetCommonIcon(string icon, int quality)
	{
		m_imgIcon.Value = icon;
		m_quality = ((quality > 0) ? quality : 0);
		SetStars(AzurWorld.ItemMgr.GetItemShowStarNum(m_data.ItemData.itemType, m_data.ItemData.itemId));
	}

	private void SetGrayEffect(bool isGray)
	{
		if (isGray)
		{
			m_activeUnproducibleMask.Value = true;
			m_imgIconImage.color = GrayIconColor;
		}
		else
		{
			m_activeUnproducibleMask.Value = false;
			m_imgIconImage.color = Color.white;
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

	private Color GetDescColor(int quality)
	{
		if (!DescImgColorMap.TryGetValue(quality, out var value))
		{
			value = DescImgColorMap.get_Item(0);
		}
		if (!ColorUtility.TryParseHtmlString(value, out var color))
		{
			return Color.white;
		}
		return color;
	}

	private string StripNameSuffix(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return name;
		}
		Match match = Regex.Match(name, " ?[a-zA-Z]+.\\d+");
		if (!match.Success)
		{
			return name;
		}
		return name.Remove(match.Index, match.Length);
	}

	private string GetProductionNewDotDef(string key)
	{
		return "ProductionNew_" + key;
	}
}
