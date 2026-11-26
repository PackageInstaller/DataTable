using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.Config;
using Pathfinding.Pooling;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellPetLaborDetail : UIModule
{
	protected const string ICON_LABOR = "icon_labor";

	protected const string TXT_LABOR_NAME = "txt_laborName";

	protected const string TXT_LABOR_VALUE = "txt_laborValue";

	protected LImageBinderWrap<string> m_iconLabor;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLaborName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLaborValue;

	protected const string TABLE_VIEW_DESC = "tableView_Desc";

	protected LList m_tableViewDesc;

	private PetData m_petData;

	private List<string> m_DescList;

	private int m_laborIndex;

	private laborInfo m_LaborInfo;

	private TDHomeLaborType m_LaborCfg;

	private TDHomeTalent m_TalentCfg;

	private TableComponent<CellLaborDescItem> m_CellLaborDescItemTable;

	private TableComponent<CellTalentDescItem> m_CellTalentDescItemTable;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tableViewDesc = bind.GetComponent<LList>("tableView_Desc");
		m_iconLabor = new LImageBinderWrap<string>("icon_labor", bind);
		m_txtLaborName = new LTextMeshProUGUIBinderWrap<string>("txt_laborName", bind);
		m_txtLaborValue = new LTextMeshProUGUIBinderWrap<string>("txt_laborValue", bind);
	}

	public override void Created()
	{
		m_CellLaborDescItemTable = AddComponent<TableComponent<CellLaborDescItem>>();
		m_CellTalentDescItemTable = AddComponent<TableComponent<CellTalentDescItem>>();
		m_tableViewDesc.getCellReuseIdentifierDelegate = getCellReuseIdentifierDelegate;
		m_tableViewDesc.onAddHandler = OnListView_Generate;
		m_tableViewDesc.onDeleteHandler = OnListView_Remove;
		m_DescList = ListPool<string>.Claim();
	}

	private void OnListView_Remove(GameObject go, int index, bool isReload)
	{
		string name = go.name;
		if (!(name == "cellLaborDescItem"))
		{
			if (name == "cellTalentDescItem")
			{
				m_CellTalentDescItemTable.Despawn(index);
			}
		}
		else
		{
			m_CellLaborDescItemTable.Despawn(index);
		}
	}

	private void OnListView_Generate(GameObject go, int index, bool isReload)
	{
		if (index < 0)
		{
			MJLog.LogError("index {0} < 0", index);
			return;
		}
		string name = go.name;
		if (!(name == "cellLaborDescItem"))
		{
			if (name == "cellTalentDescItem")
			{
				m_CellTalentDescItemTable.Spawn(go, index).RefreshUI(m_TalentCfg);
			}
		}
		else if (index < m_DescList.Count)
		{
			m_CellLaborDescItemTable.Spawn(go, index).RefreshUI(m_DescList.get_Item(index), index);
		}
	}

	public string getCellReuseIdentifierDelegate(int idx)
	{
		if (idx < m_DescList.Count)
		{
			return "cellLaborDescItem";
		}
		return "cellTalentDescItem";
	}

	public override void OnPreOpen()
	{
	}

	public override void OnClose()
	{
		ListPool<string>.Release(m_DescList);
	}

	public uint GetTalentIdByLaborId(PetData petData, uint laborId)
	{
		foreach (uint talentId in petData.talentIds)
		{
			if (TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetData((int)talentId).laborTypeId == laborId)
			{
				return talentId;
			}
		}
		return 0u;
	}

	private string GetLaborBuffValue(int idx)
	{
		double num = 0.0;
		bool flag = false;
		TDHomeLaborEfficiency data = TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>.GetData((int)m_LaborInfo.laborGrade);
		if (data != null && idx < m_LaborCfg.laborParameter.Count)
		{
			switch (m_LaborCfg.laborParameter.get_Item(idx))
			{
			case "TimeReduct":
				num = data.timeReduct;
				break;
			case "SeedRecycle":
				num = data.seedRecycle;
				flag = true;
				break;
			case "SeedHarvest":
				num = data.seedHarvest;
				flag = true;
				break;
			case "WaterTimeReduct":
				num = data.waterTimeReduct;
				break;
			case "GatherTimeReduct":
				num = data.gatherTimeReduct;
				break;
			case "EggTimeReduct":
				num = data.eggTimeReduct;
				break;
			case "PastureTimeReduct":
				num = data.pastureTimeReduct;
				break;
			case "AccessoryTimeReduct":
				num = data.accessoryTimeReduct;
				break;
			}
		}
		num = ((!flag) ? (10000.0 / (10000.0 - num) - 1.0) : (num / 10000.0));
		num *= 100.0;
		return $"{Mathf.FloorToInt((float)num)}%";
	}

	public void RefreshUI(PetData petData, int idx)
	{
		m_LaborInfo = petData.GetLaborInfoList().get_Item(idx);
		uint talentIdByLaborId = GetTalentIdByLaborId(petData, m_LaborInfo.laborId);
		m_LaborCfg = TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetData((int)m_LaborInfo.laborId);
		if (m_LaborCfg == null)
		{
			return;
		}
		m_TalentCfg = TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetData((int)talentIdByLaborId);
		List<LangString> list = m_LaborCfg.desc.FindAll((LangString v) => !string.IsNullOrWhiteSpace(v.value));
		m_DescList.Clear();
		for (int num = 0; num < list.Count; num++)
		{
			if (num < m_LaborCfg.laborParameter.Count)
			{
				m_DescList.Add(StringTool.Format(list.get_Item(num).value, GetLaborBuffValue(num)));
			}
		}
		m_iconLabor.Value = m_LaborCfg.icon[0];
		m_txtLaborName.Value = StringTool.Format(TDWordsTable.GetValue("ui_homecenter_labor"), m_LaborCfg.name);
		m_txtLaborValue.Value = StringTool.Format("{0}", m_LaborInfo.laborGrade);
		m_tableViewDesc.totalCount = m_DescList.Count + ((m_TalentCfg != null) ? 1 : 0);
		m_tableViewDesc.ReloadData();
	}

	public void Clear()
	{
		m_tableViewDesc.totalCount = 0;
		m_tableViewDesc.ReloadData();
	}
}
