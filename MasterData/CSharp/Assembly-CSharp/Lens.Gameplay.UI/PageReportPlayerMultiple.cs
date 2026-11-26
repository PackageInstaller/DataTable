using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageReportPlayerMultiple")]
public class PageReportPlayerMultiple : Page
{
	protected const string ON_CLICK_CLOSE = "onClick_close";

	protected const string ON_CLICK_CONFIRM = "onClick_confirm";

	protected const string ON_CLICK_BG = "onClick_bg";

	protected const string BG_UNSELECT = "bgUnselect";

	protected const string BG_SELECT = "bgSelect";

	protected const string BTN_CANCEL = "btn_cancel";

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LButtonBinderWrap<UnityAction> m_onClickConfirm;

	protected LButtonBinderWrap<UnityAction> m_onClickBg;

	protected GameObjectBinderWrapBool m_bgUnselect;

	protected GameObjectBinderWrapBool m_bgSelect;

	protected LButtonBinderWrap<UnityAction> m_btnCancel;

	protected const string INPUT_TEXT = "InputText";

	protected const string LIST_REASONS_TAB_GROUP = "ListReasonsTabGroup";

	protected const string LIST_REPORT_PLAYERS_TAB_GROUP = "ListReportPlayersTabGroup";

	protected const string LIST_REPORT_PLAYERS = "ListReportPlayers";

	protected const string LIST_REASONS = "ListReasons";

	protected LTMPInputField m_inputText;

	protected LTabGroup m_listReasonsTabGroup;

	protected LTabGroup m_listReportPlayersTabGroup;

	protected LList m_listReportPlayers;

	protected LList m_listReasons;

	private const string REPORT_REASON_EMPTY_TIP_KEY = "notice_complain_01";

	private const string REPORT_OBJECT_EMPTY_TIP_KEY = "notice_complain_03";

	private static readonly int SelectAnimatorParameter = Animator.StringToHash("select");

	private readonly List<int> m_reasonEntryIds = new List<int>();

	private readonly HashSet<int> m_selectedReportPlayerIndices = new HashSet<int>();

	private PageReportParams m_params;

	private TableComponent<CellReportItem> m_reasonTable;

	private int m_currentIndex;

	private int m_limit;

