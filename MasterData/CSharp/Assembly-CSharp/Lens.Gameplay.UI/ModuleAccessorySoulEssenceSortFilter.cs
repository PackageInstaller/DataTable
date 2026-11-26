using System;
using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleAccessorySoulEssenceSortFilter : UIModule
{
	protected const string TOGGLE_SORT_FILTER = "toggle_sortFilter";

	protected const string CELL_FILTER_1 = "cell_filter_1";

	protected const string CELL_FILTER_2 = "cell_filter_2";

	protected const string CELL_FILTER_3 = "cell_filter_3";

	protected const string CELL_FILTER_4 = "cell_filter_4";

	protected const string MODULE_FILTER = "module_filter";

	protected const string TXT_BAR_NAME = "txt_bar_name";

	protected const string ON_CLICK_REVERSE = "on_click_reverse";

	protected const string ACTIVE_FORBIT = "active_forbit";

	protected const string ACTIVE_DROPDOWN = "active_dropdown";

	protected const string ON_CLICK_BAR = "on_click_bar";

	protected const string ON_CLICK_CLOSE = "on_click_close";

	protected const string ON_CLICK_DROPDOWN = "on_click_dropdown";

	protected const string TXT_DROPDOWN_TITLE = "txt_dropdown_title";

	protected const string ACTIVE_FILTER = "active_filter";

	protected const string ACTIVE_QUALITY_OPTION = "active_quality_option";

	protected const string GO_FILTERLIST = "go_filterlist";

	protected const string GO_FILTER_NO_NODE = "go_filterNoNode";

	protected const string TXT_FILTER_RECOMMEND_TIPS = "txt_filterRecommendTips";

	protected const string GO_TIPS_NODE = "go_tipsNode";

	protected const string BTN_FILTER_RECOMMEND_CLOSE_TIPS = "btn_filterRecommendCloseTips";

	protected const string BTN_FILTER_NO = "btn_filter_no";

	protected const string TOGGLE_IS_ON = "toggle_is_on";

	protected const string TXT_DES = "txt_des";

	protected LToggleBinderWrap<UnityAction<bool>> m_toggleSortFilter;

	protected UIBindingBinderWrap<CellSortFilterOption> m_cellFilter1;

	protected UIBindingBinderWrap<CellSortFilterOption> m_cellFilter2;

	protected UIBindingBinderWrap<CellSortFilterOption> m_cellFilter3;

	protected UIBindingBinderWrap<CellSortFilterOption> m_cellFilter4;

	protected UIBindingBinderWrap<ModuleAccessorySmeltingSortFilter> m_moduleFilter;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBarName;

	protected LButtonBinderWrap<UnityAction> m_onClickReverse;

	protected GameObjectBinderWrapBool m_activeForbit;

	protected GameObjectBinderWrapBool m_activeDropdown;

	protected LButtonBinderWrap<UnityAction> m_onClickBar;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LButtonBinderWrap<UnityAction> m_onClickDropdown;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDropdownTitle;

	protected GameObjectBinderWrapBool m_activeFilter;

	protected GameObjectBinderWrapBool m_activeQualityOption;

	protected GameObjectBinderWrapBool m_goFilterlist;

	protected GameObjectBinderWrapBool m_goFilterNoNode;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFilterRecommendTips;

	protected GameObjectBinderWrapBool m_goTipsNode;

	protected LButtonBinderWrap<UnityAction> m_btnFilterRecommendCloseTips;

	protected LButtonBinderWrap<UnityAction> m_btnFilterNo;

	protected LToggleBinderWrapBool m_toggleIsOn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDes;

	protected const string M_DROPDOWN_PROP = "m_DropdownProp";

	protected const string IMG_REVERSE_ANIM = "imgReverseAnim";

	protected const string ANIM_TIPSNODE = "animTipsNode";

	protected const string ANIM_CHAINPLAYERr = "animationChainPlayer";

	protected RectTransform m_mDropdownProp;

	protected Animation m_imgReverseAnim;

	protected Animation m_animTipsNode;

	protected LAnimationChainPlayer m_animationChainPlayer;

	private const string TipsOpenAnim = "anim_moduleAccessorySoulEssenceSortFilter_open";

	private const string TipsCloseAnim = "anim_moduleAccessorySoulEssenceSortFilter_close";

	private Action<EAccessorySoulEssenceSortOrder> m_onSortRuleChanged;

	private Action m_onReverseChanged;

	private Action m_onOpenFilter;

	private Action m_onClickRecommendCloseTips;

	private Action m_onClickFilterNo;

	private Action m_onRecommendToggleOff;

	private Action<HashSet<long>> m_onFilterRuleChanged;

	private bool m_selectedAscending;

	private bool m_isInitializingFilter;

	private EAccessorySoulEssenceSortOrder m_accessorySortOrder = EAccessorySoulEssenceSortOrder.recommend;

	private EAccessorySoulEssenceSortOrder m_soulEssenceSortOrder = EAccessorySoulEssenceSortOrder.recommend;

	private bool m_isSoulEseenceType;

	private EAccessorySoulEssenceSortOrder m_currentSortOrder
	{
		get
		{
			if (!m_isSoulEseenceType)
			{
				return m_accessorySortOrder;
			}
			return m_soulEssenceSortOrder;
		}
		set
		{
			if (m_isSoulEseenceType)
			{
				m_soulEssenceSortOrder = value;
			}
			else
			{
				m_accessorySortOrder = value;
			}
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_mDropdownProp = bind.GetComponent<RectTransform>("m_DropdownProp");
		m_imgReverseAnim = bind.GetComponent<Animation>("imgReverseAnim");
		m_animTipsNode = bind.GetComponent<Animation>("animTipsNode");
		m_animationChainPlayer = bind.GetComponent<LAnimationChainPlayer>("animationChainPlayer");
		m_toggleSortFilter = new LToggleBinderWrap<UnityAction<bool>>("toggle_sortFilter", bind);
		m_cellFilter1 = new UIBindingBinderWrap<CellSortFilterOption>("cell_filter_1", bind, this);
		m_cellFilter2 = new UIBindingBinderWrap<CellSortFilterOption>("cell_filter_2", bind, this);
		m_cellFilter3 = new UIBindingBinderWrap<CellSortFilterOption>("cell_filter_3", bind, this);
		m_cellFilter4 = new UIBindingBinderWrap<CellSortFilterOption>("cell_filter_4", bind, this);
		m_moduleFilter = new UIBindingBinderWrap<ModuleAccessorySmeltingSortFilter>("module_filter", bind, this);
		m_txtBarName = new LTextMeshProUGUIBinderWrap<string>("txt_bar_name", bind);
		m_onClickReverse = new LButtonBinderWrap<UnityAction>("on_click_reverse", bind);
		m_activeForbit = new GameObjectBinderWrapBool("active_forbit", bind);
		m_activeDropdown = new GameObjectBinderWrapBool("active_dropdown", bind);
		m_onClickBar = new LButtonBinderWrap<UnityAction>("on_click_bar", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("on_click_close", bind);
		m_onClickDropdown = new LButtonBinderWrap<UnityAction>("on_click_dropdown", bind);
		m_txtDropdownTitle = new LTextMeshProUGUIBinderWrap<string>("txt_dropdown_title", bind);
		m_activeFilter = new GameObjectBinderWrapBool("active_filter", bind);
		m_activeQualityOption = new GameObjectBinderWrapBool("active_quality_option", bind);
		m_goFilterlist = new GameObjectBinderWrapBool("go_filterlist", bind);
		m_goFilterNoNode = new GameObjectBinderWrapBool("go_filterNoNode", bind);
		m_txtFilterRecommendTips = new LTextMeshProUGUIBinderWrap<string>("txt_filterRecommendTips", bind);
		m_goTipsNode = new GameObjectBinderWrapBool("go_tipsNode", bind);
		m_btnFilterRecommendCloseTips = new LButtonBinderWrap<UnityAction>("btn_filterRecommendCloseTips", bind);
		m_btnFilterNo = new LButtonBinderWrap<UnityAction>("btn_filter_no", bind);
		m_toggleIsOn = new LToggleBinderWrapBool("toggle_is_on", bind);
		m_txtDes = new LTextMeshProUGUIBinderWrap<string>("txt_des", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellFilter1.Dispose();
		m_cellFilter2.Dispose();
		m_cellFilter3.Dispose();
		m_cellFilter4.Dispose();
		m_moduleFilter.Dispose();
	}

	public override void Created()
	{
		m_onClickReverse.Add = _OnClickReverse;
		m_onClickBar.Add = _OnClickBar;
		m_onClickDropdown.Add = _OnClickBar;
		m_onClickClose.Add = _OnClickClose;
		m_btnFilterRecommendCloseTips.Add = _OnClickRecommendCloseTips;
		m_btnFilterNo.Add = _OnClickFilterNo;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		_InitModule();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_onClickReverse.Remove = _OnClickReverse;
		m_onClickBar.Remove = _OnClickBar;
		m_onClickDropdown.Remove = _OnClickBar;
		m_onClickClose.Remove = _OnClickClose;
		m_btnFilterRecommendCloseTips.Remove = _OnClickRecommendCloseTips;
		m_btnFilterNo.Remove = _OnClickFilterNo;
	}

	public void SetOnSortRuleChanged(Action<EAccessorySoulEssenceSortOrder> onSortRuleChanged, Action onReverseChanged, Action<HashSet<long>> onFilterRuleChanged, Action onOpenFilter, Action onClickRecommendCloseTips, Action onRecommendToggleOff = null)
	{
		m_onSortRuleChanged = onSortRuleChanged;
		m_onReverseChanged = onReverseChanged;
		m_onFilterRuleChanged = onFilterRuleChanged;
		m_onOpenFilter = onOpenFilter;
		m_onClickRecommendCloseTips = onClickRecommendCloseTips;
		m_onRecommendToggleOff = onRecommendToggleOff;
		m_moduleFilter.Value.InitClickAction(m_onOpenFilter);
	}

	public void SetIsSoulEssenceType(bool isSoulEssence)
	{
		m_activeFilter.Value = !isSoulEssence;
		m_isSoulEseenceType = isSoulEssence;
		m_activeQualityOption.Value = !isSoulEssence;
		_RefreshModule();
	}

	private void _InitModule()
	{
		m_toggleSortFilter.Add = OnRecommendToggle;
		m_cellFilter1.Value.SetOptionData(EAccessorySoulEssenceSortOrder.rarity, _OnSortRuleChanged);
		m_cellFilter2.Value.SetOptionData(EAccessorySoulEssenceSortOrder.level, _OnSortRuleChanged);
		m_cellFilter3.Value.SetOptionData(EAccessorySoulEssenceSortOrder.grade, _OnSortRuleChanged);
		m_cellFilter4.Value.SetOptionData(EAccessorySoulEssenceSortOrder.quality, _OnSortRuleChanged);
		_RefreshModule();
	}

	public void OnSetFilterOption(ModuleAccessorySmeltingSortFilterOption _option)
	{
		ModuleAccessorySmeltingSortFilterOption moduleAccessorySmeltingSortFilterOption = new ModuleAccessorySmeltingSortFilterOption
		{
			OnFilterSortResultChanged = OnSortFilterResultChanged,
			DefaultSelectedMap = _option?.DefaultSelectedMap
		};
		m_isInitializingFilter = true;
		m_moduleFilter.Value.SetOptions(moduleAccessorySmeltingSortFilterOption);
		List<AccessoryEquipmentFilterItem> list = new List<AccessoryEquipmentFilterItem>();
		foreach (KeyValuePair<int, AccessoryManager.AccessoryItem> item in AzurWorld.AccessoryMgr.getHeroAccessory())
		{
			list.Add(new AccessoryEquipmentFilterItem
			{
				guid = item.Key,
				itemId = item.Value.accessoryId
			});
		}
		m_moduleFilter.Value.SetItemList(list, notify: false);
		m_isInitializingFilter = false;
	}

	public void OnPublicClearFilter()
	{
		m_moduleFilter.Value.ClearAllSelected();
	}

	public void OnCloseFilterTips()
	{
		m_moduleFilter.Value.OnClick_Hide();
	}

	public void OnSetTipsNodeState(bool state, string content)
	{
		m_animationChainPlayer.StopPlay();
		if (state)
		{
			m_txtFilterRecommendTips.Value = content;
			if (!m_goFilterNoNode.Value)
			{
				m_goTipsNode.Value = true;
				m_goFilterNoNode.Value = true;
				TryPlayTipsAnimation("anim_moduleAccessorySoulEssenceSortFilter_open");
			}
		}
		else
		{
			TryPlayTipsAnimation("anim_moduleAccessorySoulEssenceSortFilter_close", () =>
			{
				m_goTipsNode.Value = false;
				m_goFilterNoNode.Value = false;
				m_txtFilterRecommendTips.Value = content;
			});
		}
	}

	private void TryPlayTipsAnimation(string animationName, Action onComplete = null)
	{
		if (!(m_animTipsNode == null) && !m_animationChainPlayer.IsPlaying())
		{
			m_animTipsNode.Stop();
			AnimPlay root = new AnimPlay(m_animTipsNode, animationName, 0f, onComplete);
			m_animationChainPlayer.PlayAnimChain(root);
		}
	}

	private void _RefreshModule()
	{
		m_toggleIsOn.Value = m_currentSortOrder == EAccessorySoulEssenceSortOrder.recommend;
		m_cellFilter1.Value.SetActiveSortType(m_currentSortOrder);
		m_cellFilter2.Value.SetActiveSortType(m_currentSortOrder);
		m_cellFilter3.Value.SetActiveSortType(m_currentSortOrder);
		m_cellFilter4.Value.SetActiveSortType(m_currentSortOrder);
		m_activeForbit.Value = m_currentSortOrder == EAccessorySoulEssenceSortOrder.recommend;
		m_goFilterlist.Value = m_currentSortOrder != EAccessorySoulEssenceSortOrder.recommend;
		m_txtBarName.Value = TDWordsTable.GetValue((m_currentSortOrder == EAccessorySoulEssenceSortOrder.recommend && m_isSoulEseenceType) ? "ui_accessory_filter_text_6" : $"ui_accessory_filter_text_{(int)m_currentSortOrder}");
		m_txtDes.Value = TDWordsTable.GetValue(m_isSoulEseenceType ? "ui_soulessence_order_text" : "ui_accessory_order_text");
		m_txtDropdownTitle.Value = m_txtBarName.Value;
	}

	private void RefreshSortReverseIcon()
	{
		if (!(m_imgReverseAnim == null))
		{
			if (m_selectedAscending)
			{
				m_imgReverseAnim.Play("anim_btn_reverse_press_1");
			}
			else
			{
				m_imgReverseAnim.Play("anim_btn_reverse_press_2");
			}
		}
	}

	private void OnRecommendToggle(bool isOn)
	{
		_OnSortRuleChanged(EAccessorySoulEssenceSortOrder.recommend);
		if (!isOn)
		{
			m_onRecommendToggleOff?.Invoke();
		}
	}

	private void _OnSortRuleChanged(EAccessorySoulEssenceSortOrder targetOrder)
	{
		if (m_currentSortOrder == targetOrder && targetOrder == EAccessorySoulEssenceSortOrder.recommend)
		{
			m_currentSortOrder = EAccessorySoulEssenceSortOrder.rarity;
		}
		else
		{
			if ((m_currentSortOrder != targetOrder && m_currentSortOrder == EAccessorySoulEssenceSortOrder.recommend) || m_currentSortOrder == targetOrder)
			{
				return;
			}
			m_currentSortOrder = targetOrder;
		}
		_RefreshModule();
		m_onSortRuleChanged?.Invoke(m_currentSortOrder);
	}

	private void _OnClickReverse()
	{
		m_onReverseChanged?.Invoke();
		m_selectedAscending = !m_selectedAscending;
		RefreshSortReverseIcon();
	}

	private void _OnClickBar()
	{
		SetDropDownActive(!m_activeDropdown.Value);
	}

	private void _OnClickClose()
	{
		SetDropDownActive(active: false);
	}

	private void _OnClickRecommendCloseTips()
	{
		m_onClickRecommendCloseTips?.Invoke();
	}

	private void _OnClickFilterNo()
	{
	}

	private void SetDropDownActive(bool active)
	{
		if (active != m_activeDropdown.Value)
		{
			AudioManager.Play(active ? "Play_SFX_System_UI_General_Drop_Open" : "Play_SFX_System_UI_General_Drop_Close");
		}
		m_activeDropdown.Value = active;
		if (!active)
		{
			_RefreshModule();
		}
		UIPageAreaStateMachine.instance.NotifyDropdownContentActive(m_mDropdownProp.gameObject, active);
		if (active && GetParentPage() is PageAccessorySoulEssenceEquipment pageAccessorySoulEssenceEquipment)
		{
			pageAccessorySoulEssenceEquipment.ResetListNavAreas();
		}
	}

	private void OnSortFilterResultChanged(List<ModuleAccessorySmeltingSortFilter.IItemInputData> fliterData)
	{
		if (!m_isInitializingFilter)
		{
			m_onFilterRuleChanged?.Invoke(fliterData.Select((ModuleAccessorySmeltingSortFilter.IItemInputData x) => x.GetGuid()).ToHashSet());
		}
	}
}
