using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Azur.Gameplay.SortFilter;

public class ModuleSortFilterCSharp : UIModule, IModuleSortFilter
{
	protected const string GO_BUTTON = "go_button";

	protected const string GO_BAR = "go_bar";

	protected const string GO_DROPDOWN = "go_dropdown";

	protected const string TXT_DROPDOWN = "txt_dropdown";

	protected const string GO_DROPDOWN_CONTENT = "go_dropdownContent";

	protected const string GO_SORT_REVERSE_BTN = "go_sort_reverse_btn";

	protected const string IS_ON_ARROW = "isOn_arrow";

	protected const string TXT_BAR = "txt_bar";

	protected const string ON_CLICK_BUTTON = "onClick_button";

	protected const string ON_CLICK_BAR = "onClick_bar";

	protected const string ON_CLICK_DROPDOWN = "onClick_dropdown";

	protected const string ON_CLICK_REVERSE = "onClick_reverse";

	protected GameObjectBinderWrapBool m_goButton;

	protected GameObjectBinderWrapBool m_goBar;

	protected GameObjectBinderWrapBool m_goDropdown;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDropdown;

	protected GameObjectBinderWrapBool m_goDropdownContent;

	protected GameObjectBinderWrapBool m_goSortReverseBtn;

	protected LToggleBinderWrapBool m_isOnArrow;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBar;

	protected LButtonBinderWrap<UnityAction> m_onClickButton;

	protected LButtonBinderWrap<UnityAction> m_onClickBar;

	protected LButtonBinderWrap<UnityAction> m_onClickDropdown;

	protected LButtonBinderWrap<UnityAction> m_onClickReverse;

	protected const string LIST_OPTION = "list_option";

	protected const string ANI_BTN_FILTER = "ani_btn_filter";

	protected const string ANI_CONTENT = "ani_content";

	protected const string RECT_CONTENT = "rect_content";

	protected const string ANI_REVERSE_ICON = "ani_reverse_icon";

	protected LList m_listOption;

	protected Animator m_aniBtnFilter;

	protected Animation m_aniContent;

	protected RectTransform m_rectContent;

	protected Animation m_aniReverseIcon;

	private ESortFilterMode m_Mode;

	private int m_SystemFilterId;

	private int m_FilterStyle;

	private int m_SortStyle;

	private bool m_IsSortReverse;

	private bool m_DropDownShow;

	private List<int> m_SortKeyList = new List<int>();

	private Dictionary<int, List<int>> m_FilterKeyDic = new Dictionary<int, List<int>>();

	private Action<List<int>, bool> m_SortCallback;

	private Action<Dictionary<int, List<int>>> m_FilterCallback;

	private TableComponent<CellSortFilterDropdownCSharp> m_TableDropdown;

	private List<int> m_DropdownSortKeyIds = new List<int>();

	private List<int> m_DropdownFilterTypeIds = new List<int>();

	private List<int> m_DropdownFilterContentIds = new List<int>();

	private List<string> m_DropdownFilterNames = new List<string>();

	private TimerComponent timerComp;

	private ModuleFilterSortParams m_params;

	private bool m_selectedAscending;

	private int m_selectedSortKey = -1;

	private readonly List<SortOptionData> m_dropdownOptions = new List<SortOptionData>();