	public override void BindComponent()
	{
		base.BindComponent();
		m_inputText = bind.GetComponent<LTMPInputField>("InputText");
		m_listReasonsTabGroup = bind.GetComponent<LTabGroup>("ListReasonsTabGroup");
		m_listReportPlayersTabGroup = bind.GetComponent<LTabGroup>("ListReportPlayersTabGroup");
		m_listReportPlayers = bind.GetComponent<LList>("ListReportPlayers");
		m_listReasons = bind.GetComponent<LList>("ListReasons");
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_onClickConfirm = new LButtonBinderWrap<UnityAction>("onClick_confirm", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClick_bg", bind);
		m_bgUnselect = new GameObjectBinderWrapBool("bgUnselect", bind);
		m_bgSelect = new GameObjectBinderWrapBool("bgSelect", bind);
		m_btnCancel = new LButtonBinderWrap<UnityAction>("btn_cancel", bind);
	}

	public override void Created()
	{
		m_reasonTable = AddComponent<TableComponent<CellReportItem>>();
		LList listReasons = m_listReasons;
		listReasons.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listReasons.onAddHandler, new Action<GameObject, int, bool>(OnAddReasonCell));
		LList listReportPlayers = m_listReportPlayers;
		listReportPlayers.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listReportPlayers.onAddHandler, new Action<GameObject, int, bool>(OnAddReportPlayerCell));
		RefreshPage();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_onClickClose.Add = OnClickClose;
		m_onClickConfirm.Add = OnClickConfirm;
		m_onClickBg.Add = OnClickClose;
		m_btnCancel.Add = OnClickClose;
		m_listReasonsTabGroup.onSelectTabId.AddListener(OnSelectReason);
		m_inputText.onValueChanged.AddListener(OnValueChangedInput);
		RefreshPage();
	}

	public override void OnClose()
	{
		m_listReasonsTabGroup.onSelectTabId.RemoveListener(OnSelectReason);
		m_inputText.onValueChanged.RemoveListener(OnValueChangedInput);
		m_onClickClose.Remove = OnClickClose;
		m_onClickConfirm.Remove = OnClickConfirm;
		m_onClickBg.Remove = OnClickClose;
		base.OnClose();
	}

	public override void Destroy()
	{
		LList listReportPlayers = m_listReportPlayers;
		listReportPlayers.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listReportPlayers.onAddHandler, new Action<GameObject, int, bool>(OnAddReportPlayerCell));
		LList listReasons = m_listReasons;
		listReasons.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listReasons.onAddHandler, new Action<GameObject, int, bool>(OnAddReasonCell));
		m_reasonEntryIds.Clear();
		m_selectedReportPlayerIndices.Clear();
		base.Destroy();
	}

	private void RefreshPage()
	{
		m_params = options as PageReportParams;
		if (m_params == null)
		{
			m_params = new PageReportParams
			{
				ReportType = EComplainType.Rogue
			};
		}
		m_reasonEntryIds.Clear();
		PageReportPlayerSingle.FillReasonEntryIds(m_reasonEntryIds, m_params.ReportType);
		m_currentIndex = -1;
		m_listReasonsTabGroup.SelectItemById(m_currentIndex, notify: false);
		InitReportPlayerSelection();
		RefreshInputText();
		m_listReasons.totalCount = m_reasonEntryIds.Count;
		m_listReasons.ReloadData();
		m_listReportPlayers.totalCount = m_params.ReportObjects.Count;
		m_listReportPlayers.ReloadData();
	}

	private void OnAddReasonCell(GameObject go, int index, bool isReload)
	{
		if (index >= 0 && index < m_reasonEntryIds.Count)
		{
			m_reasonTable.Spawn(go, index).SetData(m_reasonEntryIds.get_Item(index));
		}
	}

	private void OnAddReportPlayerCell(GameObject go, int index, bool isReload)
	{
		if (index >= 0 && index < m_params.ReportObjects.Count)
		{
			TMP_Text[] componentsInChildren = go.GetComponentsInChildren<TMP_Text>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].text = m_params.ReportObjects.get_Item(index);
			}
			LButton component = go.GetComponent<LButton>();
			LTabItem tabItem = go.GetComponentInChildren<LTabItem>(includeInactive: true);
			Animator animator = go.GetComponent<Animator>();
			tabItem.id = index;
			tabItem.Group = null;
			component.onClick.RemoveAllListeners();
			component.onClick.AddListener(() =>
			{
				OnSelectReportPlayer(index, tabItem, animator);
			});
			SetReportPlayerSelected(tabItem, animator, m_selectedReportPlayerIndices.Contains(index));
		}
	}

	private void OnSelectReason(int reasonId)
	{
		m_currentIndex = reasonId;
	}

	private void InitReportPlayerSelection()
	{
		m_selectedReportPlayerIndices.Clear();
	}

	private void OnSelectReportPlayer(int index, LTabItem tabItem, Animator animator)
	{
		bool isSelected;
		if (m_selectedReportPlayerIndices.Contains(index))
		{
			m_selectedReportPlayerIndices.Remove(index);
			isSelected = false;
		}
		else
		{
			m_selectedReportPlayerIndices.Add(index);
			isSelected = true;
		}
		SetReportPlayerSelected(tabItem, animator, isSelected);
	}

	private static void SetReportPlayerSelected(LTabItem tabItem, Animator animator, bool isSelected)
	{
		tabItem.SetIsOn(isSelected, notify: false);
		animator.SetBool(SelectAnimatorParameter, isSelected);
	}

	private void OnClickConfirm()
	{
		if (m_params == null)
		{
			return;
		}
		if (m_selectedReportPlayerIndices.Count <= 0)
		{
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("notice_complain_03"));
			return;
		}
		if (m_currentIndex < 0)
		{
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("notice_complain_01"));
			return;
		}
		ReportStore store = ReportStore.GetStore();
		if (store.IsReportInCooldown(m_params.ReportType))
		{
			store.ShowReportCooldownTip();
			return;
		}
		RefreshSelectedReportObjects();
		m_params.ReportText = m_inputText.text;
		m_params.ReportEntryId = (uint)m_currentIndex;
		m_params.ReportReason = GetCurrentReason();
		store.ReqReportOnPlayers(m_params, OnReportResponse);
	}

	private void OnClickClose()
	{
		m_params?.CloseCallback?.Invoke();
		UIManager.Close("PageReportPlayerMultiple");
	}

	private void OnReportResponse(int errorCode)
	{
		if (errorCode == 0)
		{
			ReportStore.GetStore().RecordReportSuccess(m_params.ReportType);
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("tips_report_success"));
			UIManager.Close("PageReportPlayerMultiple");
			PageReportPlayerSingle.DispatchAntiCheatReports(m_params);
		}
	}

	private string GetCurrentReason()
	{
		return PageReportPlayerSingle.GetReasonName(m_currentIndex);
	}

	private void RefreshSelectedReportObjects()
	{
		List<string> list = new List<string>();
		List<uint> list2 = new List<uint>();
		for (int i = 0; i < m_params.ReportObjects.Count; i++)
		{
			if (m_selectedReportPlayerIndices.Contains(i))
			{
				list.Add(m_params.ReportObjects.get_Item(i));
				if (i < m_params.PlayerIds.Count)
				{
					list2.Add(m_params.PlayerIds.get_Item(i));
				}
			}
		}
		m_params.ReportObjects.Clear();
		m_params.ReportObjects.AddRange(list);
		m_params.PlayerIds.Clear();
		m_params.PlayerIds.AddRange(list2);
	}

	private void RefreshInputText()
	{
		m_inputText.text = string.Empty;
		m_limit = ReportStore.GetReportDescLimit();
		SetPlaceholder(StringTool.Format(TDWordsTable.GetValue("notice_report_default"), m_limit));
		m_bgSelect.Value = false;
		m_bgUnselect.Value = true;
	}

	private void SetPlaceholder(string placeHolder)
	{
		if (m_inputText.placeholder is TMP_Text tMP_Text)
		{
			tMP_Text.text = placeHolder ?? string.Empty;
		}
	}

	private void OnValueChangedInput(string value)
	{
		string text = value ?? string.Empty;
		if (m_limit > 0 && text.Length > m_limit)
		{
			m_inputText.text = text.Substring(0, m_limit);
			return;
		}
		bool flag = !string.IsNullOrEmpty(m_inputText.text);
		m_bgSelect.Value = flag;
		m_bgUnselect.Value = !flag;
	}
}
