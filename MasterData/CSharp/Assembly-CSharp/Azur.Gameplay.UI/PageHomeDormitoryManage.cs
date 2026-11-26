using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using Unity.Mathematics;

namespace Azur.Gameplay.UI;

[CSPage("pageHomeDormitoryManage")]
public class PageHomeDormitoryManage : Page
{
	private int m_curHomeDormBuildingNum;

	private int m_maxHomeDormBuildingNum;

	private List<HomeBuildData> m_homeDormBuildDataList = new List<HomeBuildData>();

	private Dictionary<uint, CellManageDormitory> m_buildingGuid2CellManageDormitory = new Dictionary<uint, CellManageDormitory>();

	private LTextMeshProUGUI m_homeDormBuildingNumText;

	private LGridView m_cellManageDormitoryGridView;

	private TableComponent<CellManageDormitory> m_cellManageDormitoryTableComponent;

	public override void Created()
	{
		EventAdapter<EPageHomeDromitoryManageEvent>.CreateInstance();
		EventAdapter<EPageHomeDromitoryManageEvent>.instance.Listen(EPageHomeDromitoryManageEvent.ClickCellManageDormitoryHero, OnClickCellManageDormitoryHero);
		m_homeDormBuildingNumText = bind.GetComponent<LTextMeshProUGUI>("homeDormBuildingNumText");
		m_cellManageDormitoryGridView = bind.GetComponent<LGridView>("cellManageDormitoryGridView");
		LGridView cellManageDormitoryGridView = m_cellManageDormitoryGridView;
		cellManageDormitoryGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(cellManageDormitoryGridView.cellOnUseDelegate, new CellOnUseDelegate(OnGridViewAddCell));
		m_cellManageDormitoryTableComponent = AddComponent<TableComponent<CellManageDormitory>>();
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
	}

	public override void OnClose()
	{
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
		m_buildingGuid2CellManageDormitory.Clear();
		m_buildingGuid2CellManageDormitory = null;
		m_homeDormBuildDataList.Clear();
		m_homeDormBuildDataList = null;
		LGridView cellManageDormitoryGridView = m_cellManageDormitoryGridView;
		cellManageDormitoryGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(cellManageDormitoryGridView.cellOnUseDelegate, new CellOnUseDelegate(OnGridViewAddCell));
		m_cellManageDormitoryGridView = null;
		m_homeDormBuildingNumText = null;
		m_maxHomeDormBuildingNum = 0;
		m_curHomeDormBuildingNum = 0;
		EventAdapter<EPageHomeDromitoryManageEvent>.instance.Dispose();
		OnCloseCallback();
	}

	public override void OnPreOpen()
	{
		RefreshData();
		RefreshView();
	}

	private void OnHomeBuildSync(EHomeStoreEvent eHomeStoreEvent, VarList varList)
	{
		object obj = varList.GetObject(0);
		if (obj == null || !(obj is List<uint> list))
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			uint key = list.get_Item(i);
			if (m_buildingGuid2CellManageDormitory.ContainsKey(key))
			{
				CellManageDormitory cellManageDormitory = m_buildingGuid2CellManageDormitory.get_Item(key);
				cellManageDormitory.RefreshDynamicData();
				cellManageDormitory.RefreshView();
			}
		}
	}

	private void OnClickCellManageDormitoryHero(EPageHomeDromitoryManageEvent ePageHomeDromitoryManageEvent, VarList varList)
	{
		uint buildingGuid = varList.GetUint(0);
		int selectHomeDormIndex = varList.GetInt(1);
		PageHomeDormitoryUIOptions pageHomeDormitoryUIOptions = ClassManager.Get<PageHomeDormitoryUIOptions>();
		pageHomeDormitoryUIOptions.BuildingGuid = buildingGuid;
		pageHomeDormitoryUIOptions.SelectHomeDormIndex = selectHomeDormIndex;
		UIManager.Open("pageHomeDormitory", pageHomeDormitoryUIOptions);
	}

	private void RefreshData()
	{
		Dictionary<uint, HomeBuildData> buildDatas = StoreManager.GetStore<HomeStore>().GetBuildDatas();
		m_curHomeDormBuildingNum = 0;
		m_homeDormBuildDataList.Clear();
		foreach (KeyValuePair<uint, HomeBuildData> item in buildDatas)
		{
			HomeBuildData value = item.Value;
			if (value.GetBuildType() == WorldMapBuildType.WmbtDorm)
			{
				m_curHomeDormBuildingNum++;
				m_homeDormBuildDataList.Add(value);
			}
		}
		m_homeDormBuildDataList.Sort((HomeBuildData left, HomeBuildData right) => (int)((left.buildId != right.buildId) ? (left.buildId - right.buildId) : (left.guid - right.guid)));
		m_maxHomeDormBuildingNum = TDHomeBuildingNumTable.GetCurMaxCanBuildNumByBuildingType(5);
	}

	private void RefreshView()
	{
		m_homeDormBuildingNumText.text = string.Format(TDWordsTable.GetValue("home_dorm_limit"), m_curHomeDormBuildingNum, m_maxHomeDormBuildingNum);
		int num = (int)math.ceil((float)m_maxHomeDormBuildingNum / 3f) * 3;
		m_cellManageDormitoryGridView.totalCount = math.max(num, 6);
		m_cellManageDormitoryGridView.ReloadData();
		m_cellManageDormitoryGridView.disableScroll = num <= 6;
	}

	private void OnGridViewAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellManageDormitory cellManageDormitory = m_cellManageDormitoryTableComponent.Spawn(cell.gameObject, id);
		CellManageDormitoryBaseData cellManageDormitoryBaseData = new CellManageDormitoryBaseData
		{
			BuildingGuid = ((id < m_homeDormBuildDataList.Count) ? m_homeDormBuildDataList.get_Item(id).guid : 0u),
			Index = id,
			MaxCanBuildDormNum = m_maxHomeDormBuildingNum,
			CellTotalCount = m_cellManageDormitoryGridView.totalCount
		};
		cellManageDormitory.RefreshData(cellManageDormitoryBaseData);
		cellManageDormitory.RefreshView();
		m_buildingGuid2CellManageDormitory.set_Item(cellManageDormitoryBaseData.BuildingGuid, cellManageDormitory);
	}
}
