using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PagePreUnlockConfirm")]
public class PagePreUnlockConfirm : Page, IEscSystem, IUISystem
{
	private const string IMG_ACTIVITY = "img_activity";

	private const string TXT_ACTIVITY_NAME = "txt_activity_name";

	private const string CLICK_CANNEL = "onClick_cancel";

	private const string CLICK_CONFIRM = "onClick_confirm";

	private const string CLICK_BG = "onClick_bg";

	private const string CLICK_HELP = "onClick_help";

	private const string CLICK_CLOSE = "onClick_close";

	private LImageBinderWrap<string> m_imgActivity;

	private LTextMeshProUGUIBinderWrap<string> m_txtActivityName;

	private LButtonBinderWrap<UnityAction> m_onClickCannel;

	private LButtonBinderWrap<UnityAction> m_onClickConfirm;

	private LButtonBinderWrap<UnityAction> m_onClickBg;

	private LButtonBinderWrap<UnityAction> m_onClickHelp;

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	protected const string LIST_CONDITION = "list_condition";

	protected const string MODULE_MODULECOMMONTIPLARGET = "moduleCommonTipLarge";

	protected LTableView m_listCondition;

	protected RectTransform moduleTip;

	private TableComponent<CellActivityCondition> m_cellCondition;

	private int m_curActId;

	private List<List<int>> mShowCdtList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgActivity = new LImageBinderWrap<string>("img_activity", bind);
		m_txtActivityName = new LTextMeshProUGUIBinderWrap<string>("txt_activity_name", bind);
		m_onClickCannel = new LButtonBinderWrap<UnityAction>("onClick_cancel", bind);
		m_onClickConfirm = new LButtonBinderWrap<UnityAction>("onClick_confirm", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClick_bg", bind);
		m_onClickHelp = new LButtonBinderWrap<UnityAction>("onClick_help", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_listCondition = bind.GetComponent<LTableView>("list_condition");
		moduleTip = bind.GetComponent<RectTransform>("moduleCommonTipLarge");
	}

	public override void Created()
	{
		m_cellCondition = AddComponent<TableComponent<CellActivityCondition>>();
		LTableView listCondition = m_listCondition;
		listCondition.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(listCondition.cellOnUseDelegate, new CellOnUseDelegate(OnTableViewAddCellCondition));
		m_onClickCannel.Add = OnClick_Cancel;
		m_onClickConfirm.Add = OnClick_Confirm;
		m_onClickBg.Add = OnClick_Close;
		m_onClickHelp.Add = OnClick_Help;
		m_onClickClose.Add = OnClick_Close;
	}

	public override void OnPreOpen()
	{
		if (options != null && options is PagePreUnlockConfirmParams pagePreUnlockConfirmParams)
		{
			m_curActId = pagePreUnlockConfirmParams.activityId;
		}
		RefreshPage();
		moduleTip.gameObject.InitBindingScript(name);
	}

	public override void OnClose()
	{
		m_onClickCannel.Remove = OnClick_Cancel;
		m_onClickConfirm.Remove = OnClick_Confirm;
		m_onClickBg.Remove = OnClick_Close;
		m_onClickHelp.Remove = OnClick_Help;
		m_onClickClose.Remove = OnClick_Close;
		base.OnClose();
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void OnEsc()
	{
		if (!InputManager.IsEnableGamePad)
		{
			OnClick_Close();
		}
	}

	private void RefreshPage()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_curActId);
		m_txtActivityName.Value = data.name.value;
		mShowCdtList = AzurWorld.ConditionMgr.ParseConditionStrGroup(data.condition);
		m_listCondition.totalCount = mShowCdtList.Count;
		m_listCondition.ReloadData();
	}

	private void OnTableViewAddCellCondition(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		CellActivityCondition cellActivityCondition = m_cellCondition.Spawn(go, id);
		if (id >= 0 && id < mShowCdtList.Count)
		{
			TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_curActId);
			int lockJumpId = 0;
			if (id >= 0 && id < data.lockJump.Count)
			{
				lockJumpId = data.lockJump.get_Item(id);
			}
			cellActivityCondition.OnRefreshData(mShowCdtList.get_Item(id), lockJumpId);
		}
	}

	private void OnClick_Close()
	{
		UIManager.Close(name);
	}

	private void OnClick_Confirm()
	{
		VarList args = VarList.Get() < m_curActId;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EActivityQuickUnlock, args);
		StoreManager.GetStore<GameEventStore>().ReqActivityConditionOpen((uint)m_curActId);
		UIManager.Close(name);
	}

	private void OnClick_Cancel()
	{
		UIManager.Close(name);
	}

	private void OnClick_Help()
	{
		UIManager.Open<PagePreUnlockRule>(new PagePreUnlockConfirmParams
		{
			activityId = m_curActId
		});
	}
}
