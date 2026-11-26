using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class ModuleExploreGroup_play : UIModule
{
	private const string TOGGLE_FINISH = "toggle_finish";

	private const string TXT_NAME_ON = "txt_nameOn";

	private const string TXT_NAME_OFF = "txt_nameOff";

	private const string LIST_DETAIL = "list_detail";

	private LToggleBinderWrapBool m_toggleFinish;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameOn;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameOff;

	private LListBinderModuleWrap<CellExploreDetail> m_listDetail;

	private readonly List<ExploreDetailCellData> m_items = new List<ExploreDetailCellData>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleFinish = new LToggleBinderWrapBool("toggle_finish", bind);
		m_txtNameOn = new LTextMeshProUGUIBinderWrap<string>("txt_nameOn", bind);
		m_txtNameOff = new LTextMeshProUGUIBinderWrap<string>("txt_nameOff", bind);
		m_listDetail = new LListBinderModuleWrap<CellExploreDetail>("list_detail", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listDetail.Dispose();
	}

	public override void Created()
	{
		m_listDetail.SetOnAddAction(OnAddDetail);
	}

	public void SetDataContent(ExploreGroupContentData data)
	{
		m_items.Clear();
		int num = 0;
		int num2 = 0;
		if (data?.groupData != null)
		{
			foreach (TDExplore groupDatum in data.groupData)
			{
				if (!ExploreGroupUtility.TryGetMissionInfo(groupDatum.id, out var complete, out var num3))
				{
					complete = false;
					num3 = 0;
				}
				int num4 = CalculateTargetNum(data.sceneId, groupDatum);
				num += num3;
				num2 += num4;
				string text = groupDatum.exploreName?.value ?? string.Empty;
				string text2 = $"{num3}/{num4}";
				m_items.Add(new ExploreDetailCellData
				{
					id = groupDatum.id,
					toggle_finish = complete,
					txt_detailOn = text,
					txt_numOn = text2,
					txt_detailOff = text,
					txt_numOff = text2,
					data = groupDatum
				});
			}
		}
		m_items.Sort((ExploreDetailCellData a, ExploreDetailCellData b) => a.id.CompareTo(b.id));
		int num5 = ((num > num2) ? num2 : num);
		string value = $"{data?.name ?? string.Empty}【{num5}/{num2}】";
		m_toggleFinish.Value = num >= num2 && num > 0;
		m_txtNameOn.Value = value;
		m_txtNameOff.Value = value;
		m_listDetail.Count = m_items.Count;
	}

	private int CalculateTargetNum(int sceneId, TDExplore explore)
	{
		return ((MapExploreFilterType)explore.filler) switch
		{
			MapExploreFilterType.Spawner => CalculateSpawnerTargetNum(sceneId, explore.fillerspawner), 
			MapExploreFilterType.CollectionBuilding => CalculateCollectionBuildingTargetNum(sceneId, explore.fillerspawner), 
			_ => explore.fillercount, 
		};
	}

	private int CalculateSpawnerTargetNum(int sceneId, List<int> objectTypeIds)
	{
		if (objectTypeIds == null || objectTypeIds.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, TDWorldSpawner> item in TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetInstance())
		{
			TDWorldSpawner value = item.Value;
			if (objectTypeIds.Contains(value.objectType))
			{
				List<TDWorldmap> allDataBySpawnerId = TDWorldmapTable.GetAllDataBySpawnerId(sceneId, value.id);
				if (allDataBySpawnerId != null)
				{
					num += allDataBySpawnerId.Count;
				}
			}
		}
		return num;
	}

	private int CalculateCollectionBuildingTargetNum(int sceneId, List<int> filterData)
	{
		if (filterData == null || filterData.Count == 0)
		{
			return 0;
		}
		int num = filterData.get_Item(0);
		int num2 = 0;
		foreach (KeyValuePair<int, TDHomeCollectionWorld> item in TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance())
		{
			TDHomeCollectionWorld value = item.Value;
			if (value.type == num)
			{
				TDDomain data = TDBaseTable<TDDomainTable, TDDomain, int>.GetData(value.domainId);
				if (data.rowOffset != 0 && data.sceneId == sceneId)
				{
					num2++;
				}
			}
		}
		return num2;
	}

	private void OnAddDetail(GameObject go, int index, bool isReload, CellExploreDetail cell)
	{
		if (cell != null && index >= 0 && index < m_items.Count)
		{
			cell.SetDataContent(m_items.get_Item(index), index);
		}
	}
}
