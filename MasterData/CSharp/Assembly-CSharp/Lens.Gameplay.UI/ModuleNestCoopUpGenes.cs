using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class ModuleNestCoopUpGenes : UIModule
{
	private const string GENE_SKILL_LIST = "geneSkillList";

	private LGridView m_geneSkillList;

	private LGridView listGridViewGeneInfo;

	private TableComponent<CellNestCoopGeneInfo> m_TableModuleGeneInfo;

	private List<int> showListInfo;

	public override void BindComponent()
	{
		base.BindComponent();
		m_geneSkillList = bind.GetComponent<LGridView>("geneSkillList");
	}

	public override void Created()
	{
		listGridViewGeneInfo = bind.GetComponent<LGridView>("geneSkillList");
		m_TableModuleGeneInfo = AddComponent<TableComponent<CellNestCoopGeneInfo>>();
		LGridView lGridView = listGridViewGeneInfo;
		lGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(lGridView.cellOnUseDelegate, new CellOnUseDelegate(OnListView_GenerateGeneInfo));
		LGridView lGridView2 = listGridViewGeneInfo;
		lGridView2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(lGridView2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnListView_ReleaseGeneInfo));
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void RefreshGeneInfos(List<int> skillIdList)
	{
		showListInfo = skillIdList;
		int totalCount = 0;
		if (showListInfo != null)
		{
			int num = 6;
			totalCount = ((skillIdList.Count < num) ? skillIdList.Count : num);
		}
		listGridViewGeneInfo.totalCount = totalCount;
		listGridViewGeneInfo.ReloadData();
	}

	private void OnListView_GenerateGeneInfo(LTableViewCell cell, bool isStart, bool isReload)
	{
		if (showListInfo != null)
		{
			int targetSkillId = showListInfo.get_Item(cell.id);
			CellNestCoopGeneInfo cellNestCoopGeneInfo = m_TableModuleGeneInfo.Spawn(cell.gameObject);
			listGridViewGeneInfo.SetTableComponent(bAdd: true, cell.id, cellNestCoopGeneInfo);
			cellNestCoopGeneInfo.SetInfo(cell.id, targetSkillId);
		}
	}

	private void OnListView_ReleaseGeneInfo(LTableViewCell cell)
	{
		m_TableModuleGeneInfo.GetCellByObject(cell.gameObject)?.Reset();
	}
}