	private readonly List<CellSortFilterDropdownParams> m_dropdownDisplayList = new List<CellSortFilterDropdownParams>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_listOption = bind.GetComponent<LList>("list_option");
		m_aniBtnFilter = bind.GetComponent<Animator>("ani_btn_filter");
		m_aniContent = bind.GetComponent<Animation>("ani_content");
		m_rectContent = bind.GetComponent<RectTransform>("rect_content");
		m_aniReverseIcon = bind.GetComponent<Animation>("ani_reverse_icon");
		m_goButton = new GameObjectBinderWrapBool("go_button", bind);
		m_goBar = new GameObjectBinderWrapBool("go_bar", bind);
		m_goDropdown = new GameObjectBinderWrapBool("go_dropdown", bind);
		m_txtDropdown = new LTextMeshProUGUIBinderWrap<string>("txt_dropdown", bind);
		m_goDropdownContent = new GameObjectBinderWrapBool("go_dropdownContent", bind);
		m_goSortReverseBtn = new GameObjectBinderWrapBool("go_sort_reverse_btn", bind);
		m_isOnArrow = new LToggleBinderWrapBool("isOn_arrow", bind);
		m_txtBar = new LTextMeshProUGUIBinderWrap<string>("txt_bar", bind);
		m_onClickButton = new LButtonBinderWrap<UnityAction>("onClick_button", bind);
		m_onClickBar = new LButtonBinderWrap<UnityAction>("onClick_bar", bind);
		m_onClickDropdown = new LButtonBinderWrap<UnityAction>("onClick_dropdown", bind);
		m_onClickReverse = new LButtonBinderWrap<UnityAction>("onClick_reverse", bind);
	}

	public override void Created()
	{
		timerComp = AddComponent<TimerComponent>();
		m_TableDropdown = AddComponent<TableComponent<CellSortFilterDropdownCSharp>>();
		LList listOption = m_listOption;
		listOption.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listOption.onAddHandler, new Action<GameObject, int, bool>(OnAddDropdownCell));
		m_onClickButton.Add = OnClickButton;
		m_onClickBar.Add = OnClickBar;
		m_onClickDropdown.Add = OnClickDropdown;
		m_onClickReverse.Add = OnClickReverse;
	}

	public void SetData<T>(SortFilterInstance<T> instance)
	{
		m_Mode = ESortFilterMode.Config;
		SortFilterManager instance2 = SortFilterManager.Instance;
		m_SystemFilterId = instance.SystemFilterId;
		m_SortCallback = instance.SortCallback;
		m_FilterCallback = instance.FilterCallback;
		m_SortKeyList.Clear();
		if (instance.SortKeyList != null)
		{
			m_SortKeyList.AddRange(instance.SortKeyList);
		}
		m_FilterKeyDic.Clear();
		if (instance.FilterKeyDic != null)
		{
			foreach (KeyValuePair<int, List<int>> item in instance.FilterKeyDic)
			{
				m_FilterKeyDic.set_Item(item.Key, new List<int>(item.Value));
			}
		}
		m_IsSortReverse = instance.IsSortReverse;
		m_FilterStyle = instance2.GetFilterComponents(m_SystemFilterId);
		m_SortStyle = instance2.GetSortComponents(m_SystemFilterId);
		bool isReverseOpen = instance2.GetIsReverseOpen(m_SystemFilterId);
		if (m_FilterStyle == m_SortStyle && m_FilterStyle != 0)
		{
			MJLog.LogError("通用筛选组件filter与sort样式相同,暂不支持，请检查配置 systemFilterId:{0}", m_SystemFilterId, ELogModule.SortFilter);
		}
		SetStyleVisibility();
		m_goSortReverseBtn.Value = isReverseOpen;
		if (isReverseOpen && m_aniReverseIcon != null)
		{
			string text = (m_IsSortReverse ? "anim_btn_reverse_press_2" : "anim_btn_reverse_press_1");
			AnimationState animationState = m_aniReverseIcon.get_Item(text);
			if (animationState != null)
			{
				m_aniReverseIcon.Play(text);
				animationState.time = 0f;
				m_aniReverseIcon.Sample();
				m_aniReverseIcon.Stop();
				animationState.weight = 0f;
			}
		}
		if (m_SortStyle == 3 || m_FilterStyle == 3)
		{
			SetDropdownData();
			UpdateDropdownText();
			RefreshDropdownSelection();
		}
		if (m_aniBtnFilter != null)
		{
			bool value = ShowFilterAnim(m_FilterKeyDic);
			m_aniBtnFilter.SetBool("On", value);
		}
	}

	private void SetStyleVisibility()
	{
		m_goButton.Value = m_FilterStyle == 1 || m_SortStyle == 1;
		m_goBar.Value = m_FilterStyle == 2 || m_SortStyle == 2;
		m_goDropdown.Value = m_FilterStyle == 3 || m_SortStyle == 3;
		if (m_goBar.Value)
		{
			MJLog.LogError("TypeBar已废弃 请检查配置", ELogModule.SortFilter);
		}
	}

	private void SetDropdownData()
	{
		m_DropDownShow = false;
		m_goDropdownContent.Value = false;
		m_isOnArrow.Value = false;
		SortFilterManager instance = SortFilterManager.Instance;
		int totalCount = 0;
		if (m_SortStyle == 3)
		{
			m_DropdownSortKeyIds.Clear();
			List<List<int>> sortTypeGroups = instance.GetSortTypeGroups(m_SystemFilterId);
			if (sortTypeGroups != null)
			{
				foreach (List<int> item in sortTypeGroups)
				{
					if (item == null)
					{
						continue;
					}
					foreach (int item2 in item)
					{
						m_DropdownSortKeyIds.Add(item2);
					}
				}
			}
			totalCount = m_DropdownSortKeyIds.Count;
		}
		else if (m_FilterStyle == 3)
		{
			m_DropdownFilterTypeIds.Clear();
			m_DropdownFilterContentIds.Clear();
			m_DropdownFilterNames.Clear();
			List<List<int>> filterConfig = instance.GetFilterConfig(m_SystemFilterId);
			if (filterConfig != null)
			{
				foreach (List<int> item3 in filterConfig)
				{
					if (item3 == null || item3.Count == 0)
					{
						continue;
					}
					int num = item3.get_Item(0);
					List<int> filterContentTargetTDIdList = instance.GetFilterContentTargetTDIdList(num);
					if (filterContentTargetTDIdList != null)
					{
						for (int i = 0; i < filterContentTargetTDIdList.Count; i++)
						{
							int targetTDID = filterContentTargetTDIdList.get_Item(i);
							int filterOptionValue = instance.GetFilterOptionValue(num, targetTDID);
							string filterOptionName = instance.GetFilterOptionName(num, targetTDID);
							m_DropdownFilterTypeIds.Add(num);
							m_DropdownFilterContentIds.Add(filterOptionValue);
							m_DropdownFilterNames.Add(filterOptionName);
						}
					}
				}
			}
			totalCount = m_DropdownFilterTypeIds.Count;
		}
		m_listOption.totalCount = totalCount;
		m_listOption.ReloadData();
	}

	private void UpdateDropdownText()
	{
		if (m_SortStyle == 3)
		{
			int notDefaultFirstSortKey = SortFilterManager.Instance.GetNotDefaultFirstSortKey(m_SystemFilterId, m_SortKeyList);
			if (notDefaultFirstSortKey != 0)
			{
				m_txtDropdown.Value = SortFilterManager.Instance.GetSortTypeName(notDefaultFirstSortKey);
			}
		}
		else if (m_FilterStyle == 3)
		{
			RefreshDropdownSelection();
		}
	}

	public void HideDropdown()
	{
		if (m_DropDownShow)
		{
			CheckDropdownShow();
		}
	}

	private void CheckDropdownShow()
	{
		m_DropDownShow = !m_DropDownShow;
		m_isOnArrow.Value = m_DropDownShow;
		if (m_DropDownShow)
		{
			m_goDropdownContent.Value = true;
			if (m_aniContent != null)
			{
				m_aniContent.Stop();
				m_aniContent.Play("anim_filter_dropdown_menu_show");
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectContent);
			if (m_rectContent != null)
			{
				UIPageAreaStateMachine.instance.NotifyDropdownContentActive(m_rectContent.gameObject, isActive: true);
			}
			timerComp.AddTimerOnce("delayRebuildLayout", (float delta) =>
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectContent);
				if (m_rectContent != null)
				{
					UIPageAreaStateMachine.instance.NotifyDropdownContentActive(m_rectContent.gameObject, isActive: true);
				}
			}, 0.033f);
			return;
		}
		if (m_aniContent != null)
		{
			m_aniContent.Stop();
			m_aniContent.Play("anim_filter_dropdown_menu_hide");
		}
		timerComp.AddTimerOnce("hideContent", (float delta) =>
		{
			m_goDropdownContent.Value = false;
			if (m_rectContent != null)
			{
				UIPageAreaStateMachine.instance.NotifyDropdownContentActive(m_rectContent.gameObject, isActive: false);
			}
		}, 0.133f);
	}

	private void OnDropdownItemClick(int keyId)
	{
		if (!m_DropDownShow)
		{
			return;
		}
		CheckDropdownShow();
		if (m_SortStyle == 3)
		{
			SortFilterManager instance = SortFilterManager.Instance;
			List<int> list = new List<int>();
			List<int> solidSortKey = instance.GetSolidSortKey(m_SystemFilterId);
			if (solidSortKey != null)
			{
				list.AddRange(solidSortKey);
			}
			list.Add(keyId);
			List<int> subSortKey = instance.GetSubSortKey(m_SystemFilterId);
			if (subSortKey != null)
			{
				list.AddRange(subSortKey);
			}
			m_SortKeyList.Clear();
			m_SortKeyList.AddRange(list);
			RefreshDropdownSelection();
			m_SortCallback?.Invoke(m_SortKeyList, m_IsSortReverse);
		}
		else if (m_FilterStyle == 3)
		{
			m_FilterKeyDic.Clear();
			m_FilterKeyDic.set_Item(keyId, new List<int> { keyId });
			RefreshDropdownSelection();
			m_FilterCallback?.Invoke(m_FilterKeyDic);
			if (m_aniBtnFilter != null)
			{
				bool value = ShowFilterAnim(m_FilterKeyDic);
				m_aniBtnFilter.SetBool("On", value);
			}
		}
	}

	private void RefreshDropdownSelection()
	{
		if (m_SortStyle == 3)
		{
			int notDefaultFirstSortKey = SortFilterManager.Instance.GetNotDefaultFirstSortKey(m_SystemFilterId, m_SortKeyList);
			{
				foreach (KeyValuePair<GameObject, CellSortFilterDropdownCSharp> cell in m_TableDropdown.GetCells())
				{
					CellSortFilterDropdownCSharp value = cell.Value;
					bool flag = value.Key == notDefaultFirstSortKey;
					value.SetSelected(flag);
					if (flag)
					{
						m_txtDropdown.Value = SortFilterManager.Instance.GetSortTypeName(value.Key);
					}
				}
				return;
			}
		}
		if (m_FilterStyle != 3)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, CellSortFilterDropdownCSharp> cell2 in m_TableDropdown.GetCells())
		{
			CellSortFilterDropdownCSharp value2 = cell2.Value;
			bool flag2 = false;
			if (m_FilterKeyDic.TryGetValue(value2.Key, out var value3) && value3 != null && value3.Count > 0 && value3.get_Item(0) == value2.Key)
			{
				flag2 = true;
			}
			value2.SetSelected(flag2);
			if (flag2)
			{
				m_txtDropdown.Value = SortFilterManager.Instance.GetFilterOptionName(value2.Key, value2.Key);
			}
		}
	}

	private void OnAddDropdownCell(GameObject go, int index, bool isAnim)
	{
		CellSortFilterDropdownCSharp cellSortFilterDropdownCSharp = m_TableDropdown.Spawn(go, index);
		m_listOption.SetTableComponent(bAdd: true, index, cellSortFilterDropdownCSharp);
		if (m_Mode == ESortFilterMode.Custom)
		{
			if (index >= 0 && index < m_dropdownDisplayList.Count)
			{
				CellSortFilterDropdownParams cellSortFilterDropdownParams = m_dropdownDisplayList.get_Item(index);
				cellSortFilterDropdownParams.showLine = index < m_dropdownDisplayList.Count - 1;
				cellSortFilterDropdownCSharp.SetData(cellSortFilterDropdownParams);
			}
		}
		else if (m_SortStyle == 3)
		{
			if (index >= 0 && index < m_DropdownSortKeyIds.Count)
			{
				int num = m_DropdownSortKeyIds.get_Item(index);
				SortFilterManager instance = SortFilterManager.Instance;
				string sortTypeName = instance.GetSortTypeName(num);
				int notDefaultFirstSortKey = instance.GetNotDefaultFirstSortKey(m_SystemFilterId, m_SortKeyList);
				cellSortFilterDropdownCSharp.SetData(new CellSortFilterDropdownParams
				{
					key = num,
					name = sortTypeName,
					sel = (num == notDefaultFirstSortKey),
					showLine = (index < m_DropdownSortKeyIds.Count - 1),
					onClickSelect = OnDropdownItemClick
				});
			}
		}
		else if (m_FilterStyle == 3 && index >= 0 && index < m_DropdownFilterTypeIds.Count)
		{
			int num2 = m_DropdownFilterContentIds.get_Item(index);
			string name = m_DropdownFilterNames.get_Item(index);
			bool sel = false;
			int key = m_DropdownFilterTypeIds.get_Item(index);
			if (m_FilterKeyDic.TryGetValue(key, out var value) && value != null && value.Count > 0 && value.get_Item(0) == num2)
			{
				sel = true;
			}
			cellSortFilterDropdownCSharp.SetData(new CellSortFilterDropdownParams
			{
				key = num2,
				name = name,
				sel = sel,
				showLine = (index < m_DropdownFilterTypeIds.Count - 1),
				onClickSelect = OnDropdownItemClick
			});
		}
	}

	private void OnClickButton()
	{
		if (m_Mode == ESortFilterMode.Custom)
		{
			OnClickFilter();
		}
		else
		{
			OpenMultiplyPage(1);
		}
	}

	private void OnClickBar()
	{
		OpenMultiplyPage(2);
	}

	private void OnClickDropdown()
	{
		if (m_DropDownShow)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_General_Drop_Close");
		}
		else
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_General_Drop_Open");
		}
		CheckDropdownShow();
		m_params?.OnClickDropdown?.Invoke(m_DropDownShow);
	}

	private void OnClickReverse()
	{
		if (m_Mode == ESortFilterMode.Custom)
		{
			OnClickReverseCustom();
			return;
		}
		if (m_aniReverseIcon != null)
		{
			m_aniReverseIcon.Stop();
			if (m_IsSortReverse)
			{
				m_aniReverseIcon.Play("anim_btn_reverse_press_2");
			}
			else
			{
				m_aniReverseIcon.Play("anim_btn_reverse_press_1");
			}
		}
		m_IsSortReverse = !m_IsSortReverse;
		m_SortCallback?.Invoke(m_SortKeyList, m_IsSortReverse);
	}

	private void OpenMultiplyPage(int sortFilterStyle)
	{
		PageMultiplySortFilterOptions pageMultiplySortFilterOptions = ClassManager.Get<PageMultiplySortFilterOptions>();
		pageMultiplySortFilterOptions.SystemFilterId = m_SystemFilterId;
		if (m_FilterStyle == sortFilterStyle)
		{
			pageMultiplySortFilterOptions.SortOrFilter = 2;
			pageMultiplySortFilterOptions.FilterKeyDic = new Dictionary<int, List<int>>();
			foreach (KeyValuePair<int, List<int>> item in m_FilterKeyDic)
			{
				pageMultiplySortFilterOptions.FilterKeyDic.set_Item(item.Key, new List<int>(item.Value));
			}
			pageMultiplySortFilterOptions.FilterConfirmCallback = OnFilterConfirm;
		}
		else if (m_SortStyle == sortFilterStyle)
		{
			pageMultiplySortFilterOptions.SortOrFilter = 1;
			pageMultiplySortFilterOptions.SortKeyList = new List<int>(m_SortKeyList);
			pageMultiplySortFilterOptions.IsSortReverse = m_IsSortReverse;
			pageMultiplySortFilterOptions.SortConfirmCallback = OnSortConfirm;
		}
		UIManager.Open("pageMultiplySortFilterCSharp", pageMultiplySortFilterOptions);
	}

	private void OnSortConfirm(List<int> newSortKeyList)
	{
		m_SortKeyList.Clear();
		m_SortKeyList.AddRange(newSortKeyList);
		if (m_SortStyle == 3)
		{
			UpdateDropdownText();
			RefreshDropdownSelection();
		}
		m_SortCallback?.Invoke(m_SortKeyList, m_IsSortReverse);
		if (m_aniBtnFilter != null)
		{
			m_aniBtnFilter.SetBool("On", newSortKeyList.Count > 0);
		}
	}

	private void OnFilterConfirm(Dictionary<int, List<int>> newFilterKeyDic)
	{
		m_FilterKeyDic.Clear();
		foreach (KeyValuePair<int, List<int>> item in newFilterKeyDic)
		{
			m_FilterKeyDic.set_Item(item.Key, new List<int>(item.Value));
		}
		m_FilterCallback?.Invoke(m_FilterKeyDic);
		if (m_aniBtnFilter != null)
		{
			bool value = ShowFilterAnim(m_FilterKeyDic);
			m_aniBtnFilter.SetBool("On", value);
		}
	}

	public override void OnClose()
	{
		timerComp.ClearTimer();
		OnCloseCustom();
		base.OnClose();
	}

	private bool ShowFilterAnim(Dictionary<int, List<int>> filterKeyDic)
	{
		int num = 0;
		foreach (KeyValuePair<int, List<int>> item in filterKeyDic)
		{
			if (item.Key != 11)
			{
				num++;
				if (num > 0)
				{
					break;
				}
			}
		}
		return num > 0;
	}

	private void OnCloseCustom()
	{
		if (m_Mode == ESortFilterMode.Custom)
		{
			m_dropdownDisplayList.Clear();
			m_dropdownOptions.Clear();
		}
	}

	public void SetData(ModuleFilterSortParams data)
	{
		m_Mode = ESortFilterMode.Custom;
		m_params = data ?? new ModuleFilterSortParams();
		m_selectedAscending = m_params.selectedAscending;
		m_goButton.Value = m_params.bShowFilter;
		m_goBar.Value = false;
		m_goDropdown.Value = m_params.bShowDropDown;
		m_goSortReverseBtn.Value = m_params.bShowReverseButton;
		m_DropDownShow = false;
		m_goDropdownContent.Value = false;
		m_isOnArrow.Value = false;
		BuildDropdownOptions();
		RefreshDropdownList();
		RefreshSelectedText();
		RefreshSortReverseIconCustom();
		NotifySortRulesChanged();
	}

	public bool TrySetSortSelection(int key, bool notify = true)
	{
		if (!m_params.bShowDropDown)
		{
			return false;
		}
		int num = -1;
		for (int i = 0; i < m_dropdownOptions.Count; i++)
		{
			if (m_dropdownOptions.get_Item(i).key == key)
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			return false;
		}
		m_selectedSortKey = key;
		RefreshDropdownListActiveState();
		RefreshSelectedText();
		if (notify)
		{
			NotifySortRulesChanged();
		}
		return true;
	}

	private void BuildDropdownOptions()
	{
		m_dropdownOptions.Clear();
		m_selectedSortKey = -1;
		List<SortOptionData> list = null;
		if (m_params.bShowDropDown)
		{
			list = m_params.sortDropdownOptions;
		}
		else
		{
			_ = m_params.bShowFilter;
		}
		if (list == null || list.Count == 0)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			SortOptionData sortOptionData = list.get_Item(i);
			SortOptionData item = new SortOptionData
			{
				key = sortOptionData.key,
				name = (sortOptionData.name ?? string.Empty),
				icon = (sortOptionData.icon ?? string.Empty),
				showIcon = sortOptionData.showIcon,
				visible = sortOptionData.visible,
				isDefaultSelected = sortOptionData.isDefaultSelected,
				defaultAscending = sortOptionData.defaultAscending,
				sortBeforePrimary = sortOptionData.sortBeforePrimary
			};
			m_dropdownOptions.Add(item);
		}
		int num = -1;
		for (int j = 0; j < m_dropdownOptions.Count; j++)
		{
			if (m_dropdownOptions.get_Item(j).isDefaultSelected)
			{
				num = j;
				break;
			}
		}
		if (num < 0)
		{
			int num2 = 0;
			if (num2 < m_dropdownOptions.Count)
			{
				num = num2;
			}
		}
		if (num >= 0)
		{
			m_selectedSortKey = m_dropdownOptions.get_Item(num).key;
		}
	}

	private void RefreshDropdownList()
	{
		m_dropdownDisplayList.Clear();
		for (int i = 0; i < m_dropdownOptions.Count; i++)
		{
			SortOptionData sortOptionData = m_dropdownOptions.get_Item(i);
			if (sortOptionData.visible)
			{
				m_dropdownDisplayList.Add(new CellSortFilterDropdownParams
				{
					key = sortOptionData.key,
					name = sortOptionData.name,
					sel = (sortOptionData.key == m_selectedSortKey),
					onClickSelect = OnSelectDropdown
				});
			}
		}
		m_listOption.totalCount = m_dropdownDisplayList.Count;
		m_listOption.ReloadData();
	}

	private void RefreshDropdownListActiveState()
	{
		for (int i = 0; i < m_dropdownDisplayList.Count; i++)
		{
			m_dropdownDisplayList.get_Item(i).sel = m_dropdownDisplayList.get_Item(i).key == m_selectedSortKey;
		}
		m_listOption.totalCount = m_dropdownDisplayList.Count;
		m_listOption.ReloadData();
	}

	private void RefreshSelectedText()
	{
		if (m_params == null)
		{
			return;
		}
		string value = m_params.dropdownText ?? string.Empty;
		for (int i = 0; i < m_dropdownOptions.Count; i++)
		{
			SortOptionData sortOptionData = m_dropdownOptions.get_Item(i);
			if (sortOptionData.key == m_selectedSortKey)
			{
				value = sortOptionData.name;
				break;
			}
		}
		m_txtDropdown.Value = value;
	}

	private void OnSelectDropdown(int key)
	{
		if (m_DropDownShow)
		{
			CheckDropdownShow();
			if (m_params.bShowDropDown)
			{
				TrySetSortSelection(key);
			}
		}
	}

	private void OnClickFilter()
	{
		m_params?.OnClickFilter?.Invoke();
	}

	private void OnClickReverseCustom()
	{
		m_selectedAscending = !m_selectedAscending;
		RefreshSortReverseIconCustom();
		NotifySortRulesChanged();
	}

	private void RefreshSortReverseIconCustom()
	{
		if (!(m_aniReverseIcon == null))
		{
			if (m_selectedAscending)
			{
				m_aniReverseIcon.Play("anim_btn_reverse_press_1");
			}
			else
			{
				m_aniReverseIcon.Play("anim_btn_reverse_press_2");
			}
		}
	}

	private void NotifySortRulesChanged()
	{
		if (m_params != null && m_params.bShowDropDown && m_params.onSortRulesChanged != null)
		{
			List<FilterSortRuleData> obj = BuildOrderedSortRules();
			m_params.onSortRulesChanged(obj);
		}
	}

	public List<FilterSortRuleData> GetOrderedSortRules()
	{
		return BuildOrderedSortRules();
	}

	private List<FilterSortRuleData> BuildOrderedSortRules()
	{
		List<FilterSortRuleData> list = new List<FilterSortRuleData>(m_dropdownOptions.Count);
		if (m_dropdownOptions.Count == 0)
		{
			return list;
		}
		List<int> list2 = new List<int>(m_dropdownOptions.Count);
		bool flag = false;
		for (int i = 0; i < m_dropdownOptions.Count; i++)
		{
			if (m_dropdownOptions.get_Item(i).key == m_selectedSortKey)
			{
				flag = true;
				break;
			}
		}
		bool flag2 = false;
		if (flag && m_selectedSortKey >= 0 && TryGetSortOption(m_selectedSortKey, out var opt))
		{
			flag2 = opt.sortBeforePrimary;
		}
		for (int j = 0; j < m_dropdownOptions.Count; j++)
		{
			SortOptionData sortOptionData = m_dropdownOptions.get_Item(j);
			if (sortOptionData.sortBeforePrimary)
			{
				list2.Add(sortOptionData.key);
			}
		}
		if (flag && m_selectedSortKey >= 0 && !flag2)
		{
			list2.Add(m_selectedSortKey);
		}
		for (int k = 0; k < m_dropdownOptions.Count; k++)
		{
			SortOptionData sortOptionData2 = m_dropdownOptions.get_Item(k);
			int key = sortOptionData2.key;
			if (!sortOptionData2.sortBeforePrimary && (!flag || key != m_selectedSortKey))
			{
				list2.Add(key);
			}
		}
		for (int l = 0; l < list2.Count; l++)
		{
			int num = list2.get_Item(l);
			bool isPrimary = flag && num == m_selectedSortKey;
			bool ruleAscending = GetRuleAscending(num, isPrimary);
			list.Add(new FilterSortRuleData
			{
				key = num,
				isAscending = ruleAscending
			});
		}
		return list;
	}

	private bool TryGetSortOption(int key, out SortOptionData opt)
	{
		for (int i = 0; i < m_dropdownOptions.Count; i++)
		{
			if (m_dropdownOptions.get_Item(i).key == key)
			{
				opt = m_dropdownOptions.get_Item(i);
				return true;
			}
		}
		opt = null;
		return false;
	}

	private bool GetRuleAscending(int key, bool isPrimary)
	{
		if (isPrimary)
		{
			return m_selectedAscending;
		}
		if (TryGetSortOption(key, out var opt) && opt.sortBeforePrimary)
		{
			return opt.defaultAscending;
		}
		return false;
	}

	public static int CompareRuleChain<T>(T a, T b, IReadOnlyList<FilterSortRuleData> rules, Func<T, T, int, bool, int> compareKey)
	{
		if (rules == null || rules.Count == 0)
		{
			return 0;
		}
		for (int i = 0; i < rules.Count; i++)
		{
			FilterSortRuleData filterSortRuleData = rules.get_Item(i);
			int num = compareKey(a, b, filterSortRuleData.key, filterSortRuleData.isAscending);
			if (num != 0)
			{
				return num;
			}
		}
		return 0;
	}

	public static int CompareInt(int va, int vb, bool ascending)
	{
		if (ascending)
		{
			return va.CompareTo(vb);
		}
		return vb.CompareTo(va);
	}

	public static int CompareLong(long va, long vb, bool ascending)
	{
		if (ascending)
		{
			return va.CompareTo(vb);
		}
		return vb.CompareTo(va);
	}
}
