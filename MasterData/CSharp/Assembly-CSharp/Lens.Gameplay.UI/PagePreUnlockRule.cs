using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PagePreUnlockRule")]
public class PagePreUnlockRule : Page, IEscSystem, IUISystem
{
	protected const string GO_RULE = "go_rule";

	private const string TXT_RULE_DESC = "txt_rule_desc";

	protected const string GO_RULE_PIC = "go_rule_pic";

	private const string IMG_RULE_PIC = "img_rule_pic";

	protected const string GO_PRE_TASK = "go_pre_task";

	private const string CLICK_BG = "onClick_bg";

	private const string CLICK_CLOSE = "onClick_close";

	protected GameObjectBinderWrapBool m_activeRule;

	protected LTextMeshProUGUIBinderWrap<string> m_textRuleDesc;

	protected GameObjectBinderWrapBool m_activeRulePic;

	protected LImageBinderWrap<string> m_imgRulePic;

	protected GameObjectBinderWrapBool m_activePreTask;

	private LButtonBinderWrap<UnityAction> m_onClickBg;

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	protected const string LIST_CONDITION = "list_condition";

	protected const string TABLE_GROUP = "tabGroup";

	protected LTableView m_listCondition;

	protected LTabGroup m_tabGroupTab;

	private ModuleCommonTab m_moduleCommonTab;

	private TableComponent<CellActivityCondition> m_cellCondition;

	private int m_curActId;

	private List<List<int>> mShowCdtList;

	private int m_tabId;

	private const string GRP_RULE = "rule";

	private const string GRP_PRE_TASK = "preTask";

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeRule = new GameObjectBinderWrapBool("go_rule", bind);
		m_textRuleDesc = new LTextMeshProUGUIBinderWrap<string>("txt_rule_desc", bind);
		m_activeRulePic = new GameObjectBinderWrapBool("go_rule_pic", bind);
		m_imgRulePic = new LImageBinderWrap<string>("img_rule_pic", bind);
		m_activePreTask = new GameObjectBinderWrapBool("go_pre_task", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClick_bg", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_listCondition = bind.GetComponent<LTableView>("list_condition");
		m_tabGroupTab = bind.GetComponent<LTabGroup>("tabGroup");
	}

	public override void Created()
	{
		m_cellCondition = AddComponent<TableComponent<CellActivityCondition>>();
		LTableView listCondition = m_listCondition;
		listCondition.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(listCondition.cellOnUseDelegate, new CellOnUseDelegate(OnTableViewAddCellCondition));
		m_onClickBg.Add = OnClick_Close;
		m_onClickClose.Add = OnClick_Close;
		m_tabGroupTab.onSelectTab += OnSelectTabItem;
	}

	public override void OnPreOpen()
	{
		if (options != null && options is PagePreUnlockConfirmParams pagePreUnlockConfirmParams)
		{
			m_curActId = pagePreUnlockConfirmParams.activityId;
		}
		m_tabId = 0;
		m_tabGroupTab.SelectItemById(1);
	}

	public override void OnClose()
	{
		GameAudioManager.PlaySound("Play_SFX_System_UI_General_Frame_Close");
		m_onClickBg.Remove = OnClick_Close;
		m_onClickClose.Remove = OnClick_Close;
		m_tabGroupTab.onSelectTab -= OnSelectTabItem;
		base.OnClose();
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void OnEsc()
	{
		OnClick_Close();
	}

	private void RefreshRulePage()
	{
		IReadOnlyList<TDIntroduction> tDIntroductions = TDBaseTable<TDIntroductionTable, TDIntroduction, int>.GetInstance().GetTDIntroductions(2000);
		if (tDIntroductions != null && tDIntroductions.Count > 0)
		{
			TDIntroduction tDIntroduction = tDIntroductions.get_Item(0);
			m_textRuleDesc.Value = tDIntroduction.content.value;
			if (tDIntroduction.isPictureIntroduction && tDIntroduction.picture != null && tDIntroduction.picture.Length != 0)
			{
				m_activeRulePic.Value = true;
				m_imgRulePic.Value = tDIntroduction.picture[0];
			}
			else
			{
				m_activeRulePic.Value = false;
			}
		}
		else
		{
			m_textRuleDesc.Value = string.Empty;
		}
	}

	private void RefreshPreTaskPage()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_curActId);
		mShowCdtList = AzurWorld.ConditionMgr.ParseConditionStrGroup(data.condition);
		m_listCondition.totalCount = mShowCdtList.Count;
		m_listCondition.ReloadData();
	}

	private void OnSelectTabItem(LTabItem tabItem)
	{
		int id = tabItem.id;
		if (m_tabId == id)
		{
			return;
		}
		switch (id)
		{
		case 1:
			m_activeRule.Value = true;
			m_activePreTask.Value = false;
			RefreshRulePage();
			if ((bool)inputActionBinding)
			{
				inputActionBinding.SetBottomCutsGroupInitName("rule", "Default", bDispatchEvent: true);
			}
			break;
		case 2:
			m_activeRule.Value = false;
			m_activePreTask.Value = true;
			RefreshPreTaskPage();
			if ((bool)inputActionBinding)
			{
				inputActionBinding.SetBottomCutsGroupInitName("preTask", "Default", bDispatchEvent: true);
			}
			break;
		}
		m_tabId = id;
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
}
