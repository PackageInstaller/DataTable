using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class CellSlotHeroGrade : CellSlot
{
	private List<CellItemInfo> m_itemList;

	protected override void OnEnable()
	{
		base.OnEnable();
		m_itemList = new List<CellItemInfo>();
		slotSelectList.totalCount = m_itemList.Count;
		LList lList = slotSelectList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddHeroTemplateItem));
		slotSelectList.ReloadData(isReload: true);
	}

	protected override void OnClickDown()
	{
		base.OnClickDown();
		BattleTeam battleTeam = BattleSimulatorManager.instance.battleTeam;
		m_itemList = battleTeam.GetHeroGradeList(battleTeam.GetHeroIdByTeamIndex(m_slotData.slotIndex));
		slotSelectList.totalCount = m_itemList.Count;
		slotSelectList.ReloadData(isReload: true);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		LList lList = slotSelectList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddHeroTemplateItem));
		slotSelectList.totalCount = 0;
		slotSelectList.ReloadData(isReload: true);
	}

	protected override void OnSetData()
	{
		base.OnSetData();
		if (m_slotData.id >= 0)
		{
			SelectTextDisplay();
		}
		else
		{
			txtSelect.text = TDWordsTable.GetValue("residual_code_cellslotherotemplate_01");
		}
	}

	protected override void OnItemClickCallBack(int id)
	{
		base.OnItemClickCallBack(id);
		TDHeroGrade data = TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetData(id);
		BattleSimulatorManager.instance.battleTeam.SetHeroGrade(m_slotData.slotIndex, (data != null) ? data.grade : 0);
		SelectTextDisplay();
		OnClickDown();
	}

	private void SelectTextDisplay()
	{
		int heroIdByTeamIndex = BattleSimulatorManager.instance.battleTeam.GetHeroIdByTeamIndex(m_slotData.slotIndex);
		if (heroIdByTeamIndex == 0)
		{
			txtSelect.text = TDWordsTable.GetValue("residual_code_cellslotherotemplate_01");
			return;
		}
		TeamHeroData heroSimulateDataByConfigId = BattleSimulatorManager.instance.battleTeam.GetHeroSimulateDataByConfigId(heroIdByTeamIndex);
		if (heroSimulateDataByConfigId.grade < 0)
		{
			heroSimulateDataByConfigId.grade = 0;
		}
		TDHeroGrade dataByHero = TDHeroGradeTable.GetDataByHero(heroIdByTeamIndex, heroSimulateDataByConfigId.grade);
		txtSelect.text = ((dataByHero != null) ? $"{dataByHero.grade}-{dataByHero.title}" : TDWordsTable.GetValue("residual_code_cellslotherotemplate_01"));
	}

	private void OnAddHeroTemplateItem(GameObject arg1, int arg2, bool arg3)
	{
		CellHeroGradeItem componentInChildren = arg1.GetComponentInChildren<CellHeroGradeItem>();
		if (!(componentInChildren == null))
		{
			componentInChildren.SetId(m_itemList.get_Item(arg2).id, m_itemCallClickBack, NameAction);
		}
		static string NameAction(int id)
		{
			TDHeroGrade data = TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetData(id);
			if (data != null)
			{
				return $"{data.grade}-{data.title}";
			}
			return TDWordsTable.GetValue("residual_code_cellslotherotemplate_01");
		}
	}
}
