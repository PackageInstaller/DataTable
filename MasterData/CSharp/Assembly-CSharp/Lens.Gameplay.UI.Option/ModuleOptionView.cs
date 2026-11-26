using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Setting;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Option;

public class ModuleOptionView : UIModule
{
	private enum OptionRowType
	{
		Title,
		Item
	}

	private sealed class OptionCandidate
	{
		public TDOptionData Config;

		public SettingItemBase SettingItem;

		public bool? IsVisible;

		public int VisibilityRequestVersion;

		public UnityAction VisibilityHandler;
	}

	private sealed class OptionSection
	{
		public TDOptionData TitleConfig;

		public readonly List<OptionCandidate> Candidates = new List<OptionCandidate>();
	}

	private sealed class OptionRow
	{
		public OptionRowType Type;

		public TDOptionData Config;

		public float ContentHeight;

		public float LayoutHeight;
	}

	private sealed class ScrollAnchor
	{
		public int RowIndex;

		public OptionRowType Type;

		public int ConfigId;
	}

	private const string VIEW_LIST = "viewList";

	private const string GO_DROP_DOWN = "goDropDown";

	private const string ON_CLICK_CLOSE_DROP_DOWN = "onClickCloseDropDown";

	private const string CONTENT_ANIMATION = "contentAnimation";

	private LTableViewBinderWrapTable m_viewList;

	private GameObjectBinderWrapBool m_goDropDown;

	private LButtonBinderWrap<UnityAction> m_onClickCloseDropDown;

	private Animation m_contentAnimation;

	private TableComponent<ModuleOptionSubView> m_optionTitleTable;

	private TableComponent<CellSetItem> m_optionItemTable;

	private const string VIEWPORT = "viewport";

	private RectTransform m_viewport;

	private const string OPTION_SUB_TITLE_REUSE_IDENTIFIER = "OptionSubTitle";

	private const string OPTION_ITEM_REUSE_IDENTIFIER = "OptionItem";

	private const string CONTENT_ENTER_ANIMATION = "anim_option_sub_in";

	private const string CONTENT_HIDE_ANIMATION = "anim_option_sub_hide";

	private const float TITLE_ROW_LAYOUT_HEIGHT = 69f;

	private const float OPTION_ITEM_CONTENT_HEIGHT = 81f;

	private const float IMAGE_SET_ITEM_CONTENT_HEIGHT = 360f;

	private const float GAMECONTROLLER_CONTENT_HEIGHT = 650f;

	private const float OPTION_ITEM_SPACING = 10.87f;

	private const float SECTION_SPACING = 23.39f;

	internal const int GAMEPAD_START_INDEX = 10;

	private const int CONTROL_GAMEPAD_SECTION = 4;

	private Action m_onInitialLayoutComplete;

	private readonly List<OptionSection> m_sections = new List<OptionSection>();

	private readonly List<OptionRow> m_rows = new List<OptionRow>();

	private readonly Dictionary<int, int> m_settingRowIndexes = new Dictionary<int, int>();

	private int m_dataVersion;

	private bool m_waitingForInitialVisibility;

	private bool m_waitingForTableRefresh;

	private bool m_rowsReady;

