using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageSoulEssenceDecomposeLockOp")]
public class PageSoulEssenceDecomposeLockOp : Page, IModuleEventSystem<EModuleCommonTipEvent>, IUISystem
{
	protected const string ON_TOGGLE_VALUE_CHANGE = "on_toggle_value_change";

	protected const string ON_CLICK_BG = "on_click_bg";

	protected const string ON_CLICK_CANCEL = "on_click_cancel";

	protected const string ON_CLICK_CONFIRM = "on_click_confirm";

	protected LTabGroupBinderWrap<UnityAction<int>> m_onToggleValueChange;

	protected LButtonBinderWrap<UnityAction> m_onClickBg;

	protected LButtonBinderWrap<UnityAction> m_onClickCancel;

	protected LButtonBinderWrap<UnityAction> m_onClickConfirm;

	protected const string FILTER0 = "filter0";

	protected const string FILTER1 = "filter1";

	protected const string TRAN_COMMON_TIP = "tran_commonTip";

	protected RectTransform m_filter0;

	protected RectTransform m_filter1;

	protected RectTransform m_tranCommonTip;

	private ModuleCommonTip m_commonTip;

	private CellSortFilterOption m_sortFilter_0;

	private CellSortFilterOption m_sortFilter_1;

	private ESoulEssenceLockOperation m_curOpertaion;

	private bool m_waitResp;

	public override void BindComponent()
	{
		base.BindComponent();
		m_filter0 = bind.GetComponent<RectTransform>("filter0");
		m_filter1 = bind.GetComponent<RectTransform>("filter1");
		m_tranCommonTip = bind.GetComponent<RectTransform>("tran_commonTip");
		m_onToggleValueChange = new LTabGroupBinderWrap<UnityAction<int>>("on_toggle_value_change", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("on_click_bg", bind);
		m_onClickCancel = new LButtonBinderWrap<UnityAction>("on_click_cancel", bind);
		m_onClickConfirm = new LButtonBinderWrap<UnityAction>("on_click_confirm", bind);
	}

	public override void Created()
	{
		m_commonTip = AddModule<ModuleCommonTip, GameObject>(this, m_tranCommonTip.gameObject);
		CommonTipParams commonTipParams = ClassManager.Get<CommonTipParams>();
		commonTipParams.txtTitle = TDWordsTable.GetValue("ui_soulessence_auto_lock_ui_text_title");
		m_commonTip.InitModule(commonTipParams);
		m_sortFilter_0 = AddModuleMulti<CellSortFilterOption, GameObject>(this, m_filter0.gameObject);
		CellSortFilterOptionParams cellSortFilterOptionParams = new CellSortFilterOptionParams();
		cellSortFilterOptionParams.index = 1;
		cellSortFilterOptionParams.OnClick = _OnClickSort;
		cellSortFilterOptionParams.name = TDWordsTable.GetValue("ui_soulessence_auto_lock_ui_text_unlock_all_sr");
		m_sortFilter_0.SetParams(cellSortFilterOptionParams);
		m_sortFilter_1 = AddModuleMulti<CellSortFilterOption, GameObject>(this, m_filter1.gameObject);
		CellSortFilterOptionParams cellSortFilterOptionParams2 = new CellSortFilterOptionParams();
		cellSortFilterOptionParams2.index = 2;
		cellSortFilterOptionParams2.OnClick = _OnClickSort;
		cellSortFilterOptionParams2.name = (cellSortFilterOptionParams.name = TDWordsTable.GetValue("ui_soulessence_auto_lock_ui_text_lock_all_sr"));
		m_sortFilter_1.SetParams(cellSortFilterOptionParams2);
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	private void _onToggleValueChange(int value)
	{
		if (value != (int)m_curOpertaion)
		{
			m_curOpertaion = (ESoulEssenceLockOperation)value;
		}
	}

	private void _OnClickClose()
	{
		UIManager.Close(name);
	}

	private void _OnClickConfirm()
	{
		if (!m_waitResp)
		{
			m_waitResp = true;
			AzurWorld.SoulEssenceMgr.SoulEssenceLockOperation(m_curOpertaion, _OnLockOpCallback);
		}
	}

	private void _OnLockOpCallback(bool success)
	{
		m_waitResp = false;
		if (success)
		{
			_OnClickClose();
		}
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args)
	{
		switch (eventId)
		{
		case EModuleCommonTipEvent.ClickConfirm:
			_OnClickConfirm();
			break;
		case EModuleCommonTipEvent.ClickCancel:
		case EModuleCommonTipEvent.ClickClose:
		case EModuleCommonTipEvent.ClickBg:
			_OnClickClose();
			break;
		}
	}

	public void _OnClickSort(int index)
	{
		m_sortFilter_0.SetSelect(index == 1);
		m_sortFilter_1.SetSelect(index == 2);
		m_curOpertaion = (ESoulEssenceLockOperation)index;
	}
}
