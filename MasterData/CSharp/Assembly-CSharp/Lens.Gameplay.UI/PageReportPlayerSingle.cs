using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageReportPlayerSingle")]
public class PageReportPlayerSingle : Page, IEscSystem, IUISystem, IModuleEventSystem<EModuleCommonTipEvent>
{
	protected const string ON_VALUE_CHANGED_RENAME_INPUT = "onValueChanged_renameInput";

	protected const string MODULE_REPORTER_REASON = "module_reporterReason";

	protected const string CUR_TAB_ID = "curTabID";

	protected const string ON_SELECT_TAB = "onSelect_tab";

	protected const string TXT_RENAME_PLACE_HOLDER = "txt_renamePlaceHolder";

	protected const string GO_SELECT_BG = "go_selectBg";

	protected const string GO_UNSELECT_BG = "go_unselectBg";

	protected LTMPInputFieldBinderWrap<UnityAction<string>> m_onValueChangedRenameInput;

	protected LListBinderModuleWrap<CellReportItem> m_moduleReporterReason;

	protected LTabGroupBinderWrapInt m_curTabID;

	protected LListBinderModuleWrap<CellReportItem> m_onSelectTab;

	protected LListBinderModuleWrap<CellReportItem> m_txtRenamePlaceHolder;

	protected GameObjectBinderWrapBool m_goSelectBg;

	protected GameObjectBinderWrapBool m_goUnselectBg;

	protected const string MODULE_COMMON_TIP_MEDIUM = "moduleCommonTipMedium";

	protected const string INPUT_TEXT_RENAME = "Input_text_rename";

	protected RectTransform m_moduleCommonTipMedium;

	protected LTMPInputField m_inputTextRename;

	private const string REPORT_REASON_EMPTY_TIP_KEY = "notice_complain_01";

	private const string INPUT_AREA_TEXT = "PageReportPlayerSingleText";

	private readonly List<int> m_reasonEntryIds = new List<int>();

	private PageReportParams m_params;

	private ModuleCommonTip m_moduleCommonTip;

	private LTabGroup m_tabGroup;

	private int m_currentIndex;

	private int m_limit;

	private bool m_wasInTextArea;

	private int m_restoreInputFocusVersion;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonTipMedium = bind.GetComponent<RectTransform>("moduleCommonTipMedium");
		m_inputTextRename = bind.GetComponent<LTMPInputField>("Input_text_rename");
		m_onValueChangedRenameInput = new LTMPInputFieldBinderWrap<UnityAction<string>>("onValueChanged_renameInput", bind);
		m_moduleReporterReason = new LListBinderModuleWrap<CellReportItem>("module_reporterReason", bind, this);
		m_curTabID = new LTabGroupBinderWrapInt("curTabID", bind);
		m_onSelectTab = new LListBinderModuleWrap<CellReportItem>("onSelect_tab", bind, this);
		m_txtRenamePlaceHolder = new LListBinderModuleWrap<CellReportItem>("txt_renamePlaceHolder", bind, this);
		m_goSelectBg = new GameObjectBinderWrapBool("go_selectBg", bind);
		m_goUnselectBg = new GameObjectBinderWrapBool("go_unselectBg", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleReporterReason.Dispose();
		m_onSelectTab.Dispose();
		m_txtRenamePlaceHolder.Dispose();
	}

	public override void Created()
	{
		m_moduleCommonTip = AddModule<ModuleCommonTip, GameObject>(this, m_moduleCommonTipMedium.gameObject);
		m_moduleReporterReason.SetOnAddAction(OnAddReasonCell);
		m_tabGroup = m_curTabID.bindData.obj as LTabGroup;
		RefreshPage(options);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_onValueChangedRenameInput.Add = OnValueChangedRenameInput;
		if (m_tabGroup != null)
		{
			m_tabGroup.onSelectTabId.AddListener(OnSelectTab);
		}
		RefreshPage(options);
	}

	public override void OnClose()
	{
		if (m_tabGroup != null)
		{
			m_tabGroup.onSelectTabId.RemoveListener(OnSelectTab);
		}
		m_onValueChangedRenameInput.Remove = OnValueChangedRenameInput;
		base.OnClose();
	}

	public override void OnShow()
	{
		base.OnShow();
		UIPageAreaStateMachine.instance.OnPreStateChange += OnAreaStatePreChange;
		UIPageAreaStateMachine.instance.OnPostStateChange += OnAreaStatePostChange;
	}

	public override void OnHide()
	{
		UIPageAreaStateMachine.instance.OnPreStateChange -= OnAreaStatePreChange;
		UIPageAreaStateMachine.instance.OnPostStateChange -= OnAreaStatePostChange;
		m_restoreInputFocusVersion++;
		m_wasInTextArea = false;
		base.OnHide();
	}

	private void OnAreaStatePreChange(TransitionReason reason)
	{
		m_restoreInputFocusVersion++;
		m_wasInTextArea = UIPageAreaStateMachine.instance.IsCurrentArea(name, "PageReportPlayerSingleText");
	}

	private void OnAreaStatePostChange(TransitionReason reason)
	{
		bool wasInTextArea = m_wasInTextArea;
		m_wasInTextArea = false;
		if (wasInTextArea && UIPageAreaStateMachine.instance.IsCurrentArea(name, "Default"))
		{
			RestoreFocusAfterInput(m_restoreInputFocusVersion).Forget();
		}
	}