	private TimerComponent timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_viewport = bind.GetComponent<RectTransform>("viewport");
		m_viewList = new LTableViewBinderWrapTable("viewList", bind);
		m_goDropDown = new GameObjectBinderWrapBool("goDropDown", bind);
		m_onClickCloseDropDown = new LButtonBinderWrap<UnityAction>("onClickCloseDropDown", bind);
		m_contentAnimation = bind.GetComponent<Animation>("contentAnimation");
		m_optionTitleTable = AddComponent<TableComponent<ModuleOptionSubView>>();
		m_optionItemTable = AddComponent<TableComponent<CellSetItem>>();
	}

	public override void UnBindComponent()
	{
		if (m_viewList?.Value != null)
		{
			LTableView value = m_viewList.Value;
			value.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(value.refreshCellsFinish, new RefreshCellsFinish(OnTableRefreshCellsFinish));
			LTableView value2 = m_viewList.Value;
			value2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Remove(value2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnTableCellUnuse));
			m_viewList.Dispose();
		}
		base.UnBindComponent();
	}

	public override void Created()
	{
		timer = AddComponent<TimerComponent>();
		m_viewList.SetOnAddAction(OnTableCellAdd);
		m_viewList.ReuseIdentifier(GetReuseIdentifier);
		LTableView value = m_viewList.Value;
		value.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(value.refreshCellsFinish, new RefreshCellsFinish(OnTableRefreshCellsFinish));
		LTableView value2 = m_viewList.Value;
		value2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(value2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnTableCellUnuse));
		EventAdapter<ESetItemEvent>.GetInstance().RegisterEvent(ESetItemEvent.OpenDropDown, OnOpenDropDown);
		EventAdapter<ESetItemEvent>.GetInstance().RegisterEvent(ESetItemEvent.CloseDropDown, OnCloseDropDown);
		m_onClickCloseDropDown.Add = OnClickCloseDropDown;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_dataVersion++;
		m_onInitialLayoutComplete = null;
		ClearTabData();
		EventAdapter<ESetItemEvent>.GetInstance().UnregisterEvent(ESetItemEvent.OpenDropDown, OnOpenDropDown);
		EventAdapter<ESetItemEvent>.GetInstance().UnregisterEvent(ESetItemEvent.CloseDropDown, OnCloseDropDown);
		UIPageAreaStateMachine.instance.RemoveKeyListener(GetParentPageName(), "Default", EInputKeyType.EGamepadUI_Triangle, OnEventOpenRouletteEdit);
	}

	public void SetType(int type, SortedDictionary<int, List<TDOptionData>> optionDataBySection)
	{
		UIPageAreaStateMachine.instance.RemoveKeyListener(GetParentPageName(), "Default", EInputKeyType.EGamepadUI_Triangle, OnEventOpenRouletteEdit);
		m_dataVersion++;
		ClearTabData();
		m_waitingForInitialVisibility = true;
		PlayContentHideAnimation();
		timer.RemoveTimer("showAni");
		timer.AddTimerOnce("showAni", (float f) =>
		{
			PlayContentEnterAnimation();
		}, 0.066f);
		m_viewList.Count = 0;
		RegisterKeycodeShortcut(type);
		BuildCandidates(type, optionDataBySection);
		RequestInitialVisibility();
		UpdateViewportBottomInset(type);
	}

	private void ClearTabData()
	{
		ClearVisibilityListeners();
		m_sections.Clear();
		m_rows.Clear();
		m_settingRowIndexes.Clear();
		m_waitingForInitialVisibility = false;
		m_waitingForTableRefresh = false;
		m_rowsReady = false;
	}

	private void RegisterKeycodeShortcut(int type)
	{
		if (type == 2 && ControllerRouletteCommon.IsControllerRouletteEditable())
		{
			UIPageAreaStateMachine.instance.AddKeyListener(GetParentPageName(), "Default", EInputKeyType.EGamepadUI_Triangle, OnEventOpenRouletteEdit);
		}
	}

	private void UpdateViewportBottomInset(int type)
	{
		float y = ((type == 7) ? 22f : 31.15f);
		m_viewport.offsetMin = new Vector2(0f, y);
	}

	private void BuildCandidates(int type, SortedDictionary<int, List<TDOptionData>> optionDataBySection)
	{
		if (optionDataBySection == null)
		{
			return;
		}
		foreach (KeyValuePair<int, List<TDOptionData>> item in optionDataBySection)
		{
			if (ShouldHideSectionForControlScheme(type, item.Key, InputManager.IsEnableGamePad))
			{
				continue;
			}
			OptionSection optionSection = new OptionSection();
			foreach (TDOptionData item2 in item.Value)
			{
				SettingItemBase settingData = GameSettingManager.GetSettingData((SettingType)item2.id);
				if (settingData != null)
				{
					if (optionSection.Candidates.Count == 0)
					{
						optionSection.TitleConfig = item2;
					}
					OptionCandidate optionCandidate = new OptionCandidate
					{
						Config = item2,
						SettingItem = settingData
					};
					optionSection.Candidates.Add(optionCandidate);
					ObserveSetting(optionCandidate);
				}
			}
			if (optionSection.Candidates.Count != 0)
			{
				m_sections.Add(optionSection);
			}
		}
	}

	internal static bool ShouldHideSectionForControlScheme(int type, int sectionType, bool isGamepad)
	{
		switch (type)
		{
		case 1:
			if (sectionType == 4)
			{
				return !isGamepad;
			}
			return false;
		default:
			return false;
		case 2:
			if (!isGamepad)
			{
				return sectionType >= 10;
			}
			return sectionType < 10;
		}
	}

	private void ObserveSetting(OptionCandidate candidate)
	{
		candidate.VisibilityHandler = () =>
		{
			RequestCandidateVisibility(candidate);
		};
		candidate.SettingItem.RefreshUIHandler.AddListener(candidate.VisibilityHandler);
	}

	private void ClearVisibilityListeners()
	{
		foreach (OptionSection section in m_sections)
		{
			foreach (OptionCandidate candidate in section.Candidates)
			{
				if (candidate.VisibilityHandler != null)
				{
					candidate.SettingItem?.RefreshUIHandler.RemoveListener(candidate.VisibilityHandler);
				}
				candidate.VisibilityHandler = null;
			}
		}
	}

	private void RequestInitialVisibility()
	{
		if (m_sections.Count == 0)
		{
			m_waitingForInitialVisibility = false;
			CommitRows(forceReload: true);
			return;
		}
		foreach (OptionSection section in m_sections)
		{
			foreach (OptionCandidate candidate in section.Candidates)
			{
				RequestCandidateVisibility(candidate);
			}
		}
	}

	private void RequestCandidateVisibility(OptionCandidate candidate)
	{
		if (candidate?.SettingItem == null)
		{
			return;
		}
		int dataVersion = m_dataVersion;
		int requestVersion = ++candidate.VisibilityRequestVersion;
		candidate.SettingItem.GetCanShowAsync((bool canShow) =>
		{
			if (dataVersion == m_dataVersion && requestVersion == candidate.VisibilityRequestVersion)
			{
				bool flag = RuntimeConfigurationManager.IsRuntimePolicyActive() && GameSettingManager.IsSettingHiddenByPolicy(candidate.SettingItem.settingType);
				bool flag2 = canShow && !flag;
				bool flag3 = !candidate.IsVisible.HasValue || candidate.IsVisible.Value != flag2;
				candidate.IsVisible = flag2;
				if (m_waitingForInitialVisibility)
				{
					if (AreAllCandidateVisibilitiesReady())
					{
						m_waitingForInitialVisibility = false;
						CommitRows(forceReload: true);
					}
				}
				else if (flag3)
				{
					CommitRows(forceReload: false);
				}
			}
		});
	}

	private bool AreAllCandidateVisibilitiesReady()
	{
		foreach (OptionSection section in m_sections)
		{
			foreach (OptionCandidate candidate in section.Candidates)
			{
				if (!candidate.IsVisible.HasValue)
				{
					return false;
				}
			}
		}
		return true;
	}

	private void CommitRows(bool forceReload)
	{
		ScrollAnchor scrollAnchor = (forceReload ? null : GetCurrentScrollAnchor());
		List<OptionRow> list = BuildRows();
		if (!forceReload && AreRowsEqual(list, m_rows))
		{
			return;
		}
		if (!forceReload && list.Count > 0 && TryApplyRowDelta(list))
		{
			RebuildSettingRowIndexes();
			return;
		}
		m_rows.Clear();
		m_rows.AddRange(list);
		RebuildSettingRowIndexes();
		if (m_rows.Count == 0)
		{
			m_viewList.Count = 0;
			m_waitingForTableRefresh = false;
			m_rowsReady = true;
			TryInvokeInitialLayoutComplete();
		}
		else
		{
			m_waitingForTableRefresh = true;
			m_viewList.Value.totalCount = m_rows.Count;
			m_viewList.Value.ReloadData(FindScrollAnchorIndex(scrollAnchor));
		}
	}

	private bool TryApplyRowDelta(List<OptionRow> rows)
	{
		LTableView lTableView = m_viewList?.Value;
		if (!m_rowsReady || lTableView == null || lTableView.IsDuringRefreshing || lTableView.totalCount != m_rows.Count)
		{
			return false;
		}
		int i;
		for (i = 0; i < m_rows.Count && i < rows.Count && IsSameRow(m_rows.get_Item(i), rows.get_Item(i)); i++)
		{
		}
		int num = m_rows.Count - 1;
		int num2 = rows.Count - 1;
		while (num >= i && num2 >= i && IsSameRow(m_rows.get_Item(num), rows.get_Item(num2)))
		{
			num--;
			num2--;
		}
		for (int num3 = num; num3 >= i; num3--)
		{
			m_rows.RemoveAt(num3);
			if (!lTableView.RemoveItemByIndex(num3))
			{
				return false;
			}
		}
		for (int j = i; j <= num2; j++)
		{
			m_rows.Insert(j, rows.get_Item(j));
			if (!lTableView.AddItemByIndex(j, scrollToItem: false))
			{
				return false;
			}
		}
		return true;
	}

	private void RebuildSettingRowIndexes()
	{
		m_settingRowIndexes.Clear();
		for (int i = 0; i < m_rows.Count; i++)
		{
			OptionRow optionRow = m_rows.get_Item(i);
			if (optionRow.Type == OptionRowType.Item)
			{
				m_settingRowIndexes.set_Item(optionRow.Config.id, i);
			}
		}
	}

	private ScrollAnchor GetCurrentScrollAnchor()
	{
		if (!m_rowsReady || m_viewList?.Value == null || m_viewList.Value.usingCells.Count == 0)
		{
			return null;
		}
		int snapIndex = m_viewList.Value.GetSnapIndex();
		if (snapIndex < 0 || snapIndex >= m_rows.Count)
		{
			return null;
		}
		OptionRow optionRow = m_rows.get_Item(snapIndex);
		return new ScrollAnchor
		{
			RowIndex = snapIndex,
			Type = optionRow.Type,
			ConfigId = optionRow.Config.id
		};
	}

	private int FindScrollAnchorIndex(ScrollAnchor scrollAnchor)
	{
		if (scrollAnchor == null)
		{
			return 0;
		}
		for (int i = 0; i < m_rows.Count; i++)
		{
			OptionRow optionRow = m_rows.get_Item(i);
			if (optionRow.Type == scrollAnchor.Type && optionRow.Config.id == scrollAnchor.ConfigId)
			{
				return i;
			}
		}
		return Mathf.Clamp(scrollAnchor.RowIndex, 0, m_rows.Count - 1);
	}

	private List<OptionRow> BuildRows()
	{
		List<OptionRow> list = new List<OptionRow>();
		List<OptionSection> list2 = new List<OptionSection>();
		foreach (OptionSection section in m_sections)
		{
			bool flag = false;
			foreach (OptionCandidate candidate in section.Candidates)
			{
				if (candidate.IsVisible == true)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				list2.Add(section);
			}
		}
		for (int i = 0; i < list2.Count; i++)
		{
			OptionSection optionSection = list2.get_Item(i);
			list.Add(new OptionRow
			{
				Type = OptionRowType.Title,
				Config = optionSection.TitleConfig,
				LayoutHeight = 69f
			});
			int num = 0;
			foreach (OptionCandidate candidate2 in optionSection.Candidates)
			{
				if (candidate2.IsVisible == true)
				{
					num++;
				}
			}
			int num2 = 0;
			foreach (OptionCandidate candidate3 in optionSection.Candidates)
			{
				if (candidate3.IsVisible == true)
				{
					num2++;
					float itemContentHeight = GetItemContentHeight(candidate3.Config);
					list.Add(new OptionRow
					{
						Type = OptionRowType.Item,
						Config = candidate3.Config,
						ContentHeight = itemContentHeight,
						LayoutHeight = GetItemLayoutHeight(itemContentHeight, num2 == num, i == list2.Count - 1)
					});
				}
			}
		}
		return list;
	}

	private static float GetItemContentHeight(TDOptionData config)
	{
		if (config.optionType == 12)
		{
			return 650f;
		}
		if (config.optionType != 9)
		{
			return 81f;
		}
		return 360f;
	}

	private static float GetItemLayoutHeight(float contentHeight, bool isLastInSection, bool isLastSection)
	{
		float num;
		if (isLastInSection)
		{
			num = (isLastSection ? 0f : 23.39f);
		}
		else
		{
			num = 10.87f;
		}
		return contentHeight + num;
	}

	private static bool AreRowsEqual(List<OptionRow> lhs, List<OptionRow> rhs)
	{
		if (lhs.Count != rhs.Count)
		{
			return false;
		}
		for (int i = 0; i < lhs.Count; i++)
		{
			if (!IsSameRow(lhs.get_Item(i), rhs.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	private static bool IsSameRow(OptionRow lhs, OptionRow rhs)
	{
		if (lhs.Type == rhs.Type && lhs.Config.id == rhs.Config.id)
		{
			return Mathf.Approximately(lhs.LayoutHeight, rhs.LayoutHeight);
		}
		return false;
	}

	private string GetReuseIdentifier(int rowIndex)
	{
		if (rowIndex < 0 || rowIndex >= m_rows.Count)
		{
			return null;
		}
		if (m_rows.get_Item(rowIndex).Type != OptionRowType.Title)
		{
			return "OptionItem";
		}
		return "OptionSubTitle";
	}

	private void OnTableCellAdd(GameObject obj, int rowIndex, bool isStart, string reuseIdentifier)
	{
		if (rowIndex < 0 || rowIndex >= m_rows.Count)
		{
			return;
		}
		OptionRow optionRow = m_rows.get_Item(rowIndex);
		if (!(reuseIdentifier == "OptionSubTitle"))
		{
			if (reuseIdentifier == "OptionItem")
			{
				CellSetItem cellSetItem = m_optionItemTable.Spawn(obj, rowIndex);
				cellSetItem.SetLayoutHeight(optionRow.LayoutHeight, optionRow.ContentHeight);
				cellSetItem.InitConfigId(optionRow.Config.id, obj.GetComponent<LTableViewCell>(), m_viewList.Value);
			}
		}
		else
		{
			m_optionTitleTable.Spawn(obj, rowIndex).SetData(optionRow.Config);
		}
	}

	private void OnTableRefreshCellsFinish()
	{
		if (m_waitingForTableRefresh)
		{
			m_waitingForTableRefresh = false;
			m_rowsReady = true;
			TryInvokeInitialLayoutComplete();
		}
	}

	private void PlayContentEnterAnimation()
	{
		if (!(m_contentAnimation == null) && !(m_contentAnimation.GetClip("anim_option_sub_in") == null))
		{
			m_contentAnimation.Rewind();
			m_contentAnimation.Play("anim_option_sub_in");
		}
	}

	private void PlayContentHideAnimation()
	{
		if (!(m_contentAnimation == null) && !(m_contentAnimation.GetClip("anim_option_sub_hide") == null))
		{
			m_contentAnimation.Rewind();
			m_contentAnimation.Play("anim_option_sub_hide");
		}
	}

	private void OnTableCellUnuse(LTableViewCell tableCell)
	{
		if (!(tableCell == null) && !(tableCell.reuseIdentifier != "OptionItem") && m_optionItemTable.GetCells().TryGetValue(tableCell.gameObject, out var value))
		{
			value.PrepareForReuse();
		}
	}

	public void SetInitialLayoutCompleteAction(Action onComplete)
	{
		m_onInitialLayoutComplete = onComplete;
		TryInvokeInitialLayoutComplete();
	}

	private void TryInvokeInitialLayoutComplete()
	{
		if (m_onInitialLayoutComplete != null && m_rowsReady)
		{
			Action onInitialLayoutComplete = m_onInitialLayoutComplete;
			m_onInitialLayoutComplete = null;
			onInitialLayoutComplete();
		}
	}

	public bool ScrollToSetting(int settingId)
	{
		if (!m_settingRowIndexes.TryGetValue(settingId, out var value))
		{
			return false;
		}
		m_viewList.Value.ScrollToCellImmediate(value, LScrollRect.SnapAlign.Start);
		return true;
	}

	private void OnOpenDropDown(ESetItemEvent e, VarList v)
	{
		m_goDropDown.Value = true;
	}

	private void OnClickCloseDropDown()
	{
		m_goDropDown.Value = false;
		EventAdapter<ESetItemEvent>.GetInstance().DispatchEvent(ESetItemEvent.CloseDropDown);
	}

	private void OnCloseDropDown(ESetItemEvent e, VarList v)
	{
		m_goDropDown.Value = false;
	}

	private void OnEventOpenRouletteEdit(bool isPress)
	{
		UIManager.Open<PageControllerEditQuickRoulette>();
	}
}
