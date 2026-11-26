using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellWildCollectionEffectBuildType : UIModule
{
	protected const string TXT_TYPE_NAME = "txtTypeName";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTypeName;

	protected const string TABLE_VIEW = "tableView";

	protected const string CONTENT_TRAN = "contentTran";

	protected LTableView m_tableView;

	protected RectTransform m_contentTran;

	private readonly List<int> curWildCollectionWorldIdList = new List<int>();

	private TableComponent<CellWildCollectionEffectSingleBuilding> m_tableSingleBuilding;

	private int m_areaId;

	private int m_wildType;

	private int m_refreshTimer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tableView = bind.GetComponent<LTableView>("tableView");
		m_txtTypeName = new LTextMeshProUGUIBinderWrap<string>("txtTypeName", bind);
		m_contentTran = bind.GetComponent<RectTransform>("contentTran");
	}

	public override void Created()
	{
		m_tableSingleBuilding = AddComponent<TableComponent<CellWildCollectionEffectSingleBuilding>>();
		LTableView tableView = m_tableView;
		tableView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(tableView.cellOnUseDelegate, new CellOnUseDelegate(OnTableView_GenerateSingleBuilding));
		LTableView tableView2 = m_tableView;
		tableView2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(tableView2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnTableView_ReleaseSingleBuilding));
	}

	public void SetData(int index, int areaId, int wildType, List<int> collectionWorldIdList)
	{
		m_areaId = areaId;
		m_wildType = wildType;
		curWildCollectionWorldIdList.Clear();
		TDHomeBuildingCollectionType data = TDBaseTable<TDHomeBuildingCollectionTypeTable, TDHomeBuildingCollectionType, int>.GetData(wildType);
		m_txtTypeName.Value = data.name.value;
		HomeStore store = StoreManager.GetStore<HomeStore>();
		for (int i = 0; i < collectionWorldIdList.Count; i++)
		{
			int item = collectionWorldIdList.get_Item(i);
			curWildCollectionWorldIdList.Add(item);
		}
		HomeStoreModule_WorldCollect worldCollectModule = store.WorldCollectModule;
		curWildCollectionWorldIdList.Sort((int a, int b) =>
		{
			bool flag = worldCollectModule.OnGetDataByCollectBuildId(a) != null;
			bool flag2 = worldCollectModule.OnGetDataByCollectBuildId(b) != null;
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			int sort = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(a).sort;
			int sort2 = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(b).sort;
			return sort.CompareTo(sort2);
		});
		RefreshSingleBuildingList(curWildCollectionWorldIdList.Count);
	}

	public override void OnClose()
	{
		if (m_refreshTimer != 0)
		{
			TimerMgr.instance.Stop(m_refreshTimer);
		}
		curWildCollectionWorldIdList.Clear();
		base.OnClose();
	}

	private void OnTableView_GenerateSingleBuilding(LTableViewCell cell, bool isStart, bool isReload)
	{
		CellWildCollectionEffectSingleBuilding cellWildCollectionEffectSingleBuilding = m_tableSingleBuilding.Spawn(cell.gameObject);
		m_tableView.SetTableComponent(bAdd: true, cell.id, cellWildCollectionEffectSingleBuilding);
		if (cell.id >= 0 && cell.id < curWildCollectionWorldIdList.Count)
		{
			cellWildCollectionEffectSingleBuilding.SetData(cell.id, curWildCollectionWorldIdList.get_Item(cell.id));
		}
	}

	private void OnTableView_ReleaseSingleBuilding(LTableViewCell cell)
	{
		m_tableSingleBuilding.GetCellByObject(cell.gameObject)?.OnRecycle();
	}

	private void RefreshSingleBuildingList(int count)
	{
		m_tableView.totalCount = count;
		m_tableView.ReloadData();
		if (m_refreshTimer != 0)
		{
			TimerMgr.instance.Stop(m_refreshTimer);
		}
		m_refreshTimer = TimerMgr.instance.Once((float _) =>
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_contentTran);
			m_refreshTimer = 0;
		}, 0f);
	}
}
