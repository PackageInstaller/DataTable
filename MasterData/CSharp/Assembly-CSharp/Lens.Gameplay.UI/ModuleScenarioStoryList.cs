using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleScenarioStoryList : UIModule
{
	private const string GRID_VIEW_STORY_LIST = "gridViewStoryList";

	private LGridViewBinderModuleWrap<CellScenarioStoryItem> m_gridViewStoryList;

	private List<CellScenarioStoryItemOpts> m_storyList = new List<CellScenarioStoryItemOpts>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_gridViewStoryList = new LGridViewBinderModuleWrap<CellScenarioStoryItem>("gridViewStoryList", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_gridViewStoryList.Dispose();
	}

	public override void Created()
	{
		m_gridViewStoryList.SetOnAddAction(SetStoryCell);
	}

	public override void OnClose()
	{
		base.OnClose();
		ClearStoryList();
	}

	public void SetData()
	{
		GetStoryList();
		m_gridViewStoryList.Count = m_storyList.Count;
	}

	private void GetStoryList()
	{
		m_storyList.Clear();
		int curSelectionID = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
		foreach (KeyValuePair<int, TDGameEventsCulStarting> item in TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance())
		{
			if (item.Value.systemId == curSelectionID)
			{
				CellScenarioStoryItemOpts cellScenarioStoryItemOpts = CellScenarioStoryItemOpts.SetData(item.Value);
				if (cellScenarioStoryItemOpts != null)
				{
					m_storyList.Add(cellScenarioStoryItemOpts);
				}
			}
		}
		m_storyList.Sort((CellScenarioStoryItemOpts x, CellScenarioStoryItemOpts y) => x.unLockType.CompareTo(y.unLockType));
	}

	private void ClearStoryList()
	{
		foreach (CellScenarioStoryItemOpts story in m_storyList)
		{
			story.Clear();
		}
		m_storyList.Clear();
	}

	private void SetStoryCell(GameObject go, int index, bool isAnim, CellScenarioStoryItem cell)
	{
		if (index >= 0 && index < m_storyList.Count)
		{
			cell.SetData(m_storyList.get_Item(index));
		}
	}
}
