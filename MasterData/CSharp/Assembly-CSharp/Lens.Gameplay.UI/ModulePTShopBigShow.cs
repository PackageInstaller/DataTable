using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModulePTShopBigShow : UIModule
{
	private const string TEXT_NAME = "text_name";

	private const string TEXT_COST = "text_cost";

	private const string IMG_COST_ICON = "img_cost_icon";

	private const string ACTIVE_LIMIT = "active_limit";

	private const string TEXT_LIMIT = "text_limit";

	private const string ACTIVE_LOCK_ICON = "active_lock_icon";

	private const string ACTIVE_ITEM = "active_item";

	private const string IMG_ITEM_BG = "img_item_bg";

	private const string IMG_ITEM_ICON = "img_item_icon";

	private const string PET_CARD_EFFECTS = "pet_card_effects";

	private const string ACTIVE_HERO = "active_hero";

	private const string IMG_HERO_ICON = "img_hero_icon";

	private const string ON_CLICK_SWITCH_LEFT = "on_click_switch_left";

	private const string ON_CLICK_SWITCH_RIGHT = "on_click_switch_right";

	private const string ON_CLICK_MAIN_GOODS = "on_click_main_goods";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtCost;

	private LImageBinderWrap<string> m_imgCostIcon;

	private GameObjectBinderWrapBool m_activeLimit;

	private LTextMeshProUGUIBinderWrap<string> m_txtLimit;

	private GameObjectBinderWrapBool m_activeLockIcon;

	private GameObjectBinderWrapBool m_activeItem;

	private LImageBinderWrap<string> m_imgItemBg;

	private LImageBinderWrap<string> m_imgItemIcon;

	private UIBindingBinderWrap<CellconPetCardEffects> m_petCardEffects;

	private GameObjectBinderWrapBool m_activeHero;

	private LImageBinderWrap<string> m_imgHeroIcon;

	private LButtonBinderWrap<UnityAction> m_onSwitchLeft;

	private LButtonBinderWrap<UnityAction> m_onSwitchRight;

	private LButtonBinderWrap<UnityAction> m_onClickMainGoods;

	private const string LIST_ACTIVITY_POINT = "list_activityPoint";

	private const string RECT_MODULE_PETCARD = "rect_modulePetCard";

	private const string RECT_MODULE_SOULESSENCE = "rect_moduleSoulessence";

	private const string RECT_DRAGBUTTON = "rect_dragButton";

	private const string LIMIT_CANVAS = "limitCanvas";

	private const string ANIM_SHOP = "anim_shop";

	private const string DYNAMIC_MULTIPLE = "dynamic_multiple";

	private LList m_listActivityPoint;

	private RectTransform m_rectModulePetCard;

	private RectTransform m_rectModuleSoulessence;

	private LDragButton m_dragButton;

	private Canvas m_limitCanvas;

	private Animation m_animShop;

	protected LDynamicModule m_dynamicMultiple;

	private string[] ItemQualityBgs = new string[2] { "tex_pointexchange_dec_light_purple_03", "tex_pointexchange_dec_light_gold_04" };

	private const float MOUSE_RANGE_X_MIN = 0f;

	private const float MOUSE_RANGE_X_MAX = 1000f;

	private const float MOUSE_RANGE_Y_MIN = 340f;

	private const float MOUSE_RANGE_Y_MAX = 1040f;

	private float mouseRangeXMin;

	private float mouseRangeXMax;

	private float mouseRangeYMin;

	private float mouseRangeYMax;

	private TableComponent<CellActivityPoint> m_cellPoint;

	private List<int> m_mainGoodsIdList;

	private ModulePTPetCard m_modulePetCard;

	private ModuleSoulEssenceCard m_moduleSoulEssenceCard;

	private TimerComponent m_timer;

	private double m_refreshMainGoodsTime;

	private float m_mainGoodsTrunTime;

	private int m_curGoodsIndex;

	private int m_itemId;

	private int m_itemType;

	private int m_unlockCountdownTimerId = -1;

	private Vector2 m_lastDragPos;

	private bool m_isDraging;

	private bool m_isDataSwapped;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("text_name", bind);
		m_txtCost = new LTextMeshProUGUIBinderWrap<string>("text_cost", bind);
		m_imgCostIcon = new LImageBinderWrap<string>("img_cost_icon", bind);
		m_activeLimit = new GameObjectBinderWrapBool("active_limit", bind);
		m_txtLimit = new LTextMeshProUGUIBinderWrap<string>("text_limit", bind);
		m_activeLockIcon = new GameObjectBinderWrapBool("active_lock_icon", bind);
		m_activeItem = new GameObjectBinderWrapBool("active_item", bind);
		m_imgItemBg = new LImageBinderWrap<string>("img_item_bg", bind);
		m_imgItemIcon = new LImageBinderWrap<string>("img_item_icon", bind);
		m_petCardEffects = new UIBindingBinderWrap<CellconPetCardEffects>("pet_card_effects", bind, this);
		m_activeHero = new GameObjectBinderWrapBool("active_hero", bind);
		m_imgHeroIcon = new LImageBinderWrap<string>("img_hero_icon", bind);
		m_onSwitchLeft = new LButtonBinderWrap<UnityAction>("on_click_switch_left", bind);
		m_onSwitchRight = new LButtonBinderWrap<UnityAction>("on_click_switch_right", bind);
		m_onClickMainGoods = new LButtonBinderWrap<UnityAction>("on_click_main_goods", bind);
		m_listActivityPoint = bind.GetComponent<LList>("list_activityPoint");
		m_rectModulePetCard = bind.GetComponent<RectTransform>("rect_modulePetCard");
		m_rectModuleSoulessence = bind.GetComponent<RectTransform>("rect_moduleSoulessence");
		m_dragButton = bind.GetComponent<LDragButton>("rect_dragButton");
		m_limitCanvas = bind.GetComponent<Canvas>("limitCanvas");
		m_animShop = bind.GetComponent<Animation>("anim_shop");
		m_dynamicMultiple = bind.GetComponent<LDynamicModule>("dynamic_multiple");
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_petCardEffects.Dispose();
	}

	public override void Created()
	{
		m_cellPoint = AddComponent<TableComponent<CellActivityPoint>>();
		LList listActivityPoint = m_listActivityPoint;
		listActivityPoint.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listActivityPoint.onAddHandler, new Action<GameObject, int, bool>(OnListAddPoint));
		mouseRangeXMin = 0f * m_limitCanvas.scaleFactor;
		mouseRangeXMax = 1000f * m_limitCanvas.scaleFactor;
		mouseRangeYMin = 340f * m_limitCanvas.scaleFactor;
		mouseRangeYMax = 1040f * m_limitCanvas.scaleFactor;
		m_timer = AddComponent<TimerComponent>();
		m_dragButton.onDragBegin.AddListener(OnDragBegin);
		m_dragButton.onDrag.AddListener(OnDrag);
		m_dragButton.onDragEnd.AddListener(OnDragEnd);
		m_dragButton.onClick.AddListener(OnClickGoods);
		m_dragButton.dragCancelClick = true;
		m_onSwitchLeft.Add = OnClickSwitchLeft;
		m_onSwitchRight.Add = OnClickSwitchRight;
		m_onClickMainGoods.Add = OnClickGoods;
		m_mainGoodsTrunTime = TDGameTable.QueryInt(ConstType.SHOP_PT_MAINGOODS_CAROUSEL);
	}

	public override void OnClose()
	{
		m_timer.RemoveTimer("update");
		m_dragButton.onDragBegin.RemoveListener(OnDragBegin);
		m_dragButton.onDrag.RemoveListener(OnDrag);
		m_dragButton.onDragEnd.RemoveListener(OnDragEnd);
		m_dragButton.onClick.RemoveListener(OnClickGoods);
		LList listActivityPoint = m_listActivityPoint;
		listActivityPoint.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listActivityPoint.onAddHandler, new Action<GameObject, int, bool>(OnListAddPoint));
		m_onSwitchLeft.Remove = OnClickSwitchLeft;
		m_onSwitchRight.Remove = OnClickSwitchRight;
		m_onClickMainGoods.Remove = OnClickGoods;
		m_mainGoodsIdList.Clear();
		m_mainGoodsIdList = null;
		StopUnLockCountdown();
		base.OnClose();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_timer.AddTimer("update", OnUpdate);
	}

	public void OnRefreshData(List<int> shopIds)
	{
		m_mainGoodsIdList = new List<int>();
		foreach (KeyValuePair<int, TDShopPtMaingoods> item in TDBaseTable<TDShopPtMaingoodsTable, TDShopPtMaingoods, int>.GetInstance())
		{
			if (shopIds.Contains(item.Value.shopId) && OnCheckGoodCanShow(item.Value.showId, item.Value.shopId))
			{
				m_mainGoodsIdList.Add(item.Value.showId);
			}
		}
		m_curGoodsIndex = 0;
		OnRefreshMainGoods();
	}

	private bool OnCheckGoodCanShow(int goodId, int shopId)
	{
		TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goodId);
		TDShop data2 = TDBaseTable<TDShopTable, TDShop, int>.GetData(shopId);
		int timeId = ((data.timelimit > 0) ? data.timelimit : data2.timelimit);
		bool result = true;
		if (data.launchType == 1)
		{
			result = true;
		}
		else
		{
			bool flag = AzurWorld.CommonTimeManager.TryGetStartTime(timeId, out var startTime);
			bool flag2 = AzurWorld.CommonTimeManager.TryGetEndTime(timeId, out var endTime);
			if (flag & flag2)
			{
				double nowServer = TimeUtility.NowServer;
				result = nowServer >= (double)startTime && nowServer <= (double)endTime;
			}
		}
		return result;
	}

	private void RefreshPointList()
	{
		m_listActivityPoint.totalCount = m_mainGoodsIdList.Count;
		m_listActivityPoint.ReloadData();
	}

	private void OnListAddPoint(GameObject go, int index, bool isAnim)
	{
		CellActivityPoint cellActivityPoint = m_cellPoint.Spawn(go, index);
		m_listActivityPoint.SetTableComponent(bAdd: true, index, cellActivityPoint);
		bool flag = m_curGoodsIndex == index;
		cellActivityPoint.SetOn(flag);
	}

	public void OnRefreshMainGoods()
	{
		m_refreshMainGoodsTime = TimeUtility.NowServer;
		TDShopPtMaingoods data = TDBaseTable<TDShopPtMaingoodsTable, TDShopPtMaingoods, int>.GetData(m_mainGoodsIdList.get_Item(m_curGoodsIndex));
		TDShop data2 = TDBaseTable<TDShopTable, TDShop, int>.GetData(data.shopId);
		TDGoods data3 = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(data.goodsId);
		RewardData itemData = RewardUtil.GetFirstRewardData(data3.item);
		m_imgItemIcon.Value = RewardUtil.GetRewardIcon(itemData);
		m_itemId = itemData.itemId;
		m_itemType = itemData.itemType;
		m_activeItem.Value = false;
		m_activeHero.Value = false;
		m_modulePetCard = null;
		m_moduleSoulEssenceCard = null;
		if (m_itemType == 1)
		{
			m_dynamicMultiple.SetCurrentModule(null);
			m_activeHero.Value = true;
			string value = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(itemData.itemId).avatarTexture[1];
			m_imgHeroIcon.Value = value;
		}
		else if (m_itemType == 5)
		{
			m_dynamicMultiple.SetCurrentModule(this, "ModulePTPetCard", "UI/Pages/PetBox/modulePetCard.prefab", ELPrefabLoadType.ForceSync, (ModulePTPetCard uiModule) =>
			{
				RectTransform rectTransform = uiModule.gameObject.transform as RectTransform;
				if ((bool)rectTransform)
				{
					rectTransform.anchoredPosition3D = new Vector3(-864f, -254f, 0f);
				}
				m_modulePetCard = uiModule;
				m_modulePetCard.SetLimitMouseRange(limit: true, mouseRangeXMin, mouseRangeXMax, mouseRangeYMin, mouseRangeYMax);
				m_modulePetCard.OnRefreshData(itemData.itemId, 0);
			});
		}
		else if (m_itemType == 30)
		{
			m_dynamicMultiple.SetCurrentModule(this, "ModulePTPetCard", "UI/Pages/PetBox/modulePetCard.prefab", ELPrefabLoadType.ForceSync, (ModulePTPetCard uiModule) =>
			{
				RectTransform rectTransform = uiModule.gameObject.transform as RectTransform;
				if ((bool)rectTransform)
				{
					rectTransform.anchoredPosition3D = new Vector3(-864f, -254f, 0f);
				}
				m_modulePetCard = uiModule;
				m_modulePetCard.SetLimitMouseRange(limit: true, mouseRangeXMin, mouseRangeXMax, mouseRangeYMin, mouseRangeYMax);
				TDPetCustomized data4 = TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(itemData.itemId);
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				(num2, num3, num4) = TDPetCustomizedTable.ResolvePetCustomizedVariant(itemData.itemId);
				m_modulePetCard.OnRefreshData(data4.petId, num2, num3 > 0, num4 > 0);
			});
		}
		else if (m_itemType == 9)
		{
			m_dynamicMultiple.SetCurrentModule(this, "ModuleSoulEssenceCard", "UI/Pages/SoulEssence/moduleSoulEssenceCard.prefab", ELPrefabLoadType.ForceSync, (ModuleSoulEssenceCard uiModule) =>
			{
				uiModule.gameObject.SetActive(value: false);
				RectTransform rectTransform = uiModule.gameObject.transform as RectTransform;
				if ((bool)rectTransform)
				{
					rectTransform.anchoredPosition3D = new Vector3(124f, 0f, 0f);
					rectTransform.localScale = new Vector3(0.46f, 0.46f, 0.46f);
				}
				m_moduleSoulEssenceCard = uiModule;
				m_moduleSoulEssenceCard.SetLimitMouseRange(limit: true, mouseRangeXMin, mouseRangeXMax, mouseRangeYMin, mouseRangeYMax);
				m_moduleSoulEssenceCard.InitModule(itemData.itemId, isCanRotate: true, ModuleSoulEssenceCardType.Shop, () =>
				{
					uiModule.gameObject.SetActive(value: true);
				});
			});
		}
		else
		{
			m_dynamicMultiple.SetCurrentModule(null);
			m_activeItem.Value = true;
			m_imgItemIcon.Value = RewardUtil.GetRewardIcon(itemData);
			int rewardQuality = RewardUtil.GetRewardQuality(itemData);
			int num = 0;
			if (rewardQuality > 3)
			{
				num = 1;
			}
			m_imgItemBg.Value = "UI/Texture/PtShop/" + ItemQualityBgs[num] + ".png";
			m_petCardEffects.Value.SetEffectsByType(data3.shiningflashfx);
		}
		m_txtName.Value = data3.goodsName.value;
		RewardData costData = RewardUtil.GetCostData(data3.costId);
		m_txtCost.Value = costData.itemNum.ToString();
		m_imgCostIcon.Value = RewardUtil.GetRewardIcon(costData);
		bool isUnlock = true;
		_ = string.Empty;
		if (!string.IsNullOrEmpty(data2.unlockCondition))
		{
			isUnlock = WorldAdapter.CheckConditionIsComplete(data2.unlockCondition, isGroup: true);
			WorldAdapter.GetConditionTipDesc(data2.unlockCondition, isGroup: true);
		}
		OnCheckLockStatus(data3, data2, isUnlock, string.Empty);
		RefreshPointList();
		if (m_itemType == 1 || m_itemType == 5 || m_itemType == 30 || m_itemType == 9)
		{
			AudioManager.Play("Play_System_UI_StarShop_Card_Pop");
		}
		else
		{
			AudioManager.Play("Play_System_UI_StarShop_Good_Pop");
		}
	}

	private bool OnCheckLockStatus(TDGoods tdGoods, TDShop tdShop, bool isUnlock, string lockText)
	{
		string unlockDesc = lockText;
		ulong m_needCountDownTime = 0uL;
		bool isStageCountdown = false;
		int maxUnlockTime = GetMaxUnlockTime(tdGoods.timelimit, tdShop.timelimit);
		ulong startTime;
		ulong startTime3;
		if (!WorldAdapter.CheckConditionIsComplete(tdShop.unlockCondition, isGroup: true))
		{
			isUnlock = false;
			unlockDesc = GetRealUnlockDesc(tdShop, tdGoods);
		}
		else if (AzurWorld.CommonTimeManager.TryGetStartTime(tdShop.timelimit, out startTime) && (double)startTime > TimeUtility.NowServer)
		{
			isUnlock = false;
			m_needCountDownTime = startTime;
			isStageCountdown = true;
			unlockDesc = GetTimeUnlockTimeText(startTime);
		}
		else if (!string.IsNullOrEmpty(tdGoods.commonCondition))
		{
			isUnlock = WorldAdapter.CheckConditionIsComplete(tdGoods.commonCondition, isGroup: true);
			ulong startTime2;
			if (!isUnlock)
			{
				unlockDesc = GetRealUnlockDesc(tdShop, tdGoods);
			}
			else if (AzurWorld.CommonTimeManager.TryGetStartTime(maxUnlockTime, out startTime2) && (double)startTime2 > TimeUtility.NowServer)
			{
				m_needCountDownTime = startTime2;
				unlockDesc = GetTimeUnlockTimeText(m_needCountDownTime);
				isUnlock = false;
			}
		}
		else if (AzurWorld.CommonTimeManager.TryGetStartTime(maxUnlockTime, out startTime3) && (double)startTime3 > TimeUtility.NowServer)
		{
			isUnlock = false;
			m_needCountDownTime = startTime3;
			unlockDesc = GetTimeUnlockTimeText(m_needCountDownTime);
		}
		StopUnLockCountdown();
		OnRefreshUnlockDesc(unlockDesc);
		if (!isUnlock && m_needCountDownTime != 0)
		{
			m_unlockCountdownTimerId = TimerMgr.instance.Repeat((float _) =>
			{
				if (TimeUtility.NowServer >= (double)m_needCountDownTime)
				{
					StopUnLockCountdown();
					if (isStageCountdown)
					{
						OnCheckLockStatus(tdGoods, tdShop, isUnlock: true, lockText);
					}
					else
					{
						isUnlock = true;
						OnRefreshUnlockStatus(isUnlock);
					}
				}
				else
				{
					OnRefreshUnlockDesc(GetTimeUnlockTimeText(m_needCountDownTime));
				}
			}, 1f);
		}
		OnRefreshUnlockStatus(isUnlock);
		return isUnlock;
	}

	private string GetTimeUnlockTimeText(double endTime)
	{
		return StringTool.Format(TDWordsTable.GetValue("shop_ptgoods_unlock_timelimit"), TimeUtility.LeftCountdownShow(endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD));
	}

	private int GetMaxUnlockTime(int limitTime1, int limitTime2)
	{
		AzurWorld.CommonTimeManager.TryGetStartTime(limitTime1, out var startTime);
		AzurWorld.CommonTimeManager.TryGetStartTime(limitTime2, out var startTime2);
		if (startTime <= startTime2)
		{
			return limitTime2;
		}
		return limitTime1;
	}

	private string GetRealUnlockDesc(TDShop tdShop, TDGoods tdGoods)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(tdShop.unlockCondition))
		{
			if (!WorldAdapter.CheckConditionIsComplete(tdShop.unlockCondition, isGroup: true))
			{
				if (tdShop.unlockConditionDesc != null)
				{
					result = tdShop.unlockConditionDesc.value;
				}
			}
			else if (CheckUnlockDescValid(tdGoods.unlockDesc))
			{
				result = tdGoods.unlockDesc.get_Item(0).value;
			}
		}
		else if (CheckUnlockDescValid(tdGoods.unlockDesc))
		{
			result = tdGoods.unlockDesc.get_Item(0).value;
		}
		return result;
	}

	private bool CheckUnlockDescValid(List<LangString> unlockDesc)
	{
		if (unlockDesc != null && unlockDesc.Count > 0 && unlockDesc.get_Item(0).value != unlockDesc.get_Item(0).langKey.ToString())
		{
			return unlockDesc.get_Item(0).value != "-1";
		}
		return false;
	}

	protected void OnRefreshUnlockDesc(string unlockDesc)
	{
		m_txtLimit.Value = unlockDesc;
	}

	protected void OnRefreshUnlockStatus(bool isUnlock)
	{
		m_activeLockIcon.Value = !isUnlock;
	}

	private void StopUnLockCountdown()
	{
		if (m_unlockCountdownTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_unlockCountdownTimerId);
			m_unlockCountdownTimerId = -1;
		}
	}

	public void OnUpdate(float time)
	{
		if (m_mainGoodsIdList != null)
		{
			bool flag = UIManager.GetTopPage(EUIGroup.Stack) is PagePTShop;
			if ((!m_isDraging & flag) && m_refreshMainGoodsTime > 0.0 && TimeUtility.NowServer - m_refreshMainGoodsTime > (double)m_mainGoodsTrunTime)
			{
				HandleDragDelta(-1f);
			}
			if (m_modulePetCard != null && (m_itemType == 5 || m_itemType == 30))
			{
				m_modulePetCard.SetIsAbleRotation(flag);
			}
			if (m_moduleSoulEssenceCard != null)
			{
				m_moduleSoulEssenceCard.SetCanRotate(flag);
			}
		}
	}

	private void HandleDragDelta(float deltaX)
	{
		int num = m_curGoodsIndex;
		if (deltaX < 0f)
		{
			num = (m_curGoodsIndex + 1) % m_mainGoodsIdList.Count;
		}
		else if (deltaX > 0f)
		{
			num = m_curGoodsIndex - 1;
			if (num < 0)
			{
				num = m_mainGoodsIdList.Count - 1;
			}
		}
		if (num != m_curGoodsIndex)
		{
			m_curGoodsIndex = num;
			OnRefreshMainGoods();
			m_animShop.Rewind();
			m_animShop.Play("anim_ptshop_switch");
		}
	}

	private void OnDragBegin(Vector2 pos)
	{
		m_lastDragPos = pos;
		m_isDraging = true;
		m_isDataSwapped = false;
	}

	private void OnDrag(Vector2 pos)
	{
		if (!m_isDataSwapped)
		{
			HandleDragDelta((pos - m_lastDragPos).x);
			m_lastDragPos = pos;
			m_isDataSwapped = true;
		}
	}

	private void OnDragEnd(Vector2 pos)
	{
		HandleDragDelta((pos - m_lastDragPos).x);
		m_lastDragPos = pos;
		m_isDraging = false;
	}

	private void OnClickGoods()
	{
		if (!m_isDraging)
		{
			TDShopPtMaingoods data = TDBaseTable<TDShopPtMaingoodsTable, TDShopPtMaingoods, int>.GetData(m_mainGoodsIdList.get_Item(m_curGoodsIndex));
			ShopStore store = StoreManager.GetStore<ShopStore>();
			store.OpenNoneMallBuyTipModel(slotId: (int)store.GetShopItemSlotId(data.shopId, data.goodsId), shopId: data.shopId, goodsId: data.goodsId);
		}
	}

	private void OnClickSwitchLeft()
	{
		HandleDragDelta(1f);
	}

	private void OnClickSwitchRight()
	{
		HandleDragDelta(-1f);
	}
}
