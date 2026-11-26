using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Utility;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellHomeOrderItem : UIModule
{
	protected const string NAME = "name";

	protected const string ORDER_LEVEL = "orderLevel";

	protected const string REGION_ICON = "regionIcon";

	protected const string TXT_REPUTATION_NUM = "txtReputationNum";

	protected const string COLOR_TAG = "color_tag";

	protected const string GO_BUFF = "go_buff";

	protected LTextMeshProUGUIBinderWrap<string> m_name;

	protected LTextMeshProUGUIBinderWrap<string> m_orderLevel;

	protected LImageBinderWrap<string> m_regionIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtReputationNum;

	protected LImageBinderWrapColor m_colorTag;

	protected GameObjectBinderWrapBool m_goBuff;

	protected const string LIST_REWARD = "list_Reward";

	protected const string LIST_CONDITION = "list_Condition";

	protected const string BTN_REFRESH = "btnRefresh";

	protected const string BTN_SUBMIT = "btnSubmit";

	protected const string BTN_NOT_F_IT = "btnNotFIt";

	protected const string ANIMATION = "animation";

	protected const string LOOP_ANIMATION = "loop_animation";

	protected const string CANVAS_GROUP = "canvasGroup";

	protected const string NAV_BINDING = "nav_binding";

	protected const string BTN_GAMEPAD = "btn_gamepad";

	protected LList m_listReward;

	protected LList m_listCondition;

	protected LButton m_btnRefresh;

	protected LButton m_btnSubmit;

	protected RectTransform m_btnNotFIt;

	protected Animation m_animation;

	protected Animation m_loopAnimation;

	protected CanvasGroup m_canvasGroup;

	protected UINavigationBinding m_navBinding;

	protected LButton m_btnGamepad;

	private HomeExchangeOrderData m_data;

	private TableComponent<CellHomeOrderRewardItem> m_tableReward;

	private TableComponent<CellHomeOrderConditionItem> m_tableCondition;

	private List<RewardData> m_cacheRewards;

	private List<RewardData> m_cacheConditions;

	private bool m_hasMonthCard;

	private bool _isValid = true;

	public UINavigationBinding navBinding => m_navBinding;

	public uint Guid => m_data.guid;

	public LButton BtnGamepad => m_btnGamepad;

	public bool IsValid => _isValid;

	public override void BindComponent()
	{
		base.BindComponent();
		m_navBinding = bind.GetComponent<UINavigationBinding>("nav_binding");
		m_btnGamepad = bind.GetComponent<LButton>("btn_gamepad");
		m_listReward = bind.GetComponent<LList>("list_Reward");
		m_listCondition = bind.GetComponent<LList>("list_Condition");
		m_btnRefresh = bind.GetComponent<LButton>("btnRefresh");
		m_btnSubmit = bind.GetComponent<LButton>("btnSubmit");
		m_btnNotFIt = bind.GetComponent<RectTransform>("btnNotFIt");
		m_animation = bind.GetComponent<Animation>("animation");
		m_loopAnimation = bind.GetComponent<Animation>("loop_animation");
		m_canvasGroup = bind.GetComponent<CanvasGroup>("canvasGroup");
		m_name = new LTextMeshProUGUIBinderWrap<string>("name", bind);
		m_orderLevel = new LTextMeshProUGUIBinderWrap<string>("orderLevel", bind);
		m_regionIcon = new LImageBinderWrap<string>("regionIcon", bind);
		m_txtReputationNum = new LTextMeshProUGUIBinderWrap<string>("txtReputationNum", bind);
		m_colorTag = new LImageBinderWrapColor("color_tag", bind);
		m_goBuff = new GameObjectBinderWrapBool("go_buff", bind);
	}

	public override void Created()
	{
		m_tableReward = AddComponent<TableComponent<CellHomeOrderRewardItem>>();
		LList listReward = m_listReward;
		listReward.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listReward.onAddHandler, new Action<GameObject, int, bool>(OnList_AddReward));
		m_tableCondition = AddComponent<TableComponent<CellHomeOrderConditionItem>>();
		LList listCondition = m_listCondition;
		listCondition.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listCondition.onAddHandler, new Action<GameObject, int, bool>(OnList_AddCondition));
		m_btnRefresh.onClick.AddListener(OnRefreshOrder);
		m_btnSubmit.onClick.AddListener(OnSubmit);
		navBinding.runtimePageName = GetParentPageName();
		m_btnGamepad.onSelected.AddListener(OnSelectGamepad);
		m_btnGamepad.onDeselected.AddListener(OnDeselectGamepad);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_loopAnimation.get_Item("anim_home_order_item_normal_loop").time = Time.realtimeSinceStartup;
		m_loopAnimation.Play("anim_home_order_item_normal_loop");
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnGamepad.gameObject.ActiveTrans(isActive: false);
		AnimationState animationState = m_animation.get_Item("anim_home_order_item_sell");
		animationState.speed = 0f;
		animationState.time = 0f;
		m_animation.Play("anim_home_order_item_sell");
		m_animation.Sample();
		m_btnRefresh.ClearBindings();
		m_btnSubmit.ClearBindings();
		LList listReward = m_listReward;
		listReward.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listReward.onAddHandler, new Action<GameObject, int, bool>(OnList_AddReward));
		LList listCondition = m_listCondition;
		listCondition.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listCondition.onAddHandler, new Action<GameObject, int, bool>(OnList_AddCondition));
	}

	public void SetData(HomeExchangeOrderData data, bool isValid)
	{
		m_data = data;
		_isValid = isValid;
		if (!isValid)
		{
			m_animation.Stop();
			m_btnGamepad.gameObject.ActiveTrans(isActive: false);
			m_canvasGroup.alpha = 0f;
		}
		else
		{
			Refresh();
		}
	}

	public void Refresh()
	{
		m_name.Value = m_data.config.orderName.value;
		m_orderLevel.Value = TDWordsTable.Get($"ui_home_orderrarity_{Mathf.Clamp(m_data.config.orderLevel, 1, 3)}");
		TDGroups data = TDBaseTable<TDGroupsTable, TDGroups, int>.GetData(m_data.config.orderSignature);
		if (data.id != 0)
		{
			m_regionIcon.Value = data.orderIcon.GetValueOrDefault(0, "");
		}
		string text = "";
		if (ColorUtility.TryParseHtmlString(m_data.config.orderLevel switch
		{
			2 => "#8678a9", 
			3 => "#eda139", 
			_ => "#627dbe", 
		}, out var color))
		{
			m_colorTag.Value = color;
		}
		RewardData reputationInfo = m_data.GetReputationInfo();
		m_txtReputationNum.Value = $"{reputationInfo.itemNum}";
		if (m_cacheConditions != null)
		{
			AzurCollectionPool<List<RewardData>, RewardData>.Release(m_cacheConditions);
		}
		m_cacheConditions = m_data.GetConditionList();
		m_listCondition.totalCount = m_cacheConditions.Count;
		m_listCondition.ReloadData();
		m_hasMonthCard = StoreManager.GetStore<MonthCardStore>().GetHasMonthCard();
		if (m_cacheRewards != null)
		{
			AzurCollectionPool<List<RewardData>, RewardData>.Release(m_cacheRewards);
		}
		m_cacheRewards = m_data.GetRewardList(includeReputation: false);
		m_listReward.totalCount = m_cacheRewards.Count;
		m_listReward.ReloadData();
		HomeExchangeOrderData.OrderState orderState = m_data.orderState;
		m_goBuff.Value = m_hasMonthCard;
		m_btnSubmit.gameObject.ActiveTrans(orderState == HomeExchangeOrderData.OrderState.Finished);
		m_btnNotFIt.gameObject.ActiveTrans(orderState == HomeExchangeOrderData.OrderState.Unfinished);
		m_btnGamepad.gameObject.ActiveTrans(isActive: true);
	}

	private void OnList_AddReward(GameObject go, int index, bool isAnim)
	{
		CellHomeOrderRewardItem cellHomeOrderRewardItem = m_tableReward.Spawn(go, index);
		m_listReward.SetTableComponent(bAdd: true, index, cellHomeOrderRewardItem);
		cellHomeOrderRewardItem.Refresh(m_cacheRewards.get_Item(index), m_hasMonthCard);
	}

	private void OnList_AddCondition(GameObject go, int index, bool isAnim)
	{
		CellHomeOrderConditionItem cellHomeOrderConditionItem = m_tableCondition.Spawn(go, index);
		m_listCondition.SetTableComponent(bAdd: true, index, cellHomeOrderConditionItem);
		cellHomeOrderConditionItem.Refresh(m_cacheConditions.get_Item(index));
	}

	private void OnSubmit()
	{
		if (_isValid)
		{
			Emit(PageHomeExchangeOrder.E_Event.SubmitOrder, m_data.guid);
		}
	}

	private void OnRefreshOrder()
	{
		if (_isValid)
		{
			Emit(PageHomeExchangeOrder.E_Event.RefreshOrder, m_data.guid);
		}
	}

	public void PlayRefreshAnimation()
	{
		m_animation.Play("anim_home_order_item_fresh");
	}

	public void PlaySubmitAnimation()
	{
		AnimationState animationState = m_animation.get_Item("anim_home_order_item_sell");
		animationState.speed = 1f;
		animationState.time = 0f;
		m_animation.Play("anim_home_order_item_sell");
	}

	public override void Destroy()
	{
		m_btnGamepad.onSelected.RemoveListener(OnSelectGamepad);
		m_btnGamepad.onDeselected.RemoveListener(OnDeselectGamepad);
		base.Destroy();
	}

	private void OnSelectGamepad()
	{
		if (GetSourcePage() is PageHomeExchangeOrder pageHomeExchangeOrder)
		{
			pageHomeExchangeOrder.canSwitchToReward = _isValid;
		}
		if (_isValid)
		{
			navBinding.enabled = true;
			inputActionBinding.enabled = true;
		}
	}

	private void OnDeselectGamepad()
	{
		if (!UIPageAreaStateMachine.instance.isPushing)
		{
			navBinding.enabled = false;
			inputActionBinding.enabled = false;
		}
	}
}