	private async UniTask RestoreFocusAfterInput(int version)
	{
		await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
		if (version == m_restoreInputFocusVersion && isShowed && InputManager.IsEnableGamePad && !(navigationBinding == null) && UIPageAreaStateMachine.instance.IsCurrentArea(name, "Default"))
		{
			m_inputTextRename.DeactivateInputField();
			navigationBinding.EnableAndSelectArea("Default");
			navigationBinding.ResetCurrentArea(-1);
		}
	}

	public override void Destroy()
	{
		m_moduleCommonTip = null;
		m_params = null;
		m_reasonEntryIds.Clear();
		base.Destroy();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (bind != null)
		{
			RefreshPage(options);
		}
	}

	public void OnEsc()
	{
		UIManager.Close("PageReportPlayerSingle");
		m_params?.CloseCallback?.Invoke();
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args)
	{
		switch (eventId)
		{
		case EModuleCommonTipEvent.ClickConfirm:
			OnClickConfirm();
			break;
		case EModuleCommonTipEvent.ClickCancel:
			OnClickCancel();
			break;
		case EModuleCommonTipEvent.ClickClose:
			OnClickClose();
			break;
		case EModuleCommonTipEvent.ClickBg:
			OnClickClose();
			break;
		}
	}

	private void RefreshPage(UIOptions openOptions)
	{
		m_params = openOptions as PageReportParams;
		if (m_params == null)
		{
			m_params = new PageReportParams
			{
				ReportType = EComplainType.Player
			};
		}
		m_reasonEntryIds.Clear();
		FillDefaultParams(m_params);
		FillReasonEntryIds(m_reasonEntryIds, m_params.ReportType);
		m_moduleCommonTip.InitModule(m_params);
		m_inputTextRename.text = string.Empty;
		m_limit = GetReportDescLimit();
		SetPlaceholder(StringTool.Format(TDWordsTable.GetValue("notice_report_default"), m_limit));
		m_currentIndex = -1;
		m_curTabID.Value = m_currentIndex;
		m_goSelectBg.Value = false;
		m_goUnselectBg.Value = true;
		m_moduleReporterReason.Count = 0;
		m_moduleReporterReason.Count = m_reasonEntryIds.Count;
	}

	private void FillDefaultParams(PageReportParams reportParams)
	{
		if (reportParams.ReportType == 0)
		{
			reportParams.ReportType = EComplainType.Player;
		}
		if (string.IsNullOrEmpty(reportParams.txtTitle))
		{
			reportParams.txtTitle = TDWordsTable.GetValue("notice_title_report");
		}
	}

	internal static void FillReasonEntryIds(List<int> reasonEntryIds, EComplainType reportType)
	{
		ReportStore.FillReasonEntryIds(reasonEntryIds, reportType);
	}

	internal static string GetReasonName(int entryId)
	{
		return ReportStore.GetReasonName(entryId);
	}

	private int GetReportDescLimit()
	{
		return ReportStore.GetReportDescLimit();
	}

	private void SetPlaceholder(string placeHolder)
	{
		if (m_inputTextRename.placeholder is TMP_Text tMP_Text)
		{
			tMP_Text.text = placeHolder ?? string.Empty;
		}
	}

	private void OnAddReasonCell(GameObject go, int index, bool isReload, CellReportItem cell)
	{
		if (index >= 0 && index < m_reasonEntryIds.Count)
		{
			cell.SetData(m_reasonEntryIds.get_Item(index));
		}
	}

	private void OnValueChangedRenameInput(string value)
	{
		string text = value ?? string.Empty;
		if (m_limit > 0 && text.Length > m_limit)
		{
			m_inputTextRename.text = text.Substring(0, m_limit);
			return;
		}
		bool flag = !string.IsNullOrEmpty(m_inputTextRename.text);
		m_goSelectBg.Value = flag;
		m_goUnselectBg.Value = !flag;
	}

	private void OnSelectTab(int tabId)
	{
		m_currentIndex = tabId;
		if (m_curTabID.Value != tabId)
		{
			m_curTabID.Value = tabId;
		}
	}

	private void OnClickConfirm()
	{
		if (m_params == null)
		{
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
		m_params.ReportText = m_inputTextRename.text;
		m_params.ReportEntryId = (uint)m_currentIndex;
		m_params.ReportReason = GetCurrentReason();
		store.ReqReportOnPlayers(m_params, OnReportResponse);
	}

	private string GetCurrentReason()
	{
		return GetReasonName(m_currentIndex);
	}

	private void OnReportResponse(int errorCode)
	{
		if (errorCode == 0)
		{
			ReportStore.GetStore().RecordReportSuccess(m_params.ReportType);
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("tips_report_success"));
			UIManager.Close("PageReportPlayerSingle");
			DispatchAntiCheatReports(m_params);
		}
	}

	internal static void DispatchAntiCheatReports(PageReportParams reportParams)
	{
		if (reportParams != null)
		{
			for (int i = 0; i < reportParams.PlayerIds.Count; i++)
			{
				VarList varList = VarList.Get();
				varList.AddInt((int)reportParams.PlayerIds.get_Item(i));
				varList.AddString((i < reportParams.ReportObjects.Count) ? reportParams.ReportObjects.get_Item(i) : string.Empty);
				varList.AddString(reportParams.ReportText ?? string.Empty);
				varList.AddString(reportParams.ReportReason ?? string.Empty);
				EventAdapter<EAntiCheatEvent>.instance.Dispatch(EAntiCheatEvent.OnReport, varList);
			}
		}
	}

	private void OnClickCancel()
	{
		UIManager.Close("PageReportPlayerSingle");
		m_params?.CancelCallback?.Invoke();
	}

	private void OnClickClose()
	{
		UIManager.Close("PageReportPlayerSingle");
		m_params?.CloseCallback?.Invoke();
	}
}
