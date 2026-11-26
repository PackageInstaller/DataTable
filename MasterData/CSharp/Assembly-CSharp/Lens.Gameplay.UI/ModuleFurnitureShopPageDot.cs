using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleFurnitureShopPageDot : UIModule
{
	private const string LIST_DOT = "list_dot";

	private LListBinderModuleWrap<CellHomeFurnitureShopDot> m_listDot;

	private int m_count;

	private int m_currentIndex;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listDot = new LListBinderModuleWrap<CellHomeFurnitureShopDot>("list_dot", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listDot.Dispose();
	}

	public override void Created()
	{
		m_listDot.SetOnAddAction(OnRefreshCell);
		RefreshModule();
	}

	private void OnRefreshCell(GameObject obj, int index, bool flag, CellHomeFurnitureShopDot cell)
	{
		if (index >= 0 && index < m_count)
		{
			bool isLastIndex = index == m_count - 1;
			cell.SetCellData(index, index == m_currentIndex, isLastIndex);
		}
	}

	public void InitModule(int count, int currentIndex)
	{
		m_count = count;
		m_currentIndex = currentIndex;
		RefreshModule();
	}

	private void RefreshModule()
	{
		if (bind != null)
		{
			m_listDot.Count = m_count;
		}
	}

	public void SetSelected(int currentIndex)
	{
		m_currentIndex = currentIndex;
		RefreshListSelected();
	}

	private void RefreshListSelected()
	{
		foreach (CellHomeFurnitureShopDot item in m_listDot.ModuleTable)
		{
			item.SetSelected(m_currentIndex == item.Index);
		}
	}
}
