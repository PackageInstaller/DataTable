using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleCommonPresetTeam : UIModule
{
	protected const string BTN_CLOSE = "btn_close";

	protected const string GO_EMPTY_CLOSE = "go_emptyClose";

	protected const string BTN_EMPTY_CLOSE = "btn_emptyClose";

	protected const string GO_BTN_CLOSE = "go_btnClose";

	protected const string ACTIVE_BLUR_BACKGROUND_SETTING = "activeBlurBackgroundSetting";

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected GameObjectBinderWrapBool m_goEmptyClose;

	protected LButtonBinderWrap<UnityAction> m_btnEmptyClose;

	protected GameObjectBinderWrapBool m_goBtnClose;

	protected GameObjectBinderWrapBool m_activeBlurBackgroundSetting;

	protected const string PRESET_TEAMS = "presetTeams";

	protected LGridView m_presetTeams;

	private TableComponent<CellCommonPresetTeam> m_presetTeamGridComp;

	private List<PresetTeam> m_teamSlotData;

	private Action m_closeAction;

	private Func<PresetTeam, bool> m_checkIsCurSelectedTeam;

	private Action<PresetTeam> m_usePresetTeam;

	private Func<PresetTeam, int> m_getPresetTeamIndex;

	public Func<ulong, int> m_getTeamIndexByGuid;

	private ETeamEditGroupType m_editType;

	private bool m_enableEmptyTeamSet;

	private int m_selectedTeamIndex;

	private int m_maxPresetTeams;

	public override void BindComponent()
	{
		base.BindComponent();
		m_presetTeams = bind.GetComponent<LGridView>("presetTeams");
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_goEmptyClose = new GameObjectBinderWrapBool("go_emptyClose", bind);
		m_btnEmptyClose = new LButtonBinderWrap<UnityAction>("btn_emptyClose", bind);
		m_goBtnClose = new GameObjectBinderWrapBool("go_btnClose", bind);
		m_activeBlurBackgroundSetting = new GameObjectBinderWrapBool("activeBlurBackgroundSetting", bind);
	}

	public override void Created()
	{
		InitFields();
		BindUIEvents();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	private void BindUIEvents()
	{
		LGridView presetTeams = m_presetTeams;
		presetTeams.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(presetTeams.cellOnUseDelegate, new CellOnUseDelegate(OnSpawnPresetTeamItem));
		m_btnClose.Add = DoClose;
		m_btnEmptyClose.Add = DoClose;
	}

	public void DoClose()
	{
		if (m_closeAction != null)
		{
			m_closeAction();
		}
		else
		{
			SetActive(isActive: false);
		}
	}

	public void InitData(ModuleCommonPresetTeamParams param)
	{
		m_closeAction = param.closeAction;
		m_checkIsCurSelectedTeam = param.checkIsCurSelectedTeam;
		m_usePresetTeam = param.usePresetTeam;
		m_getPresetTeamIndex = param.getPresetTeamIndex;
		m_getTeamIndexByGuid = param.getTeamIndexByGuid;
		m_editType = param.editType;
		m_enableEmptyTeamSet = param.enableEmptyTeamSet;
		m_selectedTeamIndex = -1;
		RefreshPresetTeamsData();
		m_presetTeams.totalCount = m_teamSlotData.Count;
		m_presetTeams.ReloadData();
		RefreshUIState();
	}

	private void InitFields()
	{
		m_maxPresetTeams = TDGameExtend.intVal(TDGameTable.GetData("FORMATION_PARTY_NUMBER"));
		m_presetTeamGridComp = AddComponent<TableComponent<CellCommonPresetTeam>>();
		m_teamSlotData = new List<PresetTeam>(m_maxPresetTeams);
	}

	private string GetDefaultTeamName(int teamIndex)
	{
		return TDWordsTable.GetData($"ui_formaiton_default_name_{teamIndex}").words.value;
	}

	private void RefreshUIState()
	{
		m_goEmptyClose.Value = m_editType == ETeamEditGroupType.Single;
		m_goBtnClose.Value = m_editType == ETeamEditGroupType.Multiple;
	}

	private void RefreshPresetTeamsData()
	{
		m_teamSlotData.Clear();
		uint formationType = 1u;
		int num = 3;
		for (int i = 1; i <= m_maxPresetTeams; i++)
		{
			PresetTeam presetTeam = new PresetTeam();
			presetTeam.teamName = GetDefaultTeamName(i);
			presetTeam.index = i;
			presetTeam.slotDatas = new List<TeamSlotData>();
			for (int j = 0; j < num; j++)
			{
				TeamSlotData teamSlotData = new TeamSlotData();
				teamSlotData.index = (uint)j;
				teamSlotData.heroGuid = 0uL;
				teamSlotData.petGuid = 0uL;
				presetTeam.slotDatas.Add(teamSlotData);
			}
			m_teamSlotData.Add(presetTeam);
		}
		for (int k = 0; k < m_teamSlotData.Count; k++)
		{
			Formation formation = AzurWorld.formationMgr.GetFormation(formationType, (uint)(k + 1));
			if (formation == null)
			{
				continue;
			}
			PresetTeam presetTeam2 = m_teamSlotData.get_Item(k);
			if (!string.IsNullOrEmpty(formation.formationName))
			{
				presetTeam2.teamName = formation.formationName;
			}
			List<ulong> posData = formation.posData;
			List<ulong> petData = formation.petData;
			for (int l = 0; l < presetTeam2.slotDatas.Count; l++)
			{
				if (posData.get_Item(l) != 0)
				{
					TeamSlotData teamSlotData2 = presetTeam2.slotDatas.get_Item(l);
					teamSlotData2.index = (uint)l;
					teamSlotData2.heroGuid = posData.get_Item(l);
					if (l < petData.Count)
					{
						teamSlotData2.petGuid = petData.get_Item(l);
					}
				}
			}
		}
	}

	private void OnSpawnPresetTeamItem(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (id >= 0 && id < m_maxPresetTeams)
		{
			PresetTeam presetTeam = m_teamSlotData.get_Item(id);
			if (presetTeam != null)
			{
				CellCommonPresetTeam cellCommonPresetTeam = m_presetTeamGridComp.Spawn(cell.gameObject, id);
				cellCommonPresetTeam.RefreshByData(presetTeam, OnClickPresetTeamItem, m_getPresetTeamIndex, m_getTeamIndexByGuid, m_editType);
				cellCommonPresetTeam.RefreshSelected(m_selectedTeamIndex);
			}
		}
	}

	private void OnClickPresetTeamItem(PresetTeam presetTeam)
	{
		if (presetTeam == null)
		{
			return;
		}
		m_selectedTeamIndex = presetTeam.index;
		RefreshSelected();
		List<TeamSlotData> slotDatas = presetTeam.slotDatas;
		if (slotDatas == null || (m_checkIsCurSelectedTeam != null && m_checkIsCurSelectedTeam(presetTeam)))
		{
			return;
		}
		bool flag = false;
		foreach (TeamSlotData item in slotDatas)
		{
			if (item.heroGuid != 0)
			{
				flag = true;
				m_usePresetTeam?.Invoke(presetTeam);
				if (m_editType == ETeamEditGroupType.Single)
				{
					DoClose();
					return;
				}
				break;
			}
		}
		if (!flag)
		{
			if (!m_enableEmptyTeamSet)
			{
				string value = TDWordsTable.GetValue("notice_empty_formation_click");
				if (!string.IsNullOrEmpty(value))
				{
					AzurWorld.PriorityQueueManager.AddNormalMsg(value);
				}
				return;
			}
			m_usePresetTeam?.Invoke(presetTeam);
		}
		RefreshCells();
	}

	public void RefreshCells()
	{
		Dictionary<UnityEngine.GameObject, CellCommonPresetTeam>.ValueCollection values = m_presetTeamGridComp.GetCells().Values;
		if (values.Count == 0 || m_teamSlotData == null)
		{
			return;
		}
		foreach (CellCommonPresetTeam item in values)
		{
			int num = item.TeamIndex - 1;
			if (num >= 0 && num < m_teamSlotData.Count)
			{
				PresetTeam presetTeam = m_teamSlotData.get_Item(num);
				if (presetTeam != null)
				{
					item.RefreshByData(presetTeam, OnClickPresetTeamItem, m_getPresetTeamIndex, m_getTeamIndexByGuid, m_editType);
				}
			}
		}
	}

	public void RefreshSelected()
	{
		Dictionary<UnityEngine.GameObject, CellCommonPresetTeam>.ValueCollection values = m_presetTeamGridComp.GetCells().Values;
		if (values.Count == 0)
		{
			return;
		}
		foreach (CellCommonPresetTeam item in values)
		{
			item.RefreshSelected(m_selectedTeamIndex);
		}
	}

	public void ResetBlurBackgroundSettingState(bool state)
	{
		m_activeBlurBackgroundSetting.Value = state;
	}

	public void RevertTeamData()
	{
		RefreshPresetTeamsData();
		m_presetTeams.ReloadData();
	}
}
