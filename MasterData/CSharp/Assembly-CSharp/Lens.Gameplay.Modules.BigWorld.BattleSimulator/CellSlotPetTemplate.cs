using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using TMPro;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class CellSlotPetTemplate : CellSlot
{
	private List<CellItemInfo> m_templateIdList;

	public TMP_InputField searchField;

	protected override void OnEnable()
	{
		base.OnEnable();
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		m_templateIdList = battleTeam.GetPetLevelTemplateList(searchField.text);
		slotSelectList.totalCount = m_templateIdList.Count;
		LList lList = slotSelectList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddPetTemplateItem));
		slotSelectList.ReloadData(isReload: true);
		searchField.onValueChanged.AddListener(OnChange);
	}

	private void OnChange(string arg0)
	{
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		m_templateIdList = battleTeam.GetPetLevelTemplateList(arg0);
		slotSelectList.totalCount = m_templateIdList.Count;
		slotSelectList.ReloadData(isReload: true);
	}

	protected override void OnClickDown()
	{
		base.OnClickDown();
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		m_templateIdList = battleTeam.GetPetLevelTemplateList(searchField.text);
		slotSelectList.totalCount = m_templateIdList.Count;
		slotSelectList.ReloadData(isReload: true);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		LList lList = slotSelectList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddPetTemplateItem));
		slotSelectList.totalCount = 0;
		slotSelectList.ReloadData(isReload: true);
		searchField.onValueChanged.RemoveAllListeners();
	}

	protected override void OnSetData()
	{
		base.OnSetData();
		if (m_slotData.id > 0)
		{
			int heroIdByTeamIndex = BattleSimulatorManager.instance.battleTeam.GetHeroIdByTeamIndex(m_slotData.slotIndex);
			TeamHeroData heroSimulateDataByConfigId = BattleSimulatorManager.instance.battleTeam.GetHeroSimulateDataByConfigId(heroIdByTeamIndex);
			if (heroSimulateDataByConfigId != null && heroSimulateDataByConfigId.teamPetData.templateId != 0)
			{
				txtSelect.text = TDBaseTable<TDTemplateHerolevelTable, TDTemplateHerolevel, int>.GetData(heroSimulateDataByConfigId.teamPetData.templateId).GetName();
			}
			else
			{
				txtSelect.text = TDWordsTable.GetValue("residual_code_cellslotpettemplate_01");
			}
		}
		else
		{
			txtSelect.text = TDWordsTable.GetValue("residual_code_cellslotpettemplate_01");
		}
	}

	protected override void OnItemClickCallBack(int templateId)
	{
		base.OnItemClickCallBack(templateId);
		BattleSimulatorManager.instance.battleTeam.SetPetTemplateLevelId(m_slotData.slotIndex, templateId);
		if (templateId > 0)
		{
			txtSelect.text = TDBaseTable<TDTemplatePetlevelTable, TDTemplatePetlevel, int>.GetData(templateId).GetName();
		}
		else
		{
			txtSelect.text = TDWordsTable.GetValue("residual_code_cellslotpettemplate_01");
		}
		OnClickDown();
	}

	private void OnAddPetTemplateItem(GameObject arg1, int arg2, bool arg3)
	{
		CellTemplateIdItem componentInChildren = arg1.GetComponentInChildren<CellTemplateIdItem>();
		if (!(componentInChildren == null))
		{
			componentInChildren.SetId(m_templateIdList.get_Item(arg2).id, m_itemCallClickBack, NameAction);
		}
		static string NameAction(int id)
		{
			if (id != 0)
			{
				return TDBaseTable<TDTemplatePetlevelTable, TDTemplatePetlevel, int>.GetData(id).GetName();
			}
			return TDWordsTable.GetValue("residual_code_cellslotpettemplate_01");
		}
	}
}
