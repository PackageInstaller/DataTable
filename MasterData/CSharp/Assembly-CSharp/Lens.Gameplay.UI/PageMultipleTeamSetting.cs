using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageMultipleTeamSetting")]
public class PageMultipleTeamSetting : Page, IModuleEventSystem<EModuleCommonTipEvent>, IUISystem
{
	private const string TEXT_NAME = "text_name";

	private LTextMeshProUGUIBinderWrap<string> m_textName;

	private const string TRAN_COMMON_TIP = "tran_commonTip";

	private const string LIST_OPTION = "list_option";

	private RectTransform m_tranCommonTip;

	private LList m_listOption;

	private TableComponent<ModuleSortFilterOption> m_optionTableComponent;

	private ModuleCommonTip m_moduleCommonTip;

	private CommonTipParams m_commonTipParams;

	private int m_curLevel;

	private List<int> m_levelLimits;

	private List<string> m_levelLimitNames;

	private TeamMatchStore m_teamMatchStore;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tranCommonTip = bind.GetComponent<RectTransform>("tran_commonTip");
		m_listOption = bind.GetComponent<LList>("list_option");
		m_textName = new LTextMeshProUGUIBinderWrap<string>("text_name", bind);
	}

	public override void Created()
	{
		m_teamMatchStore = StoreManager.GetStore<TeamMatchStore>();
		m_optionTableComponent = AddComponent<TableComponent<ModuleSortFilterOption>>();
		m_moduleCommonTip = AddModule<ModuleCommonTip, GameObject>(this, m_tranCommonTip.gameObject);
		LList listOption = m_listOption;
		listOption.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listOption.onAddHandler, new Action<GameObject, int, bool>(_OnLimitListAddCell));
		EventAdapter<TeamMatchEvents>.instance.RegisterEvent(TeamMatchEvents.MatchStateUpdate, _OnTeamMatchStateUpdate);
		EventAdapter<TeamMatchEvents>.instance.RegisterEvent(TeamMatchEvents.TeamSetSuccess, _OnTeamSettingChangeSuccess);
	}

	public override void OnClose()
	{
		LList listOption = m_listOption;
		listOption.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listOption.onAddHandler, new Action<GameObject, int, bool>(_OnLimitListAddCell));
		EventAdapter<TeamMatchEvents>.instance.UnregisterEvent(TeamMatchEvents.MatchStateUpdate, _OnTeamMatchStateUpdate);
		EventAdapter<TeamMatchEvents>.instance.UnregisterEvent(TeamMatchEvents.TeamSetSuccess, _OnTeamSettingChangeSuccess);
		if (m_commonTipParams != null)
		{
			ClassManager.Free(m_commonTipParams);
		}
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_commonTipParams = ClassManager.Get<CommonTipParams>();
		m_commonTipParams.txtTitle = TDWordsTable.GetValue("multi_teamup_setting_title_1");
		m_moduleCommonTip.InitModule(m_commonTipParams);
		_RefreshLevelLimit();
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.InterruptMatching);
		int newDefaultIndex = m_levelLimits.IndexOf(m_curLevel);
		navigationBinding.TrySetConfigDefaultSelectedIndex("Default", 0, newDefaultIndex);
	}

	private void _RefreshLevelLimit()
	{
		m_textName.Value = TDWordsTable.GetValue("multi_teamup_setting_title_2");
		if (m_levelLimits == null)
		{
			m_levelLimits = new List<int>();
		}
		m_levelLimits.Clear();
		if (m_levelLimitNames == null)
		{
			m_levelLimitNames = new List<string>();
		}
		m_levelLimitNames.Clear();
		m_curLevel = AzurWorld.MultiTeamMgr.GetMultipleTeamLevelLimit();
		string[] array = TDGameTable.GetData("MULTI_TEAM_SET_LEVEL").stringVal.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				m_levelLimits.Add(result);
				string item = ((result == 1) ? TDWordsTable.GetValue("ui_multiple_team_level_set_1") : StringTool.Format(TDWordsTable.GetValue("ui_multiple_team_level_set_2"), result));
				m_levelLimitNames.Add(item);
			}
		}
		m_listOption.totalCount = m_levelLimitNames.Count;
		m_listOption.ReloadData();
	}

	private void _OnLimitListAddCell(GameObject go, int index, bool isAnim)
	{
		if (index >= 0 && index < m_levelLimitNames.Count)
		{
			ModuleSortFilterOption moduleSortFilterOption = m_optionTableComponent.Spawn(go, index);
			moduleSortFilterOption.InitNestSettingMode(m_levelLimitNames.get_Item(index), _OnClickLimit, 1);
			moduleSortFilterOption.SetActive(m_curLevel == m_levelLimits.get_Item(index));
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

	private void _OnClickClose()
	{
		UIManager.Close(name);
	}

	private void _OnClickConfirm()
	{
		if (m_teamMatchStore == null)
		{
			return;
		}
		Dictionary<GameObject, ModuleSortFilterOption> cells = m_optionTableComponent.GetCells();
		int num = -1;
		foreach (KeyValuePair<GameObject, ModuleSortFilterOption> item in cells)
		{
			if (item.Value.GetIsOn())
			{
				num = m_optionTableComponent.IndexOf(item.Value);
				break;
			}
		}
		if (num >= 0 && num < m_levelLimits.Count)
		{
			int num2 = m_levelLimits.get_Item(num);
			if (!m_teamMatchStore.Beh.IsCreateSTeamed())
			{
				AzurWorld.MultiTeamMgr.SetLocalMultipleTeamSetting(num2);
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_notice_multiple_team_set_success"));
				_OnClickClose();
			}
			else if (m_teamMatchStore.Beh.MyIsLeader())
			{
				AzurWorld.MultiTeamMgr.ReqUpdateTeamSetting(m_teamMatchStore.Beh.CurTeam.teamId, num2);
			}
		}
	}

	private void _OnClickLimit()
	{
		foreach (KeyValuePair<GameObject, ModuleSortFilterOption> cell in m_optionTableComponent.GetCells())
		{
			cell.Value.SetActive(isActive: false);
		}
	}

	private void _OnTeamMatchStateUpdate(TeamMatchEvents eType, VarList varList)
	{
		if (m_teamMatchStore.Beh.IsCreateSTeamed())
		{
			_OnClickClose();
		}
	}

	private void _OnTeamSettingChangeSuccess(TeamMatchEvents eType, VarList varList)
	{
		AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_notice_multiple_team_set_success"));
		_OnClickClose();
	}
}
